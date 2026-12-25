using System;
using System.Collections.Generic;
using System.Linq;
using SmallWonders.Core;
namespace SmallWonders.Validation
{
    // SW-C01d fixtures for a resident's interpretation of a noticed giant point. Shared by .NET headless and Unity
    // EditMode. An interpretation is what the resident may take the gesture to mean, from their own circumstances. It is
    // never checked against a player intention, because Core holds none, and never treated as agreement or a response.
    public static class C01dAcceptance
    {
        static void Require(bool v,string message)=>Acceptance.Require(v,message);
        // Pinned C01b scenario outcome with interpretation (seed 42, 6000 ticks): interpretation digest and C01d-view hash.
        // Since SW-C01e canonical state also carries a willingness section; ScenarioHash is the hash without that section, which is
        // the value accepted at C01d, unchanged.
        public static readonly string ScenarioInterpretation="b8fa88405d87a48a",ScenarioHash="8c99f17a20028a17eee945f43f115bca1777e71a98019aa1ac104c70f6c057a7";
        public static string C01dHash(Simulation s)=>Units.Hash(string.Join("|",s.CanonicalState().Split('|').Where(p=>!C01bAcceptance.WillingnessPart(p))));
        const long Pip=1,Tern=2,Moss=3,Wren=4;
        const long Store=100,Source=101,Refuge=102,Bead=104,Spool=105,Clip=106,Cap=108,Exit=109,Matchbox=110,Stool=114;
        const int LineCell=122,Watch5=170,Neutral=700,Low=300;

        static GiantPoint Find(Simulation s,long sequence)=>s.Points.Find(p=>p.Sequence==sequence);
        static IEnumerable<EventRecord> Events(Simulation s,long sequence)=>s.Events.Where(e=>e.Kind=="PointInterpreted"&&e.Cause==sequence);
        public static string Line(GiantPoint p)=>p.Sequence+"|"+(p.Interpretation?.ToString()??"none");
        public static string Digest(Simulation s){ulong h=14695981039346656037UL;foreach(var p in s.Points)foreach(char ch in Line(p)+"\n"){h^=ch;h=unchecked(h*1099511628211UL);}return h.ToString("x16");}
        static string Short(PointInterpretation r)=>r.Outcome==InterpretationOutcome.Formed?Short(r.Reading):r.Outcome==InterpretationOutcome.Unclear?"Unclear/"+r.Unclear:"Ambiguous("+string.Join(" or ",Leading(r).Select(Short))+")";
        static string Short(CandidateMeaning c)=>c.Meaning+(c.Use==""?"":"/"+c.Use)+"@"+c.Object;
        static IEnumerable<CandidateMeaning> Leading(PointInterpretation r)=>r.Candidates.Any(c=>c.Meaning!=GestureMeaning.ShowingObject)?r.Candidates.Where(c=>c.Meaning!=GestureMeaning.ShowingObject):r.Candidates;

        // A resident watching from two cells right of the referent, every need level except the one named, no open intention.
        // Only what each case then changes can explain a difference. Fixture-only control, like the C01c fixtures.
        internal static Simulation Watching(Catalog c,long resident,long referent,int lowNeed=-1)
        {
            var s=C01cAcceptance.Fresh(c);var a=C01cAcceptance.Hold(s,resident,"observe",-1,s.Item(referent).Cell+2);
            Level(a,lowNeed);return s;
        }
        internal static void Level(Agent a,int lowNeed){for(int i=0;i<6;i++)a.Needs[i]=i==lowNeed?Low:i==1?Neutral-50:Neutral;a.Life.Intention="";} // rest least by default: no habitat object restores it
        internal static PointInterpretation PointAt(Simulation s,long resident,long referent)
        {
            long seq=s.LastCommand+1;Require(s.Enqueue(C01bAcceptance.Point(s,seq,resident,referent)),"C01d submission");s.Step();
            var p=Find(s,seq);Require(p.Perception==PointPerception.Noticed&&p.Interpretation!=null&&p.Interpretation.Tick==s.Tick,"C01d not noticed and interpreted in the processing tick: "+C01cAcceptance.Line(p));
            var e=Events(s,seq).Single();Require(e.Tick==s.Tick&&e.Actor==resident&&s.Events.IndexOf(e)>s.Events.FindIndex(x=>x.Kind=="PointNoticed"&&x.Cause==seq),"C01d event "+e);
            return p.Interpretation;
        }
        static void Expect(PointInterpretation r,string expected,string label)=>Require(Short(r)==expected,"C01d "+label+": expected "+expected+", got "+r);

        // One plausible contextual meaning each: current activity, own open plan, own motive for a known use, and an object
        // that means something to them without explaining the gesture. The evidence names what supported it.
        public static string Plausible(Catalog c)
        {
            var notes=new List<string>();
            void Case(string label,PointInterpretation r,string expected,MeaningEvidence evidence){Expect(r,expected,label);Require(r.Reading.Evidence==evidence,"C01d "+label+" evidence "+r);notes.Add(label+" → "+expected+" ["+evidence+"]");}
            var s=new Simulation(c,42);s.Step(169);var natural=PointAt(s,Tern,Spool);
            Case("unscripted: Tern at tick 170, spool",natural,"ShowingObject@105",MeaningEvidence.KnownUse|MeaningEvidence.Remembered);
            Require(s.Agent(Tern).Life.Memories.Exists(m=>m.Id==natural.Reading.Memory&&m.Target==Spool&&m.Actor==Tern&&m.Use=="inspect"),"C01d natural memory evidence is not Tern's own"); // inspected it earlier in the run
            var sit=C01cAcceptance.Fresh(c);Level(C01cAcceptance.Hold(sit,Tern,"quiet-sit",Stool,105),-1);
            Case("Tern sitting on the stool",PointAt(sit,Tern,Stool),"RelevantToActivity/quiet-sit@114",MeaningEvidence.KnownUse|MeaningEvidence.CurrentAction|MeaningEvidence.Drive);
            var plan=Watching(c,Pip,111);plan.Agent(Pip).Life.Intention="practice";plan.Agent(Pip).Life.IntentUntil=plan.Tick+720;
            Case("Pip, planning to practise, workbench",PointAt(plan,Pip,111),"RelevantToActivity/practice@111",MeaningEvidence.KnownUse|MeaningEvidence.OpenIntention);
            plan=Watching(c,Pip,111);plan.Agent(Pip).Life.Intention="practice";plan.Agent(Pip).Life.IntentUntil=plan.Tick+1;
            Case("the same plan, expired",PointAt(plan,Pip,111),"ShowingObject@111",MeaningEvidence.KnownUse);
            Case("hungry Pip, food store",PointAt(Watching(c,Pip,Store,0),Pip,Store),"SuggestingUse/eat@100",MeaningEvidence.KnownUse|MeaningEvidence.PressingNeed);
            Case("Pip not hungry, food store",PointAt(Watching(c,Pip,Store),Pip,Store),"ShowingObject@100",MeaningEvidence.KnownUse);
            Case("Wren, who collects, loose cap",PointAt(Watching(c,Wren,Cap),Wren,Cap),"SuggestingUse/admire@108",MeaningEvidence.KnownUse|MeaningEvidence.Drive);
            return string.Join("; ",notes);
        }

        // Identical gesture, cell, tick and need levels: only the resident differs. Then one resident, only one
        // circumstance differs at a time: need, activity, experience.
        public static string Circumstances(Catalog c)
        {
            var notes=new List<string>();
            string Read(long who,long referent,int low=-1,Action<Simulation> change=null){var s=Watching(c,who,referent,low);change?.Invoke(s);return Short(PointAt(s,who,referent));}
            void Same(string label,string got,string expected){Require(got==expected,"C01d "+label+": expected "+expected+", got "+got);notes.Add(label+" → "+got);}
            Same("stool: Tern (drives make, order)",Read(Tern,Stool),"SuggestingUse/quiet-sit@114");
            Same("stool: Moss (protect, socialize)",Read(Moss,Stool),"SuggestingUse/relax@114");
            Same("stool: Pip (explore, invent)",Read(Pip,Stool),"ShowingObject@114");
            Same("loose cap: Tern",Read(Tern,Cap),"SuggestingUse/deliver@108");
            Same("loose cap: Wren (collect, play)",Read(Wren,Cap),"SuggestingUse/admire@108");
            Same("stool: Pip, companionship least",Read(Pip,Stool,3),"SuggestingUse/relax@114");
            Same("spool: Tern watching",Read(Tern,Spool),"ShowingObject@105");
            var busy=C01cAcceptance.Fresh(c);Level(C01cAcceptance.Hold(busy,Tern,"inspect",Spool,107),-1);
            Same("spool: Tern inspecting it",Short(PointAt(busy,Tern,Spool)),"RelevantToActivity/inspect@105");
            // Experience: the clip has no use anyone knows at first. Whoever tried it, even without success, has a reason to
            // find it significant; so does whoever has discovered its use.
            Same("clip: Pip, never tried it",Read(Pip,Clip),"Unclear/NoKnownSignificance");
            var tried=C01cAcceptance.Fresh(c);var pip=C01cAcceptance.Hold(tried,Pip,"experiment",Clip,93);pip.Action.LockedOutcome=0;long action=pip.Action.Id;
            for(int i=0;i<200&&pip.Action?.Id==action;i++)tried.Step();
            var memory=pip.Life.Memories.FindLast(m=>m.Target==Clip);Require(memory!=null&&memory.Valence<0&&!pip.KnownUses.Contains("clip-hook"),"C01d failed experiment fixture");
            C01cAcceptance.Hold(tried,Pip,"observe",-1,93);Level(pip,-1);var after=PointAt(tried,Pip,Clip);
            Require(after.Reading?.Evidence==MeaningEvidence.Remembered&&after.Reading.Memory==memory.Id,"C01d remembered evidence "+after);
            Same("clip: Pip, remembers a failed attempt",Short(after),"ShowingObject@106");
            Same("clip: Pip, has discovered its use",Read(Pip,Clip,-1,s=>s.Agent(Pip).KnownUses.Add("clip-hook")),"ShowingObject@106");
            return string.Join("; ",notes);
        }

        // Two well-supported meanings are left unresolved: every one is recorded and none is selected.
        public static string Ambiguous(Catalog c)
        {
            var notes=new List<string>();
            void Case(string label,PointInterpretation r,string expected)
            {
                Expect(r,expected,label);Require(r.Outcome==InterpretationOutcome.Ambiguous&&r.Selected==-1&&r.Reading==null&&Leading(r).Count()>1,"C01d "+label+" resolved an ambiguity "+r);
                notes.Add(label+" → "+expected);
            }
            Case("orderly Tern, lonely, stool",PointAt(Watching(c,Tern,Stool,3),Tern,Stool),"Ambiguous(SuggestingUse/quiet-sit@114 or SuggestingUse/relax@114)");
            Case("protective Moss, hungry, food source",PointAt(Watching(c,Moss,Source,0),Moss,Source),"Ambiguous(SuggestingUse/eat@101 or SuggestingUse/gather@101)");
            var sit=C01cAcceptance.Fresh(c);Level(C01cAcceptance.Hold(sit,Moss,"quiet-sit",Stool,105),-1);
            Case("sociable Moss sitting alone on the stool",PointAt(sit,Moss,Stool),"Ambiguous(RelevantToActivity/quiet-sit@114 or SuggestingUse/relax@114)");
            // The same circumstances always give the same answer: there is no draw.
            var again=PointAt(Watching(c,Tern,Stool,3),Tern,Stool);Require(again.ToString()==PointAt(Watching(c,Tern,Stool,3),Tern,Stool).ToString(),"C01d ambiguity not deterministic");
            return string.Join("; ",notes);
        }

        // Not understanding is a normal outcome, with its reason: a known object without significance, an object this
        // resident does not know (but the one who found it does), and nothing at the indicated place any more.
        public static string Unclear(Catalog c)
        {
            var notes=new List<string>();
            void Case(string label,PointInterpretation r,UnclearReason reason){Expect(r,"Unclear/"+reason,label);Require(r.Candidates.Count==0&&r.Selected==-1,"C01d "+label+" has candidates "+r);notes.Add(label+" → Unclear/"+reason);}
            Case("Tern, matchbox",PointAt(Watching(c,Tern,Matchbox),Tern,Matchbox),UnclearReason.NoKnownSignificance);
            var s=Found(c,out var finder,out var found);long other=finder.Id==Tern?Moss:Tern;
            found.Cell=100; // moved off the exit, where found objects land, so it is indicated on its own
            var a=C01cAcceptance.Hold(s,other,"observe",-1,98);Level(a,-1);
            Case($"{a.Name}, {found.Kind} #{found.Id} that {finder.Name} brought back",PointAt(s,other,found.Id),UnclearReason.UnfamiliarObject);
            var twin=Found(c,out finder,out found);found.Cell=100;Level(C01cAcceptance.Hold(twin,finder.Id,"observe",-1,98),-1);
            var own=PointAt(twin,finder.Id,found.Id);Require(own.ObjectsKnown==1&&own.Unclear!=UnclearReason.UnfamiliarObject,"C01d finder does not know their own find "+own);notes.Add($"{finder.Name}, who found it → {Short(own)}");
            var gone=C01cAcceptance.Fresh(c);C01cAcceptance.Hold(gone,Tern,"observe",-1,Watch5);gone.Enqueue(C01cAcceptance.Lab(gone,1,LabCommandKind.BlockCell,LineCell));
            gone.Enqueue(C01bAcceptance.Point(gone,2,Tern,Spool));gone.Enqueue(C01cAcceptance.Lab(gone,3,LabCommandKind.RemoveLooseObject,Spool,2));gone.Enqueue(C01cAcceptance.Lab(gone,4,LabCommandKind.UnblockCell,LineCell,4));
            Case("spool taken away before Tern looked",C01cAcceptance.Settle(gone,2).Interpretation,UnclearReason.NothingThere);
            return string.Join("; ",notes);
        }
        // First natural expedition that brings something back, seed 42.
        internal static Simulation Found(Catalog c,out Agent finder,out Item found)
        {
            var s=new Simulation(c,42);for(int i=0;i<6*Units.CycleTicks&&s.Items.Count==15;i++)s.Step();
            var item=found=s.Items[s.Items.Count-1];Require(item.Id>114,"C01d no natural find");finder=s.Agents.Find(a=>a.Perceived.Contains(item.Id));
            Require(finder!=null&&s.Agents.Count(a=>a.Perceived.Contains(item.Id))==1,"C01d a find must start known to its finder only");return s;
        }

        // The interpreter sees the place, not the player's choice. Two objects share the exit cell; pointing at either one
        // gives the same interpretation, even though the ledger knows which was meant.
        public static string NoPlayerIntention(Catalog c)
        {
            string[] read=new string[2];string note="";
            for(int i=0;i<2;i++)
            {
                var s=Found(c,out var finder,out var found);long who=finder.Id==Tern?Moss:Tern;
                Require(found.Cell==s.Item(Exit).Cell,"C01d shared cell fixture");Level(C01cAcceptance.Hold(s,who,"observe",-1,HabitatLayout.Exit-3),-1);
                long referent=i==0?Exit:found.Id;var r=PointAt(s,who,referent);Require(s.LastPoint.Referent==referent&&r.ObjectsThere==2&&r.ObjectsKnown==1,"C01d shared cell "+r);
                read[i]=r.ToString();note=$"{s.Agent(who).Name}: exit #{Exit} or unfamiliar {found.Kind} #{found.Id} in the same cell → {Short(r)} either way";
            }
            Require(read[0]==read[1],"C01d interpretation depends on the player's chosen referent: "+read[0]+" vs "+read[1]);
            // Sequence and seen version are the player's side of the record too, and change nothing.
            var x=Watching(c,Moss,Stool);var y=Watching(c,Moss,Stool);x.Enqueue(C01bAcceptance.Point(x,1,Moss,Stool));y.Enqueue(C01bAcceptance.Point(y,77,Moss,Stool));x.Step();y.Step();
            Require(x.LastPoint.Interpretation.ToString()==y.LastPoint.Interpretation.ToString(),"C01d interpretation depends on command sequence");
            return note+"; command sequence has no influence";
        }

        // Context is read once, at the tick of noticing: not when the point was processed, and never again afterwards.
        public static string Timing(Catalog c)
        {
            var s=C01cAcceptance.Fresh(c);var a=C01cAcceptance.Hold(s,Moss,"observe",-1,Watch5);Level(a,-1);
            s.Enqueue(C01cAcceptance.Lab(s,1,LabCommandKind.BlockCell,LineCell));Require(s.Enqueue(C01bAcceptance.Point(s,2,Moss,Spool)),"C01d timing point");long at=s.Tick+1;
            s.Enqueue(C01cAcceptance.Lab(s,3,LabCommandKind.UnblockCell,LineCell,4));
            s.Step();var p=Find(s,2);Require(p.Perception==PointPerception.Pending&&p.Interpretation==null&&s.PointsFormed==0,"C01d interpreted before it was noticed");
            string whenProcessed=Short(s.Interpret(a,p.ReferentCell));s.Step();Level(a,5);s.Step(); // stimulation becomes the least satisfied need while the view is still blocked
            Require(p.Interpretation==null,"C01d interpreted while pending");s.Step();
            var r=p.Interpretation;Require(p.PerceivedTick==at+3&&r?.Tick==at+3,"C01d interpretation tick "+Line(p));
            Require(whenProcessed=="ShowingObject@105","C01d context at processing "+whenProcessed);Expect(r,"SuggestingUse/inspect@105","context at noticing");
            string decided=r.ToString();Level(a,-1);Require(Short(s.Interpret(a,p.ReferentCell))!=Short(r),"C01d later context fixture did not change");
            s.Step(20);Require(ReferenceEquals(r,p.Interpretation)&&r.ToString()==decided&&Events(s,2).Count()==1&&s.PointsFormed==1,"C01d a decided interpretation was revised");
            return $"processed at t (would read {whenProcessed}), noticed at t+3 after a need changed → {Short(r)}; context changed back, 20 ticks later still {Short(r)}, one event";
        }

        // Invalid, Duplicate, pending and unnoticed points have no interpretation, no event and no total.
        public static string OnlyNoticed(Catalog c)
        {
            var s=C01cAcceptance.Fresh(c);C01cAcceptance.Hold(s,Tern,"observe",-1,Watch5);
            foreach(var cmd in new[]{C01bAcceptance.Point(s,1,Tern,Spool),C01bAcceptance.Point(s,2,Tern,Spool),C01bAcceptance.Point(s,3,99,Spool),C01bAcceptance.Point(s,4,Tern,999),C01bAcceptance.Point(s,5,Tern,Spool,7),C01bAcceptance.Point(s,6,Tern,Source)})Require(s.Enqueue(cmd),"C01d batch submission");
            Require(!s.Enqueue(C01bAcceptance.Point(s,1,Tern,Spool)),"C01d resubmission accepted");s.Step(Simulation.PointHoldTicks+4);
            Require(Find(s,1).Interpretation!=null&&Find(s,2).Outcome==PointOutcome.Duplicate&&Find(s,6).Perception==PointPerception.Unnoticed,"C01d batch fixture");
            foreach(var p in s.Points.Where(p=>p.Sequence!=1))Require(p.Interpretation==null&&!Events(s,p.Sequence).Any(),"C01d interpreted "+p.Outcome+"/"+p.Perception);
            Require(Events(s,1).Count()==1&&s.PointsFormed+s.PointsAmbiguous+s.PointsUnclear==1&&s.PointsNoticed==1,"C01d totals");
            return string.Join(" ; ",s.Points.Select(p=>p.Outcome+"/"+p.Perception+" → "+(p.Interpretation==null?"none":Short(p.Interpretation))));
        }

        // Several gestures in one tick, submitted in two orders: identical records, hash and events. Within a tick every
        // noticing precedes every interpretation, both in sequence order, and one gesture does not colour the next.
        public static string Ordering(Catalog c)
        {
            Simulation Run(int[] order)
            {
                var s=C01cAcceptance.Fresh(c);Level(C01cAcceptance.Hold(s,Tern,"observe",-1,107),-1);long t=s.Tick+1;long[] at={Stool,Spool,113,Cap,Spool};
                var cmds=at.Select((o,i)=>new LabCommand{Sequence=i+1,Tick=t+(i==4?2:0),Kind=LabCommandKind.Point,Target=Tern,Referent=o}).ToArray();
                foreach(int i in order)Require(s.Enqueue(cmds[i]),"C01d ordering enqueue");s.Step(12);return s;
            }
            var a=Run(new[]{0,1,2,3,4});var b=Run(new[]{4,2,0,3,1});
            Require(a.CanonicalHash()==b.CanonicalHash()&&a.EventDigest==b.EventDigest&&Digest(a)==Digest(b),"C01d submission order changed interpretation");
            var done=a.Events.Where(e=>e.Kind=="PointInterpreted").ToList();Require(done.Count==a.PointsNoticed&&done.Count>=4,"C01d ordering coverage "+done.Count);
            foreach(var g in done.GroupBy(e=>e.Tick))
            {
                Require(g.Select(e=>e.Cause).SequenceEqual(g.Select(e=>e.Cause).OrderBy(x=>x)),"C01d interpretation order at "+g.Key);
                Require(a.Events.Where(e=>e.Kind=="PointNoticed"&&e.Tick==g.Key).Max(e=>e.Sequence)<g.Min(e=>e.Sequence),"C01d stage order at "+g.Key);
            }
            var alone=C01cAcceptance.Fresh(c);Level(C01cAcceptance.Hold(alone,Tern,"observe",-1,107),-1);
            Require(PointAt(alone,Tern,Spool).ToString()==Find(a,2).Interpretation.ToString(),"C01d a neighbouring gesture changed the reading");
            return string.Join(" ; ",a.Points.Select(p=>p.Sequence+"@"+p.PerceivedTick+" "+(p.Interpretation==null?p.Perception.ToString():Short(p.Interpretation))));
        }

        // Records stay bounded: at most eight candidates each (the rest counted), and they leave with the 64-record ledger
        // while the totals keep counting every noticed point once.
        public static string Bounded(Catalog c)
        {
            var s=Watching(c,Pip,Stool);var a=s.Agent(Pip);for(int i=0;i<9;i++){s.Items.Add(new Item{Id=500+i,Kind="spool",Cell=s.Item(Stool).Cell});a.Perceived.Add(500+i);}
            var r=PointAt(s,Pip,Stool);Require(r.Outcome==InterpretationOutcome.Ambiguous&&r.Candidates.Count==Simulation.CandidateMeaningLimit&&r.Omitted>0,"C01d candidate bound "+r);
            var many=new Simulation(c,42);long seq=0;for(int i=0;i<200;i++){many.Enqueue(C01bAcceptance.Point(many,++seq,1+i%4,100+i%15));many.Step();}many.Step(Simulation.PointHoldTicks);
            long kept=many.Points.Count(p=>p.Interpretation!=null),total=many.PointsFormed+many.PointsAmbiguous+many.PointsUnclear;
            Require(many.Points.Count==Simulation.PointLedgerLimit&&total==many.PointsNoticed&&total>kept&&kept>0,"C01d ledger bound "+kept+"/"+total);
            return $"10 objects in one cell: {r.Candidates.Count} candidates kept, {r.Omitted} omitted, Ambiguous; 200 points: {total} interpreted, {kept} still in the 64-record ledger (formed {many.PointsFormed}, ambiguous {many.PointsAmbiguous}, unclear {many.PointsUnclear})";
        }

        // Unscripted lives, nothing arranged: every 20 ticks of one activity cycle, what each resident would make of each object
        // they could notice right then. Every meaning and outcome arises, and residents often read the same gesture differently.
        public static string Natural(Catalog c)
        {
            var counts=new SortedDictionary<string,int>(StringComparer.Ordinal);int shared=0,differ=0;string example="";
            foreach(ulong seed in new ulong[]{42,7})
            {
                var s=new Simulation(c,seed);
                while(s.Tick<Units.CycleTicks)
                {
                    s.Step(20);
                    foreach(var o in s.Items)
                    {
                        if(o.Ownership==Ownership.Retired)continue;
                        var reads=s.Agents.Where(a=>Simulation.Noticed(s.Attend(a,o.Cell,out _))).Select(a=>(a.Name,Read:s.Interpret(a,o.Cell))).ToList();
                        foreach(var (_,r) in reads){string key=r.Outcome==InterpretationOutcome.Formed?"Formed/"+r.Reading.Meaning:r.Outcome==InterpretationOutcome.Unclear?"Unclear/"+r.Unclear:"Ambiguous";counts[key]=counts.TryGetValue(key,out int n)?n+1:1;}
                        if(reads.Count<2)continue;shared++;if(reads.Select(x=>Short(x.Read)).Distinct().Count()==1)continue;
                        differ++;if(example==""&&reads.All(x=>x.Read.Outcome==InterpretationOutcome.Formed))example=$"seed {seed} tick {s.Tick}, {o.Kind} #{o.Id}: "+string.Join(", ",reads.Select(x=>x.Name+" "+Short(x.Read)));
                    }
                }
            }
            foreach(string key in new[]{"Ambiguous","Formed/RelevantToActivity","Formed/ShowingObject","Formed/SuggestingUse","Unclear/NoKnownSignificance"})Require(counts.ContainsKey(key),"C01d never arises unscripted: "+key);
            Require(differ>0,"C01d residents never differ unscripted");
            return string.Join(", ",counts.Select(k=>k.Key+"="+k.Value))+$"; {differ} of {shared} gestures visible to several residents read differently, e.g. {example}";
        }

        // Exact replay of the shared C01b scenario, pinned. Nothing in it is arranged for interpretation.
        public static string Replay(Catalog c)
        {
            var live=C01bAcceptance.RunScenario(c,42,6000);
            var replay=new Simulation(c,42);foreach(var cmd in live.AppliedCommands)Require(replay.Enqueue(cmd),"C01d replay enqueue");replay.Step((int)live.Tick);
            Require(replay.CanonicalHash()==live.CanonicalHash()&&replay.EventDigest==live.EventDigest&&Digest(replay)==Digest(live),"C01d replay mismatch");
            Require(C01cAcceptance.C01cHash(live)==C01cAcceptance.ScenarioHash&&C01bAcceptance.C01bHash(live)==C01bAcceptance.ScenarioHash,"C01d changed the C01b or C01c view of the scenario");
            string digest=Digest(live);
            Require(digest==ScenarioInterpretation&&C01dHash(live)==ScenarioHash,"C01d pinned scenario changed: "+digest+" "+C01dHash(live));
            return $"noticed {live.PointsNoticed}: formed {live.PointsFormed}, ambiguous {live.PointsAmbiguous}, unclear {live.PointsUnclear}; "+string.Join(" ; ",live.Points.Where(p=>p.Interpretation!=null).Select(p=>$"t{p.PerceivedTick} {live.Agent(p.Recipient).Name} {Short(p.Interpretation)}"))+$"; digest {digest}; C01d-view hash {C01dHash(live)}; C01b and C01c views unchanged";
        }

        // No-player parity and no unintended effects: the C01b comparison of world state, world events and RNG streams
        // against an unpointed run, with interpretation active; and Interpret itself writes nothing.
        public static string NoSideEffects(Catalog c)
        {
            string detail=C01bAcceptance.NoSideEffects(c);
            foreach(ulong seed in new ulong[]{42,7}){var s=C01bAcceptance.RunScenario(c,seed,6000);Require(s.PointsFormed>0&&s.PointsNoticed==s.PointsFormed+s.PointsAmbiguous+s.PointsUnclear,"C01d parity scenario "+seed);detail+=$"; seed {seed}: formed {s.PointsFormed}, ambiguous {s.PointsAmbiguous}, unclear {s.PointsUnclear}";}
            var np=new Simulation(c,42);np.Step(600);string before=np.CanonicalState();
            foreach(var a in np.Agents)for(int cell=0;cell<Grid.Count;cell++)np.Interpret(a,cell);
            Require(np.CanonicalState()==before&&!before.Contains("|interpret:"),"C01d Interpret wrote state, or a no-player section exists");
            return detail+"; Interpret for every resident and cell writes nothing";
        }
    }
}
