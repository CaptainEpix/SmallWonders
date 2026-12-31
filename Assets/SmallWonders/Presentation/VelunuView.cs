using System.Linq;
using UnityEngine;

namespace SmallWonders.Presentation
{
    // Optional private art on the existing selection root. Never drives the root or the simulation.
    internal sealed class VelunuView
    {
        readonly MeshRenderer[] proxies;
        readonly Animator animator;
        readonly VelunuContact contact;
        readonly float phase;
        bool? walking;

        public VelunuView(HumanoidRig rig, long id)
        {
            var model = PopulationMesh.Create(rig.Root,id,Appearance.For(id));
            if (!model) return;
            proxies = rig.Posture.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.enabled).ToArray();
            animator = model.GetComponent<Animator>();
            phase = Mathf.Repeat(id*.31f,1);
            if (Application.isPlaying) {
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