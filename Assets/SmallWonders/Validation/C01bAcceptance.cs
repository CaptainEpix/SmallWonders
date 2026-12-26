using System;
using System.Collections.Generic;
using System.Linq;
using SmallWonders.Core;
namespace SmallWonders.Validation
{
    // SW-C01b fixtures for the player point command. Shared by .NET headless and Unity EditMode so the same
    // deterministic expectations run under both runtimes. A point is a recorded player signal, never
    // perception, comprehension, agreement, obedience or help, so every fixture also checks that nothing
    // else in the world moved.
    public static class C01bAcceptance
    {
        static void Require(bool v,string message)=>Acceptance.Require(v,message);
        // Pre-C01b main (07d16b0) no-player canonical hash and event digest after 6000 ticks. Recorded with the
        // unchanged Core before this slice; a no-player run must still reproduce them exactly.
        public static readonly string[][] NoPlayerBaseline={
            new[]{"42","7583aead2576ff4e6e2667656202fe2de1eb2fd3dce36afa857acb902a3ca3d9","ce2526ada876f96b"},
            new[]{"7","038891cfa2696151ea12ad61af5bbca4c9d2a1621e4de51944ce0609aa1e33e9","a66bdecd5fce6c8c"}};
        // Pinned scenario outcome (seed 42, 6000 ticks): ledger digest and final canonical hash.
        // Since SW-C01c the canonical state also carries a separate resident-perception section; ScenarioHash is the
        // hash of the C01b view (canonical state without that section), so it is the value accepted at C01b, unchanged.
        public static readonly string ScenarioLedger="6a0f526cf3766bae",ScenarioHash="afc41ee0fccc5ce5c7b4038a0733909b817ce5b292383fda54a34ca215d2636e";
        static bool PerceptionPart(string part)=>part.StartsWith("perceive:",StringComparison.Ordinal)||part.StartsWith("pc:",StringComparison.Ordinal)||InterpretationPart(part);
        public static bool InterpretationPart(string part)=>part.StartsWith("interpret:",StringComparison.Ordinal)||part.StartsWith("ip:",StringComparison.Ordinal)||WillingnessPart(part);
        public static bool WillingnessPart(string part)=>part.StartsWith("willing:",StringComparison.Ordinal)||part.StartsWith("pw:",StringComparison.Ordinal)||ResponsePart(part);
        public static bool ResponsePart(string part)=>part.StartsWith("respond:",StringComparison.Ordinal)||part.StartsWith("pr:",StringComparison.Ordinal);
        // Canonical state exactly as C01b defined it: everything except the SW-C01c perception, SW-C01d interpretation, SW-C01e willingness and SW-C01f response sections.
        public static string C01bView(Simulation s)=>string.Join("|",s.CanonicalState().Split('|').Where(p=>!PerceptionPart(p)));
        public static string C01bHash(Simulation s)=>Units.Hash(C01bView(s));

        // Submit exactly as the Laboratory does: stamped for the next tick, carrying the referent version
        // currently visible to the player.
        public static LabCommand Point(Simulation s,long sequence,long recipient,long referent,int? seen=null)=>
            new LabCommand{Sequence=sequence,Tick=s.Tick+1,Kind=LabCommandKind.Point,Target=recipient,Referent=referent,ReferentVersion=seen??s.Item(referent)?.Version??0};
        static GiantPoint Find(Simulation s,long sequence)=>s.Points.Find(p=>p.Sequence==sequence);
        static long[] Onstage(Simulation s)=>s.Agents.Where(a=>!a.Offstage).Select(a=>a.Id).ToArray();

        // Valid recipient and referent: the record names intent, recipient, referent, the version the player
        // saw, the processing tick and authoritative cells. Submission alone changes nothing but the queue.
        public static string Valid(Catalog c)
        {
            var s=new Simulation(c,42);var twin=new Simulation(c,42);s.Step(169);twin.Step(169);
            var cmd=Point(s,1,2,105);Require(s.Enqueue(cmd),"C01b valid point refused at submission");
            Require(s.Points.Count==0&&s.PointCount==0,"C01b submission processed early");
            s.Step();twin.Step();var p=s.LastPoint;
            Require(p!=null&&p.Valid&&p.Sequence==1&&p.Tick==170&&p.Recipient==2&&p.Referent==105&&p.SeenVersion==0,"C01b valid record: "+p);
            Require(p.RecipientCell==s.Agent(2).Cell&&p.ReferentCell==s.Item(105).Cell,"C01b record cells");
            Require(s.PointCount==1&&s.ValidPointCount==1&&s.LastCommand==1&&s.RejectedCommands==0,"C01b counters");
            var e=s.Events.FindLast(x=>x.Kind.StartsWith("GiantPoint",StringComparison.Ordinal));
            Require(e!=null&&e.Kind=="GiantPoint"&&e.Tick==170&&e.Actor==0&&e.Target==105&&e.Cause==1,"C01b point event: "+e);
            Require(Simulation.IsPlayerCommand(LabCommandKind.Point)&&!Simulation.IsPlayerCommand(LabCommandKind.Interrupt),"C01b player/developer distinction");
            // Recipient's own action, needs and giant relationship fields are exactly those of the unpointed twin.
            var a=s.Agent(2);var b=twin.Agent(2);
            Require(a.Action?.Id==b.Action?.Id&&a.Action?.Stage==b.Action?.Stage&&a.Needs.SequenceEqual(b.Needs),"C01b point changed the recipient's action or needs");
            Require(a.Life.Familiarity==b.Life.Familiarity&&a.Life.Safety==b.Life.Safety&&a.Life.Affection==b.Life.Affection&&a.Life.Reliability==b.Life.Reliability,"C01b point changed giant relationship");
            // The C01a diagnostic food cue is independent of player points.
            var cue=FoodNeedProjection.For(s,a,out string _);var twinCue=FoodNeedProjection.For(twin,b,out string _);
            Require((cue?.ToString()??"none")==(twinCue?.ToString()??"none"),"C01b point altered the diagnostic food cue");
            return "record "+p+"; event "+e+"; food cue "+(cue?.ToString()??"none")+" identical to unpointed twin";
        }

        // Invalid recipient and invalid, unavailable, stale and offstage targets are processed, recorded with a
        // distinct outcome and never treated as valid.
        public static string Invalid(Catalog c)
        {
            var results=new List<string>();
            var s=new Simulation(c,42);s.Step(100);long seq=0;
            var batch=new[]{Point(s,++seq,99,105),Point(s,++seq,0,105),Point(s,++seq,-3,105),Point(s,++seq,1,999),Point(s,++seq,1,2),Point(s,++seq,1,105,1),Point(s,++seq,1,105,-1)};
            var expect=new[]{PointOutcome.UnknownRecipient,PointOutcome.UnknownRecipient,PointOutcome.UnknownRecipient,PointOutcome.UnknownReferent,PointOutcome.UnknownReferent,PointOutcome.StaleReferent,PointOutcome.StaleReferent};
            foreach(var cmd in batch)Require(s.Enqueue(cmd),"C01b invalid point refused at submission; validity is decided at processing");
            s.Step();
            for(int i=0;i<batch.Length;i++){var p=Find(s,batch[i].Sequence);Require(p!=null&&p.Outcome==expect[i]&&!p.Valid,"C01b expected "+expect[i]+" got "+p);results.Add(p.Outcome.ToString());}
            Require(s.ValidPointCount==0&&s.PointCount==batch.Length&&s.Events.Count(e=>e.Kind=="GiantPointInvalid"&&e.Tick==s.Tick)==batch.Length,"C01b invalid points counted as valid");

            // Removed (Retired) object, seen before removal.
            var r=new Simulation(c,42);r.Step(50);var seen=r.Item(104).Version;
            r.Enqueue(new LabCommand{Sequence=1,Tick=r.Tick+1,Kind=LabCommandKind.RemoveLooseObject,Target=104});
            r.Enqueue(new LabCommand{Sequence=2,Tick=r.Tick+1,Kind=LabCommandKind.Point,Target=1,Referent=104,ReferentVersion=seen});r.Step();
            Require(Find(r,2)?.Outcome==PointOutcome.ReferentUnavailable,"C01b retired referent: "+Find(r,2));results.Add("Retired → "+Find(r,2).Outcome);

            // Natural staleness: the player saw the loose cap, it was staged for the dish before processing.
            var n=new Simulation(c,42);int capSeen=n.Item(108).Version;long changed=0;
            for(int i=0;i<Units.CycleTicks&&changed==0;i++){n.Step();if(n.Item(108).Version!=capSeen)changed=n.Tick;}
            Require(changed>0,"C01b cap never changed version in one cycle");
            n.Enqueue(Point(n,1,3,108,capSeen));n.Step();var stale=Find(n,1);
            var cap=n.Item(108);int capCell=cap.Ownership==Ownership.CarriedByAgent?n.Agent(cap.Owner).Cell:cap.Cell;
            Require(stale.Outcome==PointOutcome.StaleReferent&&stale.ReferentCell==capCell,"C01b natural stale referent: "+stale);
            results.Add($"cap changed at {changed} ({cap.Ownership}) → {stale.Outcome}, located at cell {stale.ReferentCell}");
            n.Enqueue(Point(n,2,3,108));n.Step();Require(Find(n,2).Valid,"C01b re-point at current version");

            // Offstage recipient: the first natural expedition.
            var o=new Simulation(c,42);Agent away=null;
            for(int i=0;i<4*Units.CycleTicks&&away==null;i++){o.Step();away=o.Agents.Find(a=>a.Offstage);}
            Require(away!=null,"C01b no natural expedition in four cycles");
            o.Enqueue(Point(o,1,away.Id,105));o.Enqueue(Point(o,2,away.Id==1?2:1,109));o.Step();
            Require(o.Agent(away.Id).Offstage,"C01b offstage fixture returned before processing");
            Require(Find(o,1).Outcome==PointOutcome.RecipientOffstage&&Find(o,1).RecipientCell==-1,"C01b offstage recipient: "+Find(o,1));
            Require(Find(o,2).Valid,"C01b pointing at the exit for an onstage resident is valid");
            results.Add($"{away.Name} offstage at {o.Tick} → {Find(o,1).Outcome}");
            return string.Join("; ",results);
        }

        // Duplicate submission: a reused sequence, a past-stamped or already-applied command is refused at
        // submission; a second identical point in the same tick is recorded as Duplicate, not a second signal.
        public static string Duplicates(Catalog c)
        {
            var s=new Simulation(c,42);s.Step(200);var on=Onstage(s);Require(on.Length>=2,"C01b duplicate fixture needs two onstage residents");long r1=on[0],r2=on[1];
            var first=Point(s,1,r1,105);
            Require(s.Enqueue(first),"C01b first submission");
            Require(!s.Enqueue(first)&&!s.Enqueue(new LabCommand{Sequence=1,Tick=s.Tick+2,Kind=LabCommandKind.Point,Target=r2,Referent=105}),"C01b reused sequence accepted");
            Require(!s.Enqueue(new LabCommand{Sequence=9,Tick=s.Tick,Kind=LabCommandKind.Point,Target=r1,Referent=105}),"C01b past-stamped command accepted");
            Require(s.RejectedCommands==3,"C01b submission rejections counted");
            s.Enqueue(Point(s,2,r1,105));s.Enqueue(Point(s,3,r2,105));s.Enqueue(Point(s,4,r1,999));s.Enqueue(Point(s,5,r1,999));
            s.Step();
            Require(Find(s,1).Valid&&Find(s,2).Outcome==PointOutcome.Duplicate&&Find(s,3).Valid,"C01b same-tick duplicate: "+string.Join(",",s.Points));
            Require(Find(s,4).Outcome==PointOutcome.UnknownReferent&&Find(s,5).Outcome==PointOutcome.UnknownReferent,"C01b invalid points never become duplicates of each other");
            Require(!s.Enqueue(Point(s,4,r1,105)),"C01b applied sequence resubmitted");
            s.Enqueue(Point(s,6,r1,105));s.Step();Require(Find(s,6).Valid,"C01b re-pointing in a later tick is a new signal");
            Require(s.PointCount==6&&s.ValidPointCount==3&&s.Points.Select(p=>p.Sequence).SequenceEqual(new long[]{1,2,3,4,5,6}),"C01b ledger after duplicates");
            return "ledger "+string.Join(" ; ",s.Points)+"; rejected at submission "+s.RejectedCommands;
        }

        // Ordering: processing order is (tick stamp, sequence) regardless of submission order. A command whose
        // sequence is lower than one already applied is dropped deterministically (existing B1 contract).
        public static string Ordering(Catalog c)
        {
            var a=new Simulation(c,42);var b=new Simulation(c,42);a.Step(300);b.Step(300);
            var on=Onstage(a);Require(on.Length>=2,"C01b ordering fixture needs two onstage residents");long r1=on[0],r2=on[1],r3=on[on.Length-1];
            LabCommand[] Batch(Simulation s)=>new[]{
                new LabCommand{Sequence=1,Tick=301,Kind=LabCommandKind.Point,Target=r1,Referent=105},
                new LabCommand{Sequence=2,Tick=301,Kind=LabCommandKind.Point,Target=r2,Referent=105},
                new LabCommand{Sequence=3,Tick=301,Kind=LabCommandKind.Point,Target=r1,Referent=105},
                new LabCommand{Sequence=4,Tick=302,Kind=LabCommandKind.Point,Target=r3,Referent=113},
                new LabCommand{Sequence=5,Tick=305,Kind=LabCommandKind.Point,Target=r2,Referent=110},
                new LabCommand{Sequence=6,Tick=305,Kind=LabCommandKind.Point,Target=r2,Referent=999}};
            foreach(var cmd in Batch(a))Require(a.Enqueue(cmd),"C01b ordered enqueue");
            var shuffled=Batch(b);foreach(int i in new[]{5,2,0,4,1,3})Require(b.Enqueue(shuffled[i]),"C01b shuffled enqueue");
            Require(a.CanonicalHash()==b.CanonicalHash(),"C01b pending queue not canonical");
            a.Step(10);b.Step(10);
            Require(a.CanonicalHash()==b.CanonicalHash()&&a.EventDigest==b.EventDigest,"C01b submission order changed outcome");
            Require(a.Points.Select(p=>p.Sequence).SequenceEqual(new long[]{1,2,3,4,5,6}),"C01b processing order");
            Require(a.Points[0].Valid&&a.Points[1].Valid&&a.Points[2].Outcome==PointOutcome.Duplicate&&a.Points[3].Tick==302&&a.Points[4].Valid&&a.Points[5].Outcome==PointOutcome.UnknownReferent,"C01b ordered outcomes: "+string.Join(",",a.Points));
            // Lower sequence stamped later than an applied higher sequence: refused at processing, both runs alike.
            foreach(var s in new[]{a,b}){s.Enqueue(new LabCommand{Sequence=8,Tick=s.Tick+1,Kind=LabCommandKind.Point,Target=r1,Referent=105});s.Enqueue(new LabCommand{Sequence=7,Tick=s.Tick+3,Kind=LabCommandKind.Point,Target=r2,Referent=105});s.Step(5);}
            Require(Find(a,8).Valid&&Find(a,7)==null&&a.RejectedCommands==1&&a.CanonicalHash()==b.CanonicalHash(),"C01b out-of-order sequence handling");
            return "order "+string.Join(" ; ",a.Points)+"; seq 7 after seq 8 dropped at processing; hash="+a.CanonicalHash().Substring(0,16);
        }

        // Scenario shared by replay, parity and presentation checks: points submitted live, as the Laboratory
        // does, at fixed ticks across 6000 ticks, mixing valid, duplicate, stale, unknown and offstage cases.
        public static int[] ScenarioTicks={169,170,200,400,600,800,1000,1400,1800,2200,2600,3000,3400,3800,4200,4600,5000,5400,5800};
        // Returns the last command submitted this tick, or null.
        public static LabCommand SubmitScenario(Simulation s,ref long sequence)
        {
            int at=Array.IndexOf(ScenarioTicks,(int)s.Tick);if(at<0)return null;
            long recipient=1+at%4,referent=100+(at*5)%15;LabCommand last=null;
            void Send(LabCommand cmd){Require(s.Enqueue(cmd),"C01b scenario submission refused");last=cmd;}
            Send(Point(s,++sequence,recipient,referent));
            if(at==2){Send(Point(s,++sequence,recipient,referent));Send(Point(s,++sequence,99,referent));}
            if(at==4)Send(Point(s,++sequence,recipient,999));
            if(at==5)Send(Point(s,++sequence,recipient,105,s.Item(105).Version+1));
            if(at%3==0)foreach(var a in s.Agents)if(a.Offstage)Send(Point(s,++sequence,a.Id,101));
            return last;
        }
        public static Simulation RunScenario(Catalog c,ulong seed,int ticks,Action<Simulation> afterStep=null)
        {
            var s=new Simulation(c,seed);long seq=0;
            for(int i=0;i<ticks;i++){SubmitScenario(s,ref seq);s.Step();afterStep?.Invoke(s);}
            return s;
        }
        public static string LedgerDigest(Simulation s){ulong h=14695981039346656037UL;foreach(var p in s.Points)foreach(char ch in p.ToString()+"\n"){h^=ch;h=unchecked(h*1099511628211UL);}return h.ToString("x16");}

        // Replay: the applied command trace (as the Laboratory exports it) reproduces the run exactly.
        public static string Replay(Catalog c)
        {
            var live=RunScenario(c,42,6000);
            Require(live.AppliedCommandCount==live.AppliedCommands.Count,"C01b scenario exceeds export window");
            var trace=new CommandTrace{CoreVersion=Simulation.CoreVersion,Definitions=c.SourceHash,Seed=42,Ticks=live.Tick,Commands=live.AppliedCommands.ToArray(),ExpectedHash=live.CanonicalHash()};
            var replay=new Simulation(c,trace.Seed);foreach(var cmd in trace.Commands)Require(replay.Enqueue(cmd),"C01b replay enqueue");replay.Step((int)trace.Ticks);
            Require(replay.CanonicalHash()==trace.ExpectedHash&&replay.EventDigest==live.EventDigest&&LedgerDigest(replay)==LedgerDigest(live),"C01b replay mismatch");
            var again=RunScenario(c,42,6000);Require(again.CanonicalHash()==live.CanonicalHash(),"C01b scenario not deterministic");
            var outcomes=live.Points.GroupBy(p=>p.Outcome).OrderBy(g=>g.Key).Select(g=>g.Key+"="+g.Count());
            Require(live.Points.Any(p=>p.Valid)&&live.Points.Any(p=>p.Outcome==PointOutcome.Duplicate)&&live.Points.Any(p=>p.Outcome==PointOutcome.StaleReferent)&&live.Points.Any(p=>p.Outcome==PointOutcome.UnknownRecipient)&&live.Points.Any(p=>p.Outcome==PointOutcome.UnknownReferent),"C01b scenario coverage");
            string ledger=LedgerDigest(live);
            if(ScenarioLedger!="unpinned")Require(ledger==ScenarioLedger&&C01bHash(live)==ScenarioHash,"C01b pinned scenario changed: "+ledger+" "+C01bHash(live));
            return $"{live.PointCount} points ({string.Join(", ",outcomes)}), {trace.Commands.Length} commands; ledger {ledger}; C01b-view hash {C01bHash(live)}; full hash {live.CanonicalHash()} events {live.EventDigest}";
        }

        // Canonical state with command bookkeeping removed: LastCommand, pending commands, the point ledger and
        // (since SW-C01c, SW-C01d) the perception and interpretation sections.
        // Everything else (agents, needs, actions, relationships, memories, knowledge, objects, claims, tasks,
        // food ledger, project, trips, RNG streams, social state) must match the no-player run exactly.
        public static string WorldOnly(Simulation s)
        {
            var parts=s.CanonicalState().Split('|');parts[7]="*";
            return string.Join("|",parts.Where(p=>!p.StartsWith("points:",StringComparison.Ordinal)&&!p.StartsWith("pt:",StringComparison.Ordinal)&&!p.StartsWith("cmd:",StringComparison.Ordinal)&&!PerceptionPart(p)));
        }
        // Point bookkeeping events: the C01b record and the recipient's perception (SW-C01c), interpretation (SW-C01d), willingness (SW-C01e) and response (SW-C01f).
        public static readonly HashSet<string> PointEvents=new HashSet<string>(StringComparer.Ordinal){"GiantPoint","GiantPointInvalid","PointNoticed","PointUnnoticed","PointInterpreted","PointWeighed","PointAnswered"};

        // No-player baseline parity and no unintended effects: no-player runs reproduce the pre-C01b hashes, and
        // the pointed scenario leaves the world, its event stream (less point events) and RNG identical.
        public static string NoSideEffects(Catalog c)
        {
            var notes=new List<string>();
            foreach(var row in NoPlayerBaseline)
            {
                var np=new Simulation(c,ulong.Parse(row[0]));np.Step(6000);
                Require(np.CanonicalHash()==row[1]&&np.EventDigest==row[2],"C01b no-player baseline changed for seed "+row[0]+": "+np.CanonicalHash()+" "+np.EventDigest);
                Require(np.PointCount==0&&!np.CanonicalState().Contains("|points:"),"C01b no-player ledger");
                notes.Add("seed "+row[0]+" no-player "+row[1].Substring(0,16)+" = pre-C01b");
            }
            foreach(ulong seed in new ulong[]{42,7})
            {
                var baseline=new Simulation(c,seed);var pointed=new Simulation(c,seed);long seq=0;int compared=0;
                for(int i=0;i<6000;i++)
                {
                    SubmitScenario(pointed,ref seq);
                    long eb=baseline.EventSequence,ep=pointed.EventSequence;baseline.Step();pointed.Step();
                    var be=baseline.Events.Where(e=>e.Sequence>eb).Select(e=>$"{e.Tick}|{e.Kind}|{e.Actor}|{e.Target}|{e.Cause}|{e.Detail}").ToList();
                    var pe=pointed.Events.Where(e=>e.Sequence>ep&&!PointEvents.Contains(e.Kind)).Select(e=>$"{e.Tick}|{e.Kind}|{e.Actor}|{e.Target}|{e.Cause}|{e.Detail}").ToList();
                    Require(be.SequenceEqual(pe),"C01b point changed world events at tick "+pointed.Tick);
                    if(i%10==0||i==5999){Require(WorldOnly(baseline)==WorldOnly(pointed),"C01b point changed world state at tick "+pointed.Tick);compared++;}
                }
                Require(pointed.PointCount>0&&pointed.ValidPointCount>0,"C01b parity scenario made no valid points");
                // Negative control: the mask must still see a one-point need change and a relationship change.
                string world=WorldOnly(pointed);pointed.Agents[0].Needs[2]^=1;bool needSeen=WorldOnly(pointed)!=world;pointed.Agents[0].Needs[2]^=1;
                pointed.Agents[0].Life.Affection++;bool bondSeen=WorldOnly(pointed)!=world;pointed.Agents[0].Life.Affection--;
                Require(needSeen&&bondSeen&&WorldOnly(pointed)==world,"C01b world-state mask too broad");
                foreach(var pair in baseline.Agents.Zip(pointed.Agents,(x,y)=>(x,y)))
                {
                    var (x,y)=pair;
                    Require(x.Needs.SequenceEqual(y.Needs)&&x.Skills.SequenceEqual(y.Skills)&&x.KnownUses.SequenceEqual(y.KnownUses)&&x.Life.Memories.Count==y.Life.Memories.Count,"C01b need/skill/learning change for "+x.Name);
                    Require(x.Life.Familiarity==y.Life.Familiarity&&x.Life.Safety==y.Life.Safety&&x.Life.Affection==y.Life.Affection&&x.Life.Reliability==y.Life.Reliability,"C01b giant relationship change for "+x.Name);
                }
                Require(baseline.Store==pointed.Store&&baseline.Source==pointed.Source&&baseline.Consumed==pointed.Consumed&&baseline.Produced==pointed.Produced,"C01b food ledger change");
                Require(baseline.Choice.State==pointed.Choice.State&&baseline.Expeditions.State==pointed.Expeditions.State&&baseline.Discovery.State==pointed.Discovery.State&&baseline.Demographics.State==pointed.Demographics.State&&baseline.Offline.State==pointed.Offline.State,"C01b RNG draw");
                notes.Add($"seed {seed}: {pointed.PointCount} points ({pointed.ValidPointCount} valid), {compared} world-state comparisons, every tick's world events equal");
            }
            return string.Join("; ",notes);
        }
    }
}
