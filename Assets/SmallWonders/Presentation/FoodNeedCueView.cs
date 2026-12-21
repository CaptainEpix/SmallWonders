using System;
using System.Collections.Generic;
using UnityEngine;
using SmallWonders.Core;

namespace SmallWonders.Presentation
{
    // SW-C01a desktop diagnostic overlay. Draws FoodNeedProjection cues: a marker over the resident,
    // a ring on the referent object and a tether between them, with an explicit "not a request" label.
    // Read-only: it never writes Simulation state, schedules work, grants benefit or draws Core RNG.
    // Every Draw recomputes cues from current authority and hides any marker without a live cue.
    public sealed class FoodNeedCueView : IDisposable
    {
        sealed class Marker{public GameObject Group,Bubble,Ring,Tether;public TextMesh Text;}
        static readonly Color Seeking=new Color(.96f,.70f,.18f),Eating=new Color(.55f,.80f,.42f);
        public readonly Transform Root;
        readonly Simulation world;readonly SettlementPresentation view;readonly GeometryFactory geometry;readonly Camera eye;readonly Font font;
        readonly Dictionary<long,Marker> markers=new Dictionary<long,Marker>();
        readonly Material seeking,eating;
        float clock;
        public List<FoodNeedCue> Current{get;private set;}=new List<FoodNeedCue>();
        public FoodNeedCueView(Simulation simulation,SettlementPresentation presentation,Camera camera,Font labelFont=null)
        {
            world=simulation;view=presentation;eye=camera;font=labelFont?labelFont:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");geometry=new GeometryFactory(null);
            Root=GeometryFactory.Group("C01a food-need cues (diagnostic, not requests)",view.Root);
            // Materials are cached per colour by the factory; fetch one per phase and swap whole materials.
            var probe=geometry.Sphere("Material probe",Root,Vector3.zero,Vector3.one,Eating);eating=probe.GetComponent<MeshRenderer>().sharedMaterial;probe.SetActive(false);GeometryFactory.Release(probe);
            probe=geometry.Sphere("Material probe",Root,Vector3.zero,Vector3.one,Seeking);seeking=probe.GetComponent<MeshRenderer>().sharedMaterial;probe.SetActive(false);GeometryFactory.Release(probe);
            foreach(var a in world.Agents)markers.Add(a.Id,Build(a.Name));
            Draw(0,false);
        }
        Marker Build(string name)
        {
            var m=new Marker{Group=GeometryFactory.Group("Food-need cue · "+name,Root).gameObject};
            m.Bubble=geometry.Sphere("Resident food-need marker",m.Group.transform,Vector3.zero,Vector3.one*.26f,Seeking);
            m.Ring=geometry.Ring("Referent highlight",m.Group.transform,Vector3.zero,new Vector3(2.2f,.5f,2.2f),Seeking);
            m.Tether=geometry.Cylinder("Resident to referent tether",m.Group.transform,Vector3.zero,new Vector3(.03f,1,.03f),Seeking);
            var t=GeometryFactory.Group("Diagnostic cue label",m.Group.transform).gameObject.AddComponent<TextMesh>();
            t.font=font;t.GetComponent<MeshRenderer>().sharedMaterial=font.material;t.fontSize=40;t.characterSize=.085f;t.anchor=TextAnchor.LowerCenter;t.color=new Color(1f,.86f,.45f);m.Text=t;
            m.Group.SetActive(false);return m;
        }
        public bool Visible(long resident)=>markers.TryGetValue(resident,out var m)&&m.Group.activeSelf;
        public void Draw(float activityDelta,bool enabled)
        {
            clock+=Mathf.Max(0,activityDelta);Root.gameObject.SetActive(enabled);
            Current=enabled?FoodNeedProjection.Observe(world):new List<FoodNeedCue>();
            foreach(var m in markers.Values)m.Group.SetActive(false);
            foreach(var cue in Current)
            {
                if(!markers.TryGetValue(cue.Resident,out var m)||!view.People.TryGetValue(cue.Resident,out var rig)||!view.Objects.TryGetValue(cue.Referent,out var model))continue;
                m.Group.SetActive(true);
                Vector3 head=rig.Root.localPosition+Vector3.up*1.75f,referent=model.Root.localPosition+Vector3.up*.08f;
                float pulse=1+.12f*Mathf.Sin(clock*4+cue.Resident);
                m.Bubble.transform.localPosition=head;m.Bubble.transform.localScale=Vector3.one*.26f*pulse;
                m.Ring.transform.localPosition=referent;m.Ring.transform.localScale=new Vector3(2.2f*pulse,.5f,2.2f*pulse);
                Vector3 delta=referent-head;m.Tether.transform.localPosition=(head+referent)*.5f;m.Tether.transform.localScale=new Vector3(.03f,delta.magnitude,.03f);
                m.Tether.transform.localRotation=delta.sqrMagnitude>1e-6f?Quaternion.FromToRotation(Vector3.up,delta.normalized):Quaternion.identity;
                var material=cue.Phase=="eating"?eating:seeking;foreach(var shape in new[]{m.Bubble,m.Ring,m.Tether})shape.GetComponent<MeshRenderer>().sharedMaterial=material;
                m.Text.transform.localPosition=head+Vector3.up*.25f;
                m.Text.text=$"{cue.ResidentName} · food need → {cue.ReferentName} #{cue.Referent}\n{cue.Phase}{(cue.Critical?" · critical":"")} · DIAGNOSTIC, not a request";
                if(eye)m.Text.transform.rotation=eye.transform.rotation;
            }
        }
        public void Dispose(){GeometryFactory.Release(Root.gameObject);geometry.Dispose();}
    }
}
