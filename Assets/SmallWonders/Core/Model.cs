using System;
using System.Collections.Generic;
using System.Text;

namespace SmallWonders.Core
{
    [Serializable] public sealed class Agent
    {
        public long Id; public string Name; public int Cell;
        public int[] Needs=new int[6], Residuals=new int[6], Traits, Skills;
        public string[] Drives, Values, PreferenceTags;
        public int[] ValueWeights, PreferenceWeights, Salience=new[]{300,300};
        public readonly SortedSet<string> KnownUses=new SortedSet<string>(StringComparer.Ordinal);
        public readonly SortedSet<long> Perceived=new SortedSet<long>();
        public readonly SortedDictionary<string,long> Cooldowns=new SortedDictionary<string,long>(StringComparer.Ordinal);
        public readonly List<string> Recent=new List<string>();
        public readonly SortedDictionary<string,long> Completions=new SortedDictionary<string,long>(StringComparer.Ordinal), TimeByFamily=new SortedDictionary<string,long>(StringComparer.Ordinal);
        public long CriticalFoodTicks,CriticalRestTicks,LongestCriticalFood,LongestCriticalRest,FoodEpisode,RestEpisode,LastCompleted;
        public int Emergency=-1; public ActionState Action;
        public List<Candidate> Candidates=new List<Candidate>();
        public string Decision="not yet scheduled";
        public bool Offstage;
        public int ExperimentFailures;
        public Experience Life=new Experience();
        public int CandidateOmitted; // Diagnostic only; not used by future decisions.
    }
    [Serializable] public sealed class Item
    {
        public long Id; public string Kind; public int Cell,Version,Quantity=1,Decoration;
        public Ownership Ownership; public long Owner;
    }
    [Serializable] public sealed class Claim
    {
        public long Resource,Action,Actor,Expires; public int Version;
    }
    [Serializable] public sealed class TaskRecord
    {
        public long Id; public string Kind,Key; public long Target,Claim; public int Urgency,Benefit; public bool Valid;
    }
    [Serializable] public sealed class Project
    {
        public long Id=200; public int Cell=HabitatLayout.Project,Progress,RequiredWork=48,WorkResidual;
        public long Component=108, Sponsor;
        public int Stage; // 0 loose, 1 carried, 2 staged, 3 complete
        public readonly SortedSet<long> Contributors=new SortedSet<long>();
    }
    [Serializable] public sealed class ExpeditionRecord
    {
        public long Id,Actor,Departure,Return; public string Outcome; public bool Committed,Cancelled;
    }
    [Serializable] public sealed class Score
    {
        public int N,D,V,P,K,C,S,H,R,E,Q,Utility;
        public override string ToString()=> $"U={Utility} N={N} D={D} V={V} P={P} K={K} C={C} S={S} H={H} R={R} E={E} Q={Q}";
    }
    [Serializable] public sealed class Candidate
    {
        public Definition Def; public long Target,Task; public int Cell,TargetVersion,Duration; public int[] Path;
        public Score Score; public string Rejection;
        public string Key=>Def.Id+":"+Target;
        public long[] Resources;
    }
    [Serializable] public sealed class ActionState
    {
        public long Id; public Candidate Candidate; public Stage Stage; public int PathIndex,MoveTick,Remaining,WorkCheckpoint;
        public long Start,LastHeartbeat; public bool Carrying;
        public int LockedOutcome;
        public int CarriedFood;
    }
    public sealed class EventRecord
    {
        public readonly long Sequence,Tick,Actor,Target,Cause; public readonly string Kind,Detail;
        public EventRecord(long sequence,long tick,string kind,long actor,long target,long cause,string detail){Sequence=sequence;Tick=tick;Kind=kind;Actor=actor;Target=target;Cause=cause;Detail=detail;}
        public override string ToString()=> $"{Sequence}|{Tick}|{Kind}|{Actor}|{Target}|{Cause}|{Detail}";
    }
    // Developer kinds are inspector injection. Point (SW-C01b) is the first player (giant) command; append
    // new kinds only at the end so serialized traces keep their meaning. See GiantPoint.cs.
    public enum LabCommandKind { Interrupt, RemoveLooseObject, BlockCell, UnblockCell, Shortage, Threat, Point }
    [Serializable] public sealed class LabCommand
    {
        public long Sequence,Tick,Target; public LabCommandKind Kind;
        // Point only: Target is the intended recipient resident, Referent the habitat object and
        // ReferentVersion the object version the player saw when submitting. Zero for developer kinds.
        public long Referent; public int ReferentVersion;
    }
    [Serializable] public sealed class CommandTrace
    {
        public string CoreVersion,Definitions,ExpectedHash;
        public ulong Seed;public long Ticks;public LabCommand[] Commands;
    }
    public sealed class AgentView
    {
        public readonly long Id; public readonly string Name,Family,Stage; public readonly int Cell; readonly int[] needs;
        public int Need(int i)=>needs[i];
        public AgentView(Agent a){Id=a.Id;Name=a.Name;Cell=a.Cell;Family=a.Action?.Candidate.Def.Family??"Idle";Stage=a.Action?.Stage.ToString()??"Idle";needs=(int[])a.Needs.Clone();}
    }
    public sealed class WorldSnapshot
    {
        public readonly long Tick; public readonly string Hash; readonly AgentView[] agents;
        public int Count=>agents.Length; public AgentView Agent(int i)=>agents[i];
        public WorldSnapshot(Simulation s){Tick=s.Tick;Hash=s.CanonicalHash();agents=s.Agents.ConvertAll(a=>new AgentView(a)).ToArray();}
    }
    public static class Grid
    {
        public const int Width=16,Height=12,Count=Width*Height;
        public static int Distance(int a,int b)=>Math.Abs(a%Width-b%Width)+Math.Abs(a/Width-b/Width);
        // Fixed neighbor ordering: north, east, south, west. Transit cells may be shared.
        public static int[] Path(int start,int goal,bool[] blocked)
        {
            if(start<0||start>=Count||goal<0||goal>=Count||blocked[start]||blocked[goal]) return null;
            var parent=new int[Count];for(int i=0;i<Count;i++)parent[i]=-1;
            var queue=new int[Count];int head=0,tail=0;queue[tail++]=start;parent[start]=start;
            while(head<tail&&parent[goal]<0){int c=queue[head++],x=c%Width,y=c/Width;int[] next={y>0?c-Width:-1,x<Width-1?c+1:-1,y<Height-1?c+Width:-1,x>0?c-1:-1};foreach(int n in next)if(n>=0&&!blocked[n]&&parent[n]<0){parent[n]=c;queue[tail++]=n;}}
            if(parent[goal]<0)return null;var result=new List<int>();for(int c=goal;c!=start;c=parent[c])result.Add(c);result.Reverse();return result.ToArray();
        }
    }
    public static class Profiles
    {
        public static Agent Create(Catalog catalog,int profile,long id,Pcg32 rng)
        {
            var p=catalog.Profiles[profile%catalog.Profiles.Count];var a=new Agent{Id=id,Name=p.Name+(id>4?" "+id:""),Cell=82+(int)(id%4),Traits=(int[])p.Traits.Clone(),Skills=(int[])p.Skills.Clone(),Drives=(string[])p.Drives.Clone(),Values=(string[])p.Values.Clone(),ValueWeights=(int[])p.ValueWeights.Clone(),PreferenceTags=(string[])p.Preferences.Clone(),PreferenceWeights=(int[])p.PreferenceWeights.Clone()};
            a.Life.InitialSkills=(int[])a.Skills.Clone();
            for(int i=0;i<6;i++)a.Needs[i]=650+rng.Below(251);
            foreach(string k in new[]{"eat","sharedmeal","nap","sleep","refuge","observe","explore","inspect","admire","play","chat","gather","maintain","deliver","assemble","expedition","idle","practice","decorate","tend","relax","quiet-sit"})a.KnownUses.Add(k);
            for(long k=100;k<=114;k++)a.Perceived.Add(k);return a;
        }
    }
}
