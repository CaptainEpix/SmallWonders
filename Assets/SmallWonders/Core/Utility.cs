using System;
using System.Collections.Generic;
namespace SmallWonders.Core
{
    public static class Utility
    {
        public const int Temperature=90;
        // Versioned exp(-delta/.09), delta=0..250 at .01 increments, scale 10000.
        public static readonly int[] ExpWeights={10000,8948,8007,7165,6412,5738,5134,4594,4111,3679,3292,2946,2636,2359,2111,1889,1690,1512,1353,1211,1084,970,867,776,695,622};
        public static int NeedTerm(int[] needs,int need,int relief)
        {
            if(need<0)return 0;int deficit=1000-needs[need];return Units.Clamp(2*Units.Mul(Units.Mul(deficit,deficit),Math.Min(deficit,relief)));
        }
        // B1.1 stimulation has diminishing returns. Other needs retain their additive contract.
        // Planning and successful execution use this same integer rule; no passive need floor.
        public static int ExpectedRelief(int current,int need,int authored)=>need==5?Units.Mul(authored,1000-current):authored;
        public static readonly string[] Skills={"craft","forage","ingenuity","social","athletics","care"};
        public static int Skill(Agent a,string skill){int i=Array.IndexOf(Skills,skill);return i<0?0:a.Skills[i];}
        public static Score Evaluate(Agent a,Definition d,int travelTicks,int urgency,bool sameIntention=false,long target=0,string experiment="")
        {
            var s=new Score { N=NeedTerm(a.Needs,d.ReliefNeed,d.ReliefNeed<0?0:ExpectedRelief(a.Needs[d.ReliefNeed],d.ReliefNeed,d.Relief)),K=Skill(a,d.Skill),R=Units.Mul(d.Risk,1000-a.Traits[0]/2),E=Units.Clamp(Units.Div((long)travelTicks*1000,80)+Units.Div((long)d.Ticks*1000,240)),H=sameIntention?1000:0 };
            s.N=Units.Clamp(s.N+NeedTerm(a.Needs,d.SecondaryNeed,d.SecondaryNeed<0?0:ExpectedRelief(a.Needs[d.SecondaryNeed],d.SecondaryNeed,d.SecondaryRelief)));
            for(int i=0;i<a.Drives.Length;i++)if(a.Drives[i]==d.Drive)s.D=Math.Max(s.D,a.Salience[i]);
            // Personality enters a single corresponding term rather than duplicated score multipliers.
            if(d.Family=="Explore"||d.Family=="Expedition")s.D=Math.Max(s.D,a.Traits[0]);
            if(d.Family=="Experiment"||d.Family=="Inspect")s.D=Math.Max(s.D,a.Traits[2]);
            if(d.Family=="Play")s.D=Math.Max(s.D,a.Traits[3]);
            int totalWeight=0,value=0;for(int i=0;i<a.Values.Length;i++){totalWeight+=a.ValueWeights[i];if(a.Values[i]==d.Value)value+=a.ValueWeights[i]*1000;}s.V=totalWeight==0?0:Units.Div(value,totalWeight);
            int pref=0,count=0;for(int i=0;i<a.PreferenceTags.Length;i++)if(a.PreferenceTags[i]==d.Preference){pref+=a.PreferenceWeights[i];count++;}s.P=count==0?0:pref/count;
            s.C=Units.Mul(Units.Mul(d.Benefit,urgency),250+Units.Mul(750,a.Traits[4]));
            s.S=d.Family=="Chat"||d.Family=="Relax"?2*a.Traits[1]-1000:0;
            if(d.Family=="Quiet")s.S=1000-2*a.Traits[1];
            if(d.Family=="Chat")s.E=Units.Mul(s.E,1000-a.Traits[5]/4);
            int repeat=0;foreach(string f in a.Recent)if(f==d.Family)repeat++;s.Q=Math.Min(1000,Units.Div(repeat*1000L,3));
            a.Life.Adjust(s,d,target,count!=0,experiment);
            int[] w=d.Weights;
            s.Utility=Units.Mul(w[0],s.N)+Units.Mul(w[1],s.D)+Units.Mul(w[2],s.V)+Units.Mul(w[3],s.P)+Units.Mul(w[4],s.K)+Units.Mul(w[5],s.C)+Units.Mul(w[6],s.S)+Units.Mul(w[7],s.H)-Units.Mul(w[8],s.R)-Units.Mul(w[9],s.E)-Units.Mul(w[10],s.Q);
            if(d.Family=="Idle")s.Utility=20;
            return s;
        }
        public static Candidate Select(List<Candidate> candidates,Pcg32 rng,out int draw)
        {
            var eligible=candidates.FindAll(c=>c.Rejection==null);eligible.Sort((a,b)=>{int n=b.Score.Utility.CompareTo(a.Score.Utility);if(n!=0)return n;n=StringComparer.Ordinal.Compare(a.Def.Id,b.Def.Id);return n!=0?n:a.Target.CompareTo(b.Target);});
            if(eligible.Count==0){draw=-1;return null;}int best=eligible[0].Score.Utility;
            if(best<=0){draw=0;return eligible.Find(c=>c.Def.Family=="Idle")??eligible[0];}
            var top=new List<Candidate>();var weights=new List<int>();int sum=0;
            foreach(var c in eligible){int delta=best-c.Score.Utility;if(top.Count==5||delta>250)break;if(c.Score.Utility<0)continue;int index=Math.Min(25,(delta+5)/10);int weight=ExpWeights[index];top.Add(c);weights.Add(weight);sum+=weight;}
            draw=rng.Below(sum);int v=draw;for(int i=0;i<top.Count;i++){v-=weights[i];if(v<0)return top[i];}throw new InvalidOperationException("Categorical selection");
        }
    }
}
