using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace SmallWonders.Core
{
    public sealed partial class Simulation
    {
        static string ReciprocityRoot => Environment.GetEnvironmentVariable("SMALL_WONDERS_EVIDENCE")
            ?? throw new Exception("Set SMALL_WONDERS_EVIDENCE to a fresh trial directory");
        sealed class Audit
        {
            public int sociability,windows,eligible,positive,offers,receivedOffers,declinedIncoming,
                outRelief,inRelief,idleSamples,idleWindows,unreachable,afterSame,afterOther,peak;
            public double expected;
            public Dictionary<string,int> context=new(),prior=new(),alternatives=new(),failure=new();
            public List<Offer> events=new();
            public long[] contributions=new long[11];
            public string previous="start";
            public long declined;
        }
        sealed class Offer
        {
            public long tick,to;
            public int need,recipient;
            public string state,result="invalid",end="none";
        }
        StreamWriter trace;
        void BeginAudit(int seed)
        {
            foreach(var a in Agents)rows[a.Id-1].social=new Audit{sociability=a.Traits[1]};
            if(seed!=31008&&seed!=31019)return;
            Directory.CreateDirectory(ReciprocityRoot);
            trace=new StreamWriter(Path.Combine(ReciprocityRoot,Experiment+seed+".tsv"));
            trace.WriteLine("tick\tactor\tcompanion\tfood\trest\tevent\tpartners(id:activity:need:affinity:visible:retry:claimed:filter:utility)");
        }
        void EndAudit(int seed)=>trace?.Dispose();
        void TraceSocial(Agent a,string what)
        {
            if(trace==null)return;
            var details=Agents.Where(b=>b!=a).Select(b=>{
                var c=a.Candidates.Find(x=>x.Def.Family=="Chat"&&x.Target==b.Id);
                return $"{b.Id}:{Activity(b)}:{b.Needs[3]}:{a.Life.Bonds[b.Id].Affinity}:{(!b.Offstage&&Visible(a,b.Cell,5)?1:0)}:{Math.Max(0,a.Life.RetryAfter[b.Id]-Tick)}:{Claims.Find(x=>x.Resource==10000+b.Id)?.Actor}:{c?.Rejection??"ok"}:{c?.Score.Utility}";
            });
            trace.WriteLine($"{Tick}\t{a.Name}\t{a.Needs[3]}\t{a.Needs[0]}\t{a.Needs[1]}\t{what}\t{string.Join("|",details)}");
        }
        static string Activity(Agent b)=>b.Offstage?"offstage":b.Action?.Candidate.Def.Family??"free";
        void IdleAudit()
        {
            foreach(var a in Agents){
                var r=rows[a.Id-1].social;
                r.peak=Math.Max(r.peak,a.Life.Memories.Count);
                if(!CanLeaveIdle(a)||Tick%4!=a.Id%4)continue;
                r.idleSamples++;
                // Post-step shadow only. Ignore the actor's own Idle claim.
                var d=Catalog.Actions.Find(x=>x.Family=="Chat");
                if(a.Emergency>=0||Cooling(a,Tick)||!a.KnownUses.Contains(d.Id)||a.Needs[3]>d.MaxSatisfaction)continue;
                foreach(var b in Agents){
                    if(b==a||b.Offstage||Busy(b)||Cooling(b,Tick)||Tick<a.Life.RetryAfter[b.Id]||
                        !Visible(a,b.Cell,5)||b.Life.Bonds[a.Id].Affinity< -500||b.Needs[3]>950||
                        b.Needs[0]<250||b.Needs[1]<250||Claims.Exists(x=>x.Resource==10000+b.Id&&x.Actor!=b.Id))continue;
                    if(Grid.Path(a.Cell,HabitatLayout.Approach(a.Cell,b.Cell,Blocked),Blocked)!=null){r.idleWindows++;break;}
                }
            }
        }
        void Decision(Agent a,Candidate chosen,int emergency,Audit r)
        {
            bool chat=chosen?.Def.Family=="Chat";
            if(trace!=null&&(a.Id==1||chat))TraceSocial(a,$"choose {chosen?.Def.Family} {chosen?.Target} {chosen?.Score.Utility}");
            if(chat){
                var b=Agent(chosen.Target);
                r.events.Add(new Offer{tick=Tick,to=b.Id,need=a.Needs[3],recipient=b.Needs[3],state=Activity(b)});
            }
            if(emergency>=0||Claims.Exists(x=>x.Resource==10000+a.Id))return;
            r.windows++;
            var social=a.Candidates.Where(c=>c.Def.Family=="Chat").ToList();
            r.unreachable+=social.Count(c=>c.Path==null);
            social.RemoveAll(c=>c.Rejection!=null);
            if(social.Count==0)return;
            r.eligible++;
            Add(r.prior,r.previous);
            if(!chat)Add(r.alternatives,chosen?.Def.Family??"none");
            foreach(var c in social){
                Add(r.context,c.Target+"-"+Activity(Agent(c.Target)));
                var s=c.Score;
                int[] terms={s.N,s.D,s.V,s.P,s.K,s.C,s.S,s.H,-s.R,-s.E,-s.Q};
                for(int i=0;i<11;i++)r.contributions[i]+=Units.Mul(c.Def.Weights[i],terms[i]);
            }
            var pool=a.Candidates.Where(c=>c.Rejection==null).OrderByDescending(c=>c.Score.Utility)
                .ThenBy(c=>c.Def.Id,StringComparer.Ordinal).ThenBy(c=>c.Target).Take(5).ToArray();
            int best=pool[0].Score.Utility,total=0,mass=0;
            if(best<=0)return;
            foreach(var c in pool){
                int delta=best-c.Score.Utility;
                if(delta>250||c.Score.Utility<0)break;
                int w=Utility.ExpWeights[(delta+5)/10];total+=w;
                if(c.Def.Family=="Chat")mass+=w;
            }
            r.expected+=(double)mass/total;
            if(mass>0)r.positive++;
        }
        void Response(Agent a,bool accepted)
        {
            var r=rows[a.Id-1].social;
            if(r==null)return;
            var e=r.events.Last();var b=Agent(e.to);var target=rows[b.Id-1].social;
            r.offers++;target.receivedOffers++;
            if(r.declined!=0){if(r.declined==b.Id)r.afterSame++;else r.afterOther++;}
            r.declined=accepted?0:b.Id;
            e.result=accepted?"yes":"no";
            if(!accepted){
                target.declinedIncoming++;
                // Explicit counterfactual only. Use the existing directed retry gate.
                if(Experiment=="Pause")a.Life.RetryAfter[b.Id]=Tick+960;
                Add(r.failure,b.Needs[0]<250?"food":b.Needs[1]<250?"rest":b.Needs[3]>950?"full":
                    b.Life.Bonds[a.Id].Affinity< -500?"bond":"idle interest");
            }
            TraceSocial(a,e.result+" "+b.Name);
        }
        void Finish(Agent a,ActionState x,bool done,Audit r)
        {
            r.previous=x.Candidate.Def.Family;
            if(r.previous!="Chat")return;
            var e=r.events.Last();e.end=done?"complete":"interrupt";
            var b=Agent(e.to);
            TraceSocial(a,e.end+" "+b.Name);
            if(!done)return;
            r.outRelief+=Math.Min(1000-a.Needs[3],x.Candidate.Def.Relief);
            rows[b.Id-1].social.inRelief+=Math.Min(1000-b.Needs[3],220);
        }
    }
}
