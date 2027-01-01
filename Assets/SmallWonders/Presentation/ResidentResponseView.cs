using System;
using System.Collections.Generic;
using UnityEngine;
using SmallWonders.Core;

namespace SmallWonders.Presentation
{
    public enum CueState { None, Silent, Waiting, Showing, Finished }
    // SW-C01f: provisional cues for what a resident lets the giant see after a point. Small marks above their head, in both clean
    // and inspect modes. They say that the resident gave a sign, and roughly of what kind; never why, or what they privately feel.
    //   Acknowledge      one still ring
    //   ShowInterest     three beads reaching toward the place
    //   ShowUncertainty  two beads swaying past each other
    //   Decline          an upright bar between them and the place
    //   Disengage        one shrinking horizontal stroke receding from the place
    //   StaySilent       nothing. Clean mode does not mark a deliberate silence either; only the inspector tells it apart
    // One colour for all of them, so colour never reads as approval or refusal. These are laboratory placeholders, not a gesture
    // language the residents are born with or the player is expected to know. Since V04 the residents also answer with their own
    // body in the same window (BodyLanguage.Reply). Set Marks to false to judge that alone.
    // Read-only: what is shown depends on Core's record and ticks alone, frame time only animates it, and Core never reads it.
    public sealed class ResidentResponseView : IDisposable
    {
        public const int BeatTicks=4;  // 1 s after they notice, so the glance is seen first. Presentation only
        public const int CueTicks=16;  // then 4 s
        const float InFront=8;            // drawn this much nearer the eye, so no resident, roof or giant fingertip hides a sign
        static readonly Color Sign=new Color(.80f,.68f,.96f);
        sealed class Glyph{public GameObject Group,Ring,Bar,Stroke;public GameObject[] Beads;}
        public readonly Transform Root;
        readonly Simulation world;readonly SettlementPresentation view;readonly GeometryFactory geometry;readonly Camera eye;
        readonly Dictionary<long,Glyph> marks=new Dictionary<long,Glyph>();readonly Dictionary<long,CommunicativeIntent> shown=new Dictionary<long,CommunicativeIntent>();
        float clock;
        public bool Marks=true;
        readonly List<Vector3> placed=new List<Vector3>();
        // Orthographic camera plane, in world units. Keep horizontal alignment with the resident.
        Vector3 Separate(Vector3 anchor)
        {
            var at=eye.transform.InverseTransformPoint(anchor);
            for(int i=0;i<placed.Count;i++)
            {
                var other=placed[i];
                if(Mathf.Abs(at.x-other.x)>=1.1f||Mathf.Abs(at.y-other.y)>=.65f)continue;
                at.y=other.y+.66f;i=-1;
            }
            placed.Add(at);
            return eye.transform.TransformPoint(at);
        }
        // Compare projected positions in the eye plane. Raise a collision at the same depth,
        // keeping each sign above its owner's horizontal bearing in both eyes.
        Vector3 SeparateSpatial(Vector3 anchor)
        {
            var at=eye.transform.InverseTransformPoint(anchor);
            if(at.z<=0)return anchor;
            float cell=view.Root.lossyScale.x/at.z;
            var bearing=new Vector3(at.x/at.z,at.y/at.z,cell);
            for(int i=0;i<placed.Count;i++)
            {
                var other=placed[i];
                float size=Mathf.Max(cell,other.z);
                if(Mathf.Abs(bearing.x-other.x)>=1.15f*size||Mathf.Abs(bearing.y-other.y)>=.86f*size)continue;
                bearing.y=other.y+.9f*size;i=-1;
            }
            placed.Add(bearing);
            at.y=bearing.y*at.z;
            return eye.transform.TransformPoint(at);
        }
        public ResidentResponseView(Simulation simulation,SettlementPresentation presentation,Camera camera)
        {
            world=simulation;view=presentation;eye=camera;geometry=new GeometryFactory(null);Root=GeometryFactory.Group("C01f resident responses (provisional cues)",view.Root);
            foreach(var a in world.Agents)
            {
                var m=new Glyph{Group=GeometryFactory.Group("Response cue · "+a.Name,Root).gameObject,Beads=new GameObject[3]};var t=m.Group.transform;
                m.Ring=geometry.Ring("Acknowledgment ring",t,Vector3.zero,new Vector3(.62f,.62f,.62f),Sign);m.Bar=geometry.Box("Declining bar",t,Vector3.zero,new Vector3(.20f,.52f,.09f),Sign);
                m.Stroke=geometry.Box("Receding stroke",t,Vector3.zero,new Vector3(.60f,.15f,.09f),Sign);
                for(int i=0;i<3;i++)m.Beads[i]=geometry.Sphere("Bead "+(i+1),t,Vector3.zero,Vector3.one*.15f,Sign);
                m.Group.SetActive(false);marks.Add(a.Id,m);
            }
        }
        public static CueState StateOf(Simulation s,GiantPoint p)
        {
            if(p?.Response==null)return CueState.None;if(!p.Response.Communicated)return CueState.Silent;
            long age=s.Tick-p.Response.Tick;return age<BeatTicks?CueState.Waiting:age<BeatTicks+CueTicks?CueState.Showing:CueState.Finished;
        }
        // The sign this resident is giving now, if any.
        public CommunicativeIntent? Showing(long resident)=>shown.TryGetValue(resident,out var intent)&&marks[resident].Group.activeInHierarchy?intent:(CommunicativeIntent?)null;
        public void Draw(float activityDelta)
        {
            clock+=Mathf.Max(0,activityDelta);shown.Clear();placed.Clear();
            foreach(var m in marks.Values)m.Group.SetActive(false);if(!Marks)return;
            for(int i=world.Points.Count-1;i>=0;i--) // latest first: a newer sign replaces an older one
            {
                var p=world.Points[i];if(StateOf(world,p)!=CueState.Showing||shown.ContainsKey(p.Recipient)||!marks.TryGetValue(p.Recipient,out var m))continue;
                if(world.Agent(p.Recipient).Offstage||!view.People.TryGetValue(p.Recipient,out var rig))continue;
                shown.Add(p.Recipient,p.Response.Intent);m.Group.SetActive(true);
                m.Group.transform.localPosition=rig.Root.localPosition+Vector3.up*1.62f;
                if(eye&&eye.orthographic)m.Group.transform.position=Separate(m.Group.transform.position)-eye.transform.forward*InFront;
                else if(eye)
                {
                    m.Group.transform.position=SeparateSpatial(m.Group.transform.position);
                    m.Ring.transform.rotation=eye.transform.rotation*Quaternion.Euler(90,0,0);
                }
                Vector3 toward=view.Cell(p.Response.Cell)-rig.Root.localPosition;toward.y=0;toward=toward.sqrMagnitude>.01f?toward.normalized:Vector3.forward;
                Pose(m,p.Response.Intent,toward,(world.Tick-p.Response.Tick-BeatTicks)/(float)CueTicks);
            }
        }
        void Pose(Glyph m,CommunicativeIntent intent,Vector3 toward,float progress)
        {
            m.Ring.SetActive(intent==CommunicativeIntent.Acknowledge);m.Bar.SetActive(intent==CommunicativeIntent.Decline);
            m.Bar.transform.localPosition=Vector3.zero;
            m.Stroke.SetActive(intent==CommunicativeIntent.Disengage);
            m.Stroke.transform.localPosition=-toward*(.08f+.32f*progress);
            m.Stroke.transform.localScale=new Vector3(.60f-.30f*progress,.15f,.09f);
            if(eye)m.Stroke.transform.rotation=m.Bar.transform.rotation=eye.transform.rotation;
            Vector3 aside=Vector3.Cross(Vector3.up,toward);
            for(int i=0;i<3;i++)
            {
                var bead=m.Beads[i];Vector3 at=Vector3.zero;float size=.21f;bool on=true;
                if(intent==CommunicativeIntent.ShowInterest){at=toward*(.32f*i-.05f)+Vector3.up*(.05f*Mathf.Sin(clock*4-i));size=.17f+.05f*i;}
                else if(intent==CommunicativeIntent.ShowUncertainty){on=i<2;at=aside*((i==0?1:-1)*(.16f+.18f*Mathf.Sin(clock*2.5f)))+Vector3.up*(i==0?.14f:-.10f);}
                else on=false;
                bead.SetActive(on);bead.transform.localPosition=at;bead.transform.localScale=Vector3.one*size;
            }
        }
        public void Dispose(){GeometryFactory.Release(Root.gameObject);geometry.Dispose();}
    }
}
