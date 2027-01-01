using System;
using UnityEngine;
using SmallWonders.Core;

namespace SmallWonders.Presentation
{
    public static class PresentationClock
    {
        // Wall time, or the fixed step while Unity is writing an offline recording.
        public static float Delta=>Time.captureDeltaTime>0?Time.captureDeltaTime:Time.unscaledDeltaTime;
    }

    // One detached adult for the labelled inspector. Uses the household's own face and body components with
    // hand-picked inputs, so a preview cannot drift from the real thing. Not a resident: no world, no choices.
    public sealed class ExpressionPreview
    {
        public readonly Performance Performance=new Performance();
        public readonly Transform Root;
        public readonly Manner Manner;
        readonly VelunuFace face;
        readonly VelunuContact contact;
        readonly Animator animator;
        bool fresh=true, walking;

        public ExpressionPreview(Transform stage,long id,Appearance traits,int[] temperament,Vector3 at,float yaw,float day=21)
        {
            Root=GeometryFactory.Group("Expression preview",stage,at);
            Root.localRotation=Quaternion.Euler(0,yaw,0);
            var model=PopulationMesh.Create(Root,id,traits,day);
            Manner=Manner.For(id,temperament);
            animator=model.GetComponent<Animator>();
            animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            face=model.AddComponent<VelunuFace>();
            face.Bind(Manner,true);
            contact=model.AddComponent<VelunuContact>();
            contact.Bind(GeometryFactory.Group("Held object attachment",Root,new Vector3(0,.63f,.35f)),Mathf.Repeat(id*.31f,1));
        }
        public Vector3 Eyes=>face.Eyes;
        public float Blink=>face.Blink;
        public Vector2 EyeAngles=>face.EyeAngles;
        public void Speak(float open,float round,float spread){face.Open=open;face.Round=round;face.Spread=spread;}
        // Fixed eyelid closure for inspection. Null returns to natural blinking.
        public void Lids(float? closure)=>face.Scrub=closure;

        // Call Performance.Clear and fill it first. speed is cells per second on the spot.
        public void Tick(float dt,HabitatPose pose=HabitatPose.Standing,float speed=0,Vector3? target=null)
        {
            contact.Blend(pose,speed,dt,fresh);
            Expressions.Limit(Performance.Pose);
            face.Perform(Performance,target,dt,fresh);
            bool walk=speed>0;
            float seconds=walk?speed*dt/contact.Stride:dt*.7f;
            animator.speed=Time.deltaTime>0?seconds/Time.deltaTime:0;
            if(fresh||walk!=walking)animator.PlayInFixedTime(walk?"Walk":"Idle",0,0);
            walking=walk;fresh=false;
        }
        public void Show(Expression e,float amount=1)
        {
            Performance.Show(e,amount*Manner.Amplitude);
            Performance[Channel.Smile]+=Mathf.Max(0,Manner.RestSmile);
            Performance[Channel.EarLeft]+=Manner.EarBias;Performance[Channel.EarRight]-=Manner.EarBias;
        }
        // The glance and the sign exactly as the household plays them, s seconds after the point was noticed.
        // ahead and giant are stage positions standing in for the fingertip and the viewer.
        public Vector3? Answer(CommunicativeIntent intent,float s,Vector3 fingertip,Vector3 giant)
        {
            BodyLanguage.Preview(intent,s,Manner,Performance);
            switch(Performance.Look.Kind)
            {
                case LookAt.Gesture:return fingertip;
                case LookAt.Giant:return giant;
                case LookAt.AwayFromGesture:
                    float side=Root.InverseTransformPoint(fingertip).x>=0?-1:1;
                    return Root.TransformPoint(Quaternion.Euler(0,side*42,0)*new Vector3(0,.45f,2));
                default:return null;
            }
        }
    }
}
