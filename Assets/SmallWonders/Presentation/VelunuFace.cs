using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;

namespace SmallWonders.Presentation
{
    // Turns a Performance into native blend shapes and small joint corrections on one Generic adult.
    // VelunuContact calls Apply between posture and the carry hold, so hands still reach their anchors.
    // Without a Contact (the labelled inspector) it applies itself.
    internal sealed class VelunuFace : MonoBehaviour
    {
        // Seconds for a channel to cover most of a change. Lids and brows lead, the body follows.
        static readonly float[] settle=Settle();
        static float[] Settle()
        {
            var t=new float[Expressions.Channels];
            for(int i=0;i<t.Length;i++)
            {
                var c=(Channel)i;
                t[i]=c<=Channel.BrowKnit?.10f:c<=Channel.Squint?.09f:c<=Channel.Frown?.15f:c<=Channel.EarRight?.11f:
                    c<=Channel.Yaw?.045f:c==Channel.Roll?.19f:c<=Channel.Turn?.26f:c<=Channel.Talk?.10f:.035f;
            }
            return t;
        }
        const float EyeYaw=19, EyePitch=15; // degrees covered by the recovered gaze targets
        readonly float[] now=new float[Expressions.Channels];
        readonly float[] shown=new float[PopulationMesh.ShapeCount], next=new float[PopulationMesh.ShapeCount];
        SkinnedMeshRenderer skin;
        Transform chest, neck, head;
        Transform[] adjusted;
        Quaternion[] sampled;
        bool applied, driven, snap=true;
        Manner manner;
        Performance wanted;
        Vector3? target;
        float clock, pending, headYaw, headPitch, yawRate, pitchRate, eyeYaw, eyePitch, lastYaw, lastPitch;
        float blinkStart=-1, nextBlink;
        int blinks;

        // Speech input for a later increment. Zero keeps the accepted lip-sync geometry dormant.
        public float Open, Round, Spread;
        public float Value(Channel c)=>now[(int)c];
        public Vector3 Eyes { get; private set; }
        public float Blink { get; private set; }
        public float? Scrub; // inspector only
        public float HeadYaw=>headYaw;
        public Vector2 EyeAngles=>new Vector2(eyeYaw,eyePitch);

        public void Bind(Manner m,bool byContact)
        {
            manner=m;driven=byContact;
            skin=GetComponent<SkinnedMeshRenderer>();
            Transform Bone(string name)=>skin.bones.First(b=>b.name==name);
            chest=Bone("UpperChest");neck=Bone("Neck");head=Bone("Head");
            adjusted=new[]{chest,neck,head,Bone("Left_EarRoot"),Bone("Right_EarRoot"),Bone("Left_EarBend"),Bone("Right_EarBend"),
                Bone("Left_Shoulder"),Bone("Right_Shoulder")};
            sampled=new Quaternion[adjusted.Length];
            Eyes=transform.TransformPoint(0,.832f,.07f);
            nextBlink=5*Manner.Choice(m.Id,0,90);
        }

        // point: where a Look lands in the world. Null keeps the eyes on a direction relative to the chest.
        public void Perform(Performance performance,Vector3? point,float dt,bool cut)
        {
            wanted=performance;target=point;
            snap|=cut;
            pending+=dt;clock+=dt;
            for(int i=0;i<now.Length;i++)
            {
                float goal=i==(int)Channel.Open?Open:i==(int)Channel.Round?Round:i==(int)Channel.Spread?Spread:performance.Pose[i];
                now[i]=cut?goal:Lerp(goal,now[i],Exp(-dt/settle[i]));
            }
            Lids(cut);
        }

        void Lids(bool cut)
        {
            if(cut||now[(int)Channel.Droop]>.9f) { blinkStart=-1;Blink=0; }
            else if(blinkStart<0&&clock>=nextBlink) blinkStart=clock;
            if(blinkStart>=0)
            {
                const float close=.075f, shut=.030f, open=.165f;
                float t=clock-blinkStart;
                Blink=t<close?SmoothStep(0,1,t/close):t<close+shut?1:1-SmoothStep(0,1,(t-close-shut)/open);
                if(t>=close+shut+open) { blinkStart=-1;Blink=0; }
            }
            if(Scrub.HasValue) { Blink=Clamp01(Scrub.Value);return; }
            if(blinkStart<0&&nextBlink<=clock)
            {
                blinks++;
                float wait=Lerp(1.9f,6.4f,Manner.Choice(manner.Id,blinks,91));
                if(Manner.Choice(manner.Id,blinks,92)<.12f) wait=.16f;
                nextBlink=clock+wait*manner.Blink;
            }
        }

        void Update() { if(!driven)Restore(); }
        void OnDisable()=>Restore();
        void LateUpdate() { if(!driven)Apply(); }
        // How far the hands are occupied. The trunk stays with what they hold, the head stays free.
        public float Load { get; set; }
        public void Restore()
        {
            if(!applied)return;
            for(int i=0;i<adjusted.Length;i++)adjusted[i].localRotation=sampled[i];
            applied=false;
        }

        static readonly Unity.Profiling.ProfilerMarker FaceMarker=new Unity.Profiling.ProfilerMarker("Velunu.Face");
        static float Share(float angle,float share)=>Sign(angle)*Max(Abs(angle)*share,Abs(angle)-15);

        public void Apply()
        {
            if(wanted==null)return;
            using var scope=FaceMarker.Auto();
            for(int i=0;i<adjusted.Length;i++)sampled[i]=adjusted[i].localRotation;
            applied=true;
            float dt=pending;pending=0;
            float V(Channel c)=>now[(int)c];
            float trunk=1-.8f*Load;
            chest.localRotation*=Quaternion.Euler(V(Channel.Lean)*trunk,V(Channel.Turn)*trunk,0);

            // Direction to the target from between the eyes, in the chest's frame.
            var frame=chest.rotation;
            var eyes=head.TransformPoint(0,.049f,.070f);
            float yaw=wanted.Look.Yaw, pitch=wanted.Look.Pitch, distance=6;
            if(target.HasValue)
            {
                var d=Quaternion.Inverse(frame)*(target.Value-eyes);
                distance=d.magnitude/Max(.0001f,transform.lossyScale.y);
                yaw=Atan2(d.x,d.z)*Rad2Deg;
                pitch=-Atan2(d.y,new Vector2(d.x,d.z).magnitude)*Rad2Deg;
            }
            yaw=Clamp(yaw,-76,76);pitch=Clamp(pitch,-42,40);
            bool asleep=V(Channel.Droop)>.9f;
            if(asleep)yaw=pitch=0;
            if(Abs(DeltaAngle(lastYaw,yaw))+Abs(pitch-lastPitch)>24&&!snap&&blinkStart<0&&clock>1.1f&&
                Manner.Choice(manner.Id,(long)(clock*8),93)<.45f) nextBlink=Min(nextBlink,clock);
            lastYaw=yaw;lastPitch=pitch;
            float goalYaw=Clamp(Share(yaw,manner.HeadShare),-60,60), goalPitch=Clamp(pitch*(pitch>0?.42f:.62f),-26,15); // down is mostly eyes and lids, or the chin meets the collar
            if(snap) { headYaw=goalYaw;headPitch=goalPitch;yawRate=pitchRate=0; }
            else if(dt>0)
            {
                float ease=.17f+.05f*manner.Dwell;
                headYaw=SmoothDamp(headYaw,goalYaw,ref yawRate,ease,300,dt);
                headPitch=SmoothDamp(headPitch,goalPitch,ref pitchRate,ease,220,dt);
            }
            var turn=Quaternion.Euler(headPitch+V(Channel.Pitch),headYaw+V(Channel.Yaw),-V(Channel.Roll));
            neck.localRotation*=Quaternion.Slerp(Quaternion.identity,turn,.34f);
            head.localRotation*=Quaternion.Slerp(Quaternion.identity,turn,.66f);

            // The eyes take up whatever the head has not covered yet, so they arrive first and stay on the
            // target through a nod, a shake or a step. Rate-limited like a real gaze shift.
            var sight=Quaternion.Euler(pitch,yaw,0)*Vector3.forward;
            if(target.HasValue&&!asleep&&Abs(yaw)<75.9f) sight=Quaternion.Inverse(frame)*(target.Value-eyes);
            sight=Quaternion.Inverse(head.rotation)*(frame*sight);
            float look=Clamp(Atan2(sight.x,sight.z)*Rad2Deg,-EyeYaw,EyeYaw);
            float tilt=Clamp(-Atan2(sight.y,new Vector2(sight.x,sight.z).magnitude)*Rad2Deg,-EyePitch,EyePitch);
            if(sight.z<0)look=Clamp(headYaw,-1,1)*EyeYaw;
            // Small resettling within a fixation.
            long still=Manner.Beat(clock,1.15f,manner.Id,94,out _);
            look+=(Manner.Choice(manner.Id,still,95)-.5f)*2.4f;
            tilt+=(Manner.Choice(manner.Id,still,96)-.5f)*1.6f;
            eyeYaw=snap?look:MoveTowards(eyeYaw,look,dt*380);
            eyePitch=snap?tilt:MoveTowards(eyePitch,tilt,dt*300);
            float converge=Min(5,Atan2(.048f,Max(.2f,distance))*Rad2Deg);
            snap=false;

            // Ears: raised and turned forward when interested, lowered and back otherwise. A rare small flick of one.
            long n=Manner.Beat(clock,9.5f,manner.Id,97,out float at);
            float flick=at<.045f?Sin(PI*at/.045f):0;
            bool which=(n&1)==0;
            Ear(3,5,V(Channel.EarLeft)-(which?flick*.4f:0),-1);
            Ear(4,6,V(Channel.EarRight)-(which?0:flick*.4f),1);
            float shrug=V(Channel.Shrug)*9*(1-Load);
            adjusted[7].localRotation*=Quaternion.Euler(0,0,-shrug);
            adjusted[8].localRotation*=Quaternion.Euler(0,0,shrug);
            Eyes=head.TransformPoint(0,.049f,.070f);
            Shapes(converge);
        }
        void Ear(int root,int bend,float perk,float side)
        {
            adjusted[root].localRotation*=Quaternion.Euler(0,-side*perk*15,side*perk*(perk>0?23:38));
            adjusted[bend].localRotation*=Quaternion.Euler(0,-side*perk*7,side*perk*13);
        }

        void Shapes(float converge)
        {
            System.Array.Clear(next,0,next.Length);
            float V(Channel c)=>now[(int)c];
            // Seen from in front, a lowered head foreshortens level brows into a scowl. Lift the inner ends to match.
            float bowed=Clamp01((headPitch+eyePitch-6)/20);
            for(int side=0;side<2;side++)
            {
                // CE names its targets from the front of the unmirrored source. "Right" is the resident's left here.
                float h=-Clamp((eyeYaw+(side==0?converge:-converge))/EyeYaw,-1,1), v=-Clamp(eyePitch/EyePitch,-1,1);
                // Lids follow a lowered eye and clear a raised one. Blink closes what is left.
                float rest=Clamp01(V(Channel.Droop)*(1-.25f*Max(0,v))+.34f*Max(0,-v));
                float upper=1-(1-rest)*(1-Blink);
                float lower=1-(1-.46f*V(Channel.Squint))*(1-Blink);
                if(rest>.9f)lower=Max(lower,rest);
                PopulationMesh.Look(next,PopulationMesh.GazeTargets*side,h,v,upper);
                int lids=PopulationMesh.LidTargets*side;
                Lid(PopulationMesh.UpperHalf+lids,upper);
                Lid(PopulationMesh.LowerHalf+lids,lower);
                next[PopulationMesh.UpperWide+lids]=Clamp01(V(Channel.Wide)+.30f*Max(0,v))*Clamp01(1-2*upper);
                float raise=V(side==0?Channel.BrowLeft:Channel.BrowRight);
                int brow=PopulationMesh.BrowTargets*side;
                next[PopulationMesh.BrowRaise+brow]=Clamp01(raise+.12f*Max(0,v)+.18f*bowed);
                next[PopulationMesh.BrowLower+brow]=Clamp01(-raise+.14f*Blink);
                next[PopulationMesh.BrowInner+brow]=Clamp01(V(Channel.BrowInner)+.45f*bowed);
                next[PopulationMesh.BrowKnit+brow]=V(Channel.BrowKnit);
            }
            // Speech shapes come first. An expression yields part of the mouth, never its timing.
            float speaking=Clamp01(V(Channel.Open)+V(Channel.Round)+V(Channel.Spread));
            next[PopulationMesh.Open]=V(Channel.Open);
            next[PopulationMesh.Round]=V(Channel.Round);
            next[PopulationMesh.Spread]=Min(V(Channel.Spread),1-V(Channel.Round));
            next[PopulationMesh.Smile]=V(Channel.Smile)*(1-.55f*speaking)*(1-.45f*bowed);
            next[PopulationMesh.Frown]=V(Channel.Frown)*(1-.55f*speaking);
            for(int i=0;i<next.Length;i++)
            {
                if(Abs(next[i]-shown[i])<.002f&&(next[i]!=0||shown[i]==0))continue;
                shown[i]=next[i];
                skin.SetBlendShapeWeight(i,100*next[i]);
            }
        }
        // Recovered CE sequence: open, half, closed, on the surface of the eye.
        void Lid(int half,float closure)
        {
            if(closure<=.5f) next[half]=2*closure;
            else { next[half]=2-2*closure;next[half+1]=2*closure-1; }
        }
    }
}
