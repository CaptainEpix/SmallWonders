using System.Linq;
using UnityEngine;

namespace SmallWonders.Presentation
{
    // Optional private art on the existing selection root. Never drives the root or the simulation.
    internal sealed class VelunuView
    {
        readonly MeshRenderer[] proxies;
        readonly Animator animator;
        readonly float phase;
        bool? walking;

        public VelunuView(HumanoidRig rig, long id)
        {
            var model = PopulationMesh.Create(rig.Root,id,Appearance.For(id));
            if (!model) return;
            proxies = rig.Posture.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.enabled).ToArray();
            animator = model.GetComponent<Animator>();
            phase = Mathf.Repeat(id*.31f,1);
        }

        public void Show(bool enabled)
        {
            if (!animator) return;
            foreach (var proxy in proxies) proxy.enabled = !enabled;
            animator.gameObject.SetActive(enabled);
            walking = null;
        }

        public void Draw(HumanoidRig rig, bool walk, float delta)
        {
            if (!animator || !animator.gameObject.activeInHierarchy) return;
            var model = animator.transform;
            bool asleep = rig.Pose==HabitatPose.Sleeping;
            model.localPosition = asleep ? rig.Posture.localPosition : Vector3.zero;
            model.localRotation = asleep ? rig.Posture.localRotation : Quaternion.identity;
            if (!Application.isPlaying) return;
            animator.speed = Time.unscaledDeltaTime>0 ? delta/Time.unscaledDeltaTime : 0;
            if (walking!=walk || !animator.isInitialized)
            {
                animator.Play(walk ? "Walk" : "Idle",0,phase);
                walking = walk;
            }
        }
    }
}
