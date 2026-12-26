using System;

namespace SmallWonders.Core
{
    // SW-C01f: what would it cost this resident to be interrupted now?
    //
    // Owner-approved correction to SW-C01e, which counted practically any chosen activity as a competing commitment. Sitting
    // around, relaxing or casually looking at things does not make a resident busy. What they are doing matters because of
    // what is at stake in it, so the grade is read from the state behind the activity, not from a table of activity names:
    //   Critical   it answers an urgent vital need (below UrgentVitalNeed, or still recovering from that emergency), or it is
    //              refuge from an active threat
    //   Important  the household needs it: a valid communal task with an authored urgency of at least HouseholdUrgency; or
    //              they are carrying the household's food or component
    //   Costly     they are in a conversation; or it answers a need of theirs that is wanting (below WantingNeed); or it is
    //              purposeful work that would be lost (an action that serves Purpose or has an authored communal benefit)
    //   Free       everything else: nothing, idling, observing, and leisure or self-care that no wanting need drives
    // The first grade that holds applies, in that order. So the same nap, meal or evening at the stool can be casual,
    // costly or critical, depending on why they are doing it.
    //
    // Interruptible is not willing: this says only what else has a claim on them. Nothing is interrupted, cancelled or
    // rescheduled, and nothing in Simulation reads it except the two point stages (willingness and response). The rules
    // residents use for each other's company (SocialOpportunity.cs) are separate and unchanged.
    public enum Interruptibility { Free, Costly, Important, Critical }
    public enum HoldReason
    {
        None,            // no activity, or one that commits them to nothing (Idle, Observe)
        Leisure,         // Free: leisure or self-care that no wanting need drives
        Conversation,    // Costly: talking with someone, whoever started it
        OwnNeed,         // Costly: it answers a need of theirs that is wanting
        Work,            // Costly: purposeful work
        HouseholdNeed,   // Important: a communal task the household needs done now
        CarryingGoods,   // Important: the household's food or component is in their hands
        UrgentNeed,      // Critical: it answers hunger or tiredness that is urgent
        Danger           // Critical: refuge from an active threat
    }
    public sealed partial class Simulation
    {
        // Midpoint of the authored task urgency scale. Restocking 900, shelter 850, the shared dish 750-800; bedding 350.
        public const int HouseholdUrgency=500;
        // Pure: reads current authority only, never writes state or draws RNG. Public for tests and inspection.
        public Interruptibility Hold(Agent a,out HoldReason reason)
        {
            Interruptibility As(Interruptibility grade,HoldReason why,out HoldReason r){r=why;return grade;}
            var x=a.Action;
            // The other party to a conversation has no action of their own; the claim on them is the conversation.
            if(x==null)return Claims.Exists(c=>c.Resource==10000+a.Id&&c.Actor!=a.Id)?As(Interruptibility.Costly,HoldReason.Conversation,out reason):As(Interruptibility.Free,HoldReason.None,out reason);
            var d=x.Candidate.Def;int need=d.ReliefNeed;
            if(d.Family=="Refuge"&&ThreatUntil>Tick)return As(Interruptibility.Critical,HoldReason.Danger,out reason);
            if((need==0||need==1)&&(a.Needs[need]<UrgentVitalNeed||a.Emergency==need))return As(Interruptibility.Critical,HoldReason.UrgentNeed,out reason);
            if(x.Carrying||x.CarriedFood>0)return As(Interruptibility.Important,HoldReason.CarryingGoods,out reason);
            if(x.Candidate.Task!=0&&Tasks.Exists(t=>t.Id==x.Candidate.Task&&t.Valid&&t.Urgency>=HouseholdUrgency))return As(Interruptibility.Important,HoldReason.HouseholdNeed,out reason);
            if(d.Family=="Idle"||d.Family=="Observe")return As(Interruptibility.Free,HoldReason.None,out reason);
            if(d.Family=="Chat")return As(Interruptibility.Costly,HoldReason.Conversation,out reason);
            if(need>=0&&a.Needs[need]<WantingNeed)return As(Interruptibility.Costly,HoldReason.OwnNeed,out reason);
            if(need==(int)Need.Purpose||d.Benefit>0)return As(Interruptibility.Costly,HoldReason.Work,out reason);
            return As(Interruptibility.Free,HoldReason.Leisure,out reason);
        }
    }
}
