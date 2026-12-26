using System.Collections.Generic;
using SmallWonders.Core;

namespace SmallWonders.Presentation
{
    // SW-C01f: developer wording for what interrupting a resident would cost and for what they let the giant see in return for a
    // point. Inspect mode only: clean observation shows the cue (ResidentResponseView), never the reasons. Reads the Core records,
    // never recomputes them.
    public static class PointResponseText
    {
        // One line for the label above the fingertip.
        public static string Summary(GiantPoint p)
        {
            var r=p?.Response;return r==null?"":$"RESPONSE {Intent(r.Intent)}: {Reason(r.Reason)}";
        }
        // The full record for the inspector: intention, reason, the circumstances read, and what the cue is doing now.
        public static string Details(Simulation s,GiantPoint p)
        {
            if(!p.Valid)return "response: none, not a valid gesture";
            if(p.Response==null)return p.Perception==PointPerception.Pending?"response: none yet, not noticed so far":"response: none, never noticed; this is not silence";
            var r=p.Response;var lines=new List<string>{
                $"response: {Intent(r.Intent).ToUpperInvariant()} at tick {r.Tick}",
                "   because "+Reason(r.Reason)+(r.Earlier>0?$" ({Intent(r.Unrepeated)}, to point #{r.Earlier})":"")+(r.Memory>0?$" (memory {r.Memory})":""),
                "   interruptible then: "+Interruptible(r.Hold,r.HoldReason,r.Activity),
                $"   temperament read: sociable {r.Sociable/10f:F0}, assertive {r.Assertive/10f:F0}, inventive {r.Inventive/10f:F0}",
                "   cue: "+Cue(s,p),
                r.Communicated?"   a sign, not a promise: it starts, stops and changes nothing":"   a choice, not a missed gesture: it starts, stops and changes nothing"};
            return string.Join("\n",lines);
        }
        static string Cue(Simulation s,GiantPoint p)
        {
            long from=p.Response.Tick+ResidentResponseView.BeatTicks,to=from+ResidentResponseView.CueTicks-1;
            return ResidentResponseView.StateOf(s,p) switch{CueState.Silent=>"none, they chose to show nothing",CueState.Waiting=>$"waiting, ticks {from} to {to}",CueState.Showing=>$"showing, ticks {from} to {to}",_=>$"finished, ticks {from} to {to}"};
        }
        public static string Interruptible(Interruptibility hold,HoldReason why,string activity)
        {
            string doing=activity==""?(why==HoldReason.Conversation?"in a conversation":"doing nothing in particular"):"doing "+activity;
            return hold switch{Interruptibility.Free=>"freely",Interruptibility.Costly=>"at a cost",Interruptibility.Important=>"hardly, it is important",_=>"no, it is critical"}+$" ({doing}"+why switch{
                HoldReason.Leisure=>", at leisure",HoldReason.Conversation=>activity==""?"":", with someone",HoldReason.OwnNeed=>", for a need of their own",HoldReason.Work=>", work that would be lost",
                HoldReason.HouseholdNeed=>", which the household needs now",HoldReason.CarryingGoods=>", carrying the household's goods",HoldReason.UrgentNeed=>", because the need is urgent",HoldReason.Danger=>", away from danger",_=>""}+")";
        }
        static string Intent(CommunicativeIntent i)=>i switch{
            CommunicativeIntent.StaySilent=>"deliberately silent",CommunicativeIntent.Acknowledge=>"acknowledges",CommunicativeIntent.ShowInterest=>"shows interest",
            CommunicativeIntent.ShowUncertainty=>"shows uncertainty",CommunicativeIntent.Decline=>"declines",_=>"disengages"};
        static string Reason(ResponseReason r)=>r switch{
            ResponseReason.RelievesUrgentNeed=>"it would relieve their own urgent need",ResponseReason.Pressed=>"something urgent leaves no attention for it",
            ResponseReason.InConversation=>"they are with someone",ResponseReason.Occupied=>"they are busy, and nothing they understood was asked of them",
            ResponseReason.NothingToAnswer=>"they saw it and, being reserved, see nothing to answer",ResponseReason.KeptPrivate=>"they have a view of it and are too reserved to show it",
            ResponseReason.AlreadyAnswered=>"they gave this answer here a moment ago",ResponseReason.NotUnderstood=>"they do not understand it",
            ResponseReason.SeveralMeanings=>"they cannot tell which meaning fits",ResponseReason.OfTwoMinds=>"their own reasons conflict",
            ResponseReason.Curious=>"they do not know this object and are inventive",ResponseReason.FondMemory=>"they remember it fondly",
            ResponseReason.LikesTheIdea=>"it appeals to them",ResponseReason.Sociable=>"they saw it and are sociable; nothing was asked",
            ResponseReason.NotSettled=>"they saw it, and have not made up their mind",ResponseReason.WithoutAgreeing=>"they saw it, without agreeing",
            ResponseReason.Frank=>"it is not for them now, and they are frank",ResponseReason.Withdraws=>"it is not for them now, and they are neither frank nor sociable",
            _=>"what they are doing matters more"};
    }
}
