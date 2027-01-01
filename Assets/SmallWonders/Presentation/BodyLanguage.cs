using System;
using UnityEngine;
using SmallWonders.Core;
using Grid=SmallWonders.Core.Grid;

namespace SmallWonders.Presentation
{
    public enum LookAt { Ahead, Aside, Resident, Object, Cell, Gesture, AwayFromGesture, Giant }
    public struct Look
    {
        public LookAt Kind; public long Id; public int Cell;
        public float Yaw,Pitch; // Aside only, relative to the chest
        public static Look At(LookAt kind,long id,int cell)=>new Look{Kind=kind,Id=id,Cell=cell};
        public static Look Away(float yaw,float pitch)=>new Look{Kind=LookAt.Aside,Yaw=yaw,Pitch=pitch};
    }
    public sealed class Performance
    {
        public readonly float[] Pose=new float[Expressions.Channels];
        public Look Look;
        public Expression Expression;      // the strongest entry, for inspection and tests
        public CommunicativeIntent? Reply; // the sign being given now, if any
        internal float weight;
        public float this[Channel c]{get=>Pose[(int)c];set=>Pose[(int)c]=value;}
        public void Clear()
        {
            Array.Clear(Pose,0,Pose.Length);
            Look=default;Expression=Expression.Relaxed;Reply=null;weight=.2f;
        }
        public void Show(Expression e,float amount)
        {
            if(amount<=0)return;
            Expressions.Add(Pose,e,amount);
            if(amount>weight){weight=amount;Expression=e;}
        }
    }

    // V04. Chooses where a resident looks and what their face and posture show, from state Core already holds.
    // A pure function of the world at one tick: no transforms, no camera, no frame time, no simulation draws and no
    // writes. Running it twice, late or not at all leaves the simulation unchanged.
    //
    // Limits, on purpose:
    //  - A resident only looks at peers Core says are visible, things they know, their own task or a point they noticed.
    //  - Only a response Core marked as communicated is acted out. A silence is the same short glance every noticed
    //    point gets, then their own business again. Interpretation and willingness are never read here.
    //  - The giant is looked at only while answering them. Never because a camera moved.
    public static class BodyLanguage
    {
        // Points apart, the performance of an ordinary moment.
        public static void Direct(Simulation world,Agent a,HabitatPose pose,float fraction,in Manner m,Performance p)
        {
            p.Clear();
            if(a.Offstage)return;
            double time=world.Tick+Mathf.Clamp01(fraction);
            if(pose==HabitatPose.Sleeping) { p.Show(Expression.Asleep,1);return; }
            Ordinary(world,a,pose,time,m,p);
            var point=Noticed(world,a.Id);
            if(point!=null) Answer(point,time-point.PerceivedTick,m,p);
            for(int i=0;i<(int)Channel.Shrug;i++) p.Pose[i]*=m.Amplitude;
            p[Channel.Smile]+=Mathf.Max(0,m.RestSmile);p[Channel.Frown]+=Mathf.Max(0,-m.RestSmile);
            p[Channel.BrowLeft]+=m.RestBrow;p[Channel.BrowRight]+=m.RestBrow;
            p[Channel.EarLeft]+=m.EarBias;p[Channel.EarRight]-=m.EarBias;
            Expressions.Limit(p.Pose);
        }

        // The latest point this resident noticed, while its glance or sign is still in play.
        static GiantPoint Noticed(Simulation world,long id)
        {
            for(int i=world.Points.Count-1;i>=0;i--)
            {
                var p=world.Points[i];
                if(p.Recipient!=id||p.Perception!=PointPerception.Noticed)continue;
                return world.Tick-p.PerceivedTick<ResidentResponseView.BeatTicks+ResidentResponseView.CueTicks?p:null;
            }
            return null;
        }

        static void Ordinary(Simulation world,Agent a,HabitatPose pose,double time,in Manner m,Performance p)
        {
            var life=a.Life;
            float strength=Mathf.Clamp01((life.Intensity-120)/560f);
            switch(life.Mood)
            {
                case Affect.Curious: p.Show(Expression.Interested,.75f*strength);break;
                case Affect.Joyful: p.Show(Expression.Pleased,.95f*strength);break;
                case Affect.Anxious: p.Show(Expression.Concerned,.9f*strength);break;
                case Affect.Irritated: p.Show(Expression.Displeased,.8f*strength);break;
                case Affect.Sad: p.Show(Expression.Concerned,.55f*strength);p[Channel.Droop]+=.2f*strength;p[Channel.Pitch]+=7*strength;break;
            }
            // Tiredness becomes visible only as the need grows serious, not as a meter.
            p.Show(Expression.Tired,.95f*Mathf.InverseLerp(330,110,a.Needs[1]));

            var partner=Partner(world,a,pose);
            long beat=Manner.Beat(time,13*m.Dwell,a.Id,70,out float within);
            float choice=Manner.Choice(a.Id,beat,71);
            if(partner!=null)
            {
                // Mostly each other, with looks aside. Turns of emphasis come from the pair, so one settles as the other speaks.
                float hold=Mathf.Lerp(.58f,.84f,(m.Regard-.72f)/.56f);
                p.Look=within<hold?Look.At(LookAt.Resident,partner.Id,partner.Cell):
                    Look.Away((choice<.5f?-1:1)*Mathf.Lerp(13,26,Manner.Choice(a.Id,beat,72)),choice<.3f?-5:9);
                long low=Math.Min(a.Id,partner.Id),high=Math.Max(a.Id,partner.Id);
                long turn=Manner.Beat(time,15,low*64+high,73,out float phase);
                bool leading=((turn&1)==0)==(a.Id==low);
                float emphasis=Mathf.Sin(Mathf.PI*Mathf.Clamp01(phase));
                float s=(float)(time*.25);
                if(leading)
                {
                    p.Show(Expression.Attentive,.55f);
                    p[Channel.Talk]=emphasis;
                    p[Channel.Pitch]+=emphasis*2.6f*Mathf.Sin(s*5.1f*m.Tempo+a.Id);
                    p[Channel.Yaw]+=emphasis*3.2f*Mathf.Sin(s*2.3f*m.Tempo+a.Id*2);
                    p[Channel.Roll]+=emphasis*2.5f*Mathf.Sin(s*1.7f+a.Id);
                }
                else
                {
                    p.Show(Expression.Interested,.42f);
                    // One slow dip partway through the other's turn.
                    p[Channel.Pitch]+=6*Dip((phase-.52f)*4);
                }
                return;
            }

            // Someone they feel something about, just now. Existing D06 cue rule.
            if(life.Focus!=0&&time-life.Onset<24)
            {
                var focus=world.Agent(life.Focus);
                if(focus!=null&&focus.Id!=a.Id&&!focus.Offstage&&world.Visible(a,focus.Cell,5)&&((long)(time-life.Onset)/7&1)==0)
                {p.Look=Look.At(LookAt.Resident,focus.Id,focus.Cell);return;}
            }

            p.Look=Task(world,a,pose,m,beat,choice,within);
            bool busy=pose!=HabitatPose.Quiet&&pose!=HabitatPose.Sitting&&pose!=HabitatPose.Standing&&pose!=HabitatPose.Walking;
            if(busy&&pose!=HabitatPose.Eating)p.Show(pose==HabitatPose.Observing||pose==HabitatPose.Inspecting?Expression.Interested:Expression.Attentive,.5f);
            if(a.Emergency>=0||world.ThreatUntil>world.Tick)return;

            // A short look at somebody nearby. Both residents read the same pair beat, so looks are often returned.
            Agent noticed=null;float best=0;
            foreach(var b in world.Agents)
            {
                if(b==a||b.Offstage||!world.Visible(a,b.Cell,5))continue;
                long pair=Math.Min(a.Id,b.Id)*64+Math.Max(a.Id,b.Id);
                long n=Manner.Beat(time,17,pair,75,out float at);
                if(at>.24f*m.Regard+.10f)continue;
                bool passing=b.Action!=null&&b.Action.Stage==Stage.Navigate;
                float chance=(busy?.26f:.46f)*m.Regard+(passing?.18f:0)-.035f*Grid.Distance(a.Cell,b.Cell);
                float draw=chance-Manner.Choice(pair,n,76);
                if(draw>best){best=draw;noticed=b;}
            }
            if(noticed==null)return;
            p.Look=Look.At(LookAt.Resident,noticed.Id,noticed.Cell);
            p.Show(Expression.Attentive,.5f);
        }

        // Whoever this resident is talking with: their own chat, or the person who holds their attention.
        static Agent Partner(Simulation world,Agent a,HabitatPose pose)
        {
            if(pose!=HabitatPose.Chatting)return null;
            if(a.Action!=null)return world.Agent(a.Action.Candidate.Target);
            foreach(var claim in world.Claims)if(claim.Resource==10000+a.Id&&claim.Actor!=a.Id)return world.Agent(claim.Actor);
            return null;
        }

        static Look Task(Simulation world,Agent a,HabitatPose pose,in Manner m,long beat,float choice,float within)
        {
            var action=a.Action;
            float side=Manner.Choice(a.Id,beat,77)*2-1;
            switch(pose)
            {
                case HabitatPose.Walking:
                    // Mostly the way they are going. Now and then the floor or the destination.
                    if(choice<.30f&&action!=null)return Look.At(LookAt.Cell,0,action.Candidate.Cell);
                    return choice<.48f?Look.Away(side*12,12):choice<.66f?Look.Away(side*24,2):Look.Away(side*5,4);
                case HabitatPose.Eating:
                    return choice<.62f||within<.3f?Look.Away(side*4,24):Look.Away(side*26,2);
                case HabitatPose.Carrying:
                    return choice<.34f?Look.Away(0,27):Look.Away(side*8,5);
                case HabitatPose.Sitting:case HabitatPose.Quiet:case HabitatPose.Standing:case HabitatPose.Observing:
                    break;
                default:
                    // At work: the thing in hand, with brief looks up.
                    var item=action==null?null:world.Item(action.Candidate.Target);
                    if(within>.82f&&choice<.4f)return Look.Away(side*28,-2);
                    if(item!=null&&item.Cell!=a.Cell)return Look.At(LookAt.Object,item.Id,item.Cell);
                    return Look.Away(side*7,25);
            }
            // Nothing demands their eyes. Let them rest on something they know and can see from here.
            if(choice<(pose==HabitatPose.Observing?.72f:.42f))
            {
                Item seen=null;float pick=-1;
                foreach(var o in world.Items)
                {
                    if(o.Ownership==Ownership.Retired||o.Cell==a.Cell||!a.Perceived.Contains(o.Id)||!world.Visible(a,o.Cell,5))continue;
                    float draw=Manner.Choice(a.Id*131+o.Id,beat,78);
                    if(draw>pick){pick=draw;seen=o;}
                }
                if(seen!=null)return Look.At(LookAt.Object,seen.Id,seen.Cell);
            }
            return choice<.62f?Look.Away(side*30,3):choice<.8f?Look.Away(side*12,16):Look.Away(side*8,0);
        }

        static float Dip(float t)=>t<=0||t>=1?0:Mathf.Pow(Mathf.Sin(Mathf.PI*t),2);
        static float Hold(float s,float from,float to,float ease=.28f)=>
            Mathf.SmoothStep(0,1,(s-from)/ease)*Mathf.SmoothStep(0,1,(to-s)/ease);

        static void Answer(GiantPoint point,double age,in Manner m,Performance p)
        {
            if(age<ResidentResponseView.BeatTicks)
            {
                // Everyone who noticed gives the same glance, before anything about their answer is read.
                Quieten(p);
                p.Look=Look.At(LookAt.Gesture,0,point.ReferentCell);
                p.Show(Expression.Attentive,.9f);
                return;
            }
            var reply=point.Response;
            if(reply==null||!reply.Communicated)return;
            Reply(reply.Intent,(float)((age-ResidentResponseView.BeatTicks)*.25),reply.Cell,m,p);
        }
        // Inspector only: the same glance and reply without a world. s counts from noticing.
        internal static void Preview(CommunicativeIntent intent,float s,in Manner m,Performance p)
        {
            p.Clear();
            p.Look=Look.Away(0,4);
            var point=new GiantPoint{Perception=PointPerception.Noticed,Response=new PointResponse{Intent=intent}};
            Answer(point,s*4,m,p);
            Expressions.Limit(p.Pose);
        }
        static void Quieten(Performance p)
        {
            for(int i=(int)Channel.Pitch;i<Expressions.Channels;i++)p.Pose[i]=0;
        }

        // Provisional body language, s seconds into the sign. Shared with the labelled preview in the inspector.
        // Each is one restrained phrase, then the resident is back with what they were doing.
        public static void Reply(CommunicativeIntent intent,float s,int cell,in Manner m,Performance p)
        {
            const float length=ResidentResponseView.CueTicks*.25f;
            if(intent==CommunicativeIntent.StaySilent||s<0||s>=length)return;
            p.Reply=intent;
            var gesture=Look.At(LookAt.Gesture,0,cell);
            var giant=Look.At(LookAt.Giant,0,cell);
            switch(intent)
            {
                case CommunicativeIntent.Acknowledge:
                {
                    // Look up, a single dip of the head, done. Neither repeated nor smiling: "I saw that", not "yes".
                    if(s>1.9f)return;
                    Quieten(p);
                    p.Look=giant;
                    p.Show(Expression.Attentive,.95f*Hold(s,-.2f,1.9f));
                    p[Channel.Pitch]+=15*Dip((s-.55f)/(.72f/m.Tempo));
                    break;
                }
                case CommunicativeIntent.ShowInterest:
                {
                    // Stay with the place itself, leaning in, with one look back at whoever showed it.
                    float on=Hold(s,-.1f,3.7f,.45f);
                    Quieten(p);
                    p.Look=s>1.75f&&s<2.45f?giant:gesture;
                    p.Show(Expression.Interested,on);
                    p[Channel.Lean]+=8*on;
                    break;
                }
                case CommunicativeIntent.ShowUncertainty:
                {
                    // From the place to the giant and back, head tilted, one hand half opened.
                    float on=Hold(s,-.1f,3.6f,.4f), ask=Hold(s,.75f,2.6f,.35f);
                    Quieten(p);
                    p.Look=s>.7f&&s<2.35f?giant:gesture;
                    p.Show(Expression.Uncertain,on);
                    p[Channel.Roll]+=5*ask;
                    p[Channel.Shrug]=.8f*ask;p[Channel.Palm]=ask;
                    break;
                }
                case CommunicativeIntent.Decline:
                {
                    // Two small slow turns of the head and a low hand passing outward. Then back to their own affairs.
                    if(s>2.5f)return;
                    float on=Hold(s,-.1f,2.5f,.35f);
                    Quieten(p);
                    p.Look=s<1.95f?giant:Look.Away(0,10);
                    p.Show(Expression.Displeased,.34f*on);
                    p[Channel.BrowInner]+=.25f*on;
                    float t=(s-.45f)*m.Tempo/1.45f;
                    if(t>0&&t<1)p[Channel.Yaw]+=10.5f*Mathf.Sin(t*4*Mathf.PI)*Mathf.Sin(t*Mathf.PI);
                    p[Channel.Sweep]=Hold(s,.25f,1.9f,.4f);
                    p[Channel.SweepAcross]=Mathf.SmoothStep(-1,1,(s-.55f)/.8f);
                    break;
                }
                case CommunicativeIntent.Disengage:
                {
                    // The look leaves the place first, the shoulders follow, and the resident is busy again.
                    if(s>2.3f)return;
                    float on=Hold(s,-.1f,2.3f,.4f);
                    Quieten(p);
                    p.Look=Look.At(LookAt.AwayFromGesture,0,cell);
                    p[Channel.EarLeft]-=.55f*on;p[Channel.EarRight]-=.55f*on;
                    p[Channel.Droop]+=.20f*on;p[Channel.BrowLeft]-=.15f*on;p[Channel.BrowRight]-=.15f*on;
                    break;
                }
            }
        }
    }
}
