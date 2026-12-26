using System;
using System.Text;

namespace SmallWonders.Core
{
    // SW-C01f: does the recipient let the giant see anything in return for a point they noticed, and what?
    //
    // The first outward communication by a resident to the giant. It is a separate decision, not a readout of what they think:
    // an inclined resident may keep it to themselves, a disinclined one may merely acknowledge the gesture, and someone who
    // did not understand is never taken to have refused. A response is not a promise, consent or an act. It starts, cancels,
    // replaces and prioritizes nothing, and has no need, affect, relationship, memory, learning, resource or RNG effect.
    // Presentation shows it and never decides it. Residents do not mislead: nothing here expresses the opposite of what they
    // feel, and an acknowledgment only ever means "I saw that".
    //
    // Respond receives the resident, their own interpretation and willingness, and the cell the fingertip was over. It never
    // sees the GiantPoint, so neither the player's referent nor their meaning can matter.
    //
    // Model. The first rule that applies decides, and its reason is recorded:
    //   it would relieve their own urgent need                        ShowInterest
    //   an urgent need, or a Critical activity                        StaySilent   (Pressed)
    //   in a conversation                                             StaySilent   (InConversation)
    //   nothing suggested to them, or not understood
    //       busy (not freely interruptible)                           StaySilent   (Occupied)
    //       several meanings fit, or none                             ShowUncertainty; an inventive resident shows interest in an
    //                                                                 object they do not know (Curious)
    //       shown something, or pointed at about their own activity   sociable: Acknowledge, or ShowInterest in something they
    //                                                                 remember fondly; reserved: StaySilent (NothingToAnswer)
    //   a use suggested to them
    //       an Important activity                                     Disengage    (BackToActivity)
    //       Inclined                                                  sociable: ShowInterest; reserved: StaySilent (KeptPrivate)
    //       Undecided, with reasons both ways                         ShowUncertainty
    //       Undecided otherwise                                       sociable: Acknowledge; reserved: StaySilent (KeptPrivate)
    //       Disinclined                                               frank: Decline; sociable: Acknowledge; neither: Disengage
    // Last, an answer they already gave to the same place within ResponseRepeatTicks is not repeated: StaySilent
    // (AlreadyAnswered). A different answer is given.
    // Sociable, inventive and frank are the existing traits with their lived offsets, compared with the midpoint Utility and
    // Weigh use; frank means assertive above the midpoint and at least as assertive as sociable. There is no responsiveness,
    // friendliness or obedience value, and no count, score or draw.
    //
    // Timing. Decided once, in the tick the point is weighed, directly after it: tick-boundary state after commands and before
    // needs, decisions and movement, in ledger (sequence) order. Never revised. StaySilent is a decision. A point nobody has
    // evaluated (invalid, Duplicate, pending or unnoticed) has no response record at all.
    public enum CommunicativeIntent
    {
        StaySilent,      // evaluated, and they chose to show nothing
        Acknowledge,     // "I saw that": never agreement
        ShowInterest,    // it appeals to them or makes them curious: never a promise
        ShowUncertainty, // they do not know what is meant, or are of two minds
        Decline,         // openly not for them now
        Disengage        // they turn away from it, back to their own affairs, without answering it
    }
    public enum ResponseReason
    {
        RelievesUrgentNeed,  // ShowInterest
        Pressed,             // StaySilent: hunger, tiredness or danger leaves no attention for it
        InConversation,      // StaySilent: they are with someone
        Occupied,            // StaySilent: busy, and nothing was asked of them that they understood
        NothingToAnswer,     // StaySilent: they saw it, and reserved as they are see nothing to answer
        KeptPrivate,         // StaySilent: they have a view of it and are too reserved to show it
        AlreadyAnswered,     // StaySilent: they gave this very answer here a moment ago
        NotUnderstood,       // ShowUncertainty
        SeveralMeanings,     // ShowUncertainty
        OfTwoMinds,          // ShowUncertainty: their own reasons conflict
        Curious,             // ShowInterest: an object they do not know, and they are inventive
        FondMemory,          // ShowInterest: shown something they remember well
        LikesTheIdea,        // ShowInterest
        Sociable,            // Acknowledge: shown something, or pointed at about their own activity
        NotSettled,          // Acknowledge: undecided, and says no more than that they saw it
        WithoutAgreeing,     // Acknowledge: disinclined, and more sociable than frank
        Frank,               // Decline
        Withdraws,           // Disengage: disinclined, neither frank nor sociable
        BackToActivity       // Disengage: what they are doing matters more
    }
    [Serializable] public sealed class PointResponse
    {
        public CommunicativeIntent Intent; public ResponseReason Reason;
        public long Tick=-1; public int Cell=-1;  // when they decided, and where the gesture was
        // What was read, kept for inspection.
        public string Activity=""; public Interruptibility Hold; public HoldReason HoldReason;
        public int Sociable,Assertive,Inventive;  // traits with lived offsets
        public long Memory;                       // Episode.Id behind FondMemory, else 0
        public CommunicativeIntent Unrepeated;    // AlreadyAnswered: the answer they did not give again
        public long Earlier;                      // AlreadyAnswered: sequence of the point they gave it to, else 0
        public bool Communicated=>Intent!=CommunicativeIntent.StaySilent;
        public override string ToString()=>$"{Intent}|{Reason}|{Tick}|{Cell}|{Activity}|{Hold}/{HoldReason}|{Sociable}/{Assertive}/{Inventive}|m{Memory}|{Unrepeated}@{Earlier}";
    }
    public sealed partial class Simulation
    {
        public const string ResponseContract="c01f-respond-1";
        // The TDD's proposed signal cooldown per intent and context: 30 s.
        public const int ResponseRepeatTicks=30*Units.TicksPerSecond;
        // Totals by CommunicativeIntent. They sum to PointsNoticed.
        public readonly long[] PointResponses=new long[Enum.GetValues(typeof(CommunicativeIntent)).Length];

        // Pure: reads current authority only, never writes state or draws RNG. Public for tests and inspection.
        public PointResponse Respond(Agent a,PointInterpretation reading,PointWillingness felt,int gestureCell)
        {
            int Lived(int trait)=>a.Traits[trait]+a.Life.Offset[trait];
            var r=new PointResponse{Tick=Tick,Cell=gestureCell,Activity=a.Action?.Candidate.Def.Id??"",Sociable=Lived(1),Assertive=Lived(5),Inventive=Lived(2)};
            r.Hold=Hold(a,out r.HoldReason);Choose(a,reading,felt,r);
            if(!r.Communicated)return r;
            for(int i=Points.Count-1;i>=0;i--)
            {
                var p=Points[i];if(p.Recipient!=a.Id||p.Response==null||p.Response.Intent!=r.Intent||p.Response.Cell!=gestureCell||Tick-p.Response.Tick>=ResponseRepeatTicks)continue;
                r.Unrepeated=r.Intent;r.Earlier=p.Sequence;r.Memory=0;r.Intent=CommunicativeIntent.StaySilent;r.Reason=ResponseReason.AlreadyAnswered;break;
            }
            return r;
        }
        static void Choose(Agent a,PointInterpretation reading,PointWillingness felt,PointResponse r)
        {
            void As(CommunicativeIntent intent,ResponseReason reason){r.Intent=intent;r.Reason=reason;}
            bool sociable=r.Sociable>TemperamentMidpoint,frank=r.Assertive>TemperamentMidpoint&&r.Assertive>=r.Sociable;
            if(felt.Grounds==WillingnessGrounds.UrgentRelief)As(CommunicativeIntent.ShowInterest,ResponseReason.RelievesUrgentNeed);
            else if(r.Hold==Interruptibility.Critical||a.Needs[0]<UrgentVitalNeed||a.Needs[1]<UrgentVitalNeed)As(CommunicativeIntent.StaySilent,ResponseReason.Pressed);
            else if(r.HoldReason==HoldReason.Conversation)As(CommunicativeIntent.StaySilent,ResponseReason.InConversation);
            else if(!felt.Applicable)
            {
                if(r.Hold!=Interruptibility.Free)As(CommunicativeIntent.StaySilent,ResponseReason.Occupied);
                else if(felt.Basis==WillingnessBasis.AmbiguousMeaning)As(CommunicativeIntent.ShowUncertainty,ResponseReason.SeveralMeanings);
                else if(reading.Unclear==UnclearReason.UnfamiliarObject&&r.Inventive>TemperamentMidpoint)As(CommunicativeIntent.ShowInterest,ResponseReason.Curious);
                else if(felt.Basis==WillingnessBasis.UnclearMeaning)As(CommunicativeIntent.ShowUncertainty,ResponseReason.NotUnderstood);
                else if(!sociable)As(CommunicativeIntent.StaySilent,ResponseReason.NothingToAnswer);
                else if(felt.Basis==WillingnessBasis.ShownSomething&&(r.Memory=Fond(a,reading.Reading.Object))!=0)As(CommunicativeIntent.ShowInterest,ResponseReason.FondMemory);
                else As(CommunicativeIntent.Acknowledge,ResponseReason.Sociable);
            }
            else if(r.Hold==Interruptibility.Important)As(CommunicativeIntent.Disengage,ResponseReason.BackToActivity);
            else if(felt.Disposition==Disposition.Inclined)As(sociable?CommunicativeIntent.ShowInterest:CommunicativeIntent.StaySilent,sociable?ResponseReason.LikesTheIdea:ResponseReason.KeptPrivate);
            else if(felt.Grounds==WillingnessGrounds.MixedFeelings)As(CommunicativeIntent.ShowUncertainty,ResponseReason.OfTwoMinds);
            else if(felt.Disposition==Disposition.Undecided)As(sociable?CommunicativeIntent.Acknowledge:CommunicativeIntent.StaySilent,sociable?ResponseReason.NotSettled:ResponseReason.KeptPrivate);
            else if(frank)As(CommunicativeIntent.Decline,ResponseReason.Frank);
            else if(sociable)As(CommunicativeIntent.Acknowledge,ResponseReason.WithoutAgreeing);
            else As(CommunicativeIntent.Disengage,ResponseReason.Withdraws);
        }
        // Their latest retained memory about this object, if it is a good one.
        static long Fond(Agent a,long target)
        {
            Episode latest=null;foreach(var m in a.Life.Memories)if(m.Target==target&&m.Valence!=0&&(latest==null||m.Id>latest.Id))latest=m;
            return latest!=null&&latest.Valence>0?latest.Id:0;
        }
        void RespondToPoints()
        {
            foreach(var p in Points)
            {
                if(p.Willingness==null||p.Response!=null)continue;
                var r=p.Response=Respond(Agent(p.Recipient),p.Interpretation,p.Willingness,p.ReferentCell);
                PointResponses[(int)r.Intent]++;
                Emit("PointAnswered",p.Recipient,p.Interpretation.Reading?.Object??0,p.Sequence,r.Intent+" "+r.Reason);
            }
        }
        // Appended only once a point has been noticed, as its own section, so the C01b to C01e sections are unaffected by it.
        void AppendResponse(StringBuilder b)
        {
            if(PointsNoticed==0)return;
            b.Append("|respond:").Append(ResponseContract);foreach(long n in PointResponses)b.Append(':').Append(n);
            foreach(var p in Points)if(p.Response!=null)b.Append("|pr:").Append(p.Sequence).Append(':').Append(p.Response.ToString().Replace('|',':'));
        }
        void ValidateResponse()
        {
            long total=0;
            foreach(var p in Points)
            {
                var r=p.Response;
                if((p.Willingness!=null)!=(r!=null))throw new InvalidOperationException("Response without exactly one willingness");
                if(r==null)continue;
                if(r.Tick!=p.Willingness.Tick||r.Cell!=p.ReferentCell||(r.Earlier!=0)!=(r.Reason==ResponseReason.AlreadyAnswered)||r.Earlier>=p.Sequence||(r.Memory!=0)!=(r.Reason==ResponseReason.FondMemory)
                    ||p.Willingness.Applicable&&(r.Hold!=p.Willingness.Hold||r.HoldReason!=p.Willingness.HoldReason||r.Activity!=p.Willingness.Activity))
                    throw new InvalidOperationException("Response record");
            }
            foreach(long n in PointResponses){if(n<0)throw new InvalidOperationException("Response totals");total+=n;}
            if(total!=PointsNoticed)throw new InvalidOperationException("Response totals");
        }
    }
}
