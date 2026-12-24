using System.Collections.Generic;
using System.Linq;
using SmallWonders.Core;

namespace SmallWonders.Presentation
{
    // SW-C01d: developer wording for a resident's interpretation of a noticed point. Inspect mode only: clean observation
    // must not reveal what a resident privately makes of a gesture. Reads the Core record and never recomputes it.
    public static class PointInterpretationText
    {
        // One line for the label above the fingertip.
        public static string Summary(Simulation s,GiantPoint p)
        {
            var r=p?.Interpretation;if(r==null)return "";
            return "INTERPRETATION "+(r.Outcome==InterpretationOutcome.Formed?"may mean: "+Meaning(s,r.Reading):
                r.Outcome==InterpretationOutcome.Ambiguous?$"ambiguous between {Leading(r).Count()}{(r.Omitted>0?" or more":"")} readings":"unclear: "+Reason(r.Unclear));
        }
        // The full record for the inspector: state, candidates with evidence, uncertainty and the context that was read.
        public static string Details(Simulation s,GiantPoint p)
        {
            if(!p.Valid)return "interpretation: none, not a valid gesture";
            if(p.Perception==PointPerception.Pending)return "interpretation: none yet, not noticed so far";
            if(p.Interpretation==null)return "interpretation: none, never noticed";
            var r=p.Interpretation;var lines=new List<string>{$"interpretation: {r.Outcome.ToString().ToUpperInvariant()} at tick {r.Tick}"};
            var leading=Leading(r).ToList();
            foreach(var c in r.Candidates)lines.Add($"   {(c==r.Reading?"selected":leading.Contains(c)?"plausible":"also possible")}: {Meaning(s,c)}\n      because {Evidence(c)}");
            if(r.Omitted>0)lines.Add($"   and {r.Omitted} more not kept");
            lines.Add("   uncertainty: "+(r.Outcome==InterpretationOutcome.Unclear?"does not understand it, "+Reason(r.Unclear):
                r.Outcome==InterpretationOutcome.Ambiguous?"several readings fit equally, none selected":r.Candidates.Count>1?"one reading explains it best, others remain possible":"only one reading, which may still be wrong"));
            lines.Add($"   context then: {(r.Activity==""?"no current action":"doing "+r.Activity)}, least satisfied need {(Need)r.LeastNeed} {r.LeastNeedValue/10f:F1}%, knew {r.ObjectsKnown} of {r.ObjectsThere} objects there");
            return string.Join("\n",lines);
        }
        static IEnumerable<CandidateMeaning> Leading(PointInterpretation r)=>r.Candidates.Any(c=>c.Meaning!=GestureMeaning.ShowingObject)?r.Candidates.Where(c=>c.Meaning!=GestureMeaning.ShowingObject):r.Candidates;
        static string Meaning(Simulation s,CandidateMeaning c)
        {
            string what=(s.Item(c.Object)?.Kind??"object")+" #"+c.Object;
            return c.Meaning switch{GestureMeaning.RelevantToActivity=>$"about their own activity ({c.Use}) with the {what}",GestureMeaning.SuggestingUse=>$"suggesting a use ({c.Use}) of the {what}",_=>$"showing them the {what}"};
        }
        static string Evidence(CandidateMeaning c)
        {
            var parts=new List<string>();void Add(MeaningEvidence e,string text){if((c.Evidence&e)!=0)parts.Add(text);}
            Add(MeaningEvidence.CurrentAction,"they are doing it now");Add(MeaningEvidence.OpenIntention,"they already intended it");Add(MeaningEvidence.PressingNeed,"it serves their least satisfied need");
            Add(MeaningEvidence.Drive,"it suits their drives");Add(MeaningEvidence.KnownUse,c.Use==""?"they know a use for it":"they know this use");Add(MeaningEvidence.Remembered,"they remember it (memory "+c.Memory+")");
            return string.Join("; ",parts);
        }
        static string Reason(UnclearReason r)=>r switch{UnclearReason.NothingThere=>"nothing was there when they looked",UnclearReason.UnfamiliarObject=>"they do not know this object",_=>"they know the object but not why it would matter"};
    }
}
