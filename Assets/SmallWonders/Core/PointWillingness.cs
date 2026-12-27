using System;
using System.Text;

namespace SmallWonders.Core
{
    // SW-C01e: does the recipient, for their own reasons, feel like doing what they take a giant point to suggest?
    //
    // A private disposition. It is not an answer to the giant, not a promise and not a decision to act: nothing in
    // Simulation reads it, and it has no action, intention, need, affect, relationship, memory, resource or RNG effect.
    // Weigh receives only the resident and their own interpretation, never the GiantPoint, so neither the player's referent
    // nor their meaning can matter. Feelings about the giant are not read, and there is no obedience or compliance value.
    // Later C01 stages (response since SW-C01f; action) must read this record, not recompute it.
    //
    // Applicability. Only a Formed SuggestingUse reading suggests that the resident do something. Every other reading is
    // recorded NotApplicable with its basis, so being shown something, being pointed at about one's own activity, not
    // knowing which meaning fits and not understanding at all are never mistaken for unwillingness.
    //
    // Model. Two questions, answered from existing state, with every reason recorded:
    //   appeal: what speaks for and against the act itself, to this resident
    //   moment: what else has a claim on them now
    //                                       free         preoccupied   more important activity, or urgent need
    //   appealing (reasons for only)        Inclined     Undecided     Disinclined
    //   mixed, or indifferent (no reasons)  Undecided    Disinclined   Disinclined
    //   unappealing (reasons against only)  Disinclined  Disinclined   Disinclined
    // SW-C01f (c01f-willing-2): an activity claims them according to what interrupting it would cost (Interruptibility.cs).
    // Free leisure is no claim, Costly preoccupies them as every activity did in c01e-willing-1, and Important or Critical
    // comes first. Being free is not being willing: the appeal is weighed exactly as before.
    // One exception comes first: an act that relieves their own urgent need is Inclined whatever else speaks against it,
    // unless their other vital need is urgent too (Undecided). Reasons are never counted, weighted or drawn.
    //
    // Feasibility (path, claims, stock, stage, cooldown) is deliberately not consulted: a resident may be willing to do what
    // they cannot do now. That check stays with Core's action selection.
    //
    // Timing. Evaluated once, in the tick the interpretation is formed, directly after it: tick-boundary state after
    // commands and before needs, decisions and movement, in ledger (sequence) order. Never revised.
    // Open follow-ups carry no promise, assignee or strength. Record the evidence at the moment of weighing.
    public enum PlanBasis { None, Ordinary, WantingNeed, SponsoredTask }
    public enum Disposition { NotApplicable, Inclined, Disinclined, Undecided }
    public enum WillingnessBasis
    {
        Suggestion,       // they think the giant suggests a use: the only basis with a disposition
        ShownSomething,   // formed, but only draws their attention to an object
        OwnActivity,      // formed, about what they already do or already plan
        AmbiguousMeaning, // several readings fit; none to be willing about
        UnclearMeaning    // not understood
    }
    public enum WillingnessGrounds
    {
        None,             // not applicable
        UrgentRelief,     // Inclined: it relieves their own urgent need
        OwnReasons,       // Inclined: appeals to them and nothing else claims them
        TwoUrgentNeeds,   // Undecided: it relieves one urgent need while the other is urgent too
        Preoccupied,      // Undecided: appeals to them, but something else claims them
        MixedFeelings,    // Undecided: reasons both ways
        Indifferent,      // Undecided: no reason either way
        MoreUrgentNeed,   // Disinclined: hunger or tiredness first
        NotEnoughAppeal,  // Disinclined: mixed or indifferent, and something else claims them
        Unappealing,      // Disinclined: only reasons against
        MoreImportantActivity // Disinclined: what they are doing matters more just now (SW-C01f)
    }
    [Flags] public enum Motive
    {
        None=0,
        // For the act.
        NeedServed=1,          // relieves a need of theirs that is wanting
        Drive=2,               // serves one of their drives
        Value=4,               // expresses one of their values
        Preference=8,          // a kind of thing they like
        Temperament=16,        // suits their adventurous, inventive, playful or sociable side
        HouseholdTask=32,      // the household needs it now and they are altruistic
        GoodExperience=64,     // their latest retained memory of this use is good
        // Against the act.
        AlreadySatisfied=128,  // the need it relieves is above the use's authored maxSatisfaction
        Dislike=256,           // a kind of thing they dislike
        AgainstTemperament=512,// company for the unsociable, or solitude for the sociable
        Risk=1024,             // authored risk, and they are not adventurous
        BadExperience=2048,    // their latest retained memory of this use is bad
        // Other claims on them now.
        UrgentNeed=4096,       // hunger or tiredness is urgent and this does not relieve it
        CompetingNeed=8192,    // another wanting need is lower than the one this relieves
        CurrentActivity=16384, // in the middle of something that is not freely interruptible (SW-C01f; any chosen activity before)
        OtherIntention=32768   // an open plan backed by a current need or sponsored task
    }
    [Serializable] public sealed class PointWillingness
    {
        public WillingnessBasis Basis; public Disposition Disposition; public WillingnessGrounds Grounds;
        public long Tick=-1;
        // What was weighed. All empty when not applicable: nothing was weighed.
        public string Use=""; public long Object;
        public Motive Supporting,Opposing,Competing;
        public int NeedServed=-1,NeedServedValue; // the need the use relieves, if any
        public int OtherNeed=-1,OtherNeedValue;   // the urgent or competing need, if any
        public string Activity="",Intention="";   // what they are doing, counted or not (CurrentActivity says which); Intention even when an ordinary plan does not compete
        public PlanBasis Plan;
        public Interruptibility Hold; public HoldReason HoldReason; // what interrupting it would cost, and why
        public long Memory;                       // Episode.Id behind Good/BadExperience, else 0
        public bool Applicable=>Basis==WillingnessBasis.Suggestion;
        public override string ToString()=>$"{Basis}|{Disposition}|{Grounds}|{Tick}|{Use}@{Object}|+{(int)Supporting}|-{(int)Opposing}|~{(int)Competing}|{NeedServed}={NeedServedValue}|{OtherNeed}={OtherNeedValue}|{Activity}|{Intention}|m{Memory}"+(Applicable?$"|{Hold}/{HoldReason}":"")+(Plan==PlanBasis.None?"":"|plan="+Plan);
    }
    public sealed partial class Simulation
    {
        public const string WillingnessContract="c01g-willing-3";
        // Both levels already decide residents' social willingness (SocialOpportunity.cs): below 500 they want company;
        // below 250 nourishment or rest they decline it. Midpoint is where Utility changes the sign of sociability.
        public const int WantingNeed=500,UrgentVitalNeed=250,TemperamentMidpoint=500;
        public long PointsInclined,PointsDisinclined,PointsUndecided,PointsWithoutSuggestion;

        // Pure: reads current authority only, never writes state or draws RNG. Public for tests and inspection.
        public PointWillingness Weigh(Agent a,PointInterpretation reading)
        {
            var r=new PointWillingness{Tick=Tick,Basis=BasisOf(reading)};
            if(!r.Applicable)return r;
            var d=Catalog.Actions.Find(x=>x.Id==reading.Reading.Use);r.Use=d.Id;r.Object=reading.Reading.Object;
            WeighAppeal(a,d,r);WeighMoment(a,d,r);Settle(r);return r;
        }
        static WillingnessBasis BasisOf(PointInterpretation reading)=>
            reading.Outcome==InterpretationOutcome.Ambiguous?WillingnessBasis.AmbiguousMeaning:
            reading.Outcome==InterpretationOutcome.Unclear?WillingnessBasis.UnclearMeaning:
            reading.Reading.Meaning==GestureMeaning.SuggestingUse?WillingnessBasis.Suggestion:
            reading.Reading.Meaning==GestureMeaning.RelevantToActivity?WillingnessBasis.OwnActivity:WillingnessBasis.ShownSomething;
        void WeighAppeal(Agent a,Definition d,PointWillingness r)
        {
            if(d.ReliefNeed>=0)
            {
                r.NeedServed=d.ReliefNeed;r.NeedServedValue=a.Needs[d.ReliefNeed];
                if(r.NeedServedValue>d.MaxSatisfaction)r.Opposing|=Motive.AlreadySatisfied;
                else if(r.NeedServedValue<WantingNeed)r.Supporting|=Motive.NeedServed;
            }
            if(Array.IndexOf(a.Drives,d.Drive)>=0)r.Supporting|=Motive.Drive;
            if(Array.IndexOf(a.Values,d.Value)>=0)r.Supporting|=Motive.Value;
            int liked=Array.IndexOf(a.PreferenceTags,d.Preference);
            if(liked>=0&&a.PreferenceWeights[liked]!=0){if(a.PreferenceWeights[liked]>0)r.Supporting|=Motive.Preference;else r.Opposing|=Motive.Dislike;}
            // The same family-to-trait pairs Utility scores, including lived temperament offsets. Only sociability cuts both ways there.
            bool Has(int trait)=>a.Traits[trait]+a.Life.Offset[trait]>TemperamentMidpoint;
            switch(d.Family)
            {
                case "Explore": case "Expedition": if(Has(0))r.Supporting|=Motive.Temperament;break;
                case "Inspect": case "Experiment": if(Has(2))r.Supporting|=Motive.Temperament;break;
                case "Play": if(Has(3))r.Supporting|=Motive.Temperament;break;
                case "Relax": if(Has(1))r.Supporting|=Motive.Temperament;else r.Opposing|=Motive.AgainstTemperament;break;
                case "Quiet": if(Has(1))r.Opposing|=Motive.AgainstTemperament;else r.Supporting|=Motive.Temperament;break;
            }
            if(d.Risk>0&&!Has(0))r.Opposing|=Motive.Risk;
            if(d.Benefit>0&&Has(4)&&Tasks.Exists(t=>t.Valid&&t.Kind==d.Family))r.Supporting|=Motive.HouseholdTask;
            Episode latest=null;foreach(var m in a.Life.Memories)if(m.Use==d.Id&&m.Valence!=0&&(latest==null||m.Id>latest.Id))latest=m;
            if(latest!=null){r.Memory=latest.Id;if(latest.Valence>0)r.Supporting|=Motive.GoodExperience;else r.Opposing|=Motive.BadExperience;}
        }
        void WeighMoment(Agent a,Definition d,PointWillingness r)
        {
            // The lower vital need if both are urgent; otherwise the lowest wanting need below the one this use relieves.
            for(int i=0;i<2;i++)if(i!=d.ReliefNeed&&a.Needs[i]<UrgentVitalNeed&&(r.OtherNeed<0||a.Needs[i]<a.Needs[r.OtherNeed]))r.OtherNeed=i;
            if(r.OtherNeed>=0)r.Competing|=Motive.UrgentNeed;
            else
            {
                int than=d.ReliefNeed>=0?Math.Min(WantingNeed,a.Needs[d.ReliefNeed]):WantingNeed;
                for(int i=0;i<a.Needs.Length;i++)if(i!=d.ReliefNeed&&a.Needs[i]<than){than=a.Needs[i];r.OtherNeed=i;}
                if(r.OtherNeed>=0)r.Competing|=Motive.CompetingNeed;
            }
            if(r.OtherNeed>=0)r.OtherNeedValue=a.Needs[r.OtherNeed];
            // Walking to a chosen activity counts like doing it.
            r.Activity=a.Action?.Candidate.Def.Id??"";r.Hold=Hold(a,out r.HoldReason);
            if(r.Hold!=Interruptibility.Free)r.Competing|=Motive.CurrentActivity;
            if(Tick>=a.Life.IntentUntil||a.Life.Intention==""||a.Life.Intention==d.Id)return;
            r.Intention=a.Life.Intention;
            var plan=Catalog.Actions.Find(x=>x.Id==r.Intention);
            r.Plan=PlanBasis.Ordinary;
            // A common opportunity alone assigns nobody. Only the named sponsor has this extra stake.
            if(plan?.Target=="project"&&Construction.Sponsor==a.Id&&
                Tasks.Exists(t=>t.Valid&&t.Target==Construction.Id&&t.Kind==plan.Family&&t.Urgency>=HouseholdUrgency))
                r.Plan=PlanBasis.SponsoredTask;
            else if(plan!=null&&plan.ReliefNeed>=0&&a.Needs[plan.ReliefNeed]<WantingNeed)
                r.Plan=PlanBasis.WantingNeed;
            if(r.Plan!=PlanBasis.Ordinary)r.Competing|=Motive.OtherIntention;
        }
        // The table above, applied to the recorded motives. Public so the matched C01e/C01f comparison uses this very rule.
        public static void Settle(PointWillingness r)
        {
            void As(Disposition disposition,WillingnessGrounds grounds){r.Disposition=disposition;r.Grounds=grounds;}
            bool urgentElsewhere=(r.Competing&Motive.UrgentNeed)!=0,claimed=r.Competing!=Motive.None;
            bool relieves=(r.NeedServed==0||r.NeedServed==1)&&r.NeedServedValue<UrgentVitalNeed,appeals=r.Supporting!=Motive.None,repels=r.Opposing!=Motive.None;
            if(relieves&&!urgentElsewhere)As(Disposition.Inclined,WillingnessGrounds.UrgentRelief);
            else if(relieves)As(Disposition.Undecided,WillingnessGrounds.TwoUrgentNeeds);
            else if(urgentElsewhere)As(Disposition.Disinclined,WillingnessGrounds.MoreUrgentNeed);
            else if(repels&&!appeals)As(Disposition.Disinclined,WillingnessGrounds.Unappealing);
            else if(r.Hold>=Interruptibility.Important)As(Disposition.Disinclined,WillingnessGrounds.MoreImportantActivity);
            else if(appeals&&!repels)As(claimed?Disposition.Undecided:Disposition.Inclined,claimed?WillingnessGrounds.Preoccupied:WillingnessGrounds.OwnReasons);
            else if(claimed)As(Disposition.Disinclined,WillingnessGrounds.NotEnoughAppeal);
            else As(Disposition.Undecided,appeals?WillingnessGrounds.MixedFeelings:WillingnessGrounds.Indifferent);
        }
        void WeighPoints()
        {
            foreach(var p in Points)
            {
                if(p.Interpretation==null||p.Willingness!=null)continue;
                var r=p.Willingness=Weigh(Agent(p.Recipient),p.Interpretation);
                switch(r.Disposition){case Disposition.Inclined:PointsInclined++;break;case Disposition.Disinclined:PointsDisinclined++;break;case Disposition.Undecided:PointsUndecided++;break;default:PointsWithoutSuggestion++;break;}
                Emit("PointWeighed",p.Recipient,r.Object,p.Sequence,r.Applicable?r.Disposition+" "+r.Grounds+" "+r.Use:"NotApplicable "+r.Basis);
            }
        }
        // Appended only once a point has been noticed, as its own section, so the C01b, C01c and C01d sections are byte-identical.
        void AppendWillingness(StringBuilder b)
        {
            if(PointsNoticed==0)return;
            b.Append("|willing:").Append(WillingnessContract).Append(':').Append(PointsInclined).Append(':').Append(PointsDisinclined).Append(':').Append(PointsUndecided).Append(':').Append(PointsWithoutSuggestion);
            foreach(var p in Points)if(p.Willingness!=null)b.Append("|pw:").Append(p.Sequence).Append(':').Append(p.Willingness.ToString().Replace('|',':'));
        }
        void ValidateWillingness()
        {
            foreach(var p in Points)
            {
                var r=p.Willingness;
                if((p.Interpretation!=null)!=(r!=null))throw new InvalidOperationException("Willingness without exactly one interpretation");
                if(r==null)continue;
                if(r.Tick!=p.Interpretation.Tick||r.Basis!=BasisOf(p.Interpretation)||r.Applicable!=(r.Disposition!=Disposition.NotApplicable)||r.Applicable!=(r.Grounds!=WillingnessGrounds.None)
                    ||(r.Applicable?r.Use!=p.Interpretation.Reading.Use||r.Object!=p.Interpretation.Reading.Object:r.Use!=""||r.Object!=0||r.Activity!=""||r.Hold!=Interruptibility.Free||(r.Supporting|r.Opposing|r.Competing)!=Motive.None))
                    throw new InvalidOperationException("Willingness record");
                if((r.Plan==PlanBasis.None)!=(r.Intention=="")||(!r.Applicable&&r.Plan!=PlanBasis.None)||
                    (r.Plan==PlanBasis.WantingNeed||r.Plan==PlanBasis.SponsoredTask)!=((r.Competing&Motive.OtherIntention)!=0))
                    throw new InvalidOperationException("Willingness plan evidence");
                if((r.Hold!=Interruptibility.Free)!=((r.Competing&Motive.CurrentActivity)!=0))throw new InvalidOperationException("Willingness activity claim");
            }
            if(PointsInclined<0||PointsDisinclined<0||PointsUndecided<0||PointsWithoutSuggestion<0||PointsInclined+PointsDisinclined+PointsUndecided+PointsWithoutSuggestion!=PointsNoticed)throw new InvalidOperationException("Willingness totals");
        }
    }
}
