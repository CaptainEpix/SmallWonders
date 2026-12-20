using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
namespace SmallWonders.Core
{
    public sealed partial class Simulation
    {
        // Compiled only into the .NET measurement harness. No candidate regeneration or RNG.
        sealed class Row
        {
            public string name,hash;
            [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public Audit social;
            public int seed,decisions,desire,none,eligible,skipped,attempt,refused,accepted,completed,received,interrupted,relief,low,below500,longest,episodes,prolonged,run,leisure,project,fallback,discoveries,memories,skill,foodMin=1000,restMin=1000;
            public long criticalFood,criticalRest,sum;
            public int[] histogram=new int[10],affinity=new int[4],familiarity=new int[4];
            public Dictionary<string,int> masks=new(),ticks=new(),ends=new(),duration=new(),cancels=new(),busy=new();
            public List<int> spans=new();
            public void Close(){if(run==0)return;spans.Add(run);episodes++;if(run>=240)prolonged++;longest=Math.Max(longest,run);run=0;}
            public void Sample(Agent a)
            {
                int n=a.Needs[3];sum+=n;histogram[Math.Min(n/100,9)]++;
                if(n<500)below500++;
                if(n<250){low++;run++;}else Close();
                foodMin=Math.Min(foodMin,a.Needs[0]);restMin=Math.Min(restMin,a.Needs[1]);
                var f=a.Action?.Candidate.Def.Family??"gap";Add(ticks,f);
                if(f is "Observe" or "Play" or "Chat" or "Relax" or "Quiet")leisure++;
            }
        }
        Row[] rows;
        static void Add(Dictionary<string,int> map,string key,int count=1)=>map[key]=map.GetValueOrDefault(key)+count;
        partial void AuditRefusal(Agent a){if(rows!=null){rows[a.Id-1].refused++;Response(a,false);}}
        partial void AuditStart(Agent a,Candidate c){if(rows!=null&&c.Def.Family=="Chat"){rows[a.Id-1].accepted++;Response(a,true);}}
        partial void AuditDecision(Agent a,Candidate selected,int emergency)
        {
            if(rows==null)return;
            var r=rows[a.Id-1];
            if(r.social!=null)Decision(a,selected,emergency,r.social);
            if(selected?.Def.Family=="Chat")r.attempt++;
            if(emergency>=0||Claims.Exists(x=>x.Resource==10000+a.Id))return;
            r.decisions++;
            if(a.Needs[3]>=500)return;
            r.desire++;
            bool eligible=false;
            foreach(var c in a.Candidates)if(c.Def.Family=="Chat")
            {
                var b=Agent(c.Target);int mask=0;
                if(b.Action!=null){mask|=1;Add(r.busy,b.Action.Candidate.Def.Family);}
                if(b.Offstage)mask|=2;
                else if(Grid.Distance(a.Cell,b.Cell)>5)mask|=4;
                else if(!Visible(a,b.Cell,5))mask|=8;
                if(a.Cooldowns.GetValueOrDefault("Chat")>Tick)mask|=16;
                if(b.Cooldowns.GetValueOrDefault("Chat")>Tick)mask|=32;
                if(b.Life.Bonds[a.Id].Affinity< -500)mask|=64;
                if(b.Needs[3]>950)mask|=128;
                if(b.Needs[0]<250||b.Needs[1]<250)mask|=256;
                if(Claims.Exists(x=>x.Resource==10000+b.Id&&x.Actor!=b.Id))mask|=512;
                if(c.Path==null)mask|=1024;
                Add(r.masks,mask.ToString());
                if(c.Rejection==null)eligible=true;
            }
            if(!eligible)r.none++;
            else {r.eligible++;if(selected?.Def.Family!="Chat")r.skipped++;}
        }
        partial void AuditEnd(Agent a,ActionState action,bool completed)
        {
            if(rows==null)return;
            var r=rows[a.Id-1];string f=action.Candidate.Def.Family;
            if(r.social!=null)Finish(a,action,completed,r.social);
            Add(completed?r.ends:r.cancels,f);Add(r.duration,f,(int)(Tick-action.Start));
            if(f!="Chat")return;
            if(!completed){r.interrupted++;return;}
            var b=Agent(action.Candidate.Target);var partner=rows[b.Id-1];
            r.completed++;partner.received++;
            r.relief+=Math.Min(1000-a.Needs[3],action.Candidate.Def.Relief);
            partner.relief+=Math.Min(1000-b.Needs[3],220);
        }
        public static void Study(Catalog cat,string[] args)
        {
            bool extended=args[0]=="b22";
            int start=int.Parse(args[1]);
            Parallel.For(0,20,new ParallelOptions{MaxDegreeOfParallelism=6},i=>{
                foreach(string policy in args.Skip(2))
                {
                    int seed=start+i;
                    var content=policy=="tags"?Catalog.Load(File.ReadAllText("Evidence/B11/After/definitions.txt")):cat;
                    var s=new Simulation(content,(ulong)seed){Experiment=policy,Policy=Enum.TryParse<SocialPolicy>(policy,out var variant)?variant:SocialPolicy.Original};
                    if(extended&&policy=="Pause")s.Policy=SocialPolicy.OpenIdle;
                    s.rows=s.Agents.Select(a=>new Row{name=a.Name,seed=seed,skill=-a.Skills.Sum()}).ToArray();
                    if(extended)s.BeginAudit(seed);
                    for(int t=0;t<Units.CycleTicks*10;t++){
                        s.Step();if(extended)s.IdleAudit();foreach(var a in s.Agents)s.rows[a.Id-1].Sample(a);
                    }
                    foreach(var a in s.Agents)
                    {
                        var r=s.rows[a.Id-1];r.Close();r.hash=s.CanonicalHash();r.project=s.CompletedProjects;r.fallback=s.Fallbacks;
                        r.criticalFood=a.CriticalFoodTicks;r.criticalRest=a.CriticalRestTicks;r.skill+=a.Skills.Sum();
                        r.discoveries=a.Life.Discoveries;r.memories=a.Life.Memories.Count;
                        foreach(var b in s.Agents){r.affinity[b.Id-1]=a.Life.Bonds[b.Id].Affinity;r.familiarity[b.Id-1]=a.Life.Bonds[b.Id].Familiarity;}
                    }
                    if(extended)s.EndAudit(seed);
                    string dir=extended?Path.Combine(ReciprocityRoot,policy):Path.Combine("Evidence/B21",start==31001?"confirmation":start==1&&policy=="OpenIdle"?"corrected":start==1?"dev":"hold",policy);
                    Directory.CreateDirectory(dir);
                    File.WriteAllText(Path.Combine(dir,seed+".json"),JsonSerializer.Serialize(s.rows,new JsonSerializerOptions{IncludeFields=true}));
                }
            });
        }
    }
}
