using System;
using System.Collections.Generic;
using System.Text;

namespace SmallWonders.Core
{
    // SW-C01d: what might the recipient take a noticed giant point to mean?
    //
    // Interpretation, not translation. The player's meaning is never read: Core does not even store one, and Interpret
    // receives only the resident and the cell the fingertip was over. It deliberately does not receive the record's
    // Referent, so where several objects share a cell the resident cannot tell which one the giant meant.
    // An interpretation may be wrong, ambiguous or missing. It is not consent, willingness or a response, and nothing in
    // Simulation reads it: no action, need, affect, relationship, memory, learned association, resource or RNG effect.
    // Later C01 stages (willingness since SW-C01e, response since SW-C01f) must read this record, not recompute it.
    //
    // Model. For each object at the indicated cell that this resident knows (Agent.Perceived):
    //   RelevantToActivity  their current action uses that object, or their own open intention does
    //   SuggestingUse       they know a use of it AND have their own reason for that use: it serves one of their
    //                       drives, or relieves their least satisfied need (within the use's authored maxSatisfaction)
    //   ShowingObject       they know a use of it or remember an experience with it, so it means something to them
    // The first two explain why the giant might point there; ShowingObject does not, so it leads only when neither of
    // them applies. Exactly one leading candidate is Formed (Selected). Several are Ambiguous and none is selected: no
    // draw and no score breaks the tie. No candidate at all is Unclear, with a reason. No confidence number is recorded.
    //
    // Timing. Evaluated once, in the tick the point is noticed, directly after perception: tick-boundary state after
    // commands and before needs, decisions and movement, in ledger (sequence) order. Context changing later never
    // revises it. Each point is read alone: repetition is not evidence, because no convention is learned yet.
    public enum GestureMeaning { RelevantToActivity, SuggestingUse, ShowingObject }
    public enum InterpretationOutcome { Formed, Ambiguous, Unclear }
    public enum UnclearReason
    {
        None,
        NothingThere,        // no object at the indicated cell when they looked
        UnfamiliarObject,    // objects there, none this resident knows
        NoKnownSignificance  // known object, but no use known and no experience remembered
    }
    [Flags] public enum MeaningEvidence
    {
        None=0,
        KnownUse=1,       // Agent.KnownUses
        CurrentAction=2,  // Agent.Action uses the object
        OpenIntention=4,  // Experience.Intention, still open
        PressingNeed=8,   // the use relieves their least satisfied need
        Drive=16,         // the use serves one of their drives
        Remembered=32     // a retained memory about this very object (Experience.Memories)
    }
    [Serializable] public sealed class CandidateMeaning
    {
        public GestureMeaning Meaning; public long Object;
        public string Use="";                    // action ID; empty for ShowingObject
        public MeaningEvidence Evidence; public long Memory; // Memory: latest supporting Episode.Id, else 0
        public override string ToString()=>$"{Meaning}/{Use}@{Object}[{(int)Evidence}]m{Memory}";
    }
    [Serializable] public sealed class PointInterpretation
    {
        public InterpretationOutcome Outcome; public UnclearReason Unclear;
        public long Tick=-1;
        // Context read at that tick, kept for inspection: current action ID ("" if none), least satisfied need and its
        // value, objects at the indicated cell and how many of them this resident knew.
        public string Activity=""; public int LeastNeed,LeastNeedValue,ObjectsThere,ObjectsKnown;
        public List<CandidateMeaning> Candidates=new List<CandidateMeaning>(); // meaning, object, use order; bounded
        public int Omitted;       // candidates beyond the bound
        public int Selected=-1;   // index into Candidates when Formed, else -1
        public CandidateMeaning Reading=>Selected<0?null:Candidates[Selected];
        public override string ToString()=>$"{Outcome}|{Unclear}|{Tick}|{Activity}|{LeastNeed}={LeastNeedValue}|{ObjectsKnown}/{ObjectsThere}|{Selected}|{string.Join(",",Candidates)}|+{Omitted}";
    }
    public sealed partial class Simulation
    {
        public const string InterpretationContract="c01d-interpret-1";
        public const int CandidateMeaningLimit=8;
        public long PointsFormed,PointsAmbiguous,PointsUnclear;

        // Pure: reads current authority only, never writes state or draws RNG. Public for tests and inspection.
        public PointInterpretation Interpret(Agent a,int gestureCell)
        {
            var r=new PointInterpretation{Tick=Tick,Activity=a.Action?.Candidate.Def.Id??""};
            for(int i=1;i<a.Needs.Length;i++)if(a.Needs[i]<a.Needs[r.LeastNeed])r.LeastNeed=i;
            r.LeastNeedValue=a.Needs[r.LeastNeed];
            var all=new List<CandidateMeaning>();
            foreach(var o in Items)
            {
                if(o.Ownership==Ownership.Retired||WhereIs(o)!=gestureCell)continue;
                r.ObjectsThere++;if(!a.Perceived.Contains(o.Id))continue;
                r.ObjectsKnown++;ConsiderObject(a,o,r.LeastNeedValue,all);
            }
            all.Sort((x,y)=>{int n=x.Meaning.CompareTo(y.Meaning);if(n!=0)return n;n=x.Object.CompareTo(y.Object);return n!=0?n:StringComparer.Ordinal.Compare(x.Use,y.Use);});
            int explaining=all.FindAll(c=>c.Meaning!=GestureMeaning.ShowingObject).Count,leading=explaining>0?explaining:all.Count;
            if(all.Count==0)
            {
                r.Outcome=InterpretationOutcome.Unclear;
                r.Unclear=r.ObjectsThere==0?UnclearReason.NothingThere:r.ObjectsKnown==0?UnclearReason.UnfamiliarObject:UnclearReason.NoKnownSignificance;
            }
            else if(leading==1){r.Outcome=InterpretationOutcome.Formed;r.Selected=0;} // sorted: explaining meanings come first
            else r.Outcome=InterpretationOutcome.Ambiguous;
            r.Omitted=Math.Max(0,all.Count-CandidateMeaningLimit);if(r.Omitted>0)all.RemoveRange(CandidateMeaningLimit,r.Omitted);
            r.Candidates=all;return r;
        }
        int WhereIs(Item o)=>o.Ownership==Ownership.CarriedByAgent?Agent(o.Owner)?.Cell??o.Cell:o.Cell;
        void ConsiderObject(Agent a,Item o,int least,List<CandidateMeaning> result)
        {
            var x=a.Action;string doing=x!=null&&(Array.IndexOf(x.Candidate.Resources,o.Id)>=0||x.Candidate.Def.Family=="Assemble"&&o.Id==Construction.Component)?x.Candidate.Def.Id:"";
            string intending=Tick<a.Life.IntentUntil?a.Life.Intention:"";
            bool significant=o.Kind=="clip"&&a.KnownUses.Contains("clip-hook"); // the one discovered use without an action of its own
            foreach(var d in Catalog.Actions)
            {
                bool affords=Affords(o,d),known=a.KnownUses.Contains(d.Id);
                var own=MeaningEvidence.None;
                if(d.Id==doing)own|=MeaningEvidence.CurrentAction;
                if(affords&&d.Id==intending)own|=MeaningEvidence.OpenIntention;
                if(own==0&&!(affords&&known))continue;
                if(known){own|=MeaningEvidence.KnownUse;significant=true;}
                if(d.ReliefNeed>=0&&a.Needs[d.ReliefNeed]==least&&least<1000&&least<=d.MaxSatisfaction)own|=MeaningEvidence.PressingNeed;
                if(Array.IndexOf(a.Drives,d.Drive)>=0)own|=MeaningEvidence.Drive;
                bool active=(own&(MeaningEvidence.CurrentAction|MeaningEvidence.OpenIntention))!=0,motivated=(own&(MeaningEvidence.PressingNeed|MeaningEvidence.Drive))!=0;
                if(active||motivated)result.Add(Recall(a,new CandidateMeaning{Meaning=active?GestureMeaning.RelevantToActivity:GestureMeaning.SuggestingUse,Object=o.Id,Use=d.Id,Evidence=own}));
            }
            var shown=Recall(a,new CandidateMeaning{Meaning=GestureMeaning.ShowingObject,Object=o.Id,Evidence=significant?MeaningEvidence.KnownUse:MeaningEvidence.None});
            if(shown.Evidence!=MeaningEvidence.None)result.Add(shown);
        }
        // Whether an authored action is a use of this object as it stands now, mirroring the targets Candidates() builds.
        // Feasibility (path, claims, stock, cooldown) is left out: that belongs to willingness and response.
        bool Affords(Item o,Definition d)
        {
            if(d.Target=="dish")return o.Id==Construction.Component&&o.Ownership==Ownership.InstalledInProject;
            if(o.Ownership!=Ownership.AtSlot)return false;
            if(d.Target=="food")return o.Kind=="food"||o.Kind=="source";
            if(d.Target=="project")return o.Id==Construction.Component&&Construction.Stage==(d.Family=="Deliver"?0:2);
            return o.Kind==d.Target&&(d.Family!="Decorate"||o.Decoration==0);
        }
        // Only memories this resident still holds about this object (and this use, if the meaning names one).
        static CandidateMeaning Recall(Agent a,CandidateMeaning c)
        {
            foreach(var m in a.Life.Memories)if(m.Target==c.Object&&(c.Use==""||m.Use==c.Use)&&m.Id>c.Memory)c.Memory=m.Id;
            if(c.Memory>0)c.Evidence|=MeaningEvidence.Remembered;return c;
        }
        void InterpretPoints()
        {
            foreach(var p in Points)
            {
                if(p.Perception!=PointPerception.Noticed||p.Interpretation!=null)continue;
                var r=p.Interpretation=Interpret(Agent(p.Recipient),p.ReferentCell);
                if(r.Outcome==InterpretationOutcome.Formed)PointsFormed++;else if(r.Outcome==InterpretationOutcome.Ambiguous)PointsAmbiguous++;else PointsUnclear++;
                Emit("PointInterpreted",p.Recipient,r.Reading?.Object??0,p.Sequence,r.Outcome+" "+(r.Reading?.ToString()??(r.Outcome==InterpretationOutcome.Unclear?r.Unclear.ToString():r.Candidates.Count+" candidates")));
            }
        }
        // Appended only once a point has been noticed, as its own section, so the C01b and C01c sections are byte-identical.
        void AppendInterpretation(StringBuilder b)
        {
            if(PointsNoticed==0)return;
            b.Append("|interpret:").Append(InterpretationContract).Append(':').Append(PointsFormed).Append(':').Append(PointsAmbiguous).Append(':').Append(PointsUnclear);
            foreach(var p in Points)if(p.Interpretation!=null)b.Append("|ip:").Append(p.Sequence).Append(':').Append(p.Interpretation.ToString().Replace('|',':'));
        }
        void ValidateInterpretation()
        {
            foreach(var p in Points)
            {
                var r=p.Interpretation;
                if((p.Perception==PointPerception.Noticed)!=(r!=null))throw new InvalidOperationException("Interpretation without exactly one noticed point");
                if(r==null)continue;
                if(r.Tick!=p.PerceivedTick||r.Candidates.Count>CandidateMeaningLimit||(r.Outcome==InterpretationOutcome.Formed)!=(r.Selected==0)||r.Selected>=r.Candidates.Count
                    ||(r.Outcome==InterpretationOutcome.Unclear)!=(r.Candidates.Count==0)||(r.Outcome==InterpretationOutcome.Unclear)!=(r.Unclear!=UnclearReason.None))
                    throw new InvalidOperationException("Interpretation record");
            }
            if(PointsFormed<0||PointsAmbiguous<0||PointsUnclear<0||PointsFormed+PointsAmbiguous+PointsUnclear!=PointsNoticed)throw new InvalidOperationException("Interpretation totals");
        }
    }
}
