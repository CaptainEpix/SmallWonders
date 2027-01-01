using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;

namespace SmallWonders.Presentation
{
    // The CE adult is a Generic rig. Apply only visual corrections after the
    // Animator writes its curves. All lengths below are in unscaled bind space.
    internal sealed class VelunuContact : MonoBehaviour
    {
        sealed class Limb
        {
            readonly Transform model, upper, lower, end;
            readonly float a, b;
            readonly Vector3 rest;
            public Limb(Transform root, Transform tip)
            {
                model=root; end=tip; lower=end.parent; upper=lower.parent;
                a=lower.localPosition.magnitude;
                b=end.localPosition.magnitude;
                rest=model.InverseTransformPoint(end.position);
            }

            // Rotate, never stretch. Solve before the resident's non-uniform
            // scale and habitat transform. The bend direction is anatomical.
            void Reach(Vector3 goal, Vector3 pole, float weight)
            {
                var start=model.InverseTransformPoint(upper.position);
                var direction=(goal-start).normalized;
                float d=Clamp(Vector3.Distance(start,goal),Abs(a-b)+.001f,a+b-.0005f);
                float along=(a*a-b*b+d*d)/(2*d);
                var bend=Vector3.ProjectOnPlane(pole,direction).normalized;
                var joint=direction*along+bend*Sqrt(Max(0,a*a-along*along));
                var up=Quaternion.FromToRotation(lower.localPosition,joint);
                var down=Quaternion.FromToRotation(end.localPosition,direction*d-joint);
                upper.rotation=Quaternion.Slerp(upper.rotation,model.rotation*up,weight);
                lower.rotation=Quaternion.Slerp(lower.rotation,model.rotation*down,weight);
            }

            public void Plant(float phase, float stride, float weight)
            {
                // Phase zero is mid support. Retreat by exactly the distance
                // travelled until toe-off, then recover with a lifted foot.
                const float half=.17f;
                float t=Repeat(phase+half,1);
                float swing=Clamp01((t-2*half)/(1-2*half));
                float lift=Sin(PI*swing);
                float z=t<2*half?half-t:SmoothStep(-half,half,swing);
                var goal=rest+new Vector3(0,.085f*lift*lift,z*stride);
                Reach(goal,Vector3.forward,weight);
                var pitch=lift*(13+17*Cos(PI*swing));
                end.rotation=Quaternion.Slerp(end.rotation,model.rotation*Quaternion.Euler(pitch,0,0),weight);
            }

            public void Sit(float weight)
            {
                // The stool flange has radius .275 cells. Clear its front lip
                // while keeping the sole at the resident's standing height.
                var goal=rest;
                goal.z=.365f/model.localScale.z;
                Reach(goal,Vector3.forward,weight);
                end.rotation=Quaternion.Slerp(end.rotation,model.rotation,weight);
            }

            public void Hold(Vector3 target, float side, float weight)
            {
                var goal=model.InverseTransformPoint(target);
                goal.x+=side*.092f;
                Reach(goal,new Vector3(side,-1,-.25f),weight);
            }

            // A hand carried through a gesture, in bind space. The wrist is absolute: the clip leaves it turned in.
            public void Gesture(Vector3 goal, Vector3 palm, float side, float weight)
            {
                Reach(goal,new Vector3(side,-1,-.45f),weight);
                end.localRotation=Quaternion.Slerp(end.localRotation,Quaternion.Euler(palm),weight);
            }
        }

        Transform hips, chest, head, carry;
        Limb left, right, leftArm, rightArm;
        Animator animator;
        VelunuFace face;
        float turn, lastYaw, time, gait, hold, rest, seat, lean, sleep, offset;
        public float Stride { get; private set; }

        public void Bind(Transform anchor, float identity)
        {
            var bones=GetComponent<SkinnedMeshRenderer>().bones;
            Transform Bone(string name)=>bones.First(b=>b.name==name);
            animator=GetComponent<Animator>();
            hips=Bone("Hips"); chest=Bone("Chest"); head=Bone("Head");
            left=new Limb(transform,Bone("Left_Foot"));
            right=new Limb(transform,Bone("Right_Foot"));
            leftArm=new Limb(transform,Bone("Left_Hand"));
            rightArm=new Limb(transform,Bone("Right_Hand"));
            adjusted=new[] { chest, head, Bone("Left_UpperLeg"), Bone("Left_LowerLeg"), Bone("Left_Foot"),
                Bone("Right_UpperLeg"), Bone("Right_LowerLeg"), Bone("Right_Foot"),
                Bone("Left_UpperArm"), Bone("Left_LowerArm"), Bone("Right_UpperArm"), Bone("Right_LowerArm"),
                Bone("Left_Hand"), Bone("Right_Hand") };
            sampled=new Quaternion[adjusted.Length];
            carry=anchor;
            offset=identity;
            // Stature sets the pace. Keep the stroke reachable at the narrowest fit.
            Stride=Min(.96f*transform.localScale.y,1.04f*transform.localScale.z);
            time=identity*17;
            face=GetComponent<VelunuFace>();
        }

        public void Blend(HabitatPose pose, float speed, float dt, bool snap)
        {
            float Approach(float value,float target,float seconds)=>
                snap?target:MoveTowards(value,target,dt/seconds);
            float yaw=transform.parent.localEulerAngles.y;
            float rate=dt>0 && !snap ? Clamp(DeltaAngle(lastYaw,yaw)/(dt*360),-1,1) : 0;
            turn=Approach(turn,rate,.09f);
            lastYaw=yaw;
            time+=dt;
            gait=Approach(gait,Clamp01(speed/1.75f),.13f);
            hold=Approach(hold,pose==HabitatPose.Carrying||pose==HabitatPose.Eating?1:0,.22f);
            rest=Approach(rest,pose==HabitatPose.Quiet||pose==HabitatPose.Sitting?1:0,.42f);
            lean=Approach(lean,pose==HabitatPose.Eating||pose==HabitatPose.Gathering||
                pose==HabitatPose.Inspecting||pose==HabitatPose.Constructing?1:0,.26f);
            seat=Approach(seat,pose==HabitatPose.Sitting?1:0,.30f);
            sleep=Approach(sleep,pose==HabitatPose.Sleeping?1:0,.48f);
            float s=SmoothStep(0,1,sleep);
            // Rotate about the waist, with clearance for the blanket and pillow.
            transform.localRotation=Quaternion.Euler(-90*s,0,0);
            var pivot=Vector3.up*(.47f*transform.localScale.y);
            transform.localPosition=Vector3.Lerp(pivot,Vector3.up*.406f,s)-transform.localRotation*pivot;
        }

        // Unity can skip writes for constant curves. Return every adjusted
        // joint to the sampled pose before the next Animator evaluation.
        Transform[] adjusted;
        Quaternion[] sampled;
        Vector3 hipPosition;
        bool applied;

        void Update()=>Restore();
        void OnDisable()=>Restore();
        void Restore()
        {
            if(face)face.Restore(); // last on, first off
            if(!applied)return;
            for(int i=0;i<adjusted.Length;i++)adjusted[i].localRotation=sampled[i];
            hips.localPosition=hipPosition;
            applied=false;
        }

        static readonly Unity.Profiling.ProfilerMarker ContactMarker=new Unity.Profiling.ProfilerMarker("Velunu.Contact");

        void LateUpdate()
        {
            using var scope=ContactMarker.Auto();
            if(!animator || !animator.isInitialized)return;
            for(int i=0;i<adjusted.Length;i++)sampled[i]=adjusted[i].localRotation;
            hipPosition=hips.localPosition;
            applied=true;
            var state=animator.GetCurrentAnimatorStateInfo(0);
            if(!state.IsName("Walk") && animator.IsInTransition(0))state=animator.GetNextAnimatorStateInfo(0);
            float phase=Repeat(state.normalizedTime,1);
            float quiet=(1-gait)*(1-sleep);
            float breath=Sin(time*(1.52f+offset*.32f));
            float shift=quiet*SmoothStep(0,1,Clamp01(Sin(time*.69f)))*Sin(time*1.23f);
            chest.localRotation*=Quaternion.Euler(lean*10+rest*3+gait*(5+offset*2)+breath*.85f,turn*8,shift*2-turn*3);
            head.localRotation*=Quaternion.Euler(lean*6-rest*2-gait*3,shift*7+turn*10,shift*-2);
            if(gait>0) {
                float stride=Stride/transform.localScale.z;
                float wave=Sin(phase*2*PI);
                hips.localPosition+=gait*new Vector3(-.016f*Cos(phase*2*PI),-.010f-.052f*wave*wave,0);
                left.Plant(phase,stride,gait);
                right.Plant(phase+.5f,stride,gait);
            }
            if(Abs(turn)>.001f && gait<1 && sleep==0) {
                float lift=Abs(turn)*(1-gait);
                (turn>0?right:left).Plant(.5f,0,lift*.52f);
            }
            if(seat>0) {
                float weight=SmoothStep(0,1,seat);
                var scale=transform.localScale;
                // Centre the pelvis just above the .32-cell seat surface.
                var seated=new Vector3(hips.localPosition.x,.39f/scale.y,.166f/scale.z);
                hips.localPosition=Vector3.Lerp(hips.localPosition,seated,weight);
                left.Sit(weight);
                right.Sit(weight);
            }
            if(face) {
                face.Load=hold;
                face.Apply();
                Gestures(phase);
            }
            if(hold>0) {
                leftArm.Hold(carry.position,-1,hold);
                rightArm.Hold(carry.position,1,hold);
            }
        }

        // Small conversational and answering gestures. A resident whose hands are occupied uses the head and face alone.
        void Gestures(float phase)
        {
            float free=(1-hold)*(1-sleep);
            float palm=face.Value(Channel.Palm)*free, sweep=face.Value(Channel.Sweep)*free;
            float talk=face.Value(Channel.Talk)*free*(1-gait);
            if(palm>.001f) {
                // Both hands open low and a little apart. The right one leads.
                rightArm.Gesture(new Vector3(.215f,.560f,.160f),new Vector3(-38,0,0),1,palm);
                leftArm.Gesture(new Vector3(-.220f,.535f,.140f),new Vector3(-38,0,0),-1,palm*.85f);
            }
            if(sweep>.001f) {
                float across=face.Value(Channel.SweepAcross);
                rightArm.Gesture(new Vector3(.150f+.085f*across,.525f,.165f-.035f*across),new Vector3(52,0,0),1,sweep);
            }
            if(talk>.001f && palm+sweep<=.001f) {
                // One hand near the waist. Left or right by resident, never the same height twice in a row.
                bool lead=offset<.5f;
                float beat=Sin(time*(3.1f+offset)), side=lead?1:-1;
                (lead?rightArm:leftArm).Gesture(new Vector3(side*(.165f+.018f*Sin(time*1.9f)),.505f+.022f*beat,.150f+.012f*beat),
                    new Vector3(-18,0,0),side,talk*.85f);
            }
        }
    }
}