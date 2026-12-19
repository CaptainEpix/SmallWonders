using System;
namespace SmallWonders.Core
{
    public sealed partial class Simulation
    {
        public bool Visible(Agent viewer,int cell,int radius)
        {
            if(viewer.Offstage||viewer.Action?.Candidate.Def.Family=="Rest"&&viewer.Action.Stage==Stage.Perform||
                cell<0||cell>=Grid.Count||Grid.Distance(viewer.Cell,cell)>radius)return false;
            int x=viewer.Cell%Grid.Width,y=viewer.Cell/Grid.Width;
            int dx=cell%Grid.Width-x,dy=cell/Grid.Width-y,n=Math.Max(Math.Abs(dx),Math.Abs(dy));
            for(int i=1;i<=n;i++)
                if(Blocked[x+Units.Div(dx*i,n)+(y+Units.Div(dy*i,n))*Grid.Width])return false;
            return true;
        }

        // Optional lab stimulus. No inferred presence from the camera or from elapsed wall time.
        public long ExperienceSequence;
        public int CalmPresenceCell=-1;
        void PerceivePresence(Agent a)
        {
            var life=a.Life;
            if(Tick<life.NextExposure||!Visible(a,CalmPresenceCell,5)||ThreatUntil>Tick){life.CalmTicks=0;return;}
            if(++life.CalmTicks<80)return;
            life.NextExposure=Tick+240;life.CalmTicks=0;
            life.Familiarity=Experience.Toward(life.Familiarity,1000,60);
            life.Safety=Experience.Toward(life.Safety,900,25);
            if(life.Familiarity==60)
            {
                Emit("FirstContact",a.Id,0,0,"calm presence");
                life.Remember(new Episode{Id=++ExperienceSequence,Tick=Tick,Actor=a.Id,Use="first contact",Valence=400,Salience=700,Highlight=true});
                life.Feel(Affect.Curious,500,Tick,"first contact",0);
            }
        }
        void ExperienceOutcome(Agent actor,ActionState action)
        {
            var c=action.Candidate;var d=c.Def;
            if(d.Family=="Idle")return;
            bool success=d.Family=="Experiment"?action.LockedOutcome==1:
                d.Family!="Expedition"||Trips.FindLast(t=>t.Actor==actor.Id).Outcome!="none";
            bool milestone=d.Family=="Assemble"||d.Family=="Experiment"&&success;
            int skill=Array.IndexOf(Utility.Skills,d.Skill);
            if(skill>=0&&d.Challenge>0)
            {
                int challenge=success?d.Challenge:d.Challenge/2;
                actor.Skills[skill]=Units.Clamp(actor.Skills[skill]+Units.Div(12L*challenge*(1000-actor.Skills[skill]),1000000));
            }
            Emit("Outcome",actor.Id,c.Target,action.Id,d.Id+(success?" succeeded":" failed"));
            long id=++ExperienceSequence;
            foreach(var observer in Agents)
            {
                bool participant=observer==actor||d.Family=="Chat"&&observer.Id==c.Target;
                if(!participant)
                {
                    if(!milestone&&d.Family!="Practice"&&d.Family!="Experiment"&&d.Family!="Decorate")continue;
                    if(!Visible(observer,actor.Cell,5))continue;
                    if(!Visible(observer,actor.Cell,3))
                    {
                        observer.Life.Feel(Affect.Curious,300,Tick,d.Id,actor.Id);
                        continue;
                    }
                    if(d.Family=="Experiment"&&success&&!observer.KnownUses.Contains("clip-hook"))
                    {
                        observer.Life.ObservedUses++;
                        if(Discovery.Below(1000)<300+Math.Max(observer.Skills[2],observer.Skills[3])/2)
                        {
                            observer.KnownUses.Add("clip-hook");observer.Life.Discoveries++;
                            Emit("ObservedDiscovery",observer.Id,c.Target,id,"clip-hook");
                        }
                    }
                }
                observer.Life.Appraise(observer,actor,c,Tick,id,success,!participant,milestone);
            }
        }
    }
}
