using System;
using System.Collections.Generic;
using System.Linq;
using SmallWonders.Core;
namespace SmallWonders.Validation
{
    // SW-C01e fixtures for a resident's own willingness toward what they take a giant point to suggest. Shared by .NET
    // headless and Unity EditMode. Willingness is a private disposition: never obedience, an answer, a promise or an act, so
    // the fixtures also check that nobody does anything differently because of it.
    public static class C01eAcceptance
    {
        static void Require(bool v,string message)=>Acceptance.Require(v,message);
        // SW-C01f changed one thing in willingness: which activities claim a resident (contract c01f-willing-2). The values below
        // are still the ones accepted at C01e. They are now checked against the C01e view: every record with the old claim put
        // back (any activity but Idle or Observe) and settled by the same table, and no response section. So they show that
        // nothing else about willingness moved. The outcomes under the new contract are pinned in C01fAcceptance.
        // Pinned C01b scenario outcome with willingness (seed 42, 6000 ticks): willingness digest and C01e-view hash.
        public static readonly string ScenarioWillingness="7fae100c9a1b4fed",ScenarioHash="3ffbc1cda0ec5ccff35ef2bb27295b993fafbad4bd8c7c8871103377c4f57200";
        // The C01b scenario happens to suggest nothing to anyone, so a second one pins actual dispositions: seed 42, 6000 ticks, a
        // point every 16 ticks at things residents may have a use for. C01e-view hash. (C01e also pinned the event digest; events name
        // dispositions and now include responses, so that pin moved to C01fAcceptance with its new value.)
        public static readonly string SuggestionHash="5a5676a152517c133826b9f4d1e7aa302e5c4f7cbc85890f50b9183077763b47";
        static readonly long[] Suggestive={Cap,Spool,Stool,Source,Bead,Exit,Bench};
        public static void SubmitSuggestions(Simulation s,ref long sequence)
        {
            if(s.Tick%16!=0)return;long n=s.Tick/16;Require(s.Enqueue(C01bAcceptance.Point(s,++sequence,1+n%4,Suggestive[n/4%Suggestive.Length])),"C01e suggestion submission");
        }
        const long Pip=1,Tern=2,Moss=3,Wren=4;
        const long Store=100,Source=101,Bead=104,Spool=105,Cap=108,Exit=109,Matchbox=110,Bench=111,Stool=114;
        const int Nourishment=0,Rest=1,Companionship=3,Stimulation=5;

        static GiantPoint Find(Simulation s,long sequence)=>s.Points.Find(p=>p.Sequence==sequence);
        static IEnumerable<EventRecord> Events(Simulation s,long sequence)=>s.Events.Where(e=>e.Kind=="PointWeighed"&&e.Cause==sequence);
        static long Total(Simulation s)=>s.PointsInclined+s.PointsDisinclined+s.PointsUndecided+s.PointsWithoutSuggestion;
        public static string Line(GiantPoint p)=>p.Sequence+"|"+(p.Willingness?.ToString()??"none");
        public static string Digest(Simulation s)=>Digest(s,Line);
        static string Digest(Simulation s,Func<GiantPoint,string> line){ulong h=14695981039346656037UL;foreach(var p in s.Points)foreach(char ch in line(p)+"\n"){h^=ch;h=unchecked(h*1099511628211UL);}return h.ToString("x16");}
        // What c01e-willing-1 made of the same motives: any activity but Idle or Observe was a claim, whatever its stakes.
        public static PointWillingness AsC01e(PointWillingness w)
        {
            if(!w.Applicable)return w;
            bool claimed=w.Activity!=""&&w.Activity!="idle"&&w.Activity!="observe";
            var old=new PointWillingness{Basis=w.Basis,Tick=w.Tick,Use=w.Use,Object=w.Object,Supporting=w.Supporting,Opposing=w.Opposing,Competing=claimed?w.Competing|Motive.CurrentActivity:w.Competing&~Motive.CurrentActivity,
                NeedServed=w.NeedServed,NeedServedValue=w.NeedServedValue,OtherNeed=w.OtherNeed,OtherNeedValue=w.OtherNeedValue,Activity=claimed?w.Activity:"",Intention=w.Intention,Memory=w.Memory};
            if(w.Intention!="")old.Competing|=Motive.OtherIntention;
            Simulation.Settle(old);return old;
        }
        static string AsC01eText(PointWillingness w){string text=AsC01e(w).ToString();return w.Applicable?text.Substring(0,text.LastIndexOf('|')):text;} // C01e records had no interruptibility field
        // Counts C01e dispositions while a run is live, because the ledger forgets old records and the totals do not. Call after each step.
        public sealed class C01eTally
        {
            readonly long[] n=new long[4]; // by Disposition
            public void Observe(Simulation s){for(int i=s.Points.Count-1;i>=0&&s.Points[i].Tick>s.Tick-Simulation.PointHoldTicks;i--){var w=s.Points[i].Willingness;if(w?.Tick==s.Tick)n[(int)AsC01e(w).Disposition]++;}}
            public string View(Simulation s)
            {
                var records=new Queue<GiantPoint>(s.Points.Where(p=>p.Willingness!=null));
                return string.Join("|",s.CanonicalState().Split('|').Where(p=>!C01bAcceptance.ResponsePart(p)).Select(p=>
                    p.StartsWith("willing:",StringComparison.Ordinal)?$"willing:c01e-willing-1:{n[1]}:{n[2]}:{n[3]}:{n[0]}":
                    p.StartsWith("pw:",StringComparison.Ordinal)?Record(records.Dequeue()):p));
            }
            static string Record(GiantPoint p)=>"pw:"+p.Sequence+":"+AsC01eText(p.Willingness).Replace('|',':');
            public string Hash(Simulation s)=>Units.Hash(View(s));
        }
        static string Short(PointWillingness w)=>w.Applicable?w.Disposition+"/"+w.Grounds+" "+w.Use:w.Disposition+"/"+w.Basis;
        static string Why(PointWillingness w)=>$"[for {w.Supporting}; against {w.Opposing}; claims {w.Competing}]";

        // Submits one point, and requires it to be noticed, read and weighed once, in that order, in the processing tick.
        static PointWillingness Ask(Simulation s,long resident,long referent)
        {
            C01dAcceptance.PointAt(s,resident,referent);var p=s.LastPoint;var w=p.Willingness;
            Require(w!=null&&w.Tick==s.Tick,"C01e not weighed in the tick it was interpreted: "+Line(p));
            var e=Events(s,p.Sequence).Single();
            Require(e.Tick==s.Tick&&e.Actor==resident&&s.Events.IndexOf(e)>s.Events.FindIndex(x=>x.Kind=="PointInterpreted"&&x.Cause==p.Sequence),"C01e event "+e);
            return w;
        }
        static void Expect(PointWillingness w,string expected,string label)=>Require(Short(w)==expected,"C01e "+label+": expected "+expected+", got "+Short(w)+" "+Why(w));
        // The resident watches from beside the referent, every need comfortable except those given. No open intention.
        static Simulation Scene(Catalog c,long who,long referent,params (int need,int value)[] needs)
        {
            var s=C01dAcceptance.Watching(c,who,referent);foreach(var (need,value) in needs)s.Agent(who).Needs[need]=value;return s;
        }

        // The same gesture at the spool, the same needs (slightly short of stimulation): four people, four answers of their own.
        public static string Contrast(Catalog c)
        {
            var notes=new List<string>();
            void Case(long who,string expected,Motive supporting,Motive opposing)
            {
                var s=Scene(c,who,Spool,(Stimulation,600));var w=Ask(s,who,Spool);string name=s.Agent(who).Name;Expect(w,expected,"spool for "+name);
                Require(w.Supporting==supporting&&w.Opposing==opposing&&w.Competing==Motive.None,"C01e spool motives for "+name+" "+Why(w));notes.Add(name+" → "+Short(w)+" "+Why(w));
            }
            Case(Pip,"Inclined/OwnReasons inspect",Motive.Drive|Motive.Temperament,Motive.None);
            Case(Tern,"Undecided/MixedFeelings inspect",Motive.Value|Motive.Preference|Motive.Temperament,Motive.Risk);
            Case(Moss,"Disinclined/Unappealing inspect",Motive.None,Motive.Risk);
            Case(Wren,"Undecided/Indifferent inspect",Motive.None,Motive.None);
            return "spool, same needs: "+string.Join("; ",notes);
        }

        // One resident, one gesture, one changed circumstance at a time: activity, plan, other needs, own need, experience.
        public static string Circumstances(Catalog c)
        {
            var notes=new List<string>();
            void Case(string label,PointWillingness w,string expected,Motive present){Expect(w,expected,label);Require(((w.Supporting|w.Opposing|w.Competing)&present)==present,"C01e "+label+" lacks "+present+": "+Why(w));notes.Add(label+" → "+Short(w)+" "+Why(w));}
            Case("Wren at leisure, cap",Ask(Scene(c,Wren,Cap),Wren,Cap),"Inclined/OwnReasons admire",Motive.Drive|Motive.Value|Motive.Temperament);
            var busy=C01cAcceptance.Fresh(c);C01dAcceptance.Level(C01cAcceptance.Hold(busy,Wren,"quiet-sit",Stool),-1);
            // Expected Undecided/Preoccupied until SW-C01f. The owner's correction is exactly this case: sitting around is not being busy.
            Case("Wren, sitting quietly",Ask(busy,Wren,Cap),"Inclined/OwnReasons admire",Motive.Drive);
            // The changed circumstance the old case was there to show, now with an activity that has something to lose.
            var craft=C01cAcceptance.Fresh(c);var maker=C01cAcceptance.Hold(craft,Wren,"practice",Bench);C01dAcceptance.Level(maker,-1);
            Case("Wren, practising",craft.Weigh(maker,craft.Interpret(maker,craft.Item(Cap).Cell)),"Undecided/Preoccupied admire",Motive.CurrentActivity);
            var plan=Scene(c,Wren,Cap);plan.Agent(Wren).Life.Intention="practice";plan.Agent(Wren).Life.IntentUntil=plan.Tick+720;
            Case("Wren, planning to practise without a need",Ask(plan,Wren,Cap),"Inclined/OwnReasons admire",Motive.Drive);
            Case("Wren, lonely",Ask(Scene(c,Wren,Cap,(Companionship,300)),Wren,Cap),"Undecided/Preoccupied admire",Motive.CompetingNeed);
            Case("Moss, a little bored, spool",Ask(Scene(c,Moss,Spool,(Stimulation,600)),Moss,Spool),"Disinclined/Unappealing inspect",Motive.Risk);
            Case("Moss, very bored, spool",Ask(Scene(c,Moss,Spool,(Stimulation,300)),Moss,Spool),"Undecided/MixedFeelings inspect",Motive.NeedServed|Motive.Risk);
            var torn=Scene(c,Moss,Spool,(Stimulation,300));torn.Agent(Moss).Life.Intention="practice";torn.Agent(Moss).Life.IntentUntil=torn.Tick+720;
            Case("Moss, very bored with ordinary plans, spool",Ask(torn,Moss,Spool),"Undecided/MixedFeelings inspect",Motive.NeedServed|Motive.Risk);
            // Lived experience: Pip returns empty-handed from an expedition, unscripted. The exit now speaks to that memory too.
            var before=Ask(AtExit(new Simulation(c,42),12),Pip,Exit);Case("Pip, exit, never been out",before,"Inclined/OwnReasons expedition",Motive.Drive|Motive.Value|Motive.Temperament);
            Simulation failed=null;Episode memory=null;
            foreach(ulong seed in new ulong[]{42,7,3,5})
            {
                var s=new Simulation(c,seed);
                for(int i=0;i<4*Units.CycleTicks&&memory==null;i++){s.Step();var latest=s.Agent(Pip).Life.Memories.FindLast(m=>m.Use=="expedition");if(latest!=null&&latest.Actor==Pip&&latest.Valence<0)memory=latest;}
                if(memory!=null){failed=s;break;}
            }
            Require(failed!=null,"C01e no natural failed expedition");var after=Ask(AtExit(failed,1),Pip,Exit);
            Require(after.Memory==memory.Id,"C01e remembered expedition "+after);Case($"Pip, exit, after coming home with nothing (seed {failed.Seed}, memory {memory.Id})",after,"Undecided/MixedFeelings expedition",Motive.BadExperience);
            return string.Join("; ",notes);
        }
        static Simulation AtExit(Simulation s,int settle)
        {
            s.Step(settle);var a=C01cAcceptance.Hold(s,Pip,"observe",-1,HabitatLayout.Exit-3);C01dAcceptance.Level(a,-1);return s;
        }

        // Hunger and tiredness are weighed as their own circumstance, with every other reason still on record.
        public static string Urgent(Catalog c)
        {
            var notes=new List<string>();
            PointWillingness Case(string label,PointWillingness w,string expected){Expect(w,expected,label);notes.Add(label+" → "+Short(w)+" "+Why(w));return w;}
            var hungry=Case("Wren, urgently hungry, cap",Ask(Scene(c,Wren,Cap,(Nourishment,200)),Wren,Cap),"Disinclined/MoreUrgentNeed admire");
            Require(hungry.Supporting==(Motive.Drive|Motive.Value|Motive.Temperament)&&hungry.OtherNeed==Nourishment&&hungry.OtherNeedValue==200,"C01e urgency erased what Wren likes "+hungry);
            Case("Pip, urgently hungry, food store",Ask(Scene(c,Pip,Store,(Nourishment,200)),Pip,Store),"Inclined/UrgentRelief eat");
            Case("Pip, urgently hungry and tired, food store",Ask(Scene(c,Pip,Store,(Nourishment,200),(Rest,210)),Pip,Store),"Undecided/TwoUrgentNeeds eat");
            Case("Pip, only peckish, food store",Ask(Scene(c,Pip,Store,(Nourishment,600)),Pip,Store),"Undecided/Indifferent eat");
            // Not a ranking of needs: with the same mildly low needs, what Wren and Moss are like decides.
            Case("Wren, hungry but not urgently, cap",Ask(Scene(c,Wren,Cap,(Nourishment,450)),Wren,Cap),"Undecided/Preoccupied admire");
            return string.Join("; ",notes);
        }

        // Willing is not able, and able is not willing. Core's own candidate check supplies feasibility; willingness never reads it.
        public static string Feasibility(Catalog c)
        {
            string Obstacle(Simulation s,long who,string action,long target){var a=s.Agent(who);s.Cancel(a,"C01e fixture");var found=s.Candidates(a).Find(x=>x.Def.Id==action&&x.Target==target);Require(found!=null,"C01e no candidate "+action);return found.Rejection;}
            var notes=new List<string>();
            var s=Scene(c,Pip,Store,(Nourishment,300));s.Enqueue(C01cAcceptance.Lab(s,1,LabCommandKind.Shortage,0));s.Step();var w=Ask(s,Pip,Store);
            Expect(w,"Inclined/OwnReasons eat","empty store");string why=Obstacle(s,Pip,"eat",Store);Require(s.Store==0&&why=="empty","C01e empty store feasible: "+why);notes.Add("hungry Pip, empty store → "+Short(w)+", but Core: "+why);
            s=C01cAcceptance.Fresh(c);C01cAcceptance.Hold(s,Wren,"admire",Cap);C01dAcceptance.Level(C01cAcceptance.Hold(s,Tern,"observe",-1,s.Item(Cap).Cell+2),-1);
            Require(s.Agent(Wren).Action?.Candidate.Def.Id=="admire","C01e cap not in use");w=Ask(s,Tern,Cap);
            Expect(w,"Inclined/OwnReasons deliver","cap in use");why=Obstacle(s,Tern,"deliver",200);Require(why=="claimed","C01e claimed cap feasible: "+why);notes.Add("Tern, cap Wren is admiring → "+Short(w)+", but Core: "+why);
            s=Scene(c,Moss,Spool,(Stimulation,600));foreach(var user in s.Agents.Where(x=>x.Id!=Moss&&x.Action!=null&&x.Action.Candidate.Resources.Contains(Spool)).ToList())s.Cancel(user,"C01e fixture");
            w=Ask(s,Moss,Spool);Expect(w,"Disinclined/Unappealing inspect","feasible spool");why=Obstacle(s,Moss,"inspect",Spool);Require(why==null,"C01e spool infeasible: "+why);notes.Add("Moss, free spool → "+Short(w)+", though Core finds it feasible");
            return string.Join("; ",notes);
        }

        // Nothing suggested, or nothing understood: recorded as not applicable, with its basis and no motives, never as unwillingness.
        // Each resident is also hungry or busy enough that a careless rule would have called it a refusal.
        public static string NotApplicable(Catalog c)
        {
            var notes=new List<string>();
            void Case(string label,PointWillingness w,WillingnessBasis basis)
            {
                Expect(w,"NotApplicable/"+basis,label);
                Require(!w.Applicable&&w.Grounds==WillingnessGrounds.None&&(w.Supporting|w.Opposing|w.Competing)==Motive.None&&w.Use==""&&w.OtherNeed==-1,"C01e "+label+" weighed anyway "+w);notes.Add(label+" → "+Short(w));
            }
            Case("hungry Pip shown the stool",Ask(Scene(c,Pip,Stool,(Nourishment,200)),Pip,Stool),WillingnessBasis.ShownSomething);
            var sit=C01cAcceptance.Fresh(c);C01dAcceptance.Level(C01cAcceptance.Hold(sit,Tern,"quiet-sit",Stool,105),-1);Case("Tern, already sitting there",Ask(sit,Tern,Stool),WillingnessBasis.OwnActivity);
            var plan=Scene(c,Pip,Bench);plan.Agent(Pip).Life.Intention="practice";plan.Agent(Pip).Life.IntentUntil=plan.Tick+720;Case("Pip, already planning to practise",Ask(plan,Pip,Bench),WillingnessBasis.OwnActivity);
            Case("lonely Tern, stool: sit or join in?",Ask(Scene(c,Tern,Stool,(Companionship,300)),Tern,Stool),WillingnessBasis.AmbiguousMeaning);
            Case("Tern, matchbox nobody has a use for",Ask(Scene(c,Tern,Matchbox),Tern,Matchbox),WillingnessBasis.UnclearMeaning);
            return string.Join("; ",notes);
        }

        // Only the resident and their own reading go in. Two referents in one cell, or another command sequence, change nothing.
        public static string NoPlayerIntention(Catalog c)
        {
            var read=new string[2];string note="";
            for(int i=0;i<2;i++)
            {
                var s=C01dAcceptance.Found(c,out var finder,out var found);C01dAcceptance.Level(C01cAcceptance.Hold(s,Pip,"observe",-1,HabitatLayout.Exit-3),-1);
                s.Agent(Pip).Perceived.Remove(found.Id);var w=Ask(s,Pip,i==0?Exit:found.Id);Require(w.Applicable&&s.LastPoint.Referent==(i==0?Exit:found.Id),"C01e shared cell fixture "+w);
                read[i]=w.ToString();note=$"exit or unfamiliar {found.Kind} #{found.Id} in the same cell → {Short(w)} either way";
            }
            Require(read[0]==read[1],"C01e willingness depends on the player's chosen referent: "+read[0]+" vs "+read[1]);
            var x=Scene(c,Moss,Spool,(Stimulation,600));var y=Scene(c,Moss,Spool,(Stimulation,600));x.Enqueue(C01bAcceptance.Point(x,1,Moss,Spool));y.Enqueue(C01bAcceptance.Point(y,77,Moss,Spool));x.Step();y.Step();
            Require(x.LastPoint.Willingness.ToString()==y.LastPoint.Willingness.ToString(),"C01e willingness depends on command sequence");
            return note+"; command sequence has no influence";
        }

        // Weighed once, from circumstances at the tick of noticing; a changed mind later never rewrites the record.
        public static string Timing(Catalog c)
        {
            var s=C01cAcceptance.Fresh(c);var a=C01cAcceptance.Hold(s,Moss,"observe",-1,170);C01dAcceptance.Level(a,-1);a.Needs[Stimulation]=600;
            s.Enqueue(C01cAcceptance.Lab(s,1,LabCommandKind.BlockCell,122));Require(s.Enqueue(C01bAcceptance.Point(s,2,Moss,Spool)),"C01e timing point");s.Enqueue(C01cAcceptance.Lab(s,3,LabCommandKind.UnblockCell,122,4));long at=s.Tick+1;
            s.Step(3);var p=Find(s,2);Require(p.Perception==PointPerception.Pending&&p.Willingness==null&&Total(s)==0,"C01e weighed before it was noticed");
            a.Needs[Stimulation]=300;s.Step();var w=p.Willingness;Require(w?.Tick==at+3&&p.PerceivedTick==at+3,"C01e tick "+Line(p));Expect(w,"Undecided/MixedFeelings inspect","circumstances at noticing");
            string decided=w.ToString();C01dAcceptance.Level(a,-1);a.Needs[Nourishment]=200;Require(Short(s.Weigh(a,p.Interpretation))=="Disinclined/MoreUrgentNeed inspect","C01e later circumstances fixture "+Short(s.Weigh(a,p.Interpretation)));
            s.Step(20);Require(ReferenceEquals(w,p.Willingness)&&w.ToString()==decided&&Events(s,2).Count()==1&&Total(s)==1,"C01e a decided willingness was revised");
            return $"processed at t, noticed at t+3 after a need changed → {Short(w)}; now urgently hungry, 20 ticks later still {Short(w)}, one event";
        }

        // Invalid, Duplicate and unnoticed points are never weighed.
        public static string OnlyNoticed(Catalog c)
        {
            var s=C01cAcceptance.Fresh(c);C01cAcceptance.Hold(s,Tern,"observe",-1,170);
            foreach(var cmd in new[]{C01bAcceptance.Point(s,1,Tern,Spool),C01bAcceptance.Point(s,2,Tern,Spool),C01bAcceptance.Point(s,3,99,Spool),C01bAcceptance.Point(s,4,Tern,999),C01bAcceptance.Point(s,5,Tern,Spool,7),C01bAcceptance.Point(s,6,Tern,Source)})Require(s.Enqueue(cmd),"C01e batch submission");
            s.Step(Simulation.PointHoldTicks+4);Require(Find(s,1).Willingness!=null&&Find(s,2).Outcome==PointOutcome.Duplicate&&Find(s,6).Perception==PointPerception.Unnoticed,"C01e batch fixture");
            foreach(var p in s.Points.Where(p=>p.Sequence!=1))Require(p.Willingness==null&&!Events(s,p.Sequence).Any(),"C01e weighed "+p.Outcome+"/"+p.Perception);
            Require(Events(s,1).Count()==1&&Total(s)==1,"C01e totals");
            return string.Join(" ; ",s.Points.Select(p=>p.Outcome+"/"+p.Perception+" → "+(p.Willingness==null?"none":Short(p.Willingness))));
        }

        // Several gestures in one tick, submitted in two orders: identical records, state and events. In a tick every reading
        // precedes every weighing, both in sequence order, and one gesture does not sway the next.
        public static string Ordering(Catalog c)
        {
            Simulation Watcher(){var s=C01cAcceptance.Fresh(c);var a=C01cAcceptance.Hold(s,Tern,"observe",-1,107);C01dAcceptance.Level(a,-1);a.Needs[Stimulation]=600;return s;}
            Simulation Run(int[] order)
            {
                var s=Watcher();long t=s.Tick+1;long[] at={Stool,Spool,113,Cap,Spool};
                var cmds=at.Select((o,i)=>new LabCommand{Sequence=i+1,Tick=t+(i==4?2:0),Kind=LabCommandKind.Point,Target=Tern,Referent=o}).ToArray();
                foreach(int i in order)Require(s.Enqueue(cmds[i]),"C01e ordering enqueue");s.Step(12);return s;
            }
            var a=Run(new[]{0,1,2,3,4});var b=Run(new[]{4,2,0,3,1});
            Require(a.CanonicalHash()==b.CanonicalHash()&&a.EventDigest==b.EventDigest&&Digest(a)==Digest(b),"C01e submission order changed willingness");
            var done=a.Events.Where(e=>e.Kind=="PointWeighed").ToList();Require(done.Count==a.PointsNoticed&&done.Count>=4,"C01e ordering coverage "+done.Count);
            foreach(var g in done.GroupBy(e=>e.Tick))
            {
                Require(g.Select(e=>e.Cause).SequenceEqual(g.Select(e=>e.Cause).OrderBy(x=>x)),"C01e order at "+g.Key);
                Require(a.Events.Where(e=>e.Kind=="PointInterpreted"&&e.Tick==g.Key).Max(e=>e.Sequence)<g.Min(e=>e.Sequence),"C01e stage order at "+g.Key);
            }
            Require(Ask(Watcher(),Tern,Spool).ToString()==Find(a,2).Willingness.ToString(),"C01e a neighbouring gesture swayed the resident");
            return string.Join(" ; ",a.Points.Select(p=>p.Sequence+"@"+p.PerceivedTick+" "+(p.Willingness==null?p.Perception.ToString():Short(p.Willingness))));
        }

        // Records leave with the 64-record ledger while totals keep counting every noticed point once.
        public static string Bounded(Catalog c)
        {
            var s=new Simulation(c,42);long seq=0;for(int i=0;i<200;i++){s.Enqueue(C01bAcceptance.Point(s,++seq,1+i%4,100+i%15));s.Step();}s.Step(Simulation.PointHoldTicks);
            long kept=s.Points.Count(p=>p.Willingness!=null);Require(s.Points.Count==Simulation.PointLedgerLimit&&Total(s)==s.PointsNoticed&&Total(s)>kept&&kept>0,"C01e ledger bound "+kept+"/"+Total(s));
            return $"200 points: {Total(s)} weighed or not applicable, {kept} still in the 64-record ledger ({Totals(s)})";
        }
        static string Totals(Simulation s)=>$"inclined {s.PointsInclined}, disinclined {s.PointsDisinclined}, undecided {s.PointsUndecided}, not applicable {s.PointsWithoutSuggestion}";

        // No outcome makes anyone do, plan or feel anything: each disposition is followed for 240 ticks beside an unpointed twin.
        public static string NoBehaviour(Catalog c)
        {
            var notes=new List<string>();
            foreach(var (who,referent,need,value,expected) in new[]{(Pip,Spool,Stimulation,600,Disposition.Inclined),(Moss,Spool,Stimulation,600,Disposition.Disinclined),(Tern,Spool,Stimulation,600,Disposition.Undecided),(Wren,Cap,Nourishment,200,Disposition.Disinclined),(Pip,Store,Nourishment,200,Disposition.Inclined)})
            {
                var s=Scene(c,who,referent,(need,value));var twin=Scene(c,who,referent,(need,value));var w=Ask(s,who,referent);twin.Step();Require(w.Disposition==expected,"C01e behaviour fixture "+Short(w));
                for(int i=0;i<240;i++)
                {
                    Require(C01bAcceptance.WorldOnly(s)==C01bAcceptance.WorldOnly(twin),"C01e "+expected+" changed the world at +"+i);
                    var a=s.Agent(who);var b=twin.Agent(who);Require(a.Action?.Candidate.Key==b.Action?.Candidate.Key&&a.Life.Intention==b.Life.Intention,"C01e "+expected+" changed what "+a.Name+" does at +"+i);
                    s.Step();twin.Step();
                }
                notes.Add($"{s.Agent(who).Name} {Short(w)}");
            }
            return string.Join("; ",notes)+": 240 ticks each identical to an unpointed twin (world, action, intention)";
        }

        // Unscripted lives: every 20 ticks of one activity cycle, how each resident would feel about each object they could notice.
        // Every disposition arises, and residents who read the same suggestion often feel differently about it.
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
                        var all=s.Agents.Where(a=>Simulation.Noticed(s.Attend(a,o.Cell,out _))).Select(a=>(a.Name,W:s.Weigh(a,s.Interpret(a,o.Cell)))).ToList();
                        foreach(var (_,w) in all){string key=w.Applicable?w.Disposition+"/"+w.Grounds:w.Disposition+"/"+w.Basis;counts[key]=counts.TryGetValue(key,out int n)?n+1:1;}
                        foreach(var same in all.Where(x=>x.W.Applicable).GroupBy(x=>x.W.Use+"@"+x.W.Object).Where(g=>g.Count()>1))
                        {
                            shared++;if(same.Select(x=>x.W.Disposition).Distinct().Count()==1)continue;differ++;
                            if(example=="")example=$"seed {seed} tick {s.Tick}, {same.Key}: "+string.Join(", ",same.Select(x=>x.Name+" "+x.W.Disposition+"/"+x.W.Grounds));
                        }
                    }
                }
            }
            foreach(string key in new[]{"Inclined/","Disinclined/","Undecided/","NotApplicable/"})Require(counts.Keys.Any(k=>k.StartsWith(key,StringComparison.Ordinal)),"C01e never arises unscripted: "+key);
            Require(differ>0,"C01e residents never differ unscripted");
            return string.Join(", ",counts.Select(k=>k.Key+"="+k.Value))+$"; {differ} of {shared} suggestions read alike by several residents were felt differently, e.g. {example}";
        }

        // Exact replay of the shared C01b scenario, pinned. Nothing in it is arranged for willingness.
        public static string Replay(Catalog c)
        {
            var tally=new C01eTally();var live=C01bAcceptance.RunScenario(c,42,6000,tally.Observe);
            var replay=new Simulation(c,42);foreach(var cmd in live.AppliedCommands)Require(replay.Enqueue(cmd),"C01e replay enqueue");replay.Step((int)live.Tick);
            Require(replay.CanonicalHash()==live.CanonicalHash()&&replay.EventDigest==live.EventDigest&&Digest(replay)==Digest(live),"C01e replay mismatch");
            Require(C01dAcceptance.C01dHash(live)==C01dAcceptance.ScenarioHash&&C01cAcceptance.C01cHash(live)==C01cAcceptance.ScenarioHash&&C01bAcceptance.C01bHash(live)==C01bAcceptance.ScenarioHash,"C01e changed an accepted view of the scenario");
            string digest=Digest(live,p=>p.Sequence+"|"+(p.Willingness==null?"none":AsC01eText(p.Willingness))),view=tally.Hash(live);
            Require(digest==ScenarioWillingness&&view==ScenarioHash,"C01e pinned scenario changed: "+digest+" "+view);
            return $"noticed {live.PointsNoticed}: {Totals(live)}; "+string.Join(" ; ",live.Points.Where(p=>p.Willingness!=null).Select(p=>$"t{p.PerceivedTick} {live.Agent(p.Recipient).Name} {Short(p.Willingness)}"))+$"; digest {digest}; C01e-view hash {view}; full hash {live.CanonicalHash()}; C01b, C01c and C01d views unchanged";
        }

        // Exact replay of the suggestion scenario, pinned, with every disposition in it, and the world beside a no-player run.
        public static string ReplaySuggestions(Catalog c)
        {
            var live=new Simulation(c,42);var alone=new Simulation(c,42);var all=new List<LabCommand>();long seq=0;var tally=new C01eTally();
            for(int i=0;i<6000;i++)
            {
                long before=seq;SubmitSuggestions(live,ref seq);if(seq>before)all.Add(C01bAcceptance.Point(live,seq,1+live.Tick/16%4,Suggestive[live.Tick/16/4%Suggestive.Length]));
                live.Step();alone.Step();tally.Observe(live);if(i%10==0||i==5999)Require(C01bAcceptance.WorldOnly(live)==C01bAcceptance.WorldOnly(alone),"C01e suggestions changed the world at tick "+live.Tick);
            }
            var replay=new Simulation(c,42);foreach(var cmd in all)Require(replay.Enqueue(cmd),"C01e suggestion replay enqueue");replay.Step(6000);
            Require(replay.CanonicalHash()==live.CanonicalHash()&&replay.EventDigest==live.EventDigest,"C01e suggestion replay mismatch");
            Require(live.PointsInclined>0&&live.PointsDisinclined>0&&live.PointsUndecided>0&&live.PointsWithoutSuggestion>0,"C01e suggestion coverage "+Totals(live));
            Require(tally.Hash(live)==SuggestionHash,"C01e pinned suggestions changed: "+tally.Hash(live)+" "+Totals(live));
            return $"{live.PointCount} points, noticed {live.PointsNoticed}: {Totals(live)}; world equal to a no-player run at 601 samples; C01e-view hash {tally.Hash(live)}; events {live.EventDigest}; full hash {live.CanonicalHash()}";
        }

        // No-player parity and no unintended effects, with willingness active; and Weigh itself writes nothing.
        public static string NoSideEffects(Catalog c)
        {
            string detail=C01bAcceptance.NoSideEffects(c);
            foreach(ulong seed in new ulong[]{42,7}){var s=C01bAcceptance.RunScenario(c,seed,6000);Require(Total(s)==s.PointsNoticed&&s.PointsNoticed>0,"C01e parity scenario "+seed);detail+=$"; seed {seed}: {Totals(s)}";}
            var np=new Simulation(c,42);np.Step(600);string before=np.CanonicalState();int weighed=0;
            foreach(var a in np.Agents)for(int cell=0;cell<Grid.Count;cell++)if(np.Weigh(a,np.Interpret(a,cell)).Applicable)weighed++;
            Require(weighed>0&&np.CanonicalState()==before&&!before.Contains("|willing:"),"C01e Weigh wrote state, or a no-player section exists");
            return detail+$"; Weigh for every resident and cell ({weighed} suggestions) writes nothing";
        }
    }
}
