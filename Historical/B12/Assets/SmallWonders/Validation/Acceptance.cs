using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using SmallWonders.Core;
namespace SmallWonders.Validation
{
    public static class Acceptance
    {
        public static void Require(bool v,string message){if(!v)throw new InvalidOperationException(message);}
        public static string B01(Catalog c)
        {
            var a=new Simulation(c,42);var b=new Simulation(c,42);a.TraceChoices=b.TraceChoices=true;
            foreach(var s in new[]{a,b}) {s.Enqueue(new LabCommand{Sequence=1,Tick=100,Kind=LabCommandKind.Interrupt,Target=1});s.Enqueue(new LabCommand{Sequence=2,Tick=200,Kind=LabCommandKind.BlockCell,Target=70});s.Enqueue(new LabCommand{Sequence=3,Tick=500,Kind=LabCommandKind.UnblockCell,Target=70});}
            a.Step(6000);var cosmetic=new Pcg32(42,99);for(int i=0;i<6000;i++){cosmetic.Next();b.Step();}
            Require(a.CanonicalHash()==b.CanonicalHash(),"B01 state replay");Require(a.EventDigest==b.EventDigest,"B01 ordered events");
            for(int i=0;i<a.Events.Count;i++)Require(a.Events[i].ToString()==b.Events[i].ToString(),"B01 ring event mismatch");
            var silent=new Simulation(c,42);silent.Enqueue(new LabCommand{Sequence=1,Tick=100,Kind=LabCommandKind.Interrupt,Target=1});silent.Enqueue(new LabCommand{Sequence=2,Tick=200,Kind=LabCommandKind.BlockCell,Target=70});silent.Enqueue(new LabCommand{Sequence=3,Tick=500,Kind=LabCommandKind.UnblockCell,Target=70});silent.Step(6000);Require(silent.CanonicalHash()==a.CanonicalHash(),"tracing changed authoritative state");
            var view=new WorldSnapshot(a);int saved=view.Agent(0).Need(0);a.Agents[0].Needs[0]=1;Require(view.Agent(0).Need(0)==saved,"snapshot was mutable");
            Require(!a.Enqueue(new LabCommand{Sequence=1,Tick=6001}),"duplicate command accepted");return "replay hash="+b.CanonicalHash()+" eventDigest="+b.EventDigest;
        }
        public static string B02(Catalog c)
        {
            int prior=1001;for(int n=0;n<=1000;n+=10){int value=Utility.NeedTerm(new[]{n,1000,1000,1000,1000,1000},0,480);Require(value<=prior,"need urgency not monotonic");prior=value;}
            var s=new Simulation(c,5);var actor=s.Agents[0];var d=c.Actions.Find(q=>q.Id=="explore");var score=Utility.Evaluate(actor,d,40,500);Require(score.R>=0&&score.E>0&&score.D>0&&score.N>=0,"utility signs");
            int[] histogram=new int[5];var candidates=new List<Candidate>();for(int i=0;i<5;i++)candidates.Add(new Candidate{Def=new Definition{Id=i.ToString(),Family="fixture"},Target=i,Score=new Score{Utility=100}});
            candidates.Add(new Candidate{Def=new Definition{Id="invalid",Family="fixture"},Score=new Score{Utility=10000},Rejection="unsafe"});var rng=new Pcg32(42,54);
            for(int i=0;i<50000;i++){var choice=Utility.Select(candidates,rng,out int _);Require(choice.Target<5,"invalid selected");histogram[choice.Target]++;}
            foreach(int count in histogram)Require(Math.Abs(count-10000)<450,"categorical uniform fixture tolerance");
            Require(Units.Div(-5,2)==-3&&Units.Div(5,2)==3,"round ties");return "equal-weight n=50000 histogram="+string.Join(",",histogram)+" " +score;
        }
        public static string B03(Catalog c)
        {
            var s=new Simulation(c,8);foreach(var a in s.Agents){a.Needs[0]=100;a.Needs[1]=100;}
            var recovered=new bool[4,2];for(int i=0;i<900;i++){s.Step();for(int j=0;j<4;j++)for(int k=0;k<2;k++)if(s.Agents[j].Needs[k]>=420)recovered[j,k]=true;}
            for(int j=0;j<4;j++)for(int k=0;k<2;k++)Require(recovered[j,k],"emergency recovery "+(j+1)+" need="+k+" current="+s.Agents[j].Needs[k]);Require(s.Fallbacks==0,"contention invoked fallback");
            var forced=new Simulation(c,9,1);forced.Agents[0].Needs[0]=10;forced.Store=0;forced.Source=0;forced.RetiredFood=forced.FoodInitial;forced.Step(180);Require(forced.Fallbacks>0&&forced.Agents[0].Needs[0]>=420,"forced fallback recovery");
            var interrupted=new Simulation(c,11,1);interrupted.Step(1);var a1=interrupted.Agents[0];interrupted.Cancel(a1,"fixture");var explore=interrupted.Candidates(a1).Find(x=>x.Def.Id=="explore"&&x.Rejection==null);Require(interrupted.TryBegin(a1,explore),"ordinary action");a1.Needs[0]=10;interrupted.Step();Require(a1.Action?.Candidate.Def.Family=="Eat","emergency did not preempt");
            return "four-agent critical food/rest contention recovers; forced fallback="+forced.Fallbacks+"; ordinary commitment preempted";
        }
        public static string B04(Catalog c)
        {
            var s=new Simulation(c,2);var a=s.Agents[0];var b=s.Agents[1];var ca=s.Candidates(a).Find(x=>x.Def.Id=="play");var cb=s.Candidates(b).Find(x=>x.Def.Id=="play");Require(s.TryBegin(a,ca),"first claim");Require(!s.TryBegin(b,cb),"double owner");s.Cancel(a,"test");Require(!s.Claims.Exists(x=>x.Actor==a.Id),"interrupt leak");Require(s.TryBegin(b,s.Candidates(b).Find(x=>x.Def.Id=="play")),"claim retry");
            s.Enqueue(new LabCommand{Sequence=1,Tick=1,Kind=LabCommandKind.RemoveLooseObject,Target=104});s.Step();Require(!s.Claims.Exists(x=>x.Resource==104),"removed object claim leak");
            var t=new Simulation(c,4,1);var actor=t.Agents[0];Require(t.TryBegin(actor,t.Candidates(actor).Find(x=>x.Def.Id=="play")),"expiry fixture");foreach(var cl in t.Claims)cl.Expires=1;t.Step();Require(t.Events.Exists(e=>e.Kind=="Interrupted"&&e.Detail=="claim expired"),"TTL didn't terminate");t.Validate();
            var grid=new Simulation(c,7,1);var walker=grid.Agents[0];var route=grid.Candidates(walker).Find(x=>x.Def.Id=="play");Require(route.Path.Length>0&&grid.TryBegin(walker,route),"path fixture");grid.Blocked[route.Path[0]]=true;grid.Step();Require(grid.PathFailures==1&&!grid.Claims.Exists(x=>x.Resource==104),"blocked route claim leak");
            var blocked=new bool[Grid.Count];blocked[1]=blocked[16]=true;Require(Grid.Path(0,17,blocked)==null,"BFS crossed blockers");
            return "collision one owner; interrupt/remove/expiry release and retry pass";
        }
        public static string B05(Catalog c)
        {
            var s=new Simulation(c,6,1);var a=s.Agents[0];Require(s.TryBegin(a,s.Candidates(a).Find(x=>x.Def.Id=="deliver")),"delivery candidate");
            for(int i=0;i<300&&!a.Action.Carrying;i++)s.Step();Require(a.Action!=null&&a.Action.Carrying,"never carried");long component=s.Construction.Component;s.Cancel(a,"mid-carry interruption");Require(s.Item(component).Ownership==Ownership.AtSlot&&s.Item(component).Owner==0,"carry safe deposit");
            s.Step(Units.CycleTicks*2);Require(s.CompletedProjects==1,"construction not complete");Require(s.Item(component).Ownership==Ownership.InstalledInProject,"component not installed");Require(s.Items.FindAll(o=>o.Id==component).Count==1,"duplicate material");s.Validate();
            var available=s.Candidates(a).FindAll(x=>x.Def.Id=="admire"&&x.Target==component);Require(available.Count==1&&available[0].Rejection!=null,"installed cap reused");
            var staged=new Simulation(c,19,1);var builder=staged.Agents[0];staged.Item(108).Cell=staged.Construction.Cell;staged.Construction.Stage=2;
            staged.Step(4);staged.Cancel(builder,"checkpoint fixture");var assembly=staged.Candidates(builder).Find(x=>x.Def.Id=="assemble");Require(staged.TryBegin(builder,assembly),"staged assembly candidate");for(int i=0;i<200&&staged.Construction.Progress==0;i++)staged.Step();int progress=staged.Construction.Progress;Require(progress>0&&progress<48,"work checkpoint fixture");staged.Cancel(builder,"checkpoint interruption");staged.Step(Units.CycleTicks);Require(staged.CompletedProjects==1&&staged.Construction.Progress==48,"checkpoint resume failed");
            var food=new Simulation(c,22,1);food.Store=0;food.Source=food.FoodInitial;food.Step(4);var carrier=food.Agents[0];food.Cancel(carrier,"food fixture");Require(food.TryBegin(carrier,food.Candidates(carrier).Find(x=>x.Def.Id=="gather")),"food carry fixture");for(int i=0;i<300&&food.CarriedFood==0;i++)food.Step();Require(food.CarriedFood>0,"food teleported instead of carry");food.Cancel(carrier,"mid-food-carry");food.Validate();Require(food.CarriedFood==0&&food.Source==food.FoodInitial,"food interruption duplicated/lost servings");
            s.Cancel(a,"dish fixture");a.Needs[0]=400;a.Needs[3]=0;var meal=s.Candidates(a).Find(x=>x.Def.Id=="sharedmeal");Require(meal.Rejection==null&&s.TryBegin(a,meal),"built dish has no usable affordance");int consumed=s.Consumed;for(int i=0;i<200&&s.Consumed==consumed;i++)s.Step();Require(s.Consumed==consumed+1&&a.Needs[3]>100,"shared meal effects/food ledger");
            return "interrupted carry deposits same ID; staged cap dish completes once; food ledger="+(s.FoodInitial+s.Produced)+"="+(s.Store+s.Source+s.Consumed+s.RetiredFood);
        }
        public static string B06(Catalog c,out string csv)=>B06(c,out csv,out string _);
        public static string B06(Catalog c,out string csv,out string cycleCsv)
        {
            var b=new StringBuilder("seed,agent,foodCriticalFraction,restCriticalFraction,maxCriticalSeconds,families,completed,project,fallback,pathFailures,foodProduced,foodConsumed,foodRemaining,idleFraction\n");
            var cycles=new StringBuilder("seed,cycle,agent,nourishment,rest,security,companionship,purpose,stimulation,foodProduced,foodConsumed,foodStock,idleTicks,completed\n");
            var sw=Stopwatch.StartNew();for(ulong seed=1;seed<=20;seed++)
            {
                var s=new Simulation(c,seed);
                for(int cycle=1;cycle<=10;cycle++){s.Step(Units.CycleTicks);foreach(var a in s.Agents){long completed=0;foreach(var n in a.Completions)completed+=n.Value;cycles.Append(seed).Append(',').Append(cycle).Append(',').Append(a.Name);foreach(int need in a.Needs)cycles.Append(',').Append(need);cycles.Append(',').Append(s.Produced).Append(',').Append(s.Consumed).Append(',').Append(s.Store+s.Source).Append(',').Append(a.TimeByFamily.TryGetValue("Idle",out long idle)?idle:0).Append(',').Append(completed).Append('\n');}}
                Require(s.Fallbacks==0,"B06 seed "+seed+" fallback="+s.Fallbacks);Require(s.CompletedProjects>=1,"B06 seed "+seed+" no project");
                foreach(var a in s.Agents)
                {
                    long total=0;foreach(var n in a.Completions)total+=n.Value;
                    double food=(double)a.CriticalFoodTicks/s.Tick,rest=(double)a.CriticalRestTicks/s.Tick,idle=a.TimeByFamily.TryGetValue("Idle",out long n1)?(double)n1/s.Tick:0;
                    b.AppendFormat(System.Globalization.CultureInfo.InvariantCulture,"{0},{1},{2:F6},{3:F6},{4:F2},{5},{6},{7},{8},{9},{10},{11},{12},{13:F6}\n",seed,a.Name,food,rest,Math.Max(a.LongestCriticalFood,a.LongestCriticalRest)/4.0,a.Completions.Count,total,s.CompletedProjects,s.Fallbacks,s.PathFailures,s.Produced,s.Consumed,s.Store+s.Source,idle);
                    Require(food<.02&&rest<.02,"B06 seed "+seed+" critical fraction "+a.Name+"="+food+","+rest);Require(a.LongestCriticalFood<=240&&a.LongestCriticalRest<=240,"B06 seed "+seed+" long critical "+a.Name);Require(a.Completions.Count>=4,"B06 diversity "+a.Name);Require(s.Tick-a.LastCompleted<1200,"B06 stuck "+a.Name);
                }
            }
            sw.Stop();csv=b.ToString();cycleCsv=cycles.ToString();return "20 seeds x 10 cycles x 4 agents pass, elapsedMs="+sw.ElapsedMilliseconds;
        }
        // Standardized fresh opportunities each draw isolate personality; then profile swap counterfactual.
        public static string B07(Catalog c)
        {
            long[] counts=new long[4];var samples=new List<string>();
            for(ulong seed=1;seed<=20;seed++)
            {
                var s=new Simulation(c,seed);var high=s.Agents[0];var low=s.Agents[1];
                low.Traits=(int[])high.Traits.Clone();high.Traits[0]=high.Traits[2]=900;low.Traits[0]=low.Traits[2]=100;
                // Everything except tested trait axes identical, including skills, drives, needs and preferences.
                low.Skills=(int[])high.Skills.Clone();low.Drives=(string[])high.Drives.Clone();low.Values=(string[])high.Values.Clone();low.ValueWeights=(int[])high.ValueWeights.Clone();low.PreferenceTags=(string[])high.PreferenceTags.Clone();low.PreferenceWeights=(int[])high.PreferenceWeights.Clone();low.Needs=(int[])high.Needs.Clone();
                high.Traits[1]=low.Traits[1]=500;high.Traits[3]=low.Traits[3]=500;
                long beforeH=Draw(c,high,seed,false),beforeL=Draw(c,low,seed,false);int adv=high.Traits[0],inv=high.Traits[2];high.Traits[0]=low.Traits[0];high.Traits[2]=low.Traits[2];low.Traits[0]=adv;low.Traits[2]=inv;long swappedH=Draw(c,high,seed,false),swappedL=Draw(c,low,seed,false);
                Require(beforeH==swappedL&&beforeL==swappedH,"profile swap did not follow traits");counts[0]+=beforeH;counts[1]+=beforeL;
                high.Traits[0]=low.Traits[0]=high.Traits[2]=low.Traits[2]=500;high.Traits[1]=900;low.Traits[1]=100;counts[2]+=Draw(c,high,seed,true);counts[3]+=Draw(c,low,seed,true);
                samples.Add(seed+","+beforeH+","+beforeL+","+swappedH+","+swappedL);
            }
            Require(counts[0]>=counts[1]*1.2,"explore/invent trait effect <20%: "+string.Join(",",counts));Require(counts[2]>=counts[3]*1.2,"social trait effect <20%: "+string.Join(",",counts));
            return "20 matched seeds, 1000 choices per profile/seed: explore+experiment high/low="+counts[0]+"/"+counts[1]+"; social high/low="+counts[2]+"/"+counts[3]+"; exact reversal after trait swap. Per seed originalH,originalL,swappedH,swappedL:\n"+string.Join("\n",samples);
        }
        static long Draw(Catalog c,Agent a,ulong seed,bool social)
        {
            var pool=new List<Candidate>();foreach(string id in social?new[]{"chat","observe","play","inspect","explore"}:new[]{"experiment","explore","observe","play","chat"}){var d=c.Actions.Find(x=>x.Id==id);pool.Add(new Candidate{Def=d,Target=0,Score=Utility.Evaluate(a,d,0,0)});}
            var r=new Pcg32(seed,54);long matches=0;for(int i=0;i<1000;i++){var v=Utility.Select(pool,r,out int _);if(social?v.Def.Family=="Chat":v.Def.Family=="Explore"||v.Def.Family=="Experiment")matches++;}return matches;
        }
    }
}
