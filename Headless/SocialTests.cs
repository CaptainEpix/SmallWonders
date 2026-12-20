using System;
using System.Linq;
using System.IO;

namespace SmallWonders.Core
{
    public sealed partial class Simulation
    {
        public static void SocialTests(Catalog catalog,string directory)
        {
            using var log=new StreamWriter(Path.Combine(directory,"social-tests.txt"));
            void Check(bool ok,string description)
            {
                if(!ok)throw new Exception(description);
                log.WriteLine("PASS "+description);
            }
            Simulation Fixture(SocialPolicy policy=SocialPolicy.Combined)
            {
                var world=new Simulation(catalog,23,3){Policy=policy};
                foreach(var person in world.Agents){person.Needs[3]=300;person.Cell=81+(int)person.Id;}
                return world;
            }
            Candidate Find(Simulation w,Agent person,string id,long target=0)=>w.Candidates(person).First(c=>c.Def.Id==id&&(target==0||target==c.Target));
            var s=Fixture();var a=s.Agent(1);var b=s.Agent(2);var third=s.Agent(3);
            Check(s.TryBegin(b,Find(s,b,"observe")),"busy participant");
            s.RememberBusy(a);s.RememberBusy(third);
            Check(a.Life.Companion==2&&third.Life.Companion==2&&s.Claims.All(x=>x.Actor==2)&&s.Claims.Count==1,"independent intentions without new claims");
            Check(Find(s,a,"chat",2).Rejection!=null&&a.Needs[3]==300&&a.Life.Bonds[2].Familiarity==0,"no busy access or reward");
            var copy=LoadLab(catalog,s.SaveLab());
            Check(copy.Agent(1).Life.Companion==2&&copy.CanonicalHash()==s.CanonicalHash(),"restore active intentions");
            copy.Step(1600);var replay=LoadLab(catalog,s.SaveLab());replay.Step(1600);
            Check(copy.CanonicalHash()==replay.CanonicalHash(),"intent deterministic continuation");
            s.Tick=720;s.Reconsider(a,-1);Check(a.Life.Companion==0&&b.Action!=null,"expires while busy");
            s=Fixture();a=s.Agent(1);b=s.Agent(2);
            s.TryBegin(b,Find(s,b,"observe"));s.RememberBusy(a);s.Cancel(b,"fixture availability");
            var c=Find(s,a,"chat",2);
            Check(c.Rejection==null&&c.Score.H==1000,"available partner earns only optional H");
            b.Offstage=true;Check(!s.TryBegin(a,c),"offstage recheck");b.Offstage=false;
            b.Cell=90;Check(!s.TryBegin(a,c),"lost sight invalidates opportunity");b.Cell=83;
            b.Cooldowns["Chat"]=80;Check(!s.TryBegin(a,c),"recipient cooldown recheck");b.Cooldowns.Clear();
            b.Life.Bonds[1].Affinity=-700;Check(!s.TryBegin(a,c),"directional refusal");
            b.Life.Bonds[1].Affinity=0;Check(!s.TryBegin(a,c)&&Find(s,a,"chat",2).Rejection!=null,"refusal suppression");
            var next=Find(s,a,"chat",3);
            s.Agent(3).Life.Bonds[1].Affinity=-700;
            Check(!s.TryBegin(a,next)&&!s.TryBegin(a,c)&&a.Life.RetryAfter[2]==240&&a.Life.RetryAfter[3]==240,"second refusal preserves first cooldown");
            s.Tick=240;Check(s.TryBegin(a,Find(s,a,"chat",2)),"retry after suppression");
            b.Needs[0]=100;s.Step();
            Check(a.Life.Bonds[2].Familiarity==0&&b.Needs[3]==300&&!s.Claims.Exists(x=>x.Actor==1&&x.Resource==10002),"emergency interrupts bilateral claim without reward");
            s=Fixture(SocialPolicy.OpenIdle);a=s.Agent(1);b=s.Agent(2);
            s.TryBegin(b,Find(s,b,"idle"));Check(Find(s,a,"chat",2).Rejection!=null,"minimum commitment");
            s.Tick=8;b.Needs[3]=900;
            Check(!s.TryBegin(a,Find(s,a,"chat",2))&&b.Action!=null&&b.Needs[3]==900,"idle recipient may decline and keep action");
            s.Tick=248;b.Needs[3]=300;Check(s.TryBegin(a,Find(s,a,"chat",2))&&b.Action==null,"willing idle recipient");
            var chat=a.Action;
            while(a.Action==chat&&s.Tick<500)s.Step();
            Check(chat.Stage==Stage.Complete&&b.Needs[3]>480&&b.Life.Bonds[1].Familiarity>0,"real completion grants relief and bond");
            s=Fixture(SocialPolicy.OpenIdle);a=s.Agent(1);b=s.Agent(2);
            var stale=Find(s,a,"chat",2);
            Check(s.TryBegin(b,Find(s,b,"quiet-sit"))&&!s.TryBegin(a,stale)&&a.Life.RetryAfter[2]==0,
                "stale proposal respects deliberate solitude without refusal");
            s.Cancel(b,"fixture");
            b.Needs[3]=900;s.TryBegin(b,Find(s,b,"idle"));s.Tick=8;
            Check(!s.TryBegin(a,Find(s,a,"chat",2))&&a.Life.RetryAfter[2]==248,"first explicit refusal");
            s.Cancel(b,"fixture");s.Tick=240;s.TryBegin(b,Find(s,b,"idle"));s.Tick=248;
            Check(!s.TryBegin(a,Find(s,a,"chat",2))&&a.Life.RetryAfter[2]==488&&b.Life.RetryAfter[1]==0,
                "repeated explicit refusal refreshes only one direction");
            var saved=LoadLab(catalog,s.SaveLab());
            Check(saved.Agent(1).Life.RetryAfter[2]==488&&saved.CanonicalHash()==s.CanonicalHash(),"retry restoration");
            // Guard the player construction path independently of the research runner.
            var production=new Simulation(catalog,42);
            var accepted=new Simulation(catalog,42){Policy=SocialPolicy.OpenIdle};
            Check(production.Policy==SocialPolicy.OpenIdle,"production defaults to corrected OpenIdle");
            production.Step(6000);accepted.Step(6000);
            Check(production.CanonicalHash()==accepted.CanonicalHash()&&production.EventDigest==accepted.EventDigest,
                "default and explicit OpenIdle state and event parity");
            foreach(var mode in new[]{SocialPolicy.OpenIdle,SocialPolicy.Original,SocialPolicy.Combined})
            {
                var plain=new Simulation(catalog,42){Policy=mode};
                var observed=new Simulation(catalog,42){Policy=mode,rows=Enumerable.Range(0,4).Select(_=>new Row()).ToArray()};
                observed.BeginAudit(42);
                for(int i=0;i<6000;i++){plain.Step();observed.Step();observed.IdleAudit();}
                Check(observed.rows.All(r=>r.social.peak<=32),"bounded episodes "+mode);
                Check(plain.CanonicalHash()==observed.CanonicalHash()&&plain.EventDigest==observed.EventDigest,"instrumentation parity "+mode);
            }
        }
    }
}
