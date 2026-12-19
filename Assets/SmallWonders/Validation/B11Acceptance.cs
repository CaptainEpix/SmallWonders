using System;
using System.Linq;
using SmallWonders.Core;

namespace SmallWonders.Validation
{
    public static class B11Acceptance
    {
        static void Require(bool value,string message)=>Acceptance.Require(value,"B1.1: "+message);
        static Simulation Fixture(Catalog c,int count=1)
        {
            var s=new Simulation(c,42,count);foreach(var a in s.Agents)for(int i=0;i<6;i++)a.Needs[i]=800;return s;
        }
        static ActionState Begin(Simulation s,Agent a,string id,long target=0)
        {
            s.Cancel(a,"acceptance fixture");var candidate=s.Candidates(a).Find(c=>c.Def.Id==id&&(target==0||c.Target==target)&&c.Rejection==null);
            Require(candidate!=null&&s.TryBegin(a,candidate),"cannot begin "+id);return a.Action;
        }
        static void Finish(Simulation s,Agent a,ActionState action)
        {
            for(int i=0;i<1200&&a.Action==action;i++)s.Step();Require(action.Stage==Stage.Complete,"action did not complete: "+action.Candidate.Def.Id);s.Validate();
        }
        public static string Practice(Catalog c)
        {
            var s=Fixture(c);var a=s.Agents[0];a.Needs[4]=300;int[] skills=(int[])a.Skills.Clone();int count=s.Items.Count,stock=s.Store+s.Source;
            var first=Begin(s,a,"practice");s.Step(3);s.Cancel(a,"test interruption");Require(skills.SequenceEqual(a.Skills),"interruption taught skill");Require(a.Needs[4]<=300,"interrupted practice granted relief");Require(!s.Claims.Exists(x=>x.Actor==a.Id),"practice leaked claims");
            Finish(s,a,Begin(s,a,"practice"));Require(a.Needs[4]>400,"practice did not satisfy purpose");Require(a.Skills[0]>skills[0]&&a.Skills.Skip(1).SequenceEqual(skills.Skip(1)),"practice must teach craft alone");Require(s.Items.Count==count&&s.Store+s.Source==stock,"practice fabricated resources");return "practice relief, interruption, claims, craft only, no material creation";
        }
        public static string Decoration(Catalog c)
        {
            var s=Fixture(c);var a=s.Agents[0];a.Needs[4]=300;var card=s.Item(107);long id=card.Id;int count=s.Items.Count;
            Begin(s,a,"decorate",id);s.Step(3);s.Cancel(a,"interrupt before commit");Require(card.Decoration==0,"decoration appeared before completion");
            Finish(s,a,Begin(s,a,"decorate",id));Require(card.Decoration==1&&s.Items.Count==count&&s.Items.Count(x=>x.Id==id)==1,"decoration duplicated or replaced material");
            a.Needs[4]=300;Require(s.Candidates(a).Find(x=>x.Def.Id=="decorate"&&x.Target==id).Rejection!=null,"already decorated card repeats");return "same card ID, commit-only fold, no duplicate input or repeat reward";
        }
        public static string Bedding(Catalog c)
        {
            var s=Fixture(c);var a=s.Agents[0];a.Needs[4]=300;s.BedUntidy[0]=true;s.Step(4);s.Cancel(a,"fixture");
            Finish(s,a,Begin(s,a,"tend",1000));Require(!s.BedUntidy[0],"tending did not straighten bedding");
            a.Needs[1]=300;Finish(s,a,Begin(s,a,"nap",1000));Require(s.BedUntidy[0],"actual use did not create housekeeping opportunity");
            return "real bed use creates dirtiness; tending clears only the claimed bed";
        }
        public static string Company(Catalog c)
        {
            var solo=Fixture(c);solo.Agents[0].Cell=101;Require(solo.Candidates(solo.Agents[0]).Where(x=>x.Def.Id=="relax").All(x=>x.Rejection!=null),"solitary actor received communal opportunity");
            var s=Fixture(c,2);var a=s.Agents[0];var other=s.Agents[1];a.Cell=101;other.Cell=102;a.Needs[3]=300;
            var action=Begin(s,a,"relax",113);for(int i=0;i<200&&action.Stage!=Stage.Perform;i++)s.Step();Require(action.Stage==Stage.Perform,"relax did not reach stool");
            s.Cancel(other,"fixture");other.Cell=0;var quiet=Begin(s,other,"idle");quiet.Remaining=1000;int before=a.Needs[3];
            for(int i=0;i<250&&a.Action==action;i++)s.Step();Require(action.Stage==Stage.Interrupted&&a.Needs[3]<=before,"absent company granted fictitious social outcome");
            var seated=Fixture(c);seated.Agents[0].Cell=101;Finish(seated,seated.Agents[0],Begin(seated,seated.Agents[0],"quiet-sit",113));
            return "communal relaxation requires real company; quiet sitting works alone";
        }
        public static string BoundedCandidates(Catalog c)
        {
            var s=Fixture(c,8);var a=s.Agents[0];for(int i=0;i<9;i++){s.Items.Add(new Item{Id=500+i,Kind="spool",Cell=i+1});a.Perceived.Add(500+i);}
            var choices=s.Candidates(a);Require(choices.Count<=48&&a.CandidateOmitted>0,"candidate budget not enforced/reported");Require(choices.Count(x=>x.Def.Family=="Rest")==16&&choices.Count(x=>x.Def.Family=="Eat")==3&&choices.Exists(x=>x.Def.Family=="Refuge"),"budget discarded protected routes");
            Require(Utility.ExpectedRelief(1000,5,140)==0&&Utility.ExpectedRelief(500,5,140)>Utility.ExpectedRelief(900,5,140),"stimulation does not diminish");Require(Utility.ExpectedRelief(500,0,480)==480,"survival relief changed");return "48-candidate cap retains all essential slots; stimulation diminishing, survival unchanged";
        }
    }
}
