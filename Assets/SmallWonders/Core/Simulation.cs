using System;
using System.Collections.Generic;
using System.Text;
namespace SmallWonders.Core
{
    // Single authoritative writer. No engine references, clocks, filesystem or presentation callbacks.
    public sealed partial class Simulation
    {
        public const string CoreVersion="b2.1";
        public readonly Catalog Catalog;
        public readonly ulong Seed;
        public long Tick { get; private set; }
        public long NextId=10000,EventSequence,LastCommand;
        public readonly Pcg32 Choice,Expeditions,Discovery,Demographics,Offline;
        public readonly List<Agent> Agents=new List<Agent>();
        public readonly List<Item> Items=new List<Item>();
        public readonly List<Claim> Claims=new List<Claim>();
        public readonly List<TaskRecord> Tasks=new List<TaskRecord>();
        public readonly List<ExpeditionRecord> Trips=new List<ExpeditionRecord>();
        public readonly List<EventRecord> Events=new List<EventRecord>();
        public readonly bool[] Blocked=new bool[Grid.Count];
        public readonly bool[] BedUntidy=new bool[8];
        public readonly Project Construction=new Project();
        readonly List<LabCommand> pending=new List<LabCommand>();
        public readonly List<LabCommand> AppliedCommands=new List<LabCommand>();
        public int AppliedCommandCount;
        public int Store=16,Source=8,FoodInitial=24,Produced,Consumed,RetiredFood,Shelter=1000,Fallbacks,PathFailures,RejectedCommands,CompletedProjects;
        public int Rotation; public bool TraceChoices;
        public long ThreatUntil;
        public string EventDigest { get; private set; }="";
        public int Production=>Math.Max(8,2*Agents.Count+2);
        public int CarriedFood { get {int n=0;foreach(var a in Agents)n+=a.Action?.CarriedFood??0;return n;} }
        public Simulation(Catalog catalog,ulong seed,int count=4)
        {
            if(count<1||count>8)throw new ArgumentOutOfRangeException(nameof(count));Catalog=catalog;Seed=seed;
            Choice=new Pcg32(seed,54);Expeditions=new Pcg32(seed,55);Discovery=new Pcg32(seed,56);Demographics=new Pcg32(seed,57);Offline=new Pcg32(seed,58);
            for(int i=0;i<count;i++)Agents.Add(Profiles.Create(catalog,i,i+1,Demographics));
            Add(100,"food",HabitatLayout.Store);Add(101,"source",HabitatLayout.Source);Add(102,"refuge",HabitatLayout.Refuge);Add(103,"shelter",HabitatLayout.Shelter);
            Add(104,"bead",88);Add(105,"spool",90);Add(106,"clip",91);Add(107,"card",121);Add(108,"cap",HabitatLayout.LooseCap);Add(109,"exit",HabitatLayout.Exit);Add(110,"matchbox",70);
            Add(111,"workbench",75);Add(112,"workbench",123);Add(113,"stool",101);Add(114,"stool",105);BedUntidy[2]=true;
            GenerateTasks();Validate();
        }
        void Add(long id,string kind,int cell)=>Items.Add(new Item{Id=id,Kind=kind,Cell=cell});
        public Agent Agent(long id)=>Agents.Find(a=>a.Id==id);
        public Item Item(long id)=>Items.Find(o=>o.Id==id);
        public bool Enqueue(LabCommand cmd)
        {
            if(cmd.Sequence<=LastCommand||pending.Exists(c=>c.Sequence==cmd.Sequence)||cmd.Tick<=Tick){RejectedCommands++;return false;}
            pending.Add(cmd);pending.Sort((a,b)=>{int n=a.Tick.CompareTo(b.Tick);return n!=0?n:a.Sequence.CompareTo(b.Sequence);});return true;
        }
        public void Step(int ticks=1){for(int i=0;i<ticks;i++)StepOne();}
        partial void AuditStart(Agent a,Candidate c);
        partial void AuditDecision(Agent a,Candidate selected,int emergency);
        partial void AuditEnd(Agent a,ActionState action,bool completed);
        void StepOne()
        {
            Tick=checked(Tick+1);ApplyCommands();PerceivePoints();InterpretPoints();WeighPoints();RespondToPoints(); // SW-C01c/d/e/f: tick-boundary perception, then interpretation, willingness and response
            // Heartbeats are renewed only by actually progressing actions; expiry is a terminal interruption.
            for(int i=Claims.Count-1;i>=0;i--)if(Claims[i].Expires<=Tick){long owner=Claims[i].Actor;var a=Agent(owner);if(a?.Action!=null)Cancel(a,"claim expired");else Claims.RemoveAt(i);i=Math.Min(i,Claims.Count);}
            int interval=Units.CycleTicks/Production;
            if(Tick%interval==0&&Source+Store+CarriedFood<3*Production){Source++;Produced++;Emit("Produced",0,101,0,"food +1");}
            if(Tick%240==0)Shelter=Math.Max(0,Shelter-10);
            foreach(var a in Agents)
            {
                a.Life.Advance(Tick);PerceivePresence(a);
                if(Tick%4==0)UpdateNeeds(a);
                if(a.Needs[0]<180){a.CriticalFoodTicks++;a.FoodEpisode++;a.LongestCriticalFood=Math.Max(a.LongestCriticalFood,a.FoodEpisode);}else a.FoodEpisode=0;
                if(a.Needs[1]<150){a.CriticalRestTicks++;a.RestEpisode++;a.LongestCriticalRest=Math.Max(a.LongestCriticalRest,a.RestEpisode);}else a.RestEpisode=0;
                if(Tick%240==0)for(int j=0;j<a.Salience.Length;j++)a.Salience[j]=Math.Min(1000,a.Salience[j]+50);
                var fam=a.Action?.Candidate.Def.Family??"Idle";a.TimeByFamily[fam]=a.TimeByFamily.TryGetValue(fam,out long n)?n+1:1;
            }
            if(Tick%4==0)GenerateTasks();
            foreach(var a in Agents)
            {
                int emergency=Emergency(a);
                Reconsider(a,emergency);
                if(a.Action!=null&&emergency>=0&&!Serves(a.Action.Candidate,emergency))Cancel(a,"emergency "+(Need)emergency);
                if(a.Action!=null)Advance(a);
            }
            // Rotate decision acquisition. Every idle actor is scheduled once per second, phase staggered.
            for(int i=0;i<Agents.Count;i++)
            {
                var a=Agents[(i+Rotation)%Agents.Count];if(a.Action!=null)continue;
                int emergency=Emergency(a);if(emergency<0 && Tick%4!=a.Id%4)continue;
                if(emergency>=0)ReleaseSocialClaimFor(a);
                if(emergency<0&&!Claims.Exists(x=>x.Resource==10000+a.Id))RememberBusy(a);
                a.Candidates=Candidates(a);Candidate selected;int draw;
                if(emergency>=0){selected=Recovery(a,emergency);draw=-1;a.Decision="emergency "+(Need)emergency;}
                else{selected=Utility.Select(a.Candidates,Choice,out draw);a.Decision="categorical draw="+draw+" T="+Utility.Temperature;}
                AuditDecision(a,selected,emergency);
                if(selected!=null)TryBegin(a,selected);
                if(TraceChoices)Emit("Decision",a.Id,selected?.Target??0,0,a.Decision+" "+(selected==null?"none":selected.Key+" "+selected.Score));
            }
            if(Tick%4==0)Rotation=(Rotation+1)%Agents.Count;
            Validate();
        }
        void ApplyCommands()
        {
            while(pending.Count>0&&pending[0].Tick<=Tick)
            {
                var c=pending[0];pending.RemoveAt(0);if(c.Sequence<=LastCommand){RejectedCommands++;continue;}LastCommand=c.Sequence;
                AppliedCommandCount++;AppliedCommands.Add(c);if(AppliedCommands.Count>128)AppliedCommands.RemoveAt(0);
                if(c.Kind==LabCommandKind.Point){ProcessPoint(c);continue;} // SW-C01b player command, GiantPoint.cs
                var a=Agent(c.Target);var o=Item(c.Target);bool accepted=true;
                switch(c.Kind)
                {
                    case LabCommandKind.Interrupt: if(a==null)accepted=false;else Cancel(a,"lab interruption");break;
                    case LabCommandKind.RemoveLooseObject:
                        if(o==null||o.Ownership!=Ownership.AtSlot||o.Kind=="food"||o.Kind=="source"||o.Kind=="refuge"||o.Kind=="shelter")accepted=false;
                        else{foreach(var owner in Agents)if(owner.Action!=null&&(owner.Action.Candidate.Target==o.Id||Array.IndexOf(owner.Action.Candidate.Resources,o.Id)>=0))Cancel(owner,"target removed");o.Ownership=Ownership.Retired;o.Version++;}break;
                    case LabCommandKind.BlockCell: case LabCommandKind.UnblockCell:
                        if(c.Target<0||c.Target>=Grid.Count)accepted=false;else Blocked[(int)c.Target]=c.Kind==LabCommandKind.BlockCell;break;
                    case LabCommandKind.Shortage: RetiredFood+=Store+Source;Store=0;Source=0;break;
                    case LabCommandKind.Threat: ThreatUntil=Tick+80;foreach(var person in Agents)if(!person.Offstage)person.Life.Feel(Affect.Anxious,850,Tick,"threat",0);break;
                    default:accepted=false;break;
                }
                if(!accepted)RejectedCommands++;Emit(accepted?"LabCommand":"RejectedCommand",0,c.Target,c.Sequence,c.Kind.ToString());
            }
        }
        void UpdateNeeds(Agent a)
        {
            int[] rate=Catalog.NeedRates;bool resting=a.Action?.Candidate.Def.Family=="Rest";
            for(int i=0;i<6;i++) { int r=rate[i]*(resting&&i!=1?7:10);a.Residuals[i]+=r;int loss=a.Residuals[i]/600;a.Residuals[i]%=600;a.Needs[i]=Units.Clamp(a.Needs[i]-loss); }
            if(a.Cell==HabitatLayout.Refuge&&Tick>=ThreatUntil)a.Needs[2]=Math.Max(650,a.Needs[2]);
        }
        int Emergency(Agent a)
        {
            if(ThreatUntil>Tick){a.Emergency=2;return 2;}
            if(a.Emergency>=0&&a.Needs[a.Emergency]<420)return a.Emergency;
            a.Emergency=-1;
            if(a.Needs[0]<180&&a.Needs[1]<150)a.Emergency=(long)(180-a.Needs[0])*150>=(long)(150-a.Needs[1])*180?0:1;
            else if(a.Needs[0]<180)a.Emergency=0;else if(a.Needs[1]<150)a.Emergency=1;
            return a.Emergency;
        }
        static bool Serves(Candidate c,int need)=>c.Def.ReliefNeed==need&&(need!=0||c.Def.Family=="Eat");
        Candidate Recovery(Agent a,int need)
        {
            Candidate best=null;foreach(var c in a.Candidates)if(c.Rejection==null&&Serves(c,need)&&(best==null||c.Duration+c.Path.Length*2<best.Duration+best.Path.Length*2))best=c;
            if(best!=null)return best;
            // An essential slot occupied by another progressing actor is contention, not a fallback.
            if(a.Candidates.Exists(c=>Serves(c,need)&&c.Rejection=="claimed"))return null;
            // Explicit protected access: source/refuge/rest never require giant assistance. Forced adversarial only.
            if(need==0&&Store==0&&Source==0){Source++;Produced++;}
            int cell=need==0?HabitatLayout.Source:HabitatLayout.Refuge;Blocked[cell]=false;if(Blocked[a.Cell]){a.Cell=HabitatLayout.Refuge;Blocked[HabitatLayout.Refuge]=false;}
            if(Grid.Path(a.Cell,cell,Blocked)==null)a.Cell=HabitatLayout.Refuge;
            Fallbacks++;Emit("EssentialFallback",a.Id,0,0,"restore reachable protected "+(Need)need);
            var d=Catalog.Actions.Find(x=>x.Id==(need==0?"eat":need==1?"nap":"refuge"));
            return Build(a,d,need==0?101:102,cell,0,1000,true);
        }
        public List<Candidate> Candidates(Agent a)
        {
            var result=new List<Candidate>();
            foreach(var d in Catalog.Actions)
            {
                if(d.Target=="bed") {for(int k=0;k<Agents.Count;k++){var task=d.Family=="Tend"?Tasks.Find(t=>t.Valid&&t.Kind=="Tend"&&t.Target==1000+k):null;result.Add(Build(a,d,1000+k,HabitatLayout.Bed(k),task?.Id??0,task?.Urgency??0));}continue;}
                if(d.Target=="agent") {foreach(var other in Agents)if(other.Id!=a.Id)result.Add(Build(a,d,other.Id,other.Cell,0,0));continue;}
                if(d.Target=="project") {var t=Tasks.Find(x=>x.Valid&&x.Kind==d.Family);if(t!=null)result.Add(Build(a,d,200,d.Id=="deliver"?(Item(Construction.Component)?.Cell??Construction.Cell):Construction.Cell,t.Id,t.Urgency));continue;}
                if(d.Target=="shelter"||d.Target=="source") {var t=Tasks.Find(x=>x.Valid&&x.Kind==d.Family);if(t!=null)result.Add(Build(a,d,d.Target=="source"?101:103,d.Target=="source"?HabitatLayout.Source:HabitatLayout.Shelter,t.Id,t.Urgency));continue;}
                if(d.Target=="food") {result.Add(Build(a,d,100,HabitatLayout.Store,0,0));result.Add(Build(a,d,101,HabitatLayout.Source,0,0));continue;}
                if(d.Target=="dish"){result.Add(Build(a,d,Construction.Component,Construction.Cell,0,0));continue;}
                if(d.Target=="self") {result.Add(Build(a,d,a.Id,a.Cell,0,0));continue;}
                if(d.Target=="cell") {int cell=(int)((Tick/4+a.Id*31)%Grid.Count);result.Add(Build(a,d,5000+cell,cell,0,0));continue;}
                foreach(var o in Items)if(o.Kind==d.Target)result.Add(Build(a,d,o.Id,o.Cell,0,0));
            }
            // Retain every essential route, then best eligible optional candidates. Expose omissions.
            a.CandidateOmitted=Math.Max(0,result.Count-48);
            if(result.Count>48){result.Sort((x,y)=>{int p=Essential(y).CompareTo(Essential(x));if(p!=0)return p;p=(x.Rejection!=null).CompareTo(y.Rejection!=null);if(p!=0)return p;p=y.Score.Utility.CompareTo(x.Score.Utility);if(p!=0)return p;p=StringComparer.Ordinal.Compare(x.Def.Id,y.Def.Id);return p!=0?p:x.Target.CompareTo(y.Target);});result.RemoveRange(48,result.Count-48);}return result;
        }
        static bool Essential(Candidate c)=>c.Def.Family=="Eat"||c.Def.Family=="Rest"||c.Def.Family=="Refuge";
        public bool HasCompany(Agent actor,int cell)=>Agents.Exists(other=>other.Id!=actor.Id&&!other.Offstage&&Grid.Distance(other.Cell,cell)<=3&&!(other.Action?.Candidate.Def.Family=="Rest"&&other.Action.Stage==Stage.Perform));
        Candidate Build(Agent a,Definition d,long target,int cell,long task,int urgency,bool protectedAccess=false)
        {
            if((d.Target!="bed"||d.Family=="Tend")&&d.Target!="stool"&&d.Target!="self"&&d.Target!="cell"&&d.Target!="refuge"&&d.Target!="exit"&&d.Family!="Rest")cell=HabitatLayout.Approach(a.Cell,cell,Blocked);
            var c=new Candidate{Def=d,Target=target,Cell=cell,Task=task,Duration=d.Ticks};var o=Item(target);c.TargetVersion=o?.Version??0;
            if(d.Skill!="none")c.Duration=Math.Max(8,Units.Mul(d.Ticks,1000-Utility.Skill(a,d.Skill)/4));
            if(d.Family=="Assemble")c.Duration=Math.Max(1,Units.Div((Construction.RequiredWork-Construction.Progress)*1000L,1000+a.Skills[0]/4));
            var resources=new List<long>{10000+a.Id};
            if(d.Target!="self"&&d.Target!="cell"&&d.Target!="refuge")resources.Add(d.Target=="agent"?10000+target:target);
            if(d.Family=="Deliver")resources.Add(Construction.Component);if(d.Family=="Gather"||d.Target=="dish")resources.Add(100);resources.Sort();c.Resources=resources.ToArray();
            if(!a.KnownUses.Contains(d.Id)&&d.Family!="Experiment")c.Rejection="unknown use";
            if(d.ReliefNeed>=0&&a.Needs[d.ReliefNeed]>d.MaxSatisfaction)c.Rejection="need already satisfied";
            if(o!=null&&(o.Ownership!=Ownership.AtSlot&&!(d.Target=="dish"&&o.Ownership==Ownership.InstalledInProject)))c.Rejection="unavailable ownership";
            if(o==null&&target>=100&&target<1000&&target!=200)c.Rejection="missing target";
            if(!protectedAccess&&o!=null&&!a.Perceived.Contains(target))c.Rejection="not perceived";
            if(d.Family=="Eat"&&(target==100||d.Target=="dish"?Store:Source)<=0)c.Rejection="empty";
            if(d.Target=="dish"&&(Construction.Stage!=3||o?.Ownership!=Ownership.InstalledInProject))c.Rejection="dish not built";
            if(d.Family=="Gather"&&(Source<=0||Store>=4))c.Rejection="not needed or empty";
            if(d.Family=="Maintain"&&Shelter>=750)c.Rejection="shelter sufficient";
            if(d.Family=="Deliver"&&(Construction.Stage!=0||Item(Construction.Component)?.Ownership!=Ownership.AtSlot))c.Rejection="component not loose";
            if(d.Family=="Assemble"&&Construction.Stage!=2)c.Rejection="not staged";
            if(d.Family=="Tend"&&(!BedUntidy[(int)(target-1000)]||task==0))c.Rejection="bedding tidy or household priority";
            if(d.Family=="Decorate"&&o?.Decoration!=0)c.Rejection="already arranged";
            if(d.Family=="Relax"&&!HasCompany(a,cell))c.Rejection="no company at common area";
            if(d.Family=="Experiment"&&(a.KnownUses.Contains("clip-hook")||Grid.Distance(a.Cell,cell)>5))c.Rejection="no perceived unknown use";
            if(d.Family=="Expedition"&&(a.Needs[0]<350||a.Needs[1]<350||Items.Count>=24))c.Rejection="expedition not prudent / storage full";
            if(d.Family=="Chat") {var other=Agent(target);if(other==null||other.Offstage||Busy(other)||Tick<a.Life.RetryAfter[target]||!LabIgnore("distance")&&!Visible(a,other.Cell,5)||!LabIgnore("bond")&&other.Life.Bonds[a.Id].Affinity < -500||(!LabIgnore("cool")&&other.Cooldowns.TryGetValue("Chat",out long stop)&&stop>Tick)||other.Needs[3]>950||other.Needs[0]<250||other.Needs[1]<250)c.Rejection="recipient unavailable or unwilling";}
            if(!(d.Family=="Chat"&&LabIgnore("cool"))&&a.Cooldowns.TryGetValue(d.Family,out long until)&&until>Tick)c.Rejection="cooldown";
            foreach(long resource in c.Resources)if(Claims.Exists(x=>x.Resource==resource)&&!(d.Family=="Chat"&&resource==10000+target&&CanLeaveIdle(Agent(target))))c.Rejection="claimed";
            c.Path=Grid.Path(a.Cell,cell,Blocked);if(c.Path==null)c.Rejection="unreachable";
            c.Score=Utility.Evaluate(a,d,(c.Path?.Length??100)*2,urgency,Construction.Sponsor==a.Id&&task!=0||a.Life.Intention==d.Id||Interested(a,d,target),target,Experiment);

            return c;
        }

        public bool TryBegin(Agent a,Candidate c)
        {
            if(a.Action!=null||c.Rejection!=null||c.Path==null)return false;
            if(c.Def.Family=="Chat"&&Policy!=SocialPolicy.Original)
            {
                if(!Consent(a,c)||Claims.Exists(x=>x.Resource==10000+a.Id))return false;
                var b=Agent(c.Target);
                if(CanLeaveIdle(b))Cancel(b,"accepted conversation");
                a.Life.Companion=b.Life.Companion=0;
            }
            foreach(long resource in c.Resources)if(Claims.Exists(x=>x.Resource==resource))return false;
            AuditStart(a,c);long id=NextId++;foreach(long resource in c.Resources)Claims.Add(new Claim{Resource=resource,Action=id,Actor=a.Id,Expires=Tick+80,Version=Item(resource)?.Version??0});
            Claims.Sort((x,y)=>x.Resource.CompareTo(y.Resource));
            var t=Tasks.Find(x=>x.Id==c.Task);if(t!=null)t.Claim=id;
            a.Action=new ActionState{Id=id,Candidate=c,Stage=Stage.Reserved,Start=Tick,LastHeartbeat=Tick,Remaining=c.Duration};
            if(c.Def.Family=="Experiment")a.Action.LockedOutcome=a.ExperimentFailures>=3||Discovery.Below(1000)<Units.Clamp(250+Units.Mul(550,a.Skills[2])+Units.Mul(150,a.Skills[0])-75,150,900)?1:0;
            Emit("Reserved",a.Id,c.Target,id,c.Def.Id);return true;
        }
        void ReleaseSocialClaimFor(Agent a)
        {
            var claim=Claims.Find(x=>x.Resource==10000+a.Id);if(claim!=null&&claim.Actor!=a.Id){var owner=Agent(claim.Actor);if(owner!=null)Cancel(owner,"recipient emergency");}
        }
        void Advance(Agent a)
        {
            var x=a.Action;var c=x.Candidate;
            foreach(var claim in Claims)if(claim.Action==x.Id&&claim.Resource<1000){var o=Item(claim.Resource);if(o!=null&&o.Version!=claim.Version){Cancel(a,"target version changed");return;}}
            if(x.Stage==Stage.Reserved)x.Stage=Stage.Navigate;
            if(Tick-x.LastHeartbeat>=20){foreach(var claim in Claims)if(claim.Action==x.Id)claim.Expires=Tick+80;x.LastHeartbeat=Tick;}
            if(x.Stage==Stage.Navigate)
            {
                if(x.PathIndex<c.Path.Length)
                {
                    if(Blocked[c.Path[x.PathIndex]]){PathFailures++;Cancel(a,"path blocked");a.Cooldowns[c.Def.Family]=Tick+120;return;}
                    if(++x.MoveTick>=2){x.MoveTick=0;a.Cell=c.Path[x.PathIndex++];if(x.Carrying)Item(Construction.Component).Cell=a.Cell;}return;
                }
                if(c.Def.Family=="Deliver"&&!x.Carrying)
                {
                    var item=Item(Construction.Component);item.Ownership=Ownership.CarriedByAgent;item.Owner=a.Id;item.Version++;RenewVersion(x.Id,item);x.Carrying=true;Construction.Stage=1;
                    c.Path=Grid.Path(a.Cell,HabitatLayout.Approach(a.Cell,Construction.Cell,Blocked),Blocked);x.PathIndex=0;if(c.Path==null){Cancel(a,"delivery unreachable");return;}Emit("Carry",a.Id,item.Id,x.Id,"component");return;
                }
                x.Stage=Stage.Perform;Emit("Perform",a.Id,c.Target,x.Id,c.Def.Id);
                if(c.Def.Family=="Expedition")
                {
                    a.Offstage=true;var tr=new ExpeditionRecord{Id=NextId++,Actor=a.Id,Departure=Tick,Return=Tick+c.Duration-1,Outcome=Expeditions.Below(1000)<Units.Clamp(450+Units.Mul(350,a.Skills[1])+Units.Mul(100,a.Traits[0])-45,350,900)?new[]{"bead","clip","card","spool"}[Expeditions.Below(4)]:"none"};Trips.Add(tr);Emit("Departed",a.Id,109,x.Id,"stored outcome="+tr.Outcome);
                    // Exit is not monopolized while offstage. Actor claim remains until return.
                    Claims.RemoveAll(cl=>cl.Action==x.Id&&cl.Resource!=10000+a.Id);
                }
            }
            if(x.Stage!=Stage.Perform)return;
            if(c.Def.Family=="Assemble"&&++x.WorkCheckpoint>=20){ApplyWork(a,x.WorkCheckpoint);x.WorkCheckpoint=0;Construction.Contributors.Add(a.Id);Emit("WorkCheckpoint",a.Id,200,x.Id,Construction.Progress.ToString());}
            if(--x.Remaining>0)return;
            x.Stage=Stage.Commit;Commit(a);
        }
        void RenewVersion(long action,Item item){foreach(var cl in Claims)if(cl.Action==action&&cl.Resource==item.Id)cl.Version=item.Version;}
        void Commit(Agent a)
        {
            var x=a.Action;var c=x.Candidate;var d=c.Def;
            foreach(long resource in c.Resources)if(!(d.Family=="Expedition"&&resource==109)&&!Claims.Exists(cl=>cl.Resource==resource&&cl.Action==x.Id)){Cancel(a,"lost claim at commit");return;}
            if(d.Family=="Eat"){bool fromStore=c.Target==100||d.Target=="dish";if((fromStore?Store:Source)<=0){Cancel(a,"food depleted");return;}if(fromStore)Store--;else Source--;Consumed++;}
            if(d.Family=="Gather")
            {
                if(x.CarriedFood==0){if(Source<=0||Store>=4){Cancel(a,"source depleted or store sufficient");return;}int take=Math.Min(4-Store,Math.Min(4,Source));Source-=take;x.CarriedFood=take;c.Path=Grid.Path(a.Cell,HabitatLayout.Approach(a.Cell,HabitatLayout.Store,Blocked),Blocked);x.PathIndex=0;x.MoveTick=0;x.Remaining=8;if(c.Path==null){Cancel(a,"store unreachable");return;}x.Stage=Stage.Navigate;Emit("CarryFood",a.Id,101,x.Id,"servings "+take);return;}
                Store+=x.CarriedFood;Emit("Deposit",a.Id,100,x.Id,"food "+x.CarriedFood);x.CarriedFood=0;
            }
            if(d.Family=="Maintain")Shelter=1000;
            if(d.Family=="Deliver")
            {
                var item=Item(Construction.Component);if(!x.Carrying||item.Owner!=a.Id){Cancel(a,"carried ownership mismatch");return;}item.Cell=Construction.Cell;item.Ownership=Ownership.AtSlot;item.Owner=0;item.Version++;Construction.Stage=2;Construction.Sponsor=Construction.Sponsor==0?a.Id:Construction.Sponsor;Construction.Contributors.Add(a.Id);Emit("Staged",a.Id,item.Id,x.Id,"cap for dish/table");
            }
            if(d.Family=="Assemble")
            {
                var item=Item(Construction.Component);if(Construction.Stage!=2||item.Ownership!=Ownership.AtSlot){Cancel(a,"project state mismatch");return;}
                ApplyWork(a,x.WorkCheckpoint);x.WorkCheckpoint=0;if(Construction.Progress<Construction.RequiredWork){x.Remaining=1;x.Stage=Stage.Perform;return;}
                item.Ownership=Ownership.InstalledInProject;item.Owner=200;item.Version++;Construction.Stage=3;Construction.Contributors.Add(a.Id);CompletedProjects++;Emit("ProjectComplete",a.Id,200,x.Id,"cap dish/table, intact cap installed");
            }
            if(d.Family=="Experiment"){if(x.LockedOutcome==1){a.KnownUses.Add("clip-hook");a.ExperimentFailures=0;}else a.ExperimentFailures++;Emit("Experiment",a.Id,c.Target,x.Id,a.KnownUses.Contains("clip-hook")?"discovered clip-hook":"attempt failed");}
            if(d.Family=="Expedition")
            {
                var tr=Trips.FindLast(t=>t.Actor==a.Id&&!t.Committed&&!t.Cancelled);if(tr==null||tr.Return>Tick){Cancel(a,"trip timing mismatch");return;}tr.Committed=true;a.Offstage=false;
                if(tr.Outcome!="none"&&Items.Count<24){Items.Add(new Item{Id=NextId++,Kind=tr.Outcome,Cell=HabitatLayout.Exit});a.Perceived.Add(Items[Items.Count-1].Id);}
                Emit("Returned",a.Id,109,x.Id,tr.Outcome);
            }
            if(d.Family=="Relax"&&!HasCompany(a,a.Cell)){a.Cooldowns[d.Family]=Tick+80;Cancel(a,"company left common area");return;}
            if(d.Family=="Practice")Emit("Practiced",a.Id,c.Target,x.Id,"thread craft");
            if(d.Family=="Decorate"){var card=Item(c.Target);card.Decoration=1;card.Version++;RenewVersion(x.Id,card);Emit("Decorated",a.Id,card.Id,x.Id,"existing card folded and arranged");}
            if(d.Family=="Tend"){BedUntidy[(int)(c.Target-1000)]=false;Emit("Tended",a.Id,c.Target,x.Id,"bedding straightened");}
            if(d.Family=="Rest"&&c.Target>=1000&&c.Target<1000+Agents.Count)BedUntidy[(int)(c.Target-1000)]=true;
            AuditEnd(a,x,true);ExperienceOutcome(a,x);
            if(d.ReliefNeed>=0)a.Needs[d.ReliefNeed]=Units.Clamp(a.Needs[d.ReliefNeed]+Utility.ExpectedRelief(a.Needs[d.ReliefNeed],d.ReliefNeed,d.Relief));
            if(d.SecondaryNeed>=0)a.Needs[d.SecondaryNeed]=Units.Clamp(a.Needs[d.SecondaryNeed]+Utility.ExpectedRelief(a.Needs[d.SecondaryNeed],d.SecondaryNeed,d.SecondaryRelief));
            if(d.Family=="Chat"){var other=Agent(c.Target);other.Needs[3]=Units.Clamp(other.Needs[3]+220);other.Cooldowns["Chat"]=Tick+80;}
            for(int i=0;i<a.Drives.Length;i++)if(a.Drives[i]==d.Drive)a.Salience[i]=300;
            a.Recent.Add(d.Family);if(a.Recent.Count>6)a.Recent.RemoveAt(0);
            a.Completions[d.Family]=a.Completions.TryGetValue(d.Family,out long n)?n+1:1;a.LastCompleted=Tick;
            if(d.Family=="Chat")a.Cooldowns[d.Family]=Tick+80;
            if(d.Family=="Inspect"||d.Family=="Experiment")a.Cooldowns[d.Family]=Tick+240;
            if(d.Family=="Expedition")a.Cooldowns[d.Family]=Tick+240;
            if(d.Family=="Practice")a.Cooldowns[d.Family]=Tick+240;
            if(d.Family=="Relax")a.Cooldowns[d.Family]=Tick+120;
            x.Stage=Stage.Complete;Emit("Complete",a.Id,c.Target,x.Id,d.Id);Release(x.Id);a.Action=null;
            // Old trips are summarized after a bounded recent record window.
            if(Trips.Count>32)Trips.RemoveAt(0);
        }
        public void Cancel(Agent a,string reason)
        {
            var x=a.Action;if(x==null)return;
            if(x.CarriedFood>0){Source+=x.CarriedFood;Emit("FoodSafeReturn",a.Id,101,x.Id,x.CarriedFood.ToString());x.CarriedFood=0;}
            if(x.Carrying){var item=Item(Construction.Component);item.Cell=a.Cell;item.Owner=0;item.Ownership=Ownership.AtSlot;item.Version++;Construction.Stage=0;}
            if(a.Offstage){a.Offstage=false;a.Cell=HabitatLayout.Exit;var t=Trips.FindLast(q=>q.Actor==a.Id&&!q.Committed&&!q.Cancelled);if(t!=null)t.Cancelled=true;}
            AuditEnd(a,x,false);x.Stage=Stage.Interrupted;Emit("Interrupted",a.Id,x.Candidate.Target,x.Id,reason);Release(x.Id);a.Action=null;
        }
        void Release(long action){Claims.RemoveAll(c=>c.Action==action);foreach(var t in Tasks)if(t.Claim==action)t.Claim=0;}
        void ApplyWork(Agent a,int ticks){long work=checked((long)ticks*(1000+a.Skills[0]/4)+Construction.WorkResidual);Construction.Progress=Math.Min(Construction.RequiredWork,Construction.Progress+(int)(work/1000));Construction.WorkResidual=(int)(work%1000);}
        void GenerateTasks()
        {
            foreach(var t in Tasks)t.Valid=false;
            if(Store<4&&Source>0)Task("Gather",101,0,900,850);
            if(Shelter<750)Task("Maintain",103,0,850,800);
            // Optional work pauses when communal essentials need attention.
            if(Store>=4&&Shelter>=750){if(Construction.Stage==0)Task("Deliver",200,0,750,700);else if(Construction.Stage==1)Task("Deliver",200,0,750,700);else if(Construction.Stage==2)Task("Assemble",200,2,800,800);for(int i=0;i<Agents.Count;i++)if(BedUntidy[i])Task("Tend",1000+i,0,350,450);}
            Tasks.RemoveAll(t=>!t.Valid&&t.Claim==0);
            if(Tasks.Count>48)throw new InvalidOperationException("Task cap");
        }
        void Task(string kind,long target,int stage,int urgency,int benefit)
        {
            string key=kind+":"+target+":"+stage;var t=Tasks.Find(q=>q.Key==key);if(t==null){t=new TaskRecord{Id=NextId++,Kind=kind,Target=target,Key=key};Tasks.Add(t);}t.Valid=true;t.Urgency=urgency;t.Benefit=benefit;
        }
        void Emit(string kind,long actor,long target,long cause,string detail)
        {
            var e=new EventRecord(++EventSequence,Tick,kind,actor,target,cause,detail);Events.Add(e);if(Events.Count>512)Events.RemoveAt(0);
            // Cheap ordered rolling digest, independent of bounded diagnostic retention. FNV-1a 64.
            foreach(char ch in e.ToString()){eventHash^=ch;eventHash=unchecked(eventHash*1099511628211UL);}EventDigest=eventHash.ToString("x16");
        }
        ulong eventHash=14695981039346656037UL;
        public void Validate()
        {
            if(Store<0||Source<0||FoodInitial+Produced!=Store+Source+CarriedFood+Consumed+RetiredFood)throw new InvalidOperationException("Food ledger at "+Tick);
            var resources=new HashSet<long>();foreach(var c in Claims){if(!resources.Add(c.Resource)||!Agents.Exists(a=>a.Id==c.Actor&&a.Action!=null&&a.Action.Id==c.Action))throw new InvalidOperationException("Claim integrity");}
            var ids=new HashSet<long>();foreach(var a in Agents){if(!ids.Add(a.Id)||a.Cell<0||a.Cell>=Grid.Count)throw new InvalidOperationException("Agent identity/location");foreach(int n in a.Needs)if(n<0||n>1000)throw new InvalidOperationException("Need range");}
            foreach(var o in Items){if(!ids.Add(o.Id)||o.Quantity<=0)throw new InvalidOperationException("Object identity");if(o.Ownership==Ownership.CarriedByAgent&&!Agents.Exists(a=>a.Id==o.Owner&&a.Action!=null&&a.Action.Carrying))throw new InvalidOperationException("Orphan carry");if(o.Ownership==Ownership.InstalledInProject&&(o.Owner!=200||Construction.Stage!=3))throw new InvalidOperationException("Installed ownership");}
            var keys=new HashSet<string>(StringComparer.Ordinal);foreach(var t in Tasks)if(!keys.Add(t.Key))throw new InvalidOperationException("Duplicate task");
            ValidatePoints();
        }
        public string CanonicalState()
        {
            var b=new StringBuilder();b.Append(Policy==SocialPolicy.Original?"b2.0":CoreVersion).Append('|').Append(CalmPresenceCell).Append('|').Append(ExperienceSequence).Append('|').Append(Catalog.SourceHash).Append('|').Append(Seed).Append('|').Append(Tick).Append('|').Append(NextId).Append('|').Append(LastCommand).Append('|').Append(Rotation).Append('|').Append(ThreatUntil).Append('|').Append(Store).Append('|').Append(Source).Append('|').Append(Produced).Append('|').Append(Consumed).Append('|').Append(RetiredFood).Append('|').Append(Shelter).Append('|').Append(Fallbacks);
            foreach(var r in new[]{Choice,Expeditions,Discovery,Demographics,Offline})b.Append('|').Append(r.State).Append(':').Append(r.Increment);
            for(int i=0;i<Blocked.Length;i++)if(Blocked[i])b.Append("|blocked:").Append(i);
            b.Append("|beds:");foreach(bool untidy in BedUntidy)b.Append(untidy?'1':'0');
            foreach(var a in Agents){b.Append("|a:").Append(a.Id).Append(':').Append(a.Name).Append(':').Append(a.ExperimentFailures).Append(':').Append(a.Cell).Append(':').Append(a.Emergency).Append(':').Append(a.Offstage);foreach(int[] array in new[]{a.Needs,a.Residuals,a.Traits,a.Skills,a.Salience,a.ValueWeights,a.PreferenceWeights})foreach(int n in array)b.Append(':').Append(n);foreach(string d in a.Values)b.Append(':').Append(d);foreach(string d in a.PreferenceTags)b.Append(':').Append(d);foreach(string d in a.Drives)b.Append(':').Append(d);foreach(var n in a.KnownUses)b.Append(":k").Append(n);foreach(var n in a.Perceived)b.Append(":p").Append(n);foreach(var n in a.Cooldowns)b.Append(':').Append(n.Key).Append('=').Append(n.Value);foreach(var n in a.Recent)b.Append(':').Append(n);if(a.Action!=null){var x=a.Action;b.Append(":x").Append(x.Id).Append(':').Append(x.Candidate.Key).Append(':').Append(x.LockedOutcome).Append(':').Append(x.Start).Append(':').Append(x.Candidate.TargetVersion).Append(':').Append(x.Candidate.Task).Append(':').Append(x.Candidate.Duration).Append(':').Append(x.Stage).Append(':').Append(x.PathIndex).Append(':').Append(x.MoveTick).Append(':').Append(x.Remaining).Append(':').Append(x.WorkCheckpoint).Append(':').Append(x.Carrying).Append(':').Append(x.CarriedFood).Append(':').Append(x.LastHeartbeat);foreach(int cell in x.Candidate.Path)b.Append(':').Append(cell);}}
            foreach(var a in Agents)a.Life.Append(b);
            foreach(var o in Items)b.Append("|o:").Append(o.Id).Append(':').Append(o.Kind).Append(':').Append(o.Cell).Append(':').Append(o.Version).Append(':').Append(o.Ownership).Append(':').Append(o.Owner).Append(':').Append(o.Quantity).Append(':').Append(o.Decoration);
            foreach(var c in Claims)b.Append("|c:").Append(c.Resource).Append(':').Append(c.Actor).Append(':').Append(c.Action).Append(':').Append(c.Expires).Append(':').Append(c.Version);
            foreach(var t in Tasks)b.Append("|t:").Append(t.Id).Append(':').Append(t.Key).Append(':').Append(t.Claim).Append(':').Append(t.Urgency).Append(':').Append(t.Valid);
            b.Append("|project:").Append(Construction.Stage).Append(':').Append(Construction.Progress).Append(':').Append(Construction.WorkResidual).Append(':').Append(Construction.Sponsor);foreach(long id in Construction.Contributors)b.Append(':').Append(id);
            foreach(var t in Trips)b.Append("|trip:").Append(t.Id).Append(':').Append(t.Actor).Append(':').Append(t.Departure).Append(':').Append(t.Return).Append(':').Append(t.Outcome).Append(':').Append(t.Committed).Append(':').Append(t.Cancelled);
            foreach(var c in pending){b.Append("|cmd:").Append(c.Sequence).Append(':').Append(c.Tick).Append(':').Append(c.Kind).Append(':').Append(c.Target);if(c.Kind==LabCommandKind.Point)b.Append(':').Append(c.Referent).Append(':').Append(c.ReferentVersion);}
            AppendSocial(b);AppendPoints(b);AppendPerception(b);AppendInterpretation(b);AppendWillingness(b);AppendResponse(b);return b.ToString();
        }
        public string CanonicalHash()=>Units.Hash(CanonicalState());
    }
}
