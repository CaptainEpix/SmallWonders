using System;
using System.Collections.Generic;
using System.Linq;
using SmallWonders.Core;
namespace SmallWonders.Validation
{
    // SW-C01c fixtures for resident perception of a valid giant point. Shared by .NET headless and Unity EditMode.
    // Perception is whether the intended recipient noticed the gesture: never comprehension, agreement, obedience
    // or help. Every fixture that perceives also checks that nothing else in the world moved.
    public static class C01cAcceptance
    {
        static void Require(bool v,string message)=>Acceptance.Require(v,message);
        // Pinned C01b scenario outcome with perception (seed 42, 6000 ticks): perception digest and C01c-view hash.
        // Canonical state also carries later sections (SW-C01d interpretation, SW-C01e willingness); ScenarioHash is the hash without them,
        // which is the value accepted at C01c, unchanged.
        public static readonly string ScenarioPerception="6a4ed124d4f19a92",ScenarioHash="f05ab0ad781f348601a49458b117ad8abde8f6a3f862e005d1091a8c2c9bd756";
        public static string C01cHash(Simulation s)=>Units.Hash(string.Join("|",s.CanonicalState().Split('|').Where(p=>!C01bAcceptance.InterpretationPart(p))));
        const long Tern=2;
        const long Spool=105,Bead=104,Refuge=102,Store=100,Stool=114;
        const int SpoolCell=90,Watch5=170,Watch6=186,LineCell=122,StoolCell=105;

        static GiantPoint Find(Simulation s,long sequence)=>s.Points.Find(p=>p.Sequence==sequence);
        static IEnumerable<EventRecord> PerceptionEvents(Simulation s,long sequence)=>s.Events.Where(e=>(e.Kind=="PointNoticed"||e.Kind=="PointUnnoticed")&&e.Cause==sequence);
        public static string Line(GiantPoint p)=>p+" ~ "+p.PerceptionText;
        public static string PerceptionDigest(Simulation s){ulong h=14695981039346656037UL;foreach(var p in s.Points)foreach(char ch in p.PerceptionText+"\n"){h^=ch;h=unchecked(h*1099511628211UL);}return h.ToString("x16");}

        // Puts a resident into a specific authored action at a chosen cell and steps until it performs. Fixture-only
        // control of the world, like the B2 witness fixtures; the perception rules themselves are not bypassed.
        public static Agent Hold(Simulation s,long id,string action,long target=-1,int cell=-1)
        {
            var a=s.Agent(id);s.Cancel(a,"C01c fixture");if(cell>=0)a.Cell=cell;
            var d=s.Catalog.Actions.Find(x=>x.Id==action);if(d.ReliefNeed>=0&&a.Needs[d.ReliefNeed]>d.MaxSatisfaction)a.Needs[d.ReliefNeed]=d.MaxSatisfaction-150;
            var c=s.Candidates(a).Find(x=>x.Def.Id==action&&(target<0||x.Target==target));
            Require(c!=null&&c.Rejection==null,"C01c fixture cannot start "+action+": "+(c?.Rejection??"no candidate"));
            Require(s.TryBegin(a,c),"C01c fixture TryBegin "+action);
            for(int i=0;i<40&&a.Action?.Stage!=Stage.Perform;i++)s.Step();
            Require(a.Action?.Candidate.Def.Id==action&&a.Action.Stage==Stage.Perform,"C01c fixture "+action+" not performing");
            return a;
        }
        public static Simulation Fresh(Catalog c){var s=new Simulation(c,42);s.Step(12);return s;}
        public static LabCommand Lab(Simulation s,long seq,LabCommandKind kind,long target,int at=1)=>new LabCommand{Sequence=seq,Tick=s.Tick+at,Kind=kind,Target=target};
        // Steps through the whole hold window and returns the record.
        public static GiantPoint Settle(Simulation s,long sequence){s.Step(Simulation.PointHoldTicks);var p=Find(s,sequence);Require(p!=null,"C01c record missing");return p;}
        static void Expect(GiantPoint p,PointPerception perception,PerceptionReason reason,long decided,string label)=>
            Require(p.Perception==perception&&p.PerceptionReason==reason&&p.PerceivedTick==decided,"C01c "+label+": expected "+perception+"/"+reason+"@"+decided+", got "+Line(p));

        // A valid point the recipient notices: the record gains its perception outcome in the processing tick, a
        // PointNoticed event names the recipient, and the world (including the recipient's mind) matches an
        // unpointed twin exactly.
        public static string Perceived(Catalog c)
        {
            var s=new Simulation(c,42);var twin=new Simulation(c,42);s.Step(169);twin.Step(169);
            Require(s.Enqueue(C01bAcceptance.Point(s,1,Tern,Spool)),"C01c submission");
            Require(s.Points.Count==0,"C01c perceived before processing");
            s.Step();twin.Step();var p=s.LastPoint;
            Require(p.Valid&&p.Tick==170,"C01c point not valid: "+p);
            Expect(p,PointPerception.Noticed,PerceptionReason.Watchful,170,"natural watchful");
            Require(p.ViewerCell==s.Agent(Tern).Cell&&p.ViewerDistance==Grid.Distance(p.ViewerCell,p.ReferentCell)&&p.ViewerDistance<=Simulation.PointNoticeRadius,"C01c viewer fields "+Line(p));
            var e=PerceptionEvents(s,1).Single();
            Require(e.Kind=="PointNoticed"&&e.Tick==170&&e.Actor==Tern&&e.Target==Spool,"C01c noticed event "+e);
            Require(s.PointsNoticed==1&&s.PointsUnnoticed==0,"C01c totals");
            for(int i=0;i<20;i++){s.Step();twin.Step();}
            Require(PerceptionEvents(s,1).Count()==1&&Find(s,1).PerceivedTick==170&&s.PointsNoticed==1,"C01c perception processed again");
            Require(C01bAcceptance.WorldOnly(s)==C01bAcceptance.WorldOnly(twin),"C01c noticing changed the world");
            var a=s.Agent(Tern).Life;var b=twin.Agent(Tern).Life;
            Require(a.Mood==b.Mood&&a.Intensity==b.Intensity&&a.Focus==b.Focus&&a.Memories.Count==b.Memories.Count&&a.Familiarity==b.Familiarity&&a.Safety==b.Safety&&a.Affection==b.Affection&&a.Reliability==b.Reliability,"C01c noticing changed the recipient's affect, memory or giant relationship");
            return "record "+Line(p)+"; event "+e+"; 20 ticks later still one outcome; world and Tern's mind equal the unpointed twin";
        }

        // Each supported factor, with a stationary recipient so the outcome is attributable: watchful range boundary,
        // obstruction (and notice once it clears, inside the hold window), engaged attention, sleep and absorption.
        public static string Constraints(Catalog c)
        {
            var notes=new List<string>();
            GiantPoint Case(string label,Func<Simulation,long> setup,long referent,PointPerception perception,PerceptionReason reason,int decidedOffset,Action<Simulation,long> during=null)
            {
                var s=Fresh(c);long seq=setup(s);long at=s.Tick+1;
                Require(s.Enqueue(C01bAcceptance.Point(s,++seq,Tern,referent)),"C01c "+label+" submission");
                during?.Invoke(s,seq);var p=Settle(s,seq);
                Require(p.Valid,"C01c "+label+" point invalid: "+p);
                Expect(p,perception,reason,at+decidedOffset,label);
                Require(PerceptionEvents(s,seq).Count()==1,"C01c "+label+" event count");
                notes.Add(label+" → "+p.Perception+"/"+p.PerceptionReason+" t+"+(p.PerceivedTick-at)+" d"+p.ViewerDistance);
                return p;
            }
            long Watch(Simulation s,int cell){Hold(s,Tern,"observe",-1,cell);return 0;}
            Case("watchful at 5 cells",s=>Watch(s,Watch5),Spool,PointPerception.Noticed,PerceptionReason.Watchful,0);
            Case("watchful at 6 cells",s=>Watch(s,Watch6),Spool,PointPerception.Unnoticed,PerceptionReason.TooFar,Simulation.PointHoldTicks-1);
            long Blocked(Simulation s){Watch(s,Watch5);s.Enqueue(Lab(s,1,LabCommandKind.BlockCell,LineCell));return 1;}
            Case("line blocked",Blocked,Spool,PointPerception.Unnoticed,PerceptionReason.Obstructed,Simulation.PointHoldTicks-1);
            Case("line clears at t+3",Blocked,Spool,PointPerception.Noticed,PerceptionReason.Watchful,3,(s,seq)=>s.Enqueue(Lab(s,seq+1,LabCommandKind.UnblockCell,LineCell,4)));
            // Clearing after the window closes does not reopen a decided record.
            var late=Fresh(c);Blocked(late);Require(late.Enqueue(C01bAcceptance.Point(late,2,Tern,Spool)),"C01c late submission");late.Enqueue(Lab(late,3,LabCommandKind.UnblockCell,LineCell,Simulation.PointHoldTicks+1));
            late.Step(Simulation.PointHoldTicks+6);var closed=Find(late,2);
            Require(closed.Perception==PointPerception.Unnoticed&&closed.PerceptionReason==PerceptionReason.Obstructed&&PerceptionEvents(late,2).Count()==1&&!late.Blocked[LineCell],"C01c decided record reopened: "+Line(closed));
            notes.Add("line clears after the window → still "+closed.Perception+"/"+closed.PerceptionReason);
            long Sit(Simulation s){Hold(s,Tern,"quiet-sit",Stool,StoolCell);return 0;}
            Case("engaged, 2 cells",Sit,Spool,PointPerception.Noticed,PerceptionReason.Glanced,0);
            Case("engaged, 4 cells",Sit,Store,PointPerception.Unnoticed,PerceptionReason.Occupied,Simulation.PointHoldTicks-1);
            Case("asleep, 1 cell",s=>{Hold(s,Tern,"nap",1001,HabitatLayout.Bed(1));return 0;},Refuge,PointPerception.Unnoticed,PerceptionReason.Asleep,Simulation.PointHoldTicks-1);
            Case("threat",s=>{Watch(s,Watch5);s.Enqueue(Lab(s,1,LabCommandKind.Threat,0));return 1;},Spool,PointPerception.Unnoticed,PerceptionReason.Absorbed,Simulation.PointHoldTicks-1);
            Case("food emergency",s=>{Watch(s,Watch5);s.Agent(Tern).Needs[0]=100;s.Step();Require(s.Agent(Tern).Emergency==0,"C01c emergency not entered");return 0;},Spool,PointPerception.Unnoticed,PerceptionReason.Absorbed,Simulation.PointHoldTicks-1);
            return string.Join("; ",notes);
        }

        // Invalid and Duplicate records are not gestures: they never enter perception and emit no perception event.
        // A valid point is perceived exactly once; refused resubmission adds nothing; a new point is a new record.
        public static string InvalidAndDuplicates(Catalog c)
        {
            var s=Fresh(c);Hold(s,Tern,"observe",-1,Watch5);
            var batch=new[]{C01bAcceptance.Point(s,1,Tern,Spool),C01bAcceptance.Point(s,2,Tern,Spool),C01bAcceptance.Point(s,3,99,Spool),C01bAcceptance.Point(s,4,Tern,999),C01bAcceptance.Point(s,5,Tern,Spool,7)};
            foreach(var cmd in batch)Require(s.Enqueue(cmd),"C01c batch submission");
            Require(!s.Enqueue(batch[0]),"C01c resubmission accepted");
            s.Step(20);
            var expect=new[]{PointOutcome.Valid,PointOutcome.Duplicate,PointOutcome.UnknownRecipient,PointOutcome.UnknownReferent,PointOutcome.StaleReferent};
            for(int i=0;i<batch.Length;i++)
            {
                var p=Find(s,batch[i].Sequence);Require(p.Outcome==expect[i],"C01c outcome "+p);
                if(i==0){Require(p.Perception==PointPerception.Noticed&&PerceptionEvents(s,1).Count()==1,"C01c valid point perceived once: "+Line(p));continue;}
                Require(p.Perception==PointPerception.NotApplicable&&p.PerceptionReason==PerceptionReason.None&&p.PerceivedTick==-1&&!PerceptionEvents(s,p.Sequence).Any(),"C01c "+p.Outcome+" entered perception: "+Line(p));
            }
            Require(s.PointsNoticed+s.PointsUnnoticed==s.ValidPointCount&&s.ValidPointCount==1,"C01c totals after batch");
            Require(s.Enqueue(C01bAcceptance.Point(s,6,Tern,Spool)),"C01c re-point");s.Step(2);
            Require(Find(s,6).Perception==PointPerception.Noticed&&s.PointsNoticed==2&&PerceptionEvents(s,1).Count()==1,"C01c a new point is a new perception record");
            return string.Join(" ; ",s.Points.Select(Line))+"; resubmission refused";
        }

        // Several gestures in one tick, submitted in two different orders, give identical records, events and hash.
        // Each is perceived independently; perception events follow sequence order within a tick.
        public static string Ordering(Catalog c)
        {
            Simulation Run(int[] order)
            {
                var s=new Simulation(c,42);s.Step(300);long t=s.Tick+1;
                var cmds=new[]{
                    new LabCommand{Sequence=1,Tick=t,Kind=LabCommandKind.Point,Target=1,Referent=Spool},
                    new LabCommand{Sequence=2,Tick=t,Kind=LabCommandKind.Point,Target=2,Referent=Spool},
                    new LabCommand{Sequence=3,Tick=t,Kind=LabCommandKind.Point,Target=3,Referent=101},
                    new LabCommand{Sequence=4,Tick=t,Kind=LabCommandKind.Point,Target=4,Referent=109},
                    new LabCommand{Sequence=5,Tick=t,Kind=LabCommandKind.Point,Target=2,Referent=109},
                    new LabCommand{Sequence=6,Tick=t+2,Kind=LabCommandKind.Point,Target=3,Referent=Bead}};
                foreach(int i in order)Require(s.Enqueue(cmds[i]),"C01c ordering enqueue");
                s.Step(12);return s;
            }
            var a=Run(new[]{0,1,2,3,4,5});var b=Run(new[]{5,3,0,4,2,1});
            Require(a.CanonicalHash()==b.CanonicalHash()&&a.EventDigest==b.EventDigest&&PerceptionDigest(a)==PerceptionDigest(b),"C01c submission order changed perception");
            var valid=a.Points.Where(p=>p.Valid).ToList();
            Require(valid.Count>=5&&valid.All(p=>p.Perception==PointPerception.Noticed||p.Perception==PointPerception.Unnoticed),"C01c ordering records unresolved");
            var events=a.Events.Where(e=>e.Kind=="PointNoticed"||e.Kind=="PointUnnoticed").ToList();
            foreach(var g in events.GroupBy(e=>e.Tick))Require(g.Select(e=>e.Cause).SequenceEqual(g.Select(e=>e.Cause).OrderBy(x=>x)),"C01c perception events out of sequence order at tick "+g.Key);
            Require(events.Count==valid.Count&&events.Select(e=>e.Cause).Distinct().Count()==events.Count,"C01c one perception event per valid point");
            return string.Join(" ; ",a.Points.Select(Line));
        }

        // Stale or unavailable participants and referents. At processing they are C01b invalid outcomes and never
        // perceived. During the hold window: a recipient who leaves on an expedition is Away; a referent removed
        // after the giant pointed does not cancel or duplicate perception of the gesture at its recorded cell.
        public static string Stale(Catalog c)
        {
            var notes=new List<string>();
            // Find the first natural departure, then point for that resident two ticks earlier at a far object.
            var probe=new Simulation(c,42);Agent leaver=null;long departs=0;
            for(int i=0;i<4*Units.CycleTicks&&leaver==null;i++){probe.Step();leaver=probe.Agents.Find(x=>x.Offstage);departs=probe.Tick;}
            Require(leaver!=null,"C01c no natural departure");
            var s=new Simulation(c,42);s.Step((int)departs-3);
            Require(s.Enqueue(C01bAcceptance.Point(s,1,leaver.Id,101)),"C01c departure point");
            s.Step(Simulation.PointHoldTicks+2);var p=Find(s,1);
            Require(p.Valid&&p.Tick==departs-2&&s.Agent(leaver.Id).Offstage,"C01c departure fixture: "+Line(p));
            Expect(p,PointPerception.Unnoticed,PerceptionReason.Away,p.Tick+Simulation.PointHoldTicks-1,"recipient departs mid-window");
            Require(p.ViewerCell==-1,"C01c away viewer cell");
            notes.Add($"{leaver.Name} departs at {departs}: "+Line(p));
            // Referent removed mid-window: the giant's gesture was at the recorded cell; it is noticed once when the line clears.
            var r=Fresh(c);Hold(r,Tern,"observe",-1,Watch5);r.Enqueue(Lab(r,1,LabCommandKind.BlockCell,LineCell));
            Require(r.Enqueue(C01bAcceptance.Point(r,2,Tern,Spool)),"C01c removal point");long at=r.Tick+1;
            r.Enqueue(Lab(r,3,LabCommandKind.RemoveLooseObject,Spool,2));r.Enqueue(Lab(r,4,LabCommandKind.UnblockCell,LineCell,4));
            var q=Settle(r,2);
            Require(r.Item(Spool).Ownership==Ownership.Retired,"C01c spool not removed");
            Expect(q,PointPerception.Noticed,PerceptionReason.Watchful,at+3,"referent removed mid-window");
            Require(q.ReferentCell==SpoolCell&&PerceptionEvents(r,2).Count()==1,"C01c removal record "+Line(q));
            notes.Add("spool removed at t+1, line clears t+3: "+Line(q));
            // Invalid at processing: never perceived.
            var o=new Simulation(c,42);o.Step((int)departs+1);
            o.Enqueue(C01bAcceptance.Point(o,1,leaver.Id,Spool));o.Enqueue(Lab(o,2,LabCommandKind.RemoveLooseObject,Bead));o.Enqueue(C01bAcceptance.Point(o,3,Tern==leaver.Id?1:Tern,Bead,0));
            o.Step(Simulation.PointHoldTicks);
            Require(Find(o,1).Outcome==PointOutcome.RecipientOffstage&&Find(o,3).Outcome==PointOutcome.ReferentUnavailable&&Find(o,1).Perception==PointPerception.NotApplicable&&Find(o,3).Perception==PointPerception.NotApplicable,"C01c unavailable participants perceived");
            notes.Add("offstage recipient and removed referent at processing → NotApplicable");
            return string.Join("; ",notes);
        }

        // Bounded records: more points than the ledger holds inside one tick. Pending records evicted before their
        // first check are recorded Unnoticed (LedgerOverflow), so every valid point is still counted exactly once.
        public static string Bounded(Catalog c)
        {
            // Two passes over every resident and object: the second pass is all Duplicate (or offstage) records, which
            // push the first pass's still-pending valid records out of the ledger before the tick's perception check.
            var s=new Simulation(c,42);s.Step(200);long seq=0;
            for(int pass=0;pass<2;pass++)foreach(var a in s.Agents)for(long o=100;o<=114;o++)Require(s.Enqueue(C01bAcceptance.Point(s,++seq,a.Id,o)),"C01c bounded submission");
            s.Step(Simulation.PointHoldTicks);
            int overflow=s.Events.Count(e=>e.Kind=="PointUnnoticed"&&e.Detail.StartsWith("LedgerOverflow",StringComparison.Ordinal));
            long evictedValid=s.ValidPointCount-s.Points.Count(p=>p.Valid);
            Require(s.Points.Count==Simulation.PointLedgerLimit&&overflow>0&&overflow==evictedValid,"C01c overflow count "+overflow+" vs evicted valid "+evictedValid);
            Require(s.PointsNoticed+s.PointsUnnoticed==s.ValidPointCount&&s.Points.All(p=>p.Perception!=PointPerception.Pending),"C01c bounded totals");
            return $"{seq} points in one tick, ledger {s.Points.Count}, {overflow} evicted before their check (LedgerOverflow), noticed {s.PointsNoticed}, unnoticed {s.PointsUnnoticed}, valid {s.ValidPointCount}";
        }

        // Exact replay of the shared C01b scenario with perception, pinned; both outcomes occur.
        public static string Replay(Catalog c)
        {
            var live=C01bAcceptance.RunScenario(c,42,6000);
            var replay=new Simulation(c,42);foreach(var cmd in live.AppliedCommands)Require(replay.Enqueue(cmd),"C01c replay enqueue");replay.Step((int)live.Tick);
            Require(replay.CanonicalHash()==live.CanonicalHash()&&replay.EventDigest==live.EventDigest&&PerceptionDigest(replay)==PerceptionDigest(live),"C01c replay mismatch");
            Require(C01bAcceptance.C01bHash(live)==C01bAcceptance.ScenarioHash,"C01c changed the C01b view of the scenario");
            var valid=live.Points.Where(p=>p.Valid).ToList();
            Require(valid.Any(p=>p.Perception==PointPerception.Noticed)&&valid.Any(p=>p.Perception==PointPerception.Unnoticed),"C01c scenario lacks one perception outcome");
            Require(live.PointsNoticed+live.PointsUnnoticed==live.ValidPointCount,"C01c scenario totals");
            string digest=PerceptionDigest(live);
            if(ScenarioPerception!="unpinned")Require(digest==ScenarioPerception&&C01cHash(live)==ScenarioHash,"C01c pinned scenario changed: "+digest+" "+C01cHash(live));
            var reasons=valid.GroupBy(p=>p.Perception+"/"+p.PerceptionReason).OrderBy(g=>g.Key,StringComparer.Ordinal).Select(g=>g.Key+"="+g.Count());
            return $"{live.ValidPointCount} valid points: noticed {live.PointsNoticed}, unnoticed {live.PointsUnnoticed} ({string.Join(", ",reasons)}); perception {digest}; C01c-view hash {C01cHash(live)}; full hash {live.CanonicalHash()}; C01b view {C01bAcceptance.C01bHash(live).Substring(0,16)} unchanged";
        }

        // No-player parity and no unintended effects: the C01b world-only comparison now runs with perception active,
        // and its scenario must actually exercise both perception outcomes.
        public static string NoSideEffects(Catalog c)
        {
            string detail=C01bAcceptance.NoSideEffects(c);
            foreach(ulong seed in new ulong[]{42,7})
            {
                var s=C01bAcceptance.RunScenario(c,seed,6000);
                Require(s.PointsNoticed>0&&s.PointsUnnoticed>0,"C01c parity scenario for seed "+seed+" lacks an outcome");
                detail+=$"; seed {seed} perceived {s.PointsNoticed}, unnoticed {s.PointsUnnoticed}";
            }
            var np=new Simulation(c,42);np.Step(600);Require(!np.CanonicalState().Contains("|perceive:")&&np.PointsNoticed+np.PointsUnnoticed==0,"C01c no-player perception section");
            return detail;
        }
    }
}
