using System;
using System.Collections.Generic;
using System.Linq;
using SmallWonders.Core;
namespace SmallWonders.Validation
{
    // SW-C01f fixtures: what an activity's interruption would cost a resident, and what they let the giant see in return for a
    // point they noticed. Shared by .NET headless and Unity EditMode. Being free is never willingness, a private disposition is
    // never an answer, and an answer is never an act, so the fixtures also check that nobody does anything differently.
    public static class C01fAcceptance
    {
        static void Require(bool v,string message)=>Acceptance.Require(v,message);
        // Pinned outcomes under c01g-willing-3 and c01f-respond-1, seed 42, 6000 ticks: the shared C01b scenario (response digest and
        // full canonical hash) and the C01e suggestion scenario (event digest and full canonical hash).
        public static readonly string ScenarioResponses="75dc6319a829b37e",ScenarioHash="2552e7c5d2e06dfb84f4232ea5c3736529a315163aaf9a72d548329ba77994bb",SuggestionEvents="548be4488035578c",SuggestionHash="2803f3594d176878537715074f70795e602a49b56201b68545568c6bd639804b";
        const long Pip=1,Tern=2,Moss=3,Wren=4;
        const long Store=100,Source=101,Spool=105,Cap=108,Exit=109,Matchbox=110,Bench=111,Stool=114;
        const int Nourishment=0,Rest=1,Companionship=3,Purpose=4,Stimulation=5;

        static GiantPoint Find(Simulation s,long sequence)=>s.Points.Find(p=>p.Sequence==sequence);
        static IEnumerable<EventRecord> Events(Simulation s,long sequence)=>s.Events.Where(e=>e.Kind=="PointAnswered"&&e.Cause==sequence);
        static long Total(Simulation s)=>s.PointResponses.Sum();
        public static string Line(GiantPoint p)=>p.Sequence+"|"+(p.Response?.ToString()??"none");
        public static string Digest(Simulation s){ulong h=14695981039346656037UL;foreach(var p in s.Points)foreach(char ch in Line(p)+"\n"){h^=ch;h=unchecked(h*1099511628211UL);}return h.ToString("x16");}
        static string Short(PointResponse r)=>r.Intent+"/"+r.Reason;
        static string Felt(PointWillingness w)=>w.Applicable?w.Disposition+" to "+w.Use:w.Basis.ToString();
        static string Totals(Simulation s)=>string.Join(", ",s.PointResponses.Select((n,i)=>(CommunicativeIntent)i+" "+n));

        // The resident watches from beside the referent, every need comfortable except those given. No open intention.
        static Simulation Scene(Catalog c,long who,long referent,params (int need,int value)[] needs)
        {
            var s=C01dAcceptance.Watching(c,who,referent);foreach(var (need,value) in needs)s.Agent(who).Needs[need]=value;return s;
        }
        // The resident is in the middle of an activity, with every need comfortable except those given.
        static Simulation During(Catalog c,long who,string action,long target,int cell=-1,params (int need,int value)[] needs)
        {
            var s=C01cAcceptance.Fresh(c);C01dAcceptance.Level(C01cAcceptance.Hold(s,who,action,target,cell),-1);foreach(var (need,value) in needs)s.Agent(who).Needs[need]=value;return s;
        }
        // The household's store is short, so Core itself asks for food to be gathered, and this resident is on it.
        internal static Simulation Hauling(Catalog c,long who,out ActionState action)
        {
            var s=C01cAcceptance.Fresh(c);int moved=s.Store-1;s.Store-=moved;s.Source+=moved;while(s.Tick%4!=0||!s.Tasks.Exists(t=>t.Kind=="Gather"&&t.Valid))s.Step();
            foreach(var other in s.Agents.Where(x=>x.Id!=who&&x.Action?.Candidate.Def.Family=="Gather").ToList())s.Cancel(other,"C01f fixture");
            var a=C01cAcceptance.Hold(s,who,"gather",Source);C01dAcceptance.Level(a,-1);action=a.Action;return s;
        }
        // Submits one point and requires it to be noticed, read, weighed and answered once, in that order, in the processing tick.
        static PointResponse Ask(Simulation s,long resident,long referent)
        {
            C01dAcceptance.PointAt(s,resident,referent);var p=s.LastPoint;var r=p.Response;
            Require(r!=null&&r.Tick==s.Tick&&r.Cell==p.ReferentCell,"C01f not answered in the tick it was weighed: "+Line(p));
            var e=Events(s,p.Sequence).Single();
            Require(e.Tick==s.Tick&&e.Actor==resident&&s.Events.IndexOf(e)>s.Events.FindIndex(x=>x.Kind=="PointWeighed"&&x.Cause==p.Sequence),"C01f event "+e);
            return r;
        }
        // The same stages without a command, for residents an engaged glance would not reach. All three are pure.
        static (PointWillingness felt,PointResponse shown) Consider(Simulation s,long who,long referent)
        {
            var a=s.Agent(who);int cell=s.Item(referent).Cell;var reading=s.Interpret(a,cell);var felt=s.Weigh(a,reading);return (felt,s.Respond(a,reading,felt,cell));
        }

        // The same activity can be casual, costly or critical: what is at stake decides, not its name.
        public static string Grades(Catalog c)
        {
            var notes=new List<string>();
            void Case(string label,Simulation s,long who,Interruptibility grade,HoldReason why)
            {
                var got=s.Hold(s.Agent(who),out var reason);Require(got==grade&&reason==why,$"C01f {label}: expected {grade}/{why}, got {got}/{reason}");notes.Add($"{label} → {got}/{reason}");
            }
            Case("watching",Scene(c,Moss,Spool),Moss,Interruptibility.Free,HoldReason.None);
            Case("sitting quietly",During(c,Wren,"quiet-sit",Stool),Wren,Interruptibility.Free,HoldReason.Leisure);
            Case("sitting quietly, starved of stimulation",During(c,Wren,"quiet-sit",Stool,-1,(Stimulation,300)),Wren,Interruptibility.Costly,HoldReason.OwnNeed);
            Case("exploring",During(c,Pip,"explore",-1),Pip,Interruptibility.Free,HoldReason.Leisure);
            foreach(var (rest,grade,why) in new[]{(600,Interruptibility.Free,HoldReason.Leisure),(400,Interruptibility.Costly,HoldReason.OwnNeed),(200,Interruptibility.Critical,HoldReason.UrgentNeed)})
                Case("napping at rest "+rest/10+"%",During(c,Tern,"nap",-1,-1,(Rest,rest)),Tern,grade,why);
            foreach(var (food,grade,why) in new[]{(600,Interruptibility.Free,HoldReason.Leisure),(400,Interruptibility.Costly,HoldReason.OwnNeed),(200,Interruptibility.Critical,HoldReason.UrgentNeed)})
                Case("eating at nourishment "+food/10+"%",During(c,Pip,"eat",Store,-1,(Nourishment,food)),Pip,grade,why);
            Case("practising a craft",During(c,Wren,"practice",Bench),Wren,Interruptibility.Costly,HoldReason.Work);
            var bed=During(c,Moss,"tend",1002);Require(bed.Tasks.Exists(t=>t.Id==bed.Agent(Moss).Action.Candidate.Task&&t.Valid&&t.Urgency<Simulation.HouseholdUrgency),"C01f tending fixture");
            Case("tidying a bed (household task, low urgency)",bed,Moss,Interruptibility.Costly,HoldReason.Work);
            var haul=Hauling(c,Moss,out var gather);Case("restocking food the household is short of",haul,Moss,Interruptibility.Important,HoldReason.HouseholdNeed);
            foreach(var t in haul.Tasks)if(t.Id==gather.Candidate.Task)t.Valid=false;
            Case("the same restocking once nobody needs it",haul,Moss,Interruptibility.Costly,HoldReason.Work);
            var carry=Hauling(c,Moss,out var carrying);for(int i=0;i<200&&carrying.CarriedFood==0;i++)carry.Step();Require(carrying.CarriedFood>0,"C01f carrying fixture");C01dAcceptance.Level(carry.Agent(Moss),-1);
            foreach(var t in carry.Tasks)t.Valid=false;Case("carrying that food",carry,Moss,Interruptibility.Important,HoldReason.CarryingGoods);
            var talk=C01cAcceptance.Fresh(c);foreach(long id in new[]{Moss,Wren})talk.Cancel(talk.Agent(id),"C01f fixture");talk.Agent(Wren).Cell=talk.Agent(Moss).Cell+1;foreach(long id in new[]{Moss,Wren}){C01dAcceptance.Level(talk.Agent(id),-1);talk.Agent(id).Cooldowns.Clear();}
            var chat=talk.Candidates(talk.Agent(Moss)).Find(x=>x.Def.Id=="chat"&&x.Target==Wren);Require(chat?.Rejection==null&&talk.TryBegin(talk.Agent(Moss),chat),"C01f conversation fixture "+chat?.Rejection);
            Case("talking to Wren",talk,Moss,Interruptibility.Costly,HoldReason.Conversation);Require(talk.Agent(Wren).Action==null,"C01f listener has an action");Case("being talked to by Moss",talk,Wren,Interruptibility.Costly,HoldReason.Conversation);
            var hide=During(c,Tern,"refuge",-1);Case("in the refuge, no danger",hide,Tern,Interruptibility.Free,HoldReason.Leisure);hide.ThreatUntil=hide.Tick+40;Case("in the refuge from a threat",hide,Tern,Interruptibility.Critical,HoldReason.Danger);
            return string.Join("; ",notes);
        }

        // Interruptibility feeds the moment, not the appeal. Free is not willing, willing is not able, and nothing is interrupted.
        public static string Availability(Catalog c)
        {
            var notes=new List<string>();
            PointWillingness Case(string label,Simulation s,long who,long referent,string expected,Interruptibility hold)
            {
                string before=s.CanonicalState();var w=Consider(s,who,referent).felt;string got=w.Disposition+"/"+w.Grounds+" "+w.Use;
                Require(got==expected&&w.Hold==hold&&((w.Competing&Motive.CurrentActivity)!=0)==(hold!=Interruptibility.Free),$"C01f {label}: expected {expected} while {hold}, got {got} while {w.Hold}/{w.HoldReason} [claims {w.Competing}]");
                Require(s.CanonicalState()==before,"C01f weighing changed the world: "+label);notes.Add($"{label} ({w.Hold}) → {got}");return w;
            }
            var leisure=Case("Wren sitting quietly, cap",During(c,Wren,"quiet-sit",Stool),Wren,Cap,"Inclined/OwnReasons admire",Interruptibility.Free);
            var work=Case("Wren practising, cap",During(c,Wren,"practice",Bench),Wren,Cap,"Undecided/Preoccupied admire",Interruptibility.Costly);
            var duty=Case("Wren restocking food the household is short of, cap",Hauling(c,Wren,out _),Wren,Cap,"Disinclined/MoreImportantActivity admire",Interruptibility.Important);
            Require(leisure.Supporting==work.Supporting&&work.Supporting==duty.Supporting&&leisure.Opposing==Motive.None,"C01f the activity changed how the suggestion appeals");
            Case("Wren eating because urgently hungry, cap",During(c,Wren,"eat",Store,-1,(Nourishment,200)),Wren,Cap,"Disinclined/MoreUrgentNeed admire",Interruptibility.Critical);
            // Free, and still not willing; free, and of two minds.
            Case("Moss sitting quietly, spool",During(c,Moss,"quiet-sit",Stool,-1,(Stimulation,600)),Moss,Spool,"Disinclined/Unappealing inspect",Interruptibility.Free);
            Case("Tern sitting quietly, spool",During(c,Tern,"quiet-sit",Stool,-1,(Stimulation,600)),Tern,Spool,"Undecided/MixedFeelings inspect",Interruptibility.Free);
            // Free and willing, and still unable: Core's own candidate check says so, and willingness never reads it.
            var taken=During(c,Pip,"admire",Cap);C01dAcceptance.Level(C01cAcceptance.Hold(taken,Wren,"quiet-sit",Stool),-1);
            Require(taken.Agent(Pip).Action?.Candidate.Def.Id=="admire","C01f cap not in use");Case("Wren sitting quietly, cap Pip is using",taken,Wren,Cap,"Inclined/OwnReasons admire",Interruptibility.Free);
            var wren=taken.Agent(Wren);taken.Cancel(wren,"C01f fixture");string obstacle=taken.Candidates(wren).Find(x=>x.Def.Id=="admire"&&x.Target==Cap)?.Rejection;Require(obstacle=="claimed","C01f claimed cap feasible: "+obstacle);notes.Add("but Core: "+obstacle);
            return string.Join("; ",notes);
        }

        // Every communicative intention, each from a noticed command, with what the resident privately made of it beside it.
        public static string Answers(Catalog c)
        {
            var notes=new List<string>();var seen=new HashSet<string>();
            void Case(string label,Simulation s,long who,long referent,string felt,string expected)
            {
                var r=Ask(s,who,referent);var w=s.LastPoint.Willingness;Require(Short(r)==expected&&Felt(w)==felt,$"C01f {label}: expected {felt} → {expected}, got {Felt(w)} → {r}");
                seen.Add(r.Intent.ToString());notes.Add($"{label}: {Felt(w)} → {Short(r)}");
            }
            // Nothing is asked of them: an acknowledgment is not agreement, because there is nothing to agree to.
            Case("Moss, shown the cap",Scene(c,Moss,Cap),Moss,Cap,"ShownSomething","Acknowledge/Sociable");
            Case("Tern, shown the spool",Scene(c,Tern,Spool),Tern,Spool,"ShownSomething","StaySilent/NothingToAnswer");
            Case("Moss, pointed at the stool they sit on",During(c,Moss,"relax",Stool),Moss,Stool,"OwnActivity","Acknowledge/Sociable");
            Case("Moss, shown the bead they enjoyed playing with",Fond(c),Moss,104,"ShownSomething","ShowInterest/FondMemory");
            // Not understood is never refusal: uncertainty, curiosity or nothing.
            Case("Tern, lonely, stool: sit or join in?",Scene(c,Tern,Stool,(Companionship,300)),Tern,Stool,"AmbiguousMeaning","ShowUncertainty/SeveralMeanings");
            Case("Tern, matchbox nobody has a use for",Scene(c,Tern,Matchbox),Tern,Matchbox,"UnclearMeaning","ShowUncertainty/NotUnderstood");
            Case("Tern, a find they do not know",Unfamiliar(c,out long found),Tern,found,"UnclearMeaning","ShowInterest/Curious");
            // Inclined, shown or kept private.
            Case("Pip, spool",Scene(c,Pip,Spool,(Stimulation,600)),Pip,Spool,"Inclined to inspect","ShowInterest/LikesTheIdea");
            Case("Tern, stool",Scene(c,Tern,Stool),Tern,Stool,"Inclined to quiet-sit","StaySilent/KeptPrivate");
            Case("Pip, urgently hungry, food store",Scene(c,Pip,Store,(Nourishment,200)),Pip,Store,"Inclined to eat","ShowInterest/RelievesUrgentNeed");
            // Undecided.
            Case("Tern, spool",Scene(c,Tern,Spool,(Stimulation,600)),Tern,Spool,"Undecided to inspect","ShowUncertainty/OfTwoMinds");
            Case("Wren, lonely, cap",Scene(c,Wren,Cap,(Companionship,300)),Wren,Cap,"Undecided to admire","Acknowledge/NotSettled");
            // Disinclined: said openly, softened to an acknowledgment, turned away from, or not worth attention now.
            Case("Wren, stool",Scene(c,Wren,Stool,(Stimulation,600)),Wren,Stool,"Disinclined to quiet-sit","Decline/Frank");
            Case("Moss, spool",Scene(c,Moss,Spool,(Stimulation,600)),Moss,Spool,"Disinclined to inspect","Acknowledge/WithoutAgreeing");
            Case("Tern, wanting purpose, exit",AtExit(c,Tern,(Purpose,600)),Tern,Exit,"Disinclined to expedition","Disengage/Withdraws");
            Case("Wren, urgently hungry, cap",Scene(c,Wren,Cap,(Nourishment,200)),Wren,Cap,"Disinclined to admire","StaySilent/Pressed");
            Require(seen.Count==Enum.GetValues(typeof(CommunicativeIntent)).Length,"C01f intentions not covered: "+string.Join(",",seen));
            return string.Join("; ",notes);
        }
        // Moss plays with the bead to the end and remembers it well; nothing about the memory is written by the fixture.
        static Simulation Fond(Catalog c)
        {
            var s=C01cAcceptance.Fresh(c);foreach(var user in s.Agents.Where(x=>x.Action!=null&&x.Action.Candidate.Resources.Contains(104)).ToList())s.Cancel(user,"C01f fixture");
            var a=C01cAcceptance.Hold(s,Moss,"play",104);long action=a.Action.Id;a.Needs[Stimulation]=100;for(int i=0;i<200&&a.Action?.Id==action;i++)s.Step();
            var memory=a.Life.Memories.FindLast(m=>m.Target==104);Require(memory?.Valence>0,"C01f no good memory of the bead");
            C01dAcceptance.Level(C01cAcceptance.Hold(s,Moss,"observe",-1,s.Item(104).Cell+2),-1);return s;
        }
        static Simulation Unfamiliar(Catalog c,out long id)
        {
            var s=C01dAcceptance.Found(c,out var finder,out var found);id=found.Id;Require(finder.Id!=Tern,"C01f finder");
            // Away from the exit it lies on, which Tern does know.
            found.Cell=170;C01dAcceptance.Level(C01cAcceptance.Hold(s,Tern,"observe",-1,172),-1);s.Agent(Tern).Perceived.Remove(id);return s;
        }
        static Simulation AtExit(Catalog c,long who,params (int need,int value)[] needs)
        {
            var s=C01cAcceptance.Fresh(c);C01dAcceptance.Level(C01cAcceptance.Hold(s,who,"observe",-1,HabitatLayout.Exit-3),-1);foreach(var (need,value) in needs)s.Agent(who).Needs[need]=value;return s;
        }

        // The same gesture, needs and leisure for four people; then one person in five situations.
        public static string Differences(Catalog c)
        {
            var people=new List<string>();var pip=new List<string>();
            foreach(var (who,expected) in new[]{(Pip,"ShowInterest/LikesTheIdea"),(Tern,"ShowUncertainty/OfTwoMinds"),(Moss,"Acknowledge/WithoutAgreeing"),(Wren,"Acknowledge/NotSettled")})
            {
                var s=Scene(c,who,Spool,(Stimulation,600));var r=Ask(s,who,Spool);Require(Short(r)==expected,"C01f spool for "+s.Agent(who).Name+": "+r);people.Add($"{s.Agent(who).Name} (sociable {r.Sociable}, assertive {r.Assertive}) {Felt(s.LastPoint.Willingness)} → {Short(r)}");
            }
            // Same disposition, same grounds, same leisure: temperament alone decides what is shown.
            var frank=Scene(c,Moss,Spool,(Stimulation,600));frank.Agent(Moss).Traits[5]=900;var shy=Scene(c,Moss,Spool,(Stimulation,600));shy.Agent(Moss).Traits[1]=300;shy.Agent(Moss).Traits[5]=300;
            string plain=Short(Ask(frank,Moss,Spool)),withdrawn=Short(Ask(shy,Moss,Spool));
            Require(plain=="Decline/Frank"&&withdrawn=="Disengage/Withdraws"&&Felt(frank.LastPoint.Willingness)==Felt(shy.LastPoint.Willingness),"C01f temperament "+plain+" "+withdrawn);
            people.Add($"a franker Moss, equally disinclined → {plain}; a shyer one → {withdrawn}");
            void Case(string label,Simulation s,string expected)
            {
                var (felt,shown)=Consider(s,Pip,Spool);Require(Short(shown)==expected,$"C01f Pip {label}: expected {expected}, got {shown} feeling {felt}");pip.Add($"{label}: {Felt(felt)} → {Short(shown)}");
            }
            Case("at leisure",During(c,Pip,"quiet-sit",Stool),"ShowInterest/LikesTheIdea");
            Case("practising",During(c,Pip,"practice",Bench),"Acknowledge/NotSettled");
            Case("restocking food the household is short of",Hauling(c,Pip,out _),"Disengage/BackToActivity");
            Case("eating because urgently hungry",During(c,Pip,"eat",Store,-1,(Nourishment,200)),"StaySilent/Pressed");
            var talk=C01cAcceptance.Fresh(c);foreach(long id in new[]{Pip,Moss}){talk.Cancel(talk.Agent(id),"C01f fixture");C01dAcceptance.Level(talk.Agent(id),-1);talk.Agent(id).Cooldowns.Clear();}talk.Agent(Moss).Cell=talk.Agent(Pip).Cell+1;
            var chat=talk.Candidates(talk.Agent(Moss)).Find(x=>x.Def.Id=="chat"&&x.Target==Pip);Require(chat?.Rejection==null&&talk.TryBegin(talk.Agent(Moss),chat),"C01f conversation fixture "+chat?.Rejection);
            Case("while Moss talks to them",talk,"StaySilent/InConversation");
            // Busy, and shown something they have no reason to use: a gesture that asks nothing is let pass.
            var busy=During(c,Pip,"practice",Bench);var pass=Consider(busy,Pip,Stool);Require(pass.felt.Basis==WillingnessBasis.ShownSomething&&Short(pass.shown)=="StaySilent/Occupied","C01f busy Pip shown the stool "+pass.shown);pip.Add("practising, shown the stool: ShownSomething → StaySilent/Occupied");
            return "spool, same needs: "+string.Join("; ",people)+". Pip and the spool: "+string.Join("; ",pip);
        }

        // Only the resident, their reading, their disposition and the place go in. Two referents in one cell change nothing.
        public static string NoPlayerIntention(Catalog c)
        {
            var read=new string[2];string note="";
            for(int i=0;i<2;i++)
            {
                var s=C01dAcceptance.Found(c,out _,out var found);C01dAcceptance.Level(C01cAcceptance.Hold(s,Pip,"observe",-1,HabitatLayout.Exit-3),-1);s.Agent(Pip).Perceived.Remove(found.Id);
                var r=Ask(s,Pip,i==0?Exit:found.Id);read[i]=r.ToString();note=$"exit or unfamiliar {found.Kind} in the same cell → {Short(r)} either way";
            }
            Require(read[0]==read[1],"C01f response depends on the player's chosen referent: "+read[0]+" vs "+read[1]);
            Require(typeof(Simulation).GetMethod("Respond").GetParameters().All(p=>p.ParameterType!=typeof(GiantPoint)&&p.ParameterType!=typeof(LabCommand)),"C01f Respond receives a point or command");
            return note;
        }

        // Decided once, in the tick of noticing, from circumstances then. Before that there is no record, which is not silence.
        public static string Timing(Catalog c)
        {
            var s=C01cAcceptance.Fresh(c);var a=C01cAcceptance.Hold(s,Moss,"observe",-1,170);C01dAcceptance.Level(a,-1);a.Needs[Stimulation]=600;
            s.Enqueue(C01cAcceptance.Lab(s,1,LabCommandKind.BlockCell,122));Require(s.Enqueue(C01bAcceptance.Point(s,2,Moss,Spool)),"C01f timing point");s.Enqueue(C01cAcceptance.Lab(s,3,LabCommandKind.UnblockCell,122,4));long at=s.Tick+1;
            s.Step(3);var p=Find(s,2);Require(p.Perception==PointPerception.Pending&&p.Response==null&&Total(s)==0,"C01f answered before it was noticed");
            s.Step();var r=p.Response;Require(r?.Tick==at+3&&Short(r)=="Acknowledge/WithoutAgreeing","C01f timing "+Line(p));string decided=r.ToString();
            C01dAcceptance.Level(a,-1);a.Needs[Nourishment]=200;Require(Short(s.Respond(a,p.Interpretation,p.Willingness,p.ReferentCell))=="StaySilent/Pressed","C01f later circumstances fixture");
            s.Step(20);Require(ReferenceEquals(r,p.Response)&&r.ToString()==decided&&Events(s,2).Count()==1&&Total(s)==1,"C01f a decided response was revised");
            var quiet=Scene(c,Tern,Stool);var silence=Ask(quiet,Tern,Stool);Require(!silence.Communicated&&quiet.PointResponses[0]==1&&Total(quiet)==1,"C01f deliberate silence not recorded");
            return $"pending at t to t+2: no record; noticed at t+3 → {Short(r)}, unchanged 20 ticks later though now urgently hungry, one event; Tern's deliberate silence is a record: {Short(silence)}";
        }

        // Invalid, Duplicate and unnoticed points are never answered, not even with silence.
        public static string OnlyNoticed(Catalog c)
        {
            var s=C01cAcceptance.Fresh(c);C01cAcceptance.Hold(s,Tern,"observe",-1,170);
            foreach(var cmd in new[]{C01bAcceptance.Point(s,1,Tern,Spool),C01bAcceptance.Point(s,2,Tern,Spool),C01bAcceptance.Point(s,3,99,Spool),C01bAcceptance.Point(s,4,Tern,999),C01bAcceptance.Point(s,5,Tern,Spool,7),C01bAcceptance.Point(s,6,Tern,Source)})Require(s.Enqueue(cmd),"C01f batch submission");
            s.Step(Simulation.PointHoldTicks+4);Require(Find(s,1).Response!=null&&Find(s,2).Outcome==PointOutcome.Duplicate&&Find(s,6).Perception==PointPerception.Unnoticed,"C01f batch fixture");
            foreach(var p in s.Points.Where(p=>p.Sequence!=1))Require(p.Response==null&&!Events(s,p.Sequence).Any(),"C01f answered "+p.Outcome+"/"+p.Perception);
            Require(Events(s,1).Count()==1&&Total(s)==1,"C01f totals");
            return string.Join(" ; ",s.Points.Select(p=>p.Outcome+"/"+p.Perception+" → "+(p.Response==null?"none":Short(p.Response))));
        }

        // The same answer is not repeated to the same place for 30 s; a different answer, or another place, is. Willingness is weighed
        // afresh each time either way.
        public static string Repeated(Catalog c)
        {
            var s=During(c,Moss,"relax",Stool,-1,(Stimulation,600));var a=s.Agent(Moss);var notes=new List<string>();long start=s.Tick+1;long action=a.Action.Id;
            void Case(long referent,int stimulation,string expected,long earlier=0)
            {
                C01dAcceptance.Level(a,-1);a.Needs[Stimulation]=stimulation;var r=Ask(s,Moss,referent);Require(Short(r)==expected&&r.Earlier==earlier&&s.LastPoint.Willingness!=null,$"C01f repeat at +{s.Tick-start}: expected {expected} after #{earlier}, got {r}");notes.Add($"+{s.Tick-start} {Short(r)}{(earlier>0?" ("+r.Unrepeated+", #"+earlier+")":"")}");
            }
            Case(Spool,600,"Acknowledge/WithoutAgreeing");s.Step(9);
            Case(Spool,600,"StaySilent/AlreadyAnswered",1);
            Case(Spool,300,"ShowUncertainty/OfTwoMinds");
            Case(Cap,700,"Acknowledge/Sociable");
            while(s.Tick<start+Simulation.ResponseRepeatTicks-2)s.Step();
            Case(Spool,600,"StaySilent/AlreadyAnswered",1);Case(Spool,600,"Acknowledge/WithoutAgreeing");
            Require(a.Action?.Id==action,"C01f answering ended what Moss was doing");
            return "Moss, still relaxing throughout: "+string.Join("; ",notes);
        }

        // Several gestures in one tick, submitted in two orders: identical records, state and events; every weighing precedes every
        // answer, both in sequence order.
        public static string Ordering(Catalog c)
        {
            Simulation Run(int[] order)
            {
                var s=C01cAcceptance.Fresh(c);var a=C01cAcceptance.Hold(s,Moss,"observe",-1,107);C01dAcceptance.Level(a,-1);a.Needs[Stimulation]=600;long t=s.Tick+1;long[] at={Stool,Spool,113,Cap,Spool};
                var cmds=at.Select((o,i)=>new LabCommand{Sequence=i+1,Tick=t+(i==4?2:0),Kind=LabCommandKind.Point,Target=Moss,Referent=o}).ToArray();
                foreach(int i in order)Require(s.Enqueue(cmds[i]),"C01f ordering enqueue");s.Step(12);return s;
            }
            var a=Run(new[]{0,1,2,3,4});var b=Run(new[]{4,2,0,3,1});
            Require(a.CanonicalHash()==b.CanonicalHash()&&a.EventDigest==b.EventDigest&&Digest(a)==Digest(b),"C01f submission order changed responses");
            var done=a.Events.Where(e=>e.Kind=="PointAnswered").ToList();Require(done.Count==a.PointsNoticed&&done.Count>=4,"C01f ordering coverage "+done.Count);
            foreach(var g in done.GroupBy(e=>e.Tick))
            {
                Require(g.Select(e=>e.Cause).SequenceEqual(g.Select(e=>e.Cause).OrderBy(x=>x)),"C01f order at "+g.Key);
                Require(a.Events.Where(e=>e.Kind=="PointWeighed"&&e.Tick==g.Key).Max(e=>e.Sequence)<g.Min(e=>e.Sequence),"C01f stage order at "+g.Key);
            }
            Require(Find(a,5).Response.Reason==ResponseReason.AlreadyAnswered&&Find(a,5).Response.Earlier==2,"C01f repeated gesture "+Line(Find(a,5)));
            return string.Join(" ; ",a.Points.Select(p=>p.Sequence+"@"+p.PerceivedTick+" "+(p.Response==null?p.Perception.ToString():Short(p.Response))));
        }

        // Records leave with the 64-record ledger while totals keep counting every noticed point once.
        public static string Bounded(Catalog c)
        {
            var s=new Simulation(c,42);long seq=0;for(int i=0;i<200;i++){s.Enqueue(C01bAcceptance.Point(s,++seq,1+i%4,100+i%15));s.Step();}s.Step(Simulation.PointHoldTicks);
            long kept=s.Points.Count(p=>p.Response!=null);Require(s.Points.Count==Simulation.PointLedgerLimit&&Total(s)==s.PointsNoticed&&Total(s)>kept&&kept>0,"C01f ledger bound "+kept+"/"+Total(s));
            return $"200 points: {Total(s)} answered or met with silence, {kept} still in the 64-record ledger ({Totals(s)})";
        }

        // No answer makes anyone do, plan, feel, learn or interrupt anything: each is followed for 240 ticks beside an unpointed twin.
        public static string NoBehaviour(Catalog c)
        {
            var notes=new List<string>();var seen=new HashSet<CommunicativeIntent>();
            foreach(var (who,referent,build) in new (long,long,Func<Simulation>)[]{
                (Pip,Spool,()=>Scene(c,Pip,Spool,(Stimulation,600))),(Tern,Spool,()=>Scene(c,Tern,Spool,(Stimulation,600))),(Moss,Spool,()=>Scene(c,Moss,Spool,(Stimulation,600))),
                (Wren,Stool,()=>Scene(c,Wren,Stool,(Stimulation,600))),(Tern,Exit,()=>AtExit(c,Tern,(Purpose,600))),(Tern,Stool,()=>Scene(c,Tern,Stool)),
                (Moss,Spool,()=>During(c,Moss,"quiet-sit",Stool,-1,(Stimulation,600)))}) // freely interruptible, and not interrupted
            {
                var s=build();var twin=build();long action=s.Agent(who).Action.Id;var r=Ask(s,who,referent);twin.Step();Require(s.Agent(who).Action?.Id==action,"C01f answering interrupted "+s.Agent(who).Name);seen.Add(r.Intent);
                for(int i=0;i<240;i++)
                {
                    Require(C01bAcceptance.WorldOnly(s)==C01bAcceptance.WorldOnly(twin),"C01f "+r.Intent+" changed the world at +"+i);
                    var a=s.Agent(who);var b=twin.Agent(who);Require(a.Action?.Id==b.Action?.Id&&a.Life.Intention==b.Life.Intention,"C01f "+r.Intent+" changed what "+a.Name+" does at +"+i);
                    s.Step();twin.Step();
                }
                notes.Add($"{s.Agent(who).Name} {Short(r)}");
            }
            Require(seen.Count==Enum.GetValues(typeof(CommunicativeIntent)).Length,"C01f behaviour coverage");
            return string.Join("; ",notes)+": 240 ticks each identical to an unpointed twin (world, action, intention)";
        }

        // Exact replay of the C01b scenario and of the C01e suggestion scenario, pinned under the current contracts.
        public static string Replay(Catalog c)
        {
            var live=C01bAcceptance.RunScenario(c,42,6000);var replay=new Simulation(c,42);foreach(var cmd in live.AppliedCommands)Require(replay.Enqueue(cmd),"C01f replay enqueue");replay.Step((int)live.Tick);
            Require(replay.CanonicalHash()==live.CanonicalHash()&&replay.EventDigest==live.EventDigest&&Digest(replay)==Digest(live),"C01f replay mismatch");
            var suggest=new Simulation(c,42);var alone=new Simulation(c,42);var again=new Simulation(c,42);long seq=0,seq2=0;
            for(int i=0;i<6000;i++)
            {
                C01eAcceptance.SubmitSuggestions(suggest,ref seq);C01eAcceptance.SubmitSuggestions(again,ref seq2);suggest.Step();again.Step();alone.Step();
                if(i%10==0||i==5999)Require(C01bAcceptance.WorldOnly(suggest)==C01bAcceptance.WorldOnly(alone),"C01f responses changed the world at tick "+suggest.Tick);
            }
            Require(suggest.CanonicalHash()==again.CanonicalHash()&&suggest.EventDigest==again.EventDigest,"C01f suggestions not deterministic");
            Require(suggest.PointResponses.SequenceEqual(new long[]{50,48,47,15,0,0}),"D07 suggestion coverage "+Totals(suggest));
            string got=$"{Digest(live)} {live.CanonicalHash()} {suggest.EventDigest} {suggest.CanonicalHash()}";
            Require(got==$"{ScenarioResponses} {ScenarioHash} {SuggestionEvents} {SuggestionHash}","C01f pinned scenarios changed: "+got+" ("+Totals(suggest)+")");
            return $"C01b scenario, {live.PointsNoticed} noticed: {Totals(live)}; digest {Digest(live)}; hash {live.CanonicalHash()}. Suggestions, {suggest.PointCount} points, {suggest.PointsNoticed} noticed: {Totals(suggest)}; world equal to a no-player run at 601 samples; events {suggest.EventDigest}; hash {suggest.CanonicalHash()}";
        }

        // No-player parity and no unintended effects with both stages active; Hold and Respond themselves write nothing.
        public static string NoSideEffects(Catalog c)
        {
            string detail=C01bAcceptance.NoSideEffects(c);var np=new Simulation(c,42);np.Step(600);string before=np.CanonicalState();int shown=0;
            foreach(var a in np.Agents)for(int cell=0;cell<Grid.Count;cell++){np.Hold(a,out _);var reading=np.Interpret(a,cell);if(np.Respond(a,reading,np.Weigh(a,reading),cell).Communicated)shown++;}
            Require(shown>0&&np.CanonicalState()==before&&!before.Contains("|respond:"),"C01f Respond wrote state, or a no-player section exists");
            return detail+$"; Hold and Respond for every resident and cell ({shown} communicated) write nothing";
        }

        // The C01e survey again, moment for moment: the same seeds, the same tick every 20 of one activity cycle, every object any
        // resident could notice. Hypothetical gestures, so nothing here is a command and nobody has answered anything before.
        public sealed class SurveyResult
        {
            public string Seeds;public int Moments,Gestures,ToAway,Noticed,Formed,Ambiguous,Unclear,Suggestions;
            public SortedDictionary<string,int> Before=New(),After=New(),GroundsBefore=New(),GroundsAfter=New(),Moved=New(),ActivityBefore=New(),ActivityAfter=New(),HoldGrades=New(),ClaimsAfter=New(),IfPlansDidNotClaim=New(),
                Responses=New(),Reasons=New(),ResponsesToSuggestions=New(),ResponsesToOther=New(),ResponsesUnderC01e=New(),ByResident=New();
            public List<string> Examples=new List<string>();
            static SortedDictionary<string,int> New()=>new SortedDictionary<string,int>(StringComparer.Ordinal);
        }
        // Reconstruct the accepted D06 model on the very same readings, including its unconditional plan claim.
        public static PointWillingness AsC01f(PointWillingness w)
        {
            if(w.Plan!=PlanBasis.Ordinary)return w;
            var old=new PointWillingness{Basis=w.Basis,Use=w.Use,Activity=w.Activity,Hold=w.Hold,HoldReason=w.HoldReason,
                Supporting=w.Supporting,Opposing=w.Opposing,Competing=w.Competing|Motive.OtherIntention,Intention=w.Intention,
                NeedServed=w.NeedServed,NeedServedValue=w.NeedServedValue};
            Simulation.Settle(old);return old;
        }
        public static SurveyResult Survey(Catalog c,params ulong[] seeds)
        {
            var r=new SurveyResult{Seeds=string.Join(",",seeds)};var examples=new SortedDictionary<string,string>(StringComparer.Ordinal);
            void Add(SortedDictionary<string,int> d,string key)=>d[key]=d.TryGetValue(key,out int n)?n+1:1;
            foreach(ulong seed in seeds)
            {
                var s=new Simulation(c,seed);
                while(s.Tick<Units.CycleTicks)
                {
                    s.Step(20);r.Moments++;
                    foreach(var o in s.Items)
                    {
                        if(o.Ownership==Ownership.Retired)continue;
                        foreach(var a in s.Agents)
                        {
                            r.Gestures++;if(a.Offstage){r.ToAway++;continue;}
                            if(!Simulation.Noticed(s.Attend(a,o.Cell,out _)))continue;
                            r.Noticed++;var reading=s.Interpret(a,o.Cell);var w=AsC01f(s.Weigh(a,reading));var shown=s.Respond(a,reading,w,o.Cell);
                            if(reading.Outcome==InterpretationOutcome.Formed)r.Formed++;else if(reading.Outcome==InterpretationOutcome.Ambiguous)r.Ambiguous++;else r.Unclear++;
                            Add(r.Responses,shown.Intent.ToString());Add(r.Reasons,Short(shown));Add(r.ByResident,a.Name+" "+shown.Intent);Add(w.Applicable?r.ResponsesToSuggestions:r.ResponsesToOther,(w.Applicable?w.Disposition.ToString():w.Basis.ToString())+" → "+shown.Intent);
                            var old=C01eAcceptance.AsC01e(w);Add(r.ResponsesUnderC01e,s.Respond(a,reading,old,o.Cell).Intent.ToString());
                            if(!w.Applicable)continue;
                            r.Suggestions++;string activity=(w.Activity==""?(w.HoldReason==HoldReason.Conversation?"(being talked to)":"(none)"):w.Activity);
                            // Not implemented: how much of what remains rests on an open intention alone. For the owner's review only.
                            var free=new PointWillingness{Basis=w.Basis,Supporting=w.Supporting,Opposing=w.Opposing,Competing=w.Competing&~Motive.OtherIntention,NeedServed=w.NeedServed,NeedServedValue=w.NeedServedValue,Hold=w.Hold};Simulation.Settle(free);Add(r.IfPlansDidNotClaim,free.Disposition.ToString());
                            Add(r.Before,old.Disposition.ToString());Add(r.After,w.Disposition.ToString());Add(r.GroundsBefore,old.Disposition+"/"+old.Grounds);Add(r.GroundsAfter,w.Disposition+"/"+w.Grounds);
                            Add(r.ActivityBefore,activity+" "+old.Disposition);Add(r.ActivityAfter,activity+" "+w.Disposition);Add(r.HoldGrades,w.Hold+"/"+w.HoldReason+" "+activity);
                            if(old.Grounds!=w.Grounds||old.Disposition!=w.Disposition)Add(r.Moved,$"{old.Disposition}/{old.Grounds} → {w.Disposition}/{w.Grounds} [{w.Hold}/{w.HoldReason}]");
                            if(w.Grounds==WillingnessGrounds.Preoccupied||w.Grounds==WillingnessGrounds.NotEnoughAppeal)Add(r.ClaimsAfter,w.Competing.ToString());
                            string kind=w.Disposition+" → "+Short(shown);if(!examples.ContainsKey(kind))examples[kind]=$"seed {seed} tick {s.Tick}: {a.Name}, {(activity=="(none)"?"doing nothing":activity)} ({w.Hold}), {o.Kind} #{o.Id}: privately {w.Disposition}/{w.Grounds} to {w.Use}; shows {Short(shown)}";
                        }
                    }
                }
            }
            r.Examples.AddRange(examples.Values);return r;
        }
        // The C01e counts at the same moments, exactly as accepted, then what changed and what is shown.
        public static string MatchedSurvey(Catalog c)
        {
            var r=Survey(c,42,7);string Row(SortedDictionary<string,int> d)=>string.Join(", ",d.Select(k=>k.Key+"="+k.Value));
            Require(r.Suggestions==2762&&r.Noticed==14050&&Row(r.GroundsBefore)=="Disinclined/NotEnoughAppeal=954, Disinclined/Unappealing=30, Inclined/OwnReasons=111, Undecided/Indifferent=9, Undecided/MixedFeelings=69, Undecided/Preoccupied=1589","C01f survey does not match the accepted C01e survey: "+r.Noticed+" "+r.Suggestions+" "+Row(r.GroundsBefore));
            Require(Enum.GetNames(typeof(CommunicativeIntent)).All(r.Responses.ContainsKey),"C01f never arises unscripted: "+Row(r.Responses));
            foreach(string pair in new[]{"Inclined → StaySilent","Inclined → ShowInterest","Disinclined → Acknowledge","Disinclined → Decline","Undecided → Acknowledge"})Require(r.ResponsesToSuggestions.ContainsKey(pair),"C01f never arises unscripted: "+pair);
            Require(!r.ResponsesToOther.Keys.Any(k=>k.EndsWith("Decline",StringComparison.Ordinal)||k.EndsWith("Disengage",StringComparison.Ordinal)),"C01f refused something nobody suggested: "+Row(r.ResponsesToOther));
            return $"{r.Gestures} gestures, {r.Noticed} noticed, {r.Suggestions} suggestions; before {Row(r.Before)}; after {Row(r.After)}; responses {Row(r.Responses)}";
        }
    }
}
