using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace SmallWonders.Core
{
    // Lab only. The partial shares access to the private tick, command queue and digest,
    // never advances time, reselects an action or rerolls a trip on restore.
    public sealed partial class Simulation
    {
        static JsonSerializerOptions LabOptions()
        {
            var resolver=new DefaultJsonTypeInfoResolver();
            resolver.Modifiers.Add(info=>{
                if(info.Type==typeof(Agent))
                    foreach(var p in info.Properties)
                        if(p.Name==nameof(SmallWonders.Core.Agent.Candidates))p.ShouldSerialize=(_,_)=>false;
            });
            return new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true,
                PreferredObjectCreationHandling=JsonObjectCreationHandling.Populate,TypeInfoResolver=resolver};
        }
        static readonly JsonSerializerOptions Options=LabOptions();
        public sealed record Envelope(int Schema,string Core,string Definitions,string Checksum,string Payload);
        public sealed record Data(SocialPolicy Policy,ulong Seed,long Tick,long Next,long Event,long Experience,long Last,long Threat,
            int Presence,int Rotation,int Store,int Source,int Initial,int Produced,int Consumed,int Retired,
            int Shelter,int Fallbacks,int Failures,int Rejected,int Projects,int AppliedCount,
            ulong Digest,bool Trace,ulong[] Random,bool[] Blocked,bool[] Beds,Project Project,
            Agent[] People,Item[] Items,Claim[] Claims,TaskRecord[] Tasks,ExpeditionRecord[] Trips,
            LabCommand[] Pending,LabCommand[] Applied,GiantPoint[] Points=null,long PointTotal=0,long PointValid=0,long Noticed=0,long Unnoticed=0,
            long Formed=0,long Ambiguous=0,long Unclear=0,long Inclined=0,long Disinclined=0,long Undecided=0,long Unasked=0,long[] Responses=null,string Weighing=null);
        Pcg32[] Streams()=>new[]{Choice,Expeditions,Discovery,Demographics,Offline};
        public byte[] SaveLab()
        {
            var data=new Data(Policy,Seed,Tick,NextId,EventSequence,ExperienceSequence,LastCommand,ThreatUntil,
                CalmPresenceCell,Rotation,Store,Source,FoodInitial,Produced,Consumed,RetiredFood,Shelter,Fallbacks,
                PathFailures,RejectedCommands,CompletedProjects,AppliedCommandCount,eventHash,TraceChoices,
                Streams().SelectMany(r=>new[]{r.State,r.Increment}).ToArray(),Blocked,BedUntidy,Construction,
                Agents.ToArray(),Items.ToArray(),Claims.ToArray(),Tasks.ToArray(),Trips.ToArray(),pending.ToArray(),AppliedCommands.ToArray(),
                Points.ToArray(),PointCount,ValidPointCount,PointsNoticed,PointsUnnoticed,PointsFormed,PointsAmbiguous,PointsUnclear,
                PointsInclined,PointsDisinclined,PointsUndecided,PointsWithoutSuggestion,PointResponses,PointsNoticed==0?null:WillingnessContract);
            var json=JsonSerializer.Serialize(data,Options);
            return JsonSerializer.SerializeToUtf8Bytes(new Envelope(2,CoreVersion,Catalog.SourceHash,Units.Hash(json),json));
        }
        static void Check(bool ok){if(!ok)throw new InvalidDataException("Invalid B2 checkpoint");}
        public static Simulation LoadLab(Catalog catalog,byte[] bytes)
        {
            var e=JsonSerializer.Deserialize<Envelope>(bytes);
            Check(e!=null&&e.Schema==2&&e.Core==CoreVersion&&e.Definitions==catalog.SourceHash&&Units.Hash(e.Payload)==e.Checksum);
            var d=JsonSerializer.Deserialize<Data>(e.Payload,Options);
            Check(d.People.Length is >=1 and <=8&&d.Tick>=0&&d.Blocked.Length==Grid.Count&&d.Beds.Length==8&&d.Random.Length==10);
            var s=new Simulation(catalog,d.Seed,d.People.Length){
                Policy=d.Policy,Tick=d.Tick,NextId=d.Next,EventSequence=d.Event,ExperienceSequence=d.Experience,LastCommand=d.Last,
                ThreatUntil=d.Threat,CalmPresenceCell=d.Presence,Rotation=d.Rotation,Store=d.Store,Source=d.Source,
                FoodInitial=d.Initial,Produced=d.Produced,Consumed=d.Consumed,RetiredFood=d.Retired,Shelter=d.Shelter,
                Fallbacks=d.Fallbacks,PathFailures=d.Failures,RejectedCommands=d.Rejected,CompletedProjects=d.Projects,
                AppliedCommandCount=d.AppliedCount,eventHash=d.Digest,EventDigest=d.Event==0?"":d.Digest.ToString("x16"),TraceChoices=d.Trace};
            int i=0;
            foreach(var r in s.Streams()){r.State=d.Random[i++];Check(r.Increment==d.Random[i++]);}
            d.Blocked.CopyTo(s.Blocked,0);d.Beds.CopyTo(s.BedUntidy,0);
            s.Agents.Clear();s.Agents.AddRange(d.People);s.Items.Clear();s.Items.AddRange(d.Items);
            s.Claims.AddRange(d.Claims);s.Tasks.Clear();s.Tasks.AddRange(d.Tasks);s.Trips.AddRange(d.Trips);
            s.pending.AddRange(d.Pending);s.AppliedCommands.AddRange(d.Applied);
            // SW-C01b point ledger; absent in pre-C01b checkpoints.
            if(d.Points!=null)s.Points.AddRange(d.Points);s.PointCount=d.PointTotal;s.ValidPointCount=d.PointValid;
            // SW-C01c perception totals; pending perception lives on the records themselves and resumes where it stopped.
            s.PointsNoticed=d.Noticed;s.PointsUnnoticed=d.Unnoticed;
            // SW-C01d interpretation totals. A noticed point without its interpretation (a checkpoint from before SW-C01d) is
            // refused by Validate below: its context is gone, so it must not be interpreted late.
            s.PointsFormed=d.Formed;s.PointsAmbiguous=d.Ambiguous;s.PointsUnclear=d.Unclear;
            Check(s.Points.All(q=>q.Interpretation==null||Enum.IsDefined(q.Interpretation.Outcome)&&Enum.IsDefined(q.Interpretation.Unclear)&&q.Interpretation.Candidates.All(m=>Enum.IsDefined(m.Meaning)&&m.Use!=null)));
            // SW-C01e willingness totals. Likewise, an interpreted point without its willingness (from before SW-C01e) is refused by
            // Validate: what the resident felt then cannot be known from their state now.
            s.PointsInclined=d.Inclined;s.PointsDisinclined=d.Disinclined;s.PointsUndecided=d.Undecided;s.PointsWithoutSuggestion=d.Unasked;
            // No safe inference of historical plan stakes, even after records have rolled off.
            Check(d.Noticed==0||d.Weighing==WillingnessContract);
            Check(s.Points.All(q=>q.Willingness==null||Enum.IsDefined(q.Willingness.Plan)&&Enum.IsDefined(q.Willingness.Basis)&&Enum.IsDefined(q.Willingness.Disposition)&&Enum.IsDefined(q.Willingness.Grounds)&&q.Willingness.Use!=null&&q.Willingness.Activity!=null&&q.Willingness.Intention!=null));
            // SW-C01f response totals. A weighed point without its response, or totals from before SW-C01f, are refused by Validate:
            // whether the resident answered then, and what they were doing, cannot be known from their state now.
            if(d.Responses!=null){Check(d.Responses.Length==s.PointResponses.Length);d.Responses.CopyTo(s.PointResponses,0);}
            Check(s.Points.All(q=>(q.Willingness==null||Enum.IsDefined(q.Willingness.Hold)&&Enum.IsDefined(q.Willingness.HoldReason))
                &&(q.Response==null||Enum.IsDefined(q.Response.Intent)&&Enum.IsDefined(q.Response.Reason)&&Enum.IsDefined(q.Response.Unrepeated)&&Enum.IsDefined(q.Response.Hold)&&Enum.IsDefined(q.Response.HoldReason)&&q.Response.Activity!=null)));
            Check(s.Points.Count<=PointLedgerLimit&&s.Points.Count<=s.PointCount&&s.ValidPointCount<=s.PointCount&&s.Points.All(q=>q.Tick<=s.Tick&&Enum.IsDefined(q.Outcome)&&Enum.IsDefined(q.Perception)&&Enum.IsDefined(q.PerceptionReason)));
            var p=s.Construction;var q=d.Project;
            Check(q.Id==p.Id&&q.Cell==p.Cell&&q.RequiredWork==p.RequiredWork&&s.Item(q.Component)!=null);
            p.Component=q.Component;p.Sponsor=q.Sponsor;p.Stage=q.Stage;p.Progress=q.Progress;p.WorkResidual=q.WorkResidual;p.Contributors.UnionWith(q.Contributors);
            Check(p.Contributors.All(id=>s.Agent(id)!=null)&&(p.Sponsor==0||s.Agent(p.Sponsor)!=null));
            Check(s.pending.All(c=>c.Tick>s.Tick)&&s.Items.All(o=>o.Cell>=0&&o.Cell<Grid.Count));
            Check(s.Items.Select(o=>o.Id).Distinct().Count()==s.Items.Count&&s.Agents.Select(a=>a.Id).Distinct().Count()==s.Agents.Count);
            Check(s.Rotation>=0&&s.Rotation<s.Agents.Count&&s.Trips.Count<=32&&s.Tasks.Count<=48&&s.AppliedCommands.Count<=128);
            Check(s.Claims.All(c=>c.Expires>s.Tick&&s.Agent(c.Actor)?.Action?.Id==c.Action));
            Check(s.Tasks.All(t=>t.Target==200||t.Target>=1000&&t.Target<1000+s.Agents.Count||s.Item(t.Target)!=null));
            Check(s.Trips.All(t=>s.Agent(t.Actor)!=null&&t.Departure<=s.Tick&&t.Return>=t.Departure));
            Check(s.Tasks.All(t=>t.Claim==0||s.Agents.Any(a=>a.Action?.Id==t.Claim)));
            foreach(var a in s.Agents)
            {
                var life=a.Life;
                Check(Enum.IsDefined(s.Policy)&&(life.Companion==0||life.Companion!=a.Id&&s.Agent(life.Companion)!=null)
                    &&life.RetryAfter.Length==9&&life.RetryAfter.All(end=>end>=0&&end<=s.Tick+240));
                Check(a.Id==s.Agents.IndexOf(a)+1&&a.Skills.Length==6&&a.Needs.Length==6&&a.Skills.All(k=>k>=0&&k<=1000));
                Check(life.Memories.Count<=32&&life.Bonds.Length==9&&life.Tastes.Count<=24&&life.Expectations.Count<=48);
                Check(life.Memories.All(m=>m.Tick>=0&&m.Tick<=s.Tick&&s.Agent(m.Actor)!=null&&m.Id>0&&m.Id<=s.ExperienceSequence));
                Check(life.Memories.Select(m=>m.Id).Distinct().Count()==life.Memories.Count&&life.Memories.Count(m=>m.Highlight)<=8);
                Check(life.Offset.Length==6&&life.Offset.All(n=>Math.Abs(n)<=150)&&life.InitialSkills.Length==6);
                Check(life.Onset<=s.Tick&&life.Intensity is >=0 and <=1000&&(life.Focus==0||s.Agent(life.Focus)!=null));
                Check(life.Tastes.Concat(life.Expectations).All(k=>k.Data.Last<=s.Tick&&k.Data.Value is >=-1000 and <=1000));
                Check(life.Bonds.All(b=>b.Affinity is >=-1000 and <=1000&&b.Familiarity is >=0 and <=1000&&b.Support is >=0 and <=1000));
                Check(a.Perceived.All(id=>s.Item(id)!=null)&&a.Offstage==s.Trips.Any(t=>t.Actor==a.Id&&!t.Cancelled&&!t.Committed));
                if(a.Action==null)continue;
                var x=a.Action;var c=x.Candidate;
                c.Def=catalog.Actions.Find(def=>def.Id==c.Def.Id);
                Check(c.Def!=null&&x.Start<=s.Tick&&x.PathIndex>=0&&x.PathIndex<=c.Path.Length&&c.Path.All(cell=>cell>=0&&cell<Grid.Count));
                Check(c.Task==0||s.Tasks.Any(t=>t.Id==c.Task&&t.Claim==x.Id));
                Check(c.Def.Target switch{
                    "self"=>c.Target==a.Id,"agent"=>s.Agent(c.Target)!=null&&c.Target!=a.Id,
                    "bed"=>c.Target>=1000&&c.Target<1000+s.Agents.Count,"project"=>c.Target==200,
                    "cell"=>c.Target>=5000&&c.Target<5000+Grid.Count,_=>s.Item(c.Target)!=null});
                Check((a.Offstage?new[]{10000+a.Id}:c.Resources).SequenceEqual(s.Claims.Where(v=>v.Action==x.Id&&v.Actor==a.Id&&v.Expires>s.Tick).Select(v=>v.Resource)));
            }
            s.Validate();return s;
        }
    }
}
