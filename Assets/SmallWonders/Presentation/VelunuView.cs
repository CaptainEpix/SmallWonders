using System.Linq;
using UnityEngine;
using SmallWonders.Core;

namespace SmallWonders.Presentation
{
    // Optional private art on the existing selection root. Never drives the root or the simulation.
    internal sealed class VelunuView
    {
        readonly MeshRenderer[] proxies;
        readonly Animator animator;
        readonly VelunuContact contact;
        readonly VelunuFace face;
        readonly Manner manner;
        readonly Performance performance=new Performance();
        readonly float phase;
        long directed=-1;
        bool cut;
        bool? walking;

        public VelunuView(HumanoidRig rig, long id, int[] traits)
        {
            var model = PopulationMesh.Create(rig.Root,id,Appearance.For(id));
            if (!model) return;
            proxies = rig.Posture.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.enabled).ToArray();
            animator = model.GetComponent<Animator>();
            phase = Mathf.Repeat(id*.31f,1);
            if (Application.isPlaying) {
                if(PopulationMesh.Available) { // the D09 meshes alone have no facial targets
                    manner=Manner.For(id,traits);
                    face=model.AddComponent<VelunuFace>();
                    face.Bind(manner,true);
                }
                contact=model.AddComponent<VelunuContact>();
                contact.Bind(rig.CarryPoint,phase);
            }
        }

        public void Show(bool enabled)
        {
            if (!animator) return;
            foreach (var proxy in proxies) proxy.enabled = !enabled;
            animator.gameObject.SetActive(enabled);
            walking = null;
        }

        // Null until the native face exists. Inspection and tests only.
        public Performance Performance=>face?performance:null;
        public VelunuFace Face=>face;
        public Vector3? Eyes=>face && face.isActiveAndEnabled?face.Eyes:(Vector3?)null;
        public bool Responding=>performance.Reply.HasValue;

        // delta is activity time. The face never plays faster than real time, however fast the day passes.
        // A single step while paused cuts straight to the new moment.
        public void Direct(Simulation world, Agent a, HumanoidRig rig, float fraction, float delta, bool expressive,
            System.Func<Look,long,Vector3?> locate)
        {
            if (!face || !animator.gameObject.activeInHierarchy) { directed=-1;return; }
            bool fresh=directed<0 || delta<=0 && directed!=world.Tick || cut!=expressive;
            if (delta<=0 && !fresh) return;
            directed=world.Tick;cut=expressive;
            if (expressive) BodyLanguage.Direct(world,a,rig.Pose,fraction,manner,performance);
            else performance.Clear();
            face.Perform(performance,locate(performance.Look,a.Id),Mathf.Min(delta,PresentationClock.Delta),fresh);
        }

        public void Suspend()
        {
            walking=null;
            if(animator && Application.isPlaying)animator.speed=0;
        }

        public void Draw(HumanoidRig rig, float distance, float delta)
        {
            if (!contact || !animator.gameObject.activeInHierarchy) return;
            bool fresh=!walking.HasValue || !animator.isInitialized;
            if(delta<=0 && !fresh) { animator.speed=0; return; }
            bool walk=distance>.00001f && delta>0;
            float speed=walk?distance/delta:0;
            contact.Blend(rig.Pose,speed,delta,fresh);
            // The source walk lasts one second. Advance by travelled cycles,
            // independent of the wall interval, simulation speed or frame rate.
            float seconds=walk?distance/contact.Stride:delta*(.58f+.19f*phase);
            animator.speed=Time.deltaTime>0?seconds/Time.deltaTime:0;
            if (fresh || walking!=walk)
            {
                string state=walk?"Walk":"Idle";
                float offset=walk?(phase<.5f?0:.5f):phase*2;
                if(fresh)animator.PlayInFixedTime(state,0,offset);
                else animator.CrossFadeInFixedTime(state,walk ? .13f : .085f,0,offset);
                walking = walk;
            }
        }
    }
}