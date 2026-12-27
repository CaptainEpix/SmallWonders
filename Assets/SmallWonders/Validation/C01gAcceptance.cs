using System;
using System.Linq;
using SmallWonders.Core;

namespace SmallWonders.Validation
{
    public static class C01gAcceptance
    {
        static void Require(bool ok,string why)=>Acceptance.Require(ok,"C01g "+why);

        public static string Plans(Catalog c)
        {
            var s=C01dAcceptance.Watching(c,4,108);
            var a=s.Agent(4);
            var reading=s.Interpret(a,s.Item(108).Cell);
            a.Life.Intention="expedition";a.Life.IntentUntil=s.Tick+720;
            var free=s.Weigh(a,reading);
            Require(free.Plan==PlanBasis.Ordinary&&free.Disposition==Disposition.Inclined&&
                C01fAcceptance.AsC01f(free).Disposition==Disposition.Undecided,"loose expedition "+free);
            // Hold the interpretation fixed. A personal need counts even at a tie with the suggested use.
            a.Needs[4]=a.Needs[5]=499;
            var personal=s.Weigh(a,reading);
            Require(personal.Plan==PlanBasis.WantingNeed&&personal.Competing==Motive.OtherIntention&&
                personal.Disposition==Disposition.Undecided,"personal stake "+personal);
            a.Needs[4]=500;
            Require(s.Weigh(a,reading).Plan==PlanBasis.Ordinary,"wanting boundary");
            a.Life.Intention="assemble";s.Construction.Sponsor=a.Id;
            var task=new TaskRecord{Kind="Assemble",Valid=true,Target=s.Construction.Id,Urgency=800};
            s.Tasks.Add(task);
            var sponsored=s.Weigh(a,reading);
            Require(sponsored.Plan==PlanBasis.SponsoredTask&&sponsored.Disposition==Disposition.Undecided,"sponsored "+sponsored);
            s.Construction.Sponsor=1;
            Require(s.Weigh(a,reading).Plan==PlanBasis.Ordinary,"assigned someone else’s project");
            s.Construction.Sponsor=a.Id;task.Valid=false;
            Require(s.Weigh(a,reading).Plan==PlanBasis.Ordinary,"stale task");
            a.Life.IntentUntil=s.Tick;
            Require(s.Weigh(a,reading).Plan==PlanBasis.None,"expired");
            a.Life.Intention="expedition";a.Life.IntentUntil=s.Tick+720;a.Needs[0]=249;
            Require(s.Weigh(a,reading).Grounds==WillingnessGrounds.MoreUrgentNeed,"urgent hunger");
            var supply=C01fAcceptance.Hauling(c,4,out var action);
            var worker=supply.Agent(4);
            Require(!action.Carrying&&action.CarriedFood==0&&supply.Hold(worker,out var why)==Interruptibility.Important&&
                why==HoldReason.HouseholdNeed&&supply.Weigh(worker,reading).Disposition==Disposition.Disinclined,"accepted gathering before pickup");
            return $"Wren: {free}; personal {personal}; sponsor {sponsored}; expiry, other sponsor, stale task, hunger and pre-pickup gathering protected";
        }

        // No fixture overrides. Same household, same tick and same stool as the owner study.
        public static void Study(Simulation s)
        {
            s.Step(2);
            for(long id=1;id<=4;id++)Require(s.Enqueue(C01bAcceptance.Point(s,id,id,113)),"study enqueue");
        }

        public static string Pipeline(Catalog c)
        {
            var s=new Simulation(c,42);Study(s);s.Step();
            Require(s.Points.Count==4&&s.Points.All(p=>p.Valid&&p.Perception==PointPerception.Noticed&&
                p.PerceivedTick==3&&p.Interpretation?.Tick==3&&p.Willingness?.Tick==3&&p.Response?.Tick==3),"stage linkage");
            foreach(var p in s.Points)
            {
                var order=s.Events.Where(e=>e.Cause==p.Sequence&&C01bAcceptance.PointEvents.Contains(e.Kind)).Select(e=>e.Kind);
                Require(string.Join("/",order)=="GiantPoint/PointNoticed/PointInterpreted/PointWeighed/PointAnswered","order "+string.Join("/",order));
            }
            Require(s.Points[1].Willingness.Disposition==Disposition.Inclined&&!s.Points[1].Response.Communicated&&
                s.Points[2].Response.Intent==CommunicativeIntent.ShowInterest&&s.Points[3].Response.Intent==CommunicativeIntent.Decline,"independence");
            Require(s.Enqueue(C01bAcceptance.Point(s,5,3,113)),"repeat");s.Step();
            Require(s.LastPoint.Response?.Intent==CommunicativeIntent.Acknowledge,"changed answer");
            Require(s.Enqueue(C01bAcceptance.Point(s,6,3,113)),"same answer");s.Step();
            Require(s.LastPoint.Response?.Earlier==5&&s.LastPoint.Response.Reason==ResponseReason.AlreadyAnswered,"repeat "+s.LastPoint.Response);
            s.Step(266);
            Require(s.Enqueue(C01bAcceptance.Point(s,7,3,108))&&s.Enqueue(C01bAcceptance.Point(s,8,2,109)),"contrast");
            s.Step(Simulation.PointHoldTicks);
            Require(s.Points[6].Willingness?.Basis==WillingnessBasis.UnclearMeaning&&s.Points[6].Response?.Intent==CommunicativeIntent.ShowUncertainty,"unclear");
            Require(s.LastPoint.Valid&&s.LastPoint.Perception==PointPerception.Unnoticed&&s.LastPoint.Interpretation==null&&
                s.LastPoint.Willingness==null&&s.LastPoint.Response==null,"unnoticed");
            var replay=new Simulation(c,42);var alone=new Simulation(c,42);
            foreach(var command in s.AppliedCommands.AsEnumerable().Reverse())Require(replay.Enqueue(command),"out of order");
            replay.Step((int)s.Tick);alone.Step((int)s.Tick);
            Require(replay.CanonicalState()==s.CanonicalState()&&replay.EventDigest==s.EventDigest,"exact replay");
            Require(C01bAcceptance.WorldOnly(s)==C01bAcceptance.WorldOnly(alone),"autonomy");
            return $"seed 42, {s.Tick} ticks, same-cell group, silence, suppression, unclear and missed; replay {s.CanonicalHash()}";
        }
    }
}
