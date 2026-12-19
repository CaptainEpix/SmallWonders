using System;
using System.Collections.Generic;
using System.Text;

namespace SmallWonders.Core
{
    public enum Affect { Content, Curious, Joyful, Anxious, Irritated, Sad }
    public sealed class Bond
    {
        public int Familiarity, Affinity, Support=500;
    }
    public sealed class Episode
    {
        public long Id, Tick, Actor, Target;
        public string Use;
        public int Valence, Salience;
        public bool Highlight, Witness;
        public int Strength(long now) => Salience >> (int)Math.Min(30,(now-Tick)/(Units.CycleTicks*(Highlight?30:3)));
    }
    public sealed class Evidence
    {
        public int Value, Count;
        public long Last;
    }
    public sealed class Experience
    {
        public List<Episode> Memories=new List<Episode>(32);
        public List<EvidenceTag> Tastes=new List<EvidenceTag>(), Expectations=new List<EvidenceTag>();
        public sealed class EvidenceTag
        {
            public string Tag;
            public Evidence Data=new Evidence();
        }
        public Bond[] Bonds=Array.ConvertAll(new int[9],_=>new Bond());
        public int[] InitialSkills, Offset=new int[6], Samples=new int[6], Sum=new int[6];
        public int Familiarity, Safety=500, Affection=500, Reliability=500, CalmTicks;
        public long Companion,SocialUntil,PauseUntil;
        public long[] RetryAfter=new long[9];
        public long NextExposure, LastEvent, Focus, Until, Onset, IntentUntil;
        public string Cause="", Intention="";
        public Affect Mood;
        public int Peak, Intensity, ObservedUses, Discoveries;
        public static int Toward(int x,int target,int rate)=>Units.Clamp(x+Units.Mul(target-x,rate),-1000,1000);
        public void Advance(long now)
        {
            if(now>=IntentUntil)Intention="";
            if(now>=Until){Mood=Affect.Content;Intensity=0;Focus=0;Cause="";return;}
            Intensity=Units.Div(Peak*(Until-now),Until-Onset);
        }
        public void Feel(Affect mood,int power,long tick,string cause,long focus)
        {
            if(power<Intensity)return;
            Mood=mood;Peak=Intensity=Units.Clamp(power);Onset=tick;Until=tick+40+Peak/5;Cause=cause;Focus=focus;
        }
        public static Evidence Find(List<EvidenceTag> list,string tag)
        {
            foreach(var entry in list)if(entry.Tag==tag)return entry.Data;
            return null;
        }
        static void Learn(List<EvidenceTag> list,int limit,string tag,int v,int rate,long tick)
        {
            var e=Find(list,tag);
            if(e==null)
            {
                if(list.Count==limit)
                {
                    int weakest=0;
                    for(int i=1;i<limit;i++)
                    {
                        var a=list[i].Data;var b=list[weakest].Data;
                        if(Math.Abs(a.Value)<Math.Abs(b.Value)||Math.Abs(a.Value)==Math.Abs(b.Value)&&a.Last<b.Last)weakest=i;
                    }
                    list.RemoveAt(weakest);
                }
                var entry=new EvidenceTag{Tag=tag};list.Add(entry);e=entry.Data;
            }
            e.Value=Toward(e.Value,v,rate);e.Last=tick;e.Count=Math.Min(10000,e.Count+1);
        }
        public void Remember(Episode e)
        {
            if(e.Id<=LastEvent)return;
            LastEvent=e.Id;
            if(!e.Highlight&&e.Salience<250)return;
            int protectedCount=0,weak=-1,oldest=-1;
            for(int i=0;i<Memories.Count;i++)
            {
                var m=Memories[i];
                if(m.Highlight){protectedCount++;if(oldest<0)oldest=i;continue;}
                if(weak<0||m.Strength(e.Tick)<Memories[weak].Strength(e.Tick))weak=i;
            }
            if(e.Highlight&&protectedCount>=8)Memories[oldest].Highlight=false;
            if(Memories.Count==32)
            {
                if(!e.Highlight&&e.Salience<Memories[weak].Strength(e.Tick))return;
                Memories.RemoveAt(weak);
            }
            Memories.Add(e);
        }
        public void Appraise(Agent self,Agent actor,Candidate c,long tick,long id,bool success,bool witness,bool milestone)
        {
            var d=c.Def;
            if(id<=LastEvent)return;
            bool social=d.Family=="Chat";
            long peer=social&&self==actor?c.Target:actor.Id;
            int deficit=d.ReliefNeed<0?0:1000-self.Needs[d.ReliefNeed];
            int fit=0;
            for(int i=0;i<self.Values.Length;i++)if(self.Values[i]==d.Value)fit=self.ValueWeights[i];
            int preference=Find(Tastes,d.Preference)?.Value??0;
            int repeat=0;foreach(var f in self.Recent)if(f==d.Family)repeat++;
            int v=success?Units.Clamp(80+deficit/2+fit/4+preference/5+d.Challenge/3-d.Risk/5-repeat*90,-350,950):-550;
            if(milestone)v=800+fit/5;
            if(social&&!witness)
            {
                var bond=Bonds[peer];
                v=Units.Clamp(v+(self.Traits[1]-500)/2+bond.Affinity/5- Math.Max(0,self.Needs[3]-800),-500,950);
                bond.Familiarity=Toward(bond.Familiarity,1000,80);
                bond.Affinity=Toward(bond.Affinity,v,120);
                bond.Support=Toward(bond.Support,500+v/2,60);
            }
            if(witness)v=v*2/3;
            int salience=Units.Clamp(Math.Abs(v)+(social?120:0)+(milestone?300:0));
            int rate=milestone||salience>=700?160:80;
            Learn(Expectations,48,d.Id,v,witness?rate/2:rate,tick);
            if(!witness)
            {
                Learn(Tastes,24,d.Preference,v,rate,tick);
                int trait=social?1:d.Family=="Experiment"||d.Family=="Inspect"?2:d.Family=="Play"?3:d.Family=="Explore"||d.Family=="Expedition"?0:-1;
                if(trait>=0&&salience>=250)
                {
                    Sum[trait]+=v;
                    if(++Samples[trait]==5)
                    {
                        int target=Units.Mul(Sum[trait]/5,150);
                        Offset[trait]+=Units.Clamp(target-Offset[trait],-20,20);
                        Sum[trait]=Samples[trait]=0;
                    }
                }
                if(Intention==d.Id)Intention="";
                string follow=d.Id=="inspect"?"practice":d.Id=="deliver"?"assemble":d.Id=="explore"?"expedition":d.Id=="experiment"&&!success?"experiment":"";
                if(follow!=""&&(v>=250||!success)){Intention=follow;IntentUntil=tick+720;}
            }
            if(salience>=250||milestone)
            {
                Remember(new Episode{Id=id,Tick=tick,Actor=actor.Id,Target=c.Target,Use=d.Id,Valence=v,Salience=salience,Highlight=milestone,Witness=witness});
                Feel(v<0?(d.Id=="expedition"?Affect.Sad:Affect.Irritated):witness||d.Id=="inspect"?Affect.Curious:v>=450?Affect.Joyful:Affect.Content,salience,tick,d.Id,peer==self.Id?0:peer);
            }
            else LastEvent=id;
        }
        public void Adjust(Score s,Definition d,long target,bool anchor,string experiment)
        {
            var taste=Find(Tastes,d.Preference);
            if(experiment!="taste"&&taste!=null)s.P=anchor?(s.P+ taste.Value)/2:taste.Value;
            var expectation=Find(Expectations,d.Id);
            if(experiment!="taste"&&expectation!=null)
            {
                s.P=(s.P+expectation.Value)/2;
                s.R=Units.Clamp(s.R+Math.Max(0,-expectation.Value)/3);
            }
            if(experiment!="bond"&&d.Family=="Chat"&&target>0&&target<Bonds.Length)
            {
                var bond=Bonds[target];
                s.S=Units.Clamp(s.S+Offset[1]+bond.Affinity/2+(bond.Support-500)/4,-1000,1000);
            }
            int trait=d.Family=="Play"?3:d.Family=="Explore"||d.Family=="Expedition"?0:d.Family=="Inspect"||d.Family=="Experiment"?2:-1;
            if(trait>=0)s.D=Units.Clamp(s.D+Offset[trait]+(Mood==Affect.Curious?Intensity/8:0));
            if(Mood==Affect.Irritated&&d.Id==Cause)s.R=Units.Clamp(s.R+Intensity/5);
        }
        public void Append(StringBuilder b)
        {
            b.Append("|life:").Append(LastEvent).Append(':').Append(Mood).Append(':').Append(Cause).Append(':').Append(Focus).Append(':').Append(Peak).Append(':').Append(Intensity).Append(':').Append(Onset).Append(':').Append(Until).Append(':').Append(Intention).Append(':').Append(IntentUntil).Append(':').Append(ObservedUses).Append(':').Append(Discoveries);
            b.Append(":giant:").Append(Familiarity).Append(':').Append(Safety).Append(':').Append(Affection).Append(':').Append(Reliability).Append(':').Append(CalmTicks).Append(':').Append(NextExposure);
            foreach(var arr in new[]{InitialSkills,Offset,Samples,Sum})foreach(int n in arr)b.Append(':').Append(n);
            foreach(var bond in Bonds)b.Append(":b").Append(bond.Familiarity).Append('/').Append(bond.Affinity).Append('/').Append(bond.Support);
            foreach(var list in new[]{Tastes,Expectations}){b.Append('|');foreach(var e in list)b.Append(':').Append(e.Tag).Append('=').Append(e.Data.Value).Append('/').Append(e.Data.Count).Append('/').Append(e.Data.Last);}
            foreach(var e in Memories)b.Append(":m").Append(e.Id).Append('/').Append(e.Tick).Append('/').Append(e.Actor).Append('/').Append(e.Target).Append('/').Append(e.Use).Append('/').Append(e.Valence).Append('/').Append(e.Salience).Append('/').Append(e.Highlight).Append('/').Append(e.Witness);
        }
    }
}
