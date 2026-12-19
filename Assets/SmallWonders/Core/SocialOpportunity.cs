namespace SmallWonders.Core
{
    public enum SocialPolicy { Original, Remember, OpenIdle, Combined, Selection }
    public sealed partial class Simulation
    {
        public SocialPolicy Policy { get; internal set; }=SocialPolicy.OpenIdle;
#if !UNITY_5_3_OR_NEWER
        internal string Experiment="";
        bool LabIgnore(string name)=>Experiment==name;
#else
        const string Experiment="";
        bool LabIgnore(string name)=>false;
#endif
        void AppendSocial(System.Text.StringBuilder b)
        {
            if(Policy==SocialPolicy.Original)return;
            b.Append("|social:").Append(Policy);
            foreach(var a in Agents)
            {
                var l=a.Life;
                b.Append('|').Append(l.Companion).Append(':').Append(l.SocialUntil).Append(':').Append(l.PauseUntil)
                    .Append(':').Append(l.RefusedBy).Append(':').Append(l.RetryAfter);
            }
        }
        bool Retains=>Policy==SocialPolicy.Remember||Policy==SocialPolicy.Combined;
        bool Busy(Agent b)=>b.Action!=null&&!CanLeaveIdle(b);
        bool CanLeaveIdle(Agent b)=>(Policy==SocialPolicy.OpenIdle||Policy==SocialPolicy.Combined)
            &&b.Action?.Candidate.Def.Family=="Idle"&&Tick-b.Action.Start>=8;

        static bool Cooling(Agent a,long now)=>a.Cooldowns.TryGetValue("Chat",out var end)&&now<end;
        bool Willing(Agent a,Agent b)
        {
            if(b.Needs[0]<250||b.Needs[1]<250||b.Needs[3]>950||b.Life.Bonds[a.Id].Affinity< -500)return false;
            // Giving up a fallback requires some interest from the recipient.
            return b.Action==null||b.Needs[3]<=500+b.Traits[1]/2;
        }
        void Reconsider(Agent a,int emergency)
        {
            if(!Retains)return;
            var l=a.Life;
            if(emergency>=0||a.Offstage||a.Needs[3]>=500||Cooling(a,Tick)||Tick>=l.SocialUntil)
                l.Companion=0;
        }
        void RememberBusy(Agent a)
        {
            if(!Retains||a.Life.Companion!=0||a.Needs[3]>=500||Cooling(a,Tick)||a.Life.PauseUntil>Tick)return;
            Agent best=null;
            foreach(var b in Agents)
            {
                if(b==a||b.Action==null||b.Offstage||!Visible(a,b.Cell,5)||a.Life.Bonds[b.Id].Affinity< -500)continue;
                if(best==null||a.Life.Bonds[b.Id].Affinity>a.Life.Bonds[best.Id].Affinity)best=b;
            }
            if(best==null)return;
            a.Life.Companion=best.Id;
            a.Life.SocialUntil=Tick+720;
            a.Life.PauseUntil=Tick+800;
        }
        bool Interested(Agent a,Definition d,long target)=>d.Family=="Chat"&&a.Needs[3]<500&&
            (Policy==SocialPolicy.Selection||Retains&&a.Life.Companion==target&&Tick<a.Life.SocialUntil);
        bool Consent(Agent a,Candidate c)
        {
            var b=Agent(c.Target);
            if(b==null||a==b||b.Emergency>=0&&b.Needs[b.Emergency]<420||a.Offstage||b.Offstage||ThreatUntil>Tick||a.Needs[0]<180||a.Needs[1]<150||
                Busy(b)||Cooling(a,Tick)||Cooling(b,Tick)||!Visible(a,b.Cell,5)||Grid.Distance(c.Cell,b.Cell)>1||
                a.Life.RefusedBy==b.Id&&Tick<a.Life.RetryAfter)return false;
            if(Willing(a,b))return true;
            a.Life.RefusedBy=b.Id;a.Life.RetryAfter=Tick+240;
            a.Life.Companion=0;a.Life.PauseUntil=Tick+240;
            AuditRefusal(a);return false;
        }
        partial void AuditRefusal(Agent a);
    }
}
