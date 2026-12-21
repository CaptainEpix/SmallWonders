using System;
using System.Collections.Generic;
using SmallWonders.Core;
namespace SmallWonders.Validation
{
    // SW-C01a fixtures for the read-only diagnostic food-need projection. Shared by .NET headless and
    // Unity EditMode so the same deterministic expectations run under both runtimes.
    public static class C01aAcceptance
    {
        static void Require(bool v,string message)=>Acceptance.Require(v,message);
        // Pinned natural fixture, seed 42 with no commands: the first cue and the ordered cue digest
        // over two activity cycles. Changing Core behaviour or the projection contract changes these.
        public static readonly long FirstTick=170,FirstResident=2,FirstReferent=101;
        public static readonly string CycleDigest="254cee8db6bb6c9d";

        static FoodNeedCue FirstCue(Simulation s,int limit)
        {
            for(int i=0;i<limit;i++){s.Step();var cues=FoodNeedProjection.Observe(s);if(cues.Count>0)return cues[0];}
            return null;
        }

        // Positive: a natural cue is grounded in the resident's own current Eat action, a real food need
        // and a valid stocked referent; it is labelled diagnostic and is never a request.
        public static string Positive(Catalog c)
        {
            var s=new Simulation(c,42);var cue=FirstCue(s,Units.CycleTicks);
            Require(cue!=null,"C01a no natural food-need cue in one cycle");
            var a=s.Agent(cue.Resident);
            Require(a.Action!=null&&a.Action.Id==cue.Action&&a.Action.Candidate.Def.Family=="Eat","C01a cue not grounded in current Eat action");
            Require(a.Action.Candidate.Target==cue.Referent&&cue.Nourishment<=cue.Ceiling&&cue.Ceiling==a.Action.Candidate.Def.MaxSatisfaction,"C01a cue need/referent mismatch");
            Require(!cue.IsRequest&&FoodNeedCue.Label.Contains("not a request"),"C01a cue presented as request");
            Require(cue.Since==a.Action.Start&&cue.Tick==s.Tick,"C01a cue timing");
            string detail=$"first cue {cue} resident {cue.ResidentName} → {cue.ReferentName} #{cue.Referent}";
            if(FirstTick>=0)Require(cue.Tick==FirstTick&&cue.Resident==FirstResident&&cue.Referent==FirstReferent,"C01a pinned first cue changed: "+cue);
            // Repeat run must produce the identical cue sequence and digest.
            string first=CueDigest(c,42,2*Units.CycleTicks,out int count,out int keys),second=CueDigest(c,42,2*Units.CycleTicks,out int _,out int _);
            Require(first==second,"C01a cue sequence not deterministic");
            if(CycleDigest!="unpinned")Require(first==CycleDigest,"C01a pinned cue digest changed: "+first);
            Require(keys>1,"C01a too few distinct cues to be readable");
            return detail+"; 2-cycle cue-ticks="+count+" distinct="+keys+" digest="+first;
        }

        public static string CueDigest(Catalog c,ulong seed,int ticks,out int cueTicks,out int distinct)
        {
            var s=new Simulation(c,seed);ulong hash=FoodNeedProjection.DigestSeed;cueTicks=0;var keys=new HashSet<string>(StringComparer.Ordinal);
            for(int i=0;i<ticks;i++){s.Step();foreach(var cue in FoodNeedProjection.Observe(s)){hash=FoodNeedProjection.Digest(hash,cue);cueTicks++;keys.Add(cue.Key);}}
            distinct=keys.Count;return hash.ToString("x16");
        }

        // Negative: no need, invalid, missing, retired, unbuilt dish, empty or offstage referents and
        // non-seeking stages never produce a cue. Fixtures mutate a disposable simulation directly, as the
        // existing presentation tests do; the projection itself never writes.
        public static string Negative(Catalog c)
        {
            var s=new Simulation(c,7);var a=s.Agents[0];var eat=c.Actions.Find(d=>d.Id=="eat");var meal=c.Actions.Find(d=>d.Id=="sharedmeal");
            void Give(Definition d,long target,Stage stage){a.Action=new ActionState{Id=99001,Stage=stage,Start=s.Tick,Candidate=new Candidate{Def=d,Target=target,Cell=a.Cell,Path=new int[0],TargetVersion=s.Item(target)?.Version??0}};}
            string Why(){var cue=FoodNeedProjection.For(s,a,out string reason);Require(cue==null,"C01a unexpected cue: "+cue);return reason;}
            var results=new List<string>();
            a.Action=null;a.Needs[0]=100;results.Add(Why());Require(results[0]=="no current action","C01a need without action");
            Give(c.Actions.Find(d=>d.Id=="explore"),104,Stage.Navigate);results.Add(Why());Require(results[1]=="current action is not Eat","C01a non-Eat action");
            Give(eat,100,Stage.Navigate);a.Needs[0]=eat.MaxSatisfaction+1;results.Add(Why());Require(results[2]=="no food need","C01a satisfied resident");
            a.Needs[0]=eat.MaxSatisfaction;Require(FoodNeedProjection.For(s,a,out string _)?.Referent==100,"C01a boundary need must cue");
            Give(eat,999,Stage.Navigate);results.Add(Why());Require(results[3]=="invalid referent","C01a missing referent");
            Give(eat,104,Stage.Navigate);results.Add(Why());Require(results[4]=="invalid referent","C01a non-food referent");
            Give(meal,s.Construction.Component,Stage.Navigate);results.Add(Why());Require(results[5]=="invalid referent","C01a unbuilt dish");
            Give(eat,100,Stage.Perform);Require(FoodNeedProjection.For(s,a,out string _)?.Phase=="eating","C01a own meal in progress must cue as eating");
            Give(eat,100,Stage.Complete);results.Add(Why());Require(results[6]=="Eat action ended (Complete)","C01a completed Eat");
            Give(eat,100,Stage.Navigate);s.Item(100).Version++;results.Add(Why());Require(results[7]=="stale referent version","C01a stale version");s.Item(100).Version--;
            Give(eat,101,Stage.Navigate);int source=s.Source;s.Source=0;results.Add(Why());Require(results[8]=="referent empty","C01a empty source");s.Source=source;
            Give(eat,100,Stage.Navigate);a.Offstage=true;results.Add(Why());Require(results[9]=="resident offstage","C01a offstage resident");a.Offstage=false;
            Require(FoodNeedProjection.For(s,null,out string unknown)==null&&unknown=="unknown resident","C01a unknown resident");
            return "rejected: "+string.Join(", ",results);
        }

        // Stale and invalid clearing on natural runs: an interruption retires the cue's key at once, and a
        // food shortage clears a cue whose action still exists but whose referent is now empty. Every cue
        // in a multi-seed scan is re-verified against live authority, and every cue key ends.
        public static string Clearing(Catalog c)
        {
            var s=new Simulation(c,42);var cue=FirstCue(s,Units.CycleTicks);Require(cue!=null,"C01a clearing fixture");
            s.Enqueue(new LabCommand{Sequence=1,Tick=s.Tick+1,Kind=LabCommandKind.Interrupt,Target=cue.Resident});s.Step();
            foreach(var next in FoodNeedProjection.Observe(s))Require(next.Key!=cue.Key,"C01a interrupted cue persisted");
            var after=FoodNeedProjection.For(s,s.Agent(cue.Resident),out string interrupted);
            Require(after==null||after.Action!=cue.Action&&after.Since==s.Tick,"C01a interrupted cue reused stale action");

            var u=new Simulation(c,42);var natural=FirstCue(u,Units.CycleTicks);string ending=null;
            for(int i=0;i<400&&ending==null;i++)
            {
                u.Step();if(FoodNeedProjection.Observe(u).Exists(q=>q.Key==natural.Key))continue;
                var end=u.Events.FindLast(e=>e.Cause==natural.Action&&e.Actor==natural.Resident&&(e.Kind=="Complete"||e.Kind=="Interrupted"));
                Require(end!=null&&end.Tick==u.Tick,"C01a cue cleared without the action ending in the same tick");
                Require(end.Kind!="Complete"||u.Agent(natural.Resident).Needs[0]>natural.Nourishment,"C01a completed meal did not relieve need");
                ending=end.Kind+" at tick "+end.Tick;
            }
            Require(ending!=null,"C01a natural cue never cleared");

            var t=new Simulation(c,42);var held=FirstCue(t,Units.CycleTicks);
            t.Enqueue(new LabCommand{Sequence=1,Tick=t.Tick+1,Kind=LabCommandKind.Shortage,Target=0});t.Step();
            var actor=t.Agent(held.Resident);var empty=FoodNeedProjection.For(t,actor,out string shortage);
            Require(actor.Action!=null&&actor.Action.Id==held.Action,"C01a shortage fixture lost the action; cannot isolate referent invalidation");
            Require(empty==null&&shortage=="referent empty","C01a empty referent still cued: "+shortage);

            int checkedCues=0,ended=0,started=0,open=0;
            foreach(ulong seed in new ulong[]{1,7,42,99})
            {
                var w=new Simulation(c,seed);var live=new Dictionary<string,FoodNeedCue>(StringComparer.Ordinal);
                if(seed==7)w.Enqueue(new LabCommand{Sequence=1,Tick=2000,Kind=LabCommandKind.Shortage});
                for(int i=0;i<2*Units.CycleTicks;i++)
                {
                    w.Step();var now=new Dictionary<string,FoodNeedCue>(StringComparer.Ordinal);
                    foreach(var q in FoodNeedProjection.Observe(w))
                    {
                        var r=w.Agent(q.Resident);var x=r.Action;checkedCues++;
                        Require(!r.Offstage&&x!=null&&x.Id==q.Action&&x.Candidate.Def.Family=="Eat"&&(x.Stage==Stage.Reserved||x.Stage==Stage.Navigate||x.Stage==Stage.Perform),"C01a cue outlived action");
                        Require(r.Needs[0]<=x.Candidate.Def.MaxSatisfaction&&(q.Kind==FoodReferentKind.Source?w.Source:w.Store)>0,"C01a cue without need or stock");
                        Require(!now.ContainsKey(q.Key)&&!q.IsRequest,"C01a duplicate cue or request");now.Add(q.Key,q);if(!live.ContainsKey(q.Key))started++;
                    }
                    foreach(var k in live.Keys)if(!now.ContainsKey(k))ended++;live=now;
                }
                open+=live.Count;
            }
            Require(started>0&&ended+open==started&&open<=16,"C01a cue lifecycle accounting");
            return $"first cue cleared by {ending}; interrupt cleared ({interrupted??"new action"}); shortage cleared ({shortage}); {checkedCues} cue-ticks re-verified, {started} cues started, {ended} cleared, {open} live at run end";
        }

        // Observer parity: identical seeds and tick-stamped commands with the observer enabled on every
        // tick versus disabled produce identical canonical state (including RNG and giant relationship
        // fields) and identical ordered event digests; each observation leaves the hash unchanged.
        public static string Parity(Catalog c)
        {
            LabCommand[] Commands()=>new[]{new LabCommand{Sequence=1,Tick=100,Kind=LabCommandKind.Interrupt,Target=1},new LabCommand{Sequence=2,Tick=200,Kind=LabCommandKind.BlockCell,Target=70},new LabCommand{Sequence=3,Tick=500,Kind=LabCommandKind.UnblockCell,Target=70},new LabCommand{Sequence=4,Tick=3000,Kind=LabCommandKind.Shortage},new LabCommand{Sequence=5,Tick=4000,Kind=LabCommandKind.Threat}};
            var on=new Simulation(c,42);var off=new Simulation(c,42);foreach(var cmd in Commands())on.Enqueue(cmd);foreach(var cmd in Commands())off.Enqueue(cmd);
            int observed=0;
            for(int i=0;i<6000;i++)
            {
                on.Step();off.Step();
                string before=i%16==0?on.CanonicalHash():null;
                observed+=FoodNeedProjection.Observe(on).Count;foreach(var a in on.Agents)FoodNeedProjection.For(on,a,out string _);
                if(before!=null)Require(before==on.CanonicalHash(),"C01a observation changed state at tick "+on.Tick);
                if(i%240==0)Require(on.CanonicalHash()==off.CanonicalHash()&&on.EventDigest==off.EventDigest,"C01a observer parity at tick "+on.Tick);
            }
            Require(on.CanonicalHash()==off.CanonicalHash()&&on.EventDigest==off.EventDigest,"C01a final observer parity");
            Require(on.Choice.State==off.Choice.State&&on.Expeditions.State==off.Expeditions.State&&on.Discovery.State==off.Discovery.State,"C01a RNG parity");
            Require(observed>0,"C01a parity run observed no cues");
            return "6000 ticks, observed cue-ticks="+observed+", hash="+on.CanonicalHash()+" eventDigest="+on.EventDigest;
        }
    }
}
