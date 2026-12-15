using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using SmallWonders.Core;

class Program
{
    sealed class Measure
    {
        public string name;
        public long ticks,quietWithAlternatives,quietWithoutAlternatives,decisionGap,passiveSocial,uncommitted,decisions;
        public long selectedSaturatedStim,selectedPurpose,positivePurposeOpportunities;
        public long intentionalLeisure,quietUnmetPurpose;
        public long[] needs=new long[6],low=new long[6];public int[] minimum=Enumerable.Repeat(1000,6).ToArray();
        public readonly SortedDictionary<string,long> actions=new SortedDictionary<string,long>(StringComparer.Ordinal),rejections=new SortedDictionary<string,long>(StringComparer.Ordinal);
        public long selectedUtility,selectedNeed,selectedEffort,selectedRepeat;
        public void Sample(Simulation sim,Agent a,ref long priorAction)
        {
            ticks++;for(int k=0;k<6;k++){needs[k]+=a.Needs[k];minimum[k]=Math.Min(minimum[k],a.Needs[k]);if(a.Needs[k]<250)low[k]++;}
            var action=a.Action;string id=action?.Candidate.Def.Id??"uncommitted";Add(actions,id);
            if(action!=null&&new[]{"Observe","Play","Chat","Relax","Quiet"}.Contains(action.Candidate.Def.Family))intentionalLeisure++;
            if(action==null){if(sim.Claims.Exists(c=>c.Resource==10000+a.Id&&c.Actor!=a.Id))passiveSocial++;else if(sim.Tick-a.LastCompleted<=4)decisionGap++;else uncommitted++;}
            else if(action.Candidate.Def.Family=="Idle")
            {
                bool alternatives=a.Candidates.Exists(c=>c.Rejection==null&&c.Def.Family!="Idle"&&c.Score.Utility>0);
                if(alternatives)quietWithAlternatives++;else {quietWithoutAlternatives++;if(a.Needs[4]<350)quietUnmetPurpose++;}
            }
            if(action==null||action.Id==priorAction)return;priorAction=action.Id;decisions++;
            var selected=action.Candidate;selectedUtility+=selected.Score.Utility;selectedNeed+=selected.Score.N;selectedEffort+=selected.Score.E;selectedRepeat+=selected.Score.Q;
            if(selected.Def.ReliefNeed==5&&a.Needs[5]>=950)selectedSaturatedStim++;
            if(selected.Def.ReliefNeed==4)selectedPurpose++;
            if(a.Candidates.Exists(c=>c.Rejection==null&&c.Def.ReliefNeed==4&&c.Score.Utility>0))positivePurposeOpportunities++;
            foreach(var c in a.Candidates)if(c.Rejection!=null)Add(rejections,c.Def.Id+":"+c.Rejection);
        }
        static void Add(SortedDictionary<string,long> map,string key){map[key]=map.TryGetValue(key,out long n)?n+1:1;}
        public object Result()=>new{name,ticks,meanNeeds=needs.Select(n=>(double)n/ticks/10).ToArray(),minimumNeeds=minimum.Select(n=>n/10.0).ToArray(),fractionBelow25=low.Select(n=>(double)n/ticks).ToArray(),quietWithAlternatives=(double)quietWithAlternatives/ticks,quietWithoutAlternatives=(double)quietWithoutAlternatives/ticks,decisionGap=(double)decisionGap/ticks,passiveSocial=(double)passiveSocial/ticks,uncommitted=(double)uncommitted/ticks,intentionalLeisure=(double)intentionalLeisure/ticks,quietUnmetPurpose=(double)quietUnmetPurpose/ticks,decisions,selectedSaturatedStim,selectedPurpose,positivePurposeOpportunities,meanUtility=(double)selectedUtility/Math.Max(1,decisions),meanNeedTerm=(double)selectedNeed/Math.Max(1,decisions),meanEffort=(double)selectedEffort/Math.Max(1,decisions),meanRepeat=(double)selectedRepeat/Math.Max(1,decisions),actions,rejections};
    }
    static int Main(string[] args)
    {
        try{
            string content=args[0],output=args[1];int seeds=args.Length>2?int.Parse(args[2]):20,cycles=args.Length>3?int.Parse(args[3]):10;
            Directory.CreateDirectory(output);File.Copy(content,Path.Combine(output,"definitions.txt"),true);
            string corePath=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(content),"..","..","Core"));
            if(Directory.Exists(corePath))foreach(string source in Directory.GetFiles(corePath,"*.cs",SearchOption.AllDirectories)){string target=Path.Combine(output,"CoreSource",Path.GetRelativePath(corePath,source));Directory.CreateDirectory(Path.GetDirectoryName(target));File.Copy(source,target,true);}
            var catalog=Catalog.Load(File.ReadAllText(content));var reports=new List<object>();var aggregate=new Measure[4];for(int i=0;i<4;i++)aggregate[i]=new Measure{name=catalog.Profiles[i].Name};
            var csv=new StringBuilder("seed,cycle,agent,nourishment,rest,security,companionship,purpose,stimulation,completed,project,fallback\n");
            var samples=new List<object>();var watch=Stopwatch.StartNew();
            for(ulong seed=1;seed<=(ulong)seeds;seed++){
                var world=new Simulation(catalog,seed);var local=new Measure[4];var previous=new long[4];for(int i=0;i<4;i++)local[i]=new Measure{name=world.Agents[i].Name};
                for(int tick=1;tick<=cycles*Units.CycleTicks;tick++){
                    world.Step();for(int i=0;i<4;i++){long old=previous[i];local[i].Sample(world,world.Agents[i],ref previous[i]);aggregate[i].Sample(world,world.Agents[i],ref old);}
                    if(tick%Units.CycleTicks==0)foreach(var a in world.Agents)csv.Append(seed).Append(',').Append(tick/Units.CycleTicks).Append(',').Append(a.Name).Append(',').Append(string.Join(",",a.Needs)).Append(',').Append(a.Completions.Values.Sum()).Append(',').Append(world.Construction.Stage).Append(',').Append(world.Fallbacks).Append('\n');
                    if(seed==1&&tick%240==0&&samples.Count<40)foreach(var a in world.Agents)if(a.Action?.Candidate.Def.Family=="Idle")samples.Add(new{tick,actor=a.Name,needs=a.Needs.ToArray(),choice=a.Action.Candidate.Key,top=a.Candidates.OrderByDescending(c=>c.Score.Utility).Take(10).Select(c=>new{key=c.Key,rejected=c.Rejection,score=c.Score.ToString()}).ToArray()});
                }
                reports.Add(new{seed,ticks=world.Tick,hash=world.CanonicalHash(),fallbacks=world.Fallbacks,pathFailures=world.PathFailures,project=world.Construction.Stage,food=new{world.FoodInitial,world.Produced,world.Store,world.Source,world.Consumed,carried=world.CarriedFood},agents=local.Select(m=>m.Result()).ToArray(),legacyIdle=world.Agents.Select(a=>new{a.Name,fraction=a.TimeByFamily.TryGetValue("Idle",out long n)?(double)n/world.Tick:0}).ToArray()});
            }
            watch.Stop();var settings=new JsonSerializerOptions{WriteIndented=true};File.WriteAllText(Path.Combine(output,"metrics.json"),JsonSerializer.Serialize(new{core=Simulation.CoreVersion,config=catalog.SourceHash,seeds,cycles,seconds=watch.Elapsed.TotalSeconds,runtime=Environment.Version.ToString(),aggregation="Per tick after Step; quiet classified by cached decision alternatives. Null states split into social claims, <=4-tick completion gaps, and other uncommitted time. No RNG or candidate regeneration.",aggregate=aggregate.Select(m=>m.Result()).ToArray(),runs=reports},settings));
            File.WriteAllText(Path.Combine(output,"cycles.csv"),csv.ToString());File.WriteAllText(Path.Combine(output,"idle-decision-samples.json"),JsonSerializer.Serialize(samples,settings));
            Console.WriteLine($"Measured {Simulation.CoreVersion}: {seeds} seeds x {cycles} cycles in {watch.Elapsed.TotalSeconds:F2}s; config={catalog.SourceHash}");
            foreach(var m in aggregate)Console.WriteLine($"{m.name}: purpose={m.needs[4]/(double)m.ticks/10:F1}, stimulation={m.needs[5]/(double)m.ticks/10:F1}, quiet choice={100.0*m.quietWithAlternatives/m.ticks:F1}%, quiet no alternative={100.0*m.quietWithoutAlternatives/m.ticks:F1}%, null={100.0*m.uncommitted/m.ticks:F2}%, saturated stimulation decisions={m.selectedSaturatedStim}/{m.decisions}");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
