using System.Collections.Generic;
using SmallWonders.Core;

namespace SmallWonders.Presentation
{
    // SW-C01e: developer wording for a resident's own willingness toward what they take a point to suggest. Inspect mode only:
    // clean observation must not reveal a private disposition nobody has expressed. Reads the Core record, never recomputes it.
    public static class PointWillingnessText
    {
        // One line for the label above the fingertip.
        public static string Summary(GiantPoint p)
        {
            var w=p?.Willingness;if(w==null)return "";
            return "WILLINGNESS "+(w.Applicable?$"{w.Disposition.ToString().ToLowerInvariant()} to {w.Use}: {Ground(w.Grounds)}":"not applicable: "+Basis(w.Basis));
        }
        // The full record for the inspector: applicability, disposition, motives each way, competing claims and open questions.
        public static string Details(GiantPoint p)
        {
            if(!p.Valid)return "willingness: none, not a valid gesture";
            if(p.Willingness==null)return p.Perception==PointPerception.Pending?"willingness: none yet, not noticed so far":"willingness: none, never noticed";
            var w=p.Willingness;
            if(!w.Applicable)return $"willingness: NOT APPLICABLE at tick {w.Tick}\n   {Basis(w.Basis)}; this is not unwillingness";
            var lines=new List<string>{
                $"willingness: {w.Disposition.ToString().ToUpperInvariant()} to {w.Use} (object #{w.Object}) at tick {w.Tick}",
                "   because "+Ground(w.Grounds),
                "   for: "+List(w,w.Supporting),"   against: "+List(w,w.Opposing),"   competing: "+List(w,w.Competing),
                "   unresolved: "+Unresolved(w)+"whether they could do it now is not considered",
                "   interruptible then: "+PointResponseText.Interruptible(w.Hold,w.HoldReason,w.Activity),
                "   private: not communicated by itself, and nothing follows from it"};
            if(w.Plan!=PlanBasis.None)lines.Add($"   other plan: {w.Intention} ({w.Plan}, {(w.Plan==PlanBasis.Ordinary?"no claim":"competes")})");
            return string.Join("\n",lines);
        }
        static string Unresolved(PointWillingness w)=>w.Disposition!=Disposition.Undecided?"":w.Grounds switch{
            WillingnessGrounds.Indifferent=>"no reason tips it either way; ",WillingnessGrounds.MixedFeelings=>"their own reasons conflict; ",
            WillingnessGrounds.TwoUrgentNeeds=>"which urgent need comes first; ",_=>"whether it is worth leaving what claims them now; "};
        static string Basis(WillingnessBasis b)=>b switch{
            WillingnessBasis.ShownSomething=>"they were only shown something",WillingnessBasis.OwnActivity=>"it is about what they already do or plan",
            WillingnessBasis.AmbiguousMeaning=>"they cannot tell which meaning fits",WillingnessBasis.UnclearMeaning=>"they do not understand it",_=>"they think it suggests something"};
        static string Ground(WillingnessGrounds g)=>g switch{
            WillingnessGrounds.UrgentRelief=>"it relieves their own urgent need",WillingnessGrounds.OwnReasons=>"it appeals to them, nothing else claims them",
            WillingnessGrounds.TwoUrgentNeeds=>"two needs are urgent at once",WillingnessGrounds.Preoccupied=>"it appeals, but something else claims them",
            WillingnessGrounds.MixedFeelings=>"reasons both ways",WillingnessGrounds.Indifferent=>"no reason either way",
            WillingnessGrounds.MoreUrgentNeed=>"a more urgent need comes first",WillingnessGrounds.NotEnoughAppeal=>"too little appeal to leave what claims them",
            WillingnessGrounds.Unappealing=>"only reasons against it",WillingnessGrounds.MoreImportantActivity=>"what they are doing matters more just now",_=>"not applicable"};
        static string Need(int need,int value)=>need<0?"":$"{((Need)need).ToString().ToLowerInvariant()} {value/10f:F1}%";
        static string List(PointWillingness w,Motive motives)
        {
            var parts=new List<string>();void Add(Motive m,string text){if((motives&m)!=0)parts.Add(text);}
            Add(Motive.NeedServed,"relieves "+Need(w.NeedServed,w.NeedServedValue));Add(Motive.Drive,"serves a drive");Add(Motive.Value,"fits a value");Add(Motive.Preference,"a kind of thing they like");
            Add(Motive.Temperament,"suits their temperament");Add(Motive.HouseholdTask,"the household needs it");Add(Motive.GoodExperience,$"good memory of it ({w.Memory})");
            Add(Motive.AlreadySatisfied,"no need of it, "+Need(w.NeedServed,w.NeedServedValue));Add(Motive.Dislike,"a kind of thing they dislike");Add(Motive.AgainstTemperament,"does not suit their temperament");
            Add(Motive.Risk,"feels risky to them");Add(Motive.BadExperience,$"bad memory of it ({w.Memory})");
            Add(Motive.UrgentNeed,"urgent "+Need(w.OtherNeed,w.OtherNeedValue));Add(Motive.CompetingNeed,"lower "+Need(w.OtherNeed,w.OtherNeedValue));Add(Motive.CurrentActivity,"busy with "+w.Activity);Add(Motive.OtherIntention,"plans to "+w.Intention);
            return parts.Count==0?"nothing":string.Join("; ",parts);
        }
    }
}
