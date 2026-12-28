using System;
using UnityEngine;
using SmallWonders.Core;
using Grid=SmallWonders.Core.Grid;

namespace SmallWonders.Presentation
{
    // SW-C01b acknowledgment that the player (the giant) pointed. Draws a giant fingertip over the referent,
    // a ring on the referent, a ring at the intended recipient's feet and a short label. It shows a pending
    // point (submitted, not yet processed by Core) and then the authoritative record for a fixed number of
    // simulation ticks. Read-only: it never writes Simulation state, never draws Core RNG and has no
    // colliders. Frame time only animates the pulse; what is shown depends on Core state and ticks alone.
    // Deliberately unlike the C01a diagnostic cue: cool blue for the player's own command, not a resident need.
    // SW-C01c: once Core decides whether the recipient noticed, the label says so in plain words (inspect mode adds
    // the reason), and for AttentionTicks after a Noticed outcome the recipient's head turns toward the fingertip
    // under a small pale mark. That is attention only: nothing here implies understanding, agreement or a response.
    // SW-C01d: inspect mode adds one line with the resident's interpretation. Clean mode says nothing about it and nothing
    // is animated (SW-C01e adds a second such line for their private willingness), so the player cannot read a resident's mind or mistake noticing for successful communication.
    // SW-C01f: once the resident's own cue starts (ResidentResponseView), the label adds that they "gave a sign", not which or
    // why. A deliberate silence leaves the plain "noticed". Inspect mode adds a line with the response and its reason.
    public sealed class GiantPointView : IDisposable
    {
        public enum State { None, Pending, Valid, Invalid }
        public const int AcknowledgeTicks=40; // 10 s of simulation; the inspector keeps the full ledger.
        public const int AttentionTicks=12;   // 3 s of simulation after Core records Noticed. Presentation only.
        static readonly Color Skin=new Color(.93f,.76f,.64f),Sent=new Color(.33f,.72f,.98f),Waiting=new Color(.66f,.74f,.82f),Refused=new Color(.86f,.38f,.36f);
        public readonly Transform Root;
        readonly Simulation world;readonly SettlementPresentation view;readonly GeometryFactory geometry;readonly Camera eye;
        readonly GameObject finger,tip,ring,recipientRing,attention;readonly TextMesh label;readonly Material sent,waiting,refused;
        float clock;
        public State Shown{get;private set;}
        public long ShownSequence{get;private set;}
        public PointPerception ShownPerception{get;private set;}
        public bool AttentionShown=>attention.activeSelf&&Root.gameObject.activeSelf;
        public string Text=>label.text;
        public GiantPointView(Simulation simulation,SettlementPresentation presentation,Camera camera,Font labelFont=null)
        {
            world=simulation;view=presentation;eye=camera;geometry=new GeometryFactory(null);
            var font=labelFont?labelFont:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Root=GeometryFactory.Group("C01b player point (giant command acknowledgment)",view.Root);
            finger=geometry.Cylinder("Giant finger",Root,Vector3.zero,Vector3.one,Skin);
            tip=geometry.Sphere("Giant fingertip",Root,Vector3.zero,Vector3.one*.34f,Skin);
            ring=geometry.Ring("Pointed referent ring",Root,Vector3.zero,new Vector3(2.6f,.5f,2.6f),Sent);
            recipientRing=geometry.Ring("Intended recipient ring",Root,Vector3.zero,new Vector3(1.5f,.4f,1.5f),Sent);
            attention=geometry.Sphere("Recipient attention mark (noticed the point)",Root,Vector3.zero,Vector3.one*.13f,new Color(.96f,.95f,.86f));
            sent=ring.GetComponent<MeshRenderer>().sharedMaterial;
            waiting=Probe(Waiting);refused=Probe(Refused);
            label=GeometryFactory.Group("Player point label",Root).gameObject.AddComponent<TextMesh>();
            label.font=font;label.GetComponent<MeshRenderer>().sharedMaterial=font.material;label.fontSize=40;label.characterSize=.07f;label.anchor=TextAnchor.LowerCenter;label.color=new Color(.78f,.91f,1f);
            Hide();
        }
        // The record to acknowledge: the latest processed tick's valid point if there is one, so a double click
        // (a valid point followed by a Duplicate in the same tick) still reads as "you pointed"; else the last record.
        public static GiantPoint Acknowledged(Simulation s)
        {
            var last=s.LastPoint;if(last==null)return null;
            for(int i=s.Points.Count-1;i>=0&&s.Points[i].Tick==last.Tick;i--)if(s.Points[i].Valid)return s.Points[i];
            return last;
        }
        Material Probe(Color color){var probe=geometry.Sphere("Material probe",Root,Vector3.zero,Vector3.one,color);var m=probe.GetComponent<MeshRenderer>().sharedMaterial;probe.SetActive(false);GeometryFactory.Release(probe);return m;}
        void Hide(){Root.gameObject.SetActive(false);Shown=State.None;ShownSequence=0;ShownPerception=PointPerception.NotApplicable;label.text="";}

        // pending: the player's latest submitted command if Core has not processed it yet, else null.
        public void Draw(float activityDelta,LabCommand pending,bool details)
        {
            clock+=Mathf.Max(0,activityDelta);
            long recipient,referent,sequence,tick;State state;string outcome;GiantPoint record=null;
            if(pending!=null&&pending.Kind==LabCommandKind.Point&&pending.Tick>world.Tick)
            {recipient=pending.Target;referent=pending.Referent;sequence=pending.Sequence;tick=pending.Tick;state=State.Pending;outcome=null;}
            else
            {
                var p=Acknowledged(world);if(p==null||world.Tick-p.Tick>=AcknowledgeTicks){Hide();return;}
                recipient=p.Recipient;referent=p.Referent;sequence=p.Sequence;tick=p.Tick;state=p.Valid?State.Valid:State.Invalid;outcome=p.Outcome.ToString();record=p;
            }
            Root.gameObject.SetActive(true);Shown=state;ShownSequence=sequence;ShownPerception=record?.Perception??PointPerception.NotApplicable;
            var who=world.Agent(recipient);var what=world.Item(referent);
            bool hasReferent=what!=null&&what.Ownership!=Ownership.Retired&&view.Objects.TryGetValue(referent,out var model)&&model.Root.gameObject.activeInHierarchy;
            bool hasRecipient=who!=null&&!who.Offstage&&view.People.ContainsKey(recipient);
            Vector3 at=hasReferent?view.Objects[referent].Root.localPosition:hasRecipient?view.People[recipient].Root.localPosition:view.Cell(Grid.Width*Grid.Height/2+Grid.Width/2);
            float pulse=state==State.Pending?1:1+.10f*Mathf.Sin(clock*5);
            var material=state==State.Pending?waiting:state==State.Valid?sent:refused;
            foreach(var shape in new[]{ring,recipientRing})shape.GetComponent<MeshRenderer>().sharedMaterial=material;
            ring.SetActive(hasReferent);ring.transform.localPosition=at+Vector3.up*.05f;ring.transform.localScale=new Vector3(2.6f*pulse,.5f,2.6f*pulse);
            recipientRing.SetActive(hasRecipient);if(hasRecipient)recipientRing.transform.localPosition=view.People[recipient].Root.localPosition+Vector3.up*.03f;
            // A fingertip descending toward the referent from the viewer's side: the giant's hand, not a resident gesture.
            Vector3 toward=eye?Vector3.ProjectOnPlane(view.Root.InverseTransformDirection(-eye.transform.forward),Vector3.up):Vector3.back;
            toward=toward.sqrMagnitude>1e-4f?toward.normalized:Vector3.back;
            float hover=state==State.Pending?1.1f:.55f;Vector3 end=at+Vector3.up*hover,start=end+toward*1.6f+Vector3.up*2.8f;
            if(eye&&!eye.orthographic)start+=view.Root.InverseTransformDirection(eye.transform.right)*1.8f;
            Vector3 d=start-end;finger.transform.localPosition=(start+end)*.5f;finger.transform.localScale=new Vector3(.26f,d.magnitude,.26f);finger.transform.localRotation=Quaternion.FromToRotation(Vector3.up,d.normalized);
            tip.transform.localPosition=end;
            // Attention: only from Core's Noticed record, only for a short time after the tick it was decided.
            bool attending=record!=null&&record.Perception==PointPerception.Noticed&&hasRecipient&&world.Tick-record.PerceivedTick<AttentionTicks;
            attention.SetActive(attending);
            if(attending)
            {
                var rig=view.People[recipient];attention.transform.localPosition=rig.Root.localPosition+Vector3.up*1.28f;
                var look=Quaternion.Inverse(rig.Posture.rotation)*(tip.transform.position-rig.Head.position);
                float yaw=Mathf.Clamp(Mathf.Atan2(look.x,look.z)*Mathf.Rad2Deg,-75,75),pitch=Mathf.Clamp(-Mathf.Atan2(look.y,new Vector2(look.x,look.z).magnitude)*Mathf.Rad2Deg,-35,15);
                rig.Head.localRotation=Quaternion.Euler(pitch,yaw,0);
            }
            string whoName=who!=null?who.Name:"resident #"+recipient,whatName=what!=null?what.Kind:"object #"+referent;
            string headline=state==State.Pending?$"Pointing at the {whatName} for {whoName}…":state==State.Valid?$"You pointed at the {whatName} for {whoName}":$"Couldn't point at the {whatName} for {whoName}";
            string detail=state==State.Pending?$"PLAYER POINT #{sequence} · submitted for tick {tick}\nnot processed yet":
                state==State.Valid?$"PLAYER POINT #{sequence} · recorded tick {tick}\nPERCEPTION {Perception(record)}{(record.Interpretation==null?"":"\n"+PointInterpretationText.Summary(world,record)+"\n"+PointWillingnessText.Summary(record)+"\n"+PointResponseText.Summary(record))}\nnoticing is not understanding, agreeing or acting":
                $"PLAYER POINT #{sequence} · tick {tick} · {outcome}\nnot a valid signal, nothing to notice";
            if(state==State.Invalid&&!details)headline+=" — "+Plain(outcome);
            if(state==State.Valid&&record.Perception==PointPerception.Noticed)headline+=$"\n{whoName} noticed"+(ResidentResponseView.StateOf(world,record)>=CueState.Showing?" and gave a sign":"");
            if(state==State.Valid&&record.Perception==PointPerception.Unnoticed)headline+=$"\n{whoName} didn't notice"+(details?"":" — "+Reason(record.PerceptionReason));
            if(eye&&!eye.orthographic)label.characterSize=details?.125f:.16f;
            label.text=details?headline+"\n"+detail:headline;
            label.transform.localPosition=end+Vector3.up*(details?2.45f:3.3f);if(eye)label.transform.rotation=eye.transform.rotation; // above the fingertip, centred on the referent; the longer inspect text sits two lines lower
        }
        // Inspect-mode perception line for a valid record.
        public static string Perception(GiantPoint p)=>p.Perception switch{
            PointPerception.Pending=>$"pending · checked each tick until {p.Tick+Simulation.PointHoldTicks-1} · now {Reason(p.PerceptionReason)}, {p.ViewerDistance} cells",
            PointPerception.Noticed=>$"noticed tick {p.PerceivedTick} · {Reason(p.PerceptionReason)}, {p.ViewerDistance} cells",
            PointPerception.Unnoticed=>$"unnoticed tick {p.PerceivedTick} · {Reason(p.PerceptionReason)}"+(p.ViewerDistance>=0?$", {p.ViewerDistance} cells":""),
            _=>"not applicable"};
        public static string Reason(PerceptionReason r)=>r switch{
            PerceptionReason.Watchful=>"watching, in view",PerceptionReason.Glanced=>"glanced up from what they were doing",
            PerceptionReason.Away=>"they were away",PerceptionReason.Asleep=>"they were asleep",PerceptionReason.Absorbed=>"absorbed by something urgent",
            PerceptionReason.TooFar=>"too far away",PerceptionReason.Occupied=>"busy, and too far to glance over",PerceptionReason.Obstructed=>"their view was blocked",
            PerceptionReason.LedgerOverflow=>"record overflowed",_=>"not yet checked"};
        static string Plain(string outcome)=>outcome switch{
            "UnknownRecipient"=>"no such resident","RecipientOffstage"=>"they are away","UnknownReferent"=>"no such object",
            "ReferentUnavailable"=>"it is no longer here","StaleReferent"=>"it changed before you pointed","Duplicate"=>"already pointed",_=>outcome};
        public void Dispose(){GeometryFactory.Release(Root.gameObject);geometry.Dispose();}
    }
}
