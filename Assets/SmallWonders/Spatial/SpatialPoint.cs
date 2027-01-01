using System;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;
using ByteDance.PICO.XR;
using UnityEngine.XR;

namespace SmallWonders.Spatial
{
    // Transient input only. Open hand, pinch and release twice, each on the same stable target.
    public sealed class PointConfirmation
    {
        public long Recipient {get;private set;}
        public bool Held {get;private set;}
        public bool Ready {get;private set;}
        long pressed;
        int version;
        float neutral,age,heldTime;

        public void Clear()
        {
            Recipient=pressed=0;Ready=Held=false;age=neutral=heldTime=0;
        }

        public LabCommand Sample(Simulation world,bool valid,float dt,float gap,long hit)
        {
            if(!valid||!(dt>0&&dt<=.25f)||!(gap>=0&&gap<.3f)||
                (Recipient!=0&&(world.Agent(Recipient)?.Offstage!=false||(age+=dt)>12)))
            {Clear();return null;}
            if(!Ready)
            {
                neutral=gap>=.04f?neutral+dt:0;
                Ready=neutral>=.18f;
                return null;
            }
            if(!Held)
            {
                if(gap>.025f)return null;
                if(hit==0||(Recipient==0?world.Agent(hit)?.Offstage!=false:world.Item(hit)==null))
                {Clear();return null;}
                pressed=hit;version=Recipient==0?0:world.Item(hit).Version;
                Held=true;heldTime=0;return null;
            }
            if(hit!=pressed||(heldTime+=dt)>2||
                (Recipient!=0&&world.Item(hit)?.Version!=version))
            {Clear();return null;}
            if(gap<.04f)return null;
            if(heldTime<.08f){Clear();return null;}
            if(Recipient==0)
            {
                Recipient=pressed;Held=Ready=false;neutral=age=0;return null;
            }
            var command=new LabCommand{Kind=LabCommandKind.Point,Target=Recipient,Referent=pressed,ReferentVersion=version,Tick=world.Tick+1};
            Clear();return command;
        }
    }

    // Floor-space PICO rig. SDK joint conversion matches PXR_Hand. Never substitute the camera for a lost hand.
    public sealed class SpatialPoint : IDisposable
    {
        readonly Simulation world;
        readonly SettlementPresentation view;
        readonly Camera eye;
        readonly GeometryFactory geometry;
        readonly GiantPointView point;
        readonly ResidentResponseView signs;
        public bool Marks { set=>signs.Marks=value; }
        readonly PointConfirmation confirmation=new PointConfirmation();
        readonly GameObject cursor,ring;
        readonly TextMesh prompt;
        HandJointLocations joints;
        Vector3 lastPalm,lastEye,lastAim;
        Quaternion lastRotation;
        bool previous;
        long sequence;
        LabCommand pending;
        public bool CanExport=>world.LastCommand==sequence&&world.AppliedCommandCount==world.AppliedCommands.Count;
        float report;
        string lastStatus="";
        static XrSessionState session;
        static int interruptions;
        int observed;
        // Subscribe before XR Management starts. With permission cached, Focused can precede scene load.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Listen()
        {
            session=XrSessionState.Unknown;
            PXR_Plugin.System.SessionStateChanged-=Session;
            PXR_Plugin.System.SessionStateChanged+=Session;
        }
        static void Session(XrSessionState state)
        {
            session=state;
            if(state!=XrSessionState.Focused)interruptions++;
        }
        public SpatialPoint(Simulation s,SettlementPresenter presenter,Camera camera)
        {
            world=s;view=presenter.View;eye=camera;sequence=s.LastCommand;
            geometry=new GeometryFactory(presenter.materialTemplate);
            point=new GiantPointView(s,view,eye,presenter.labelFont);
            signs=new ResidentResponseView(s,view,eye);
            cursor=geometry.Sphere("Hand cursor",view.Root,Vector3.zero,.18f*Vector3.one,Color.cyan);
            ring=geometry.Ring("Selected resident",view.Root,Vector3.zero,new Vector3(1.3f,.4f,1.3f),Color.yellow);
            prompt=GeometryFactory.Group("Aim preview",view.Root).gameObject.AddComponent<TextMesh>();
            prompt.font=presenter.labelFont?presenter.labelFont:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            prompt.GetComponent<MeshRenderer>().sharedMaterial=prompt.font.material;
            prompt.anchor=TextAnchor.LowerCenter;prompt.fontSize=40;prompt.characterSize=.15f;
            Cancel();
        }
        public void Cancel()
        {
            previous=false;confirmation.Clear();cursor.SetActive(false);ring.SetActive(false);prompt.gameObject.SetActive(false);
        }
        public static bool HeadReady(bool focused,bool tracked,float height)=>focused&&tracked&&height>.45f&&height<3f;

        bool Joint(HandJoint index,out Vector3 pos)
        {
            pos=default;
            if(joints.jointLocations==null||joints.jointCount<=(int)index)return false;
            var j=joints.jointLocations[(int)index];
            const HandLocationStatus required=HandLocationStatus.PositionValid|HandLocationStatus.PositionTracked;
            if((j.locationStatus&required)!=required)return false;
            pos=eye.transform.parent.TransformPoint(j.pose.Position.ToVector3());
            return float.IsFinite(pos.sqrMagnitude);
        }

        public static long Pick(Simulation s,SettlementPresentation view,Ray ray,bool resident,out Vector3 anchor)
        {
            long best=0;float distance=float.PositiveInfinity;
            Vector3 center=ray.GetPoint(2);
            void Consider(long id,Vector3 p)
            {
                Vector3 v=p-ray.origin;float along=Vector3.Dot(v,ray.direction);
                if(along<=0||along>6)return;
                float miss=(v-ray.direction*along).magnitude;
                if(miss>view.Root.lossyScale.x*.64f)return;
                float score=miss/along;
                if(score<distance||(score==distance&&id<best)){best=id;distance=score;center=p;}
            }
            if(resident)
            {
                foreach(var a in s.Agents)if(!a.Offstage&&view.People.TryGetValue(a.Id,out var rig)&&rig.Root.gameObject.activeInHierarchy)
                    Consider(a.Id,rig.Root.TransformPoint(Vector3.up*.75f));
            }
            else foreach(var o in s.Items)if(o.Ownership!=Ownership.Retired&&view.Objects.TryGetValue(o.Id,out var model)&&model.Root.gameObject.activeInHierarchy)
                Consider(o.Id,model.Root.TransformPoint(Vector3.up*.15f));
            anchor=center;return best;
        }

        public void Draw(float delta,bool inspect,bool active,bool controller=false)
        {
            if(pending!=null&&world.Tick>=pending.Tick)pending=null;
            point.Draw(delta,pending,inspect);signs.Draw(delta);
            if(Application.platform!=RuntimePlatform.Android)return;
            var head=eye.transform;
            var hmd=InputDevices.GetDeviceAtXRNode(XRNode.CenterEye);
            const InputTrackingState required=InputTrackingState.Position|InputTrackingState.Rotation;
            bool tracked=hmd.TryGetFeatureValue(CommonUsages.trackingState,out var state)&&(state&required)==required;
            bool focus=PXR_Plugin.System.UPxr_GetFocusState();
            bool allowed=HeadReady(active&&Application.isFocused&&focus&&session==XrSessionState.Focused,tracked,head.position.y);
            Vector3 palm=default,thumb=default,index=default;
            bool hand=!controller&&allowed&&PXR_HandTracking.GetJointLocations(HandType.HandRight,ref joints)&&joints.isActive!=0&&
                Joint(HandJoint.JointPalm,out palm)&&Joint(HandJoint.JointThumbTip,out thumb)&&Joint(HandJoint.JointIndexTip,out index);
            float dt=Time.unscaledDeltaTime;
            var direction=palm-head.position;
            var origin=head.position;
            bool trigger=false,control=false;
            InputTrackingState buttons=InputTrackingState.None;
            if(controller&&allowed)
            {
                var device=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
                control=device.TryGetFeatureValue(CommonUsages.trackingState,out buttons)&&(buttons&required)==required&&
                    device.TryGetFeatureValue(CommonUsages.triggerButton,out trigger);
                if(control)
                {
                    Quaternion rotation=default;
                    if(!device.TryGetFeatureValue(new InputFeatureUsage<Vector3>("pointerPosition"),out var position)||
                       !device.TryGetFeatureValue(new InputFeatureUsage<Quaternion>("pointerRotation"),out rotation))
                        control=device.TryGetFeatureValue(CommonUsages.devicePosition,out position)&&
                            device.TryGetFeatureValue(CommonUsages.deviceRotation,out rotation);
                    if(control)
                    {
                        origin=palm=head.parent.TransformPoint(position);
                        direction=head.parent.TransformDirection(rotation*Vector3.forward);
                    }
                }
            }
            bool valid=(hand||control)&&float.IsFinite(palm.sqrMagnitude)&&dt>0&&dt<=.25f&&observed==interruptions&&direction.magnitude>.1f&&direction.magnitude<1.5f&&
                Vector3.Dot(head.forward,direction.normalized)>.6f&&(!previous||
                (Vector3.Angle(lastAim,direction)<25&&Vector3.Distance(lastPalm,palm)<.22f&&Vector3.Distance(lastEye,head.position)<.15f&&Quaternion.Angle(lastRotation,head.rotation)<25));
            observed=interruptions;
            float gap=control?(trigger?0:.06f):Vector3.Distance(thumb,index);
            long hit=0;
            if(!valid)Cancel();
            else
            {
                previous=true;lastAim=direction;lastPalm=palm;lastEye=head.position;lastRotation=head.rotation;
                var ray=new Ray(origin,direction);
                bool resident=confirmation.Recipient==0;
                hit=Pick(world,view,ray,resident,out var center);
                cursor.SetActive(true);cursor.transform.position=(hit==0?center:ray.GetPoint(Vector3.Distance(center,origin)))-ray.direction*.045f;
                prompt.gameObject.SetActive(hit!=0);
                if(hit!=0)
                {
                    prompt.transform.position=center+Vector3.up*.10f;prompt.transform.rotation=head.rotation;
                    prompt.text=resident?world.Agent(hit).Name:world.Agent(confirmation.Recipient).Name+"  /  "+world.Item(hit).Kind;
                }
                var cmd=confirmation.Sample(world,true,dt,gap,hit);
                if(confirmation.Held||cmd!=null)prompt.gameObject.SetActive(false);
                ring.SetActive(confirmation.Recipient!=0);
                if(confirmation.Recipient!=0)ring.transform.localPosition=view.People[confirmation.Recipient].Root.localPosition+Vector3.up*.04f;
                if(cmd!=null)
                {
                    cmd.Sequence=sequence+1;
                    if(world.Enqueue(cmd)){sequence=cmd.Sequence;pending=cmd;Debug.Log($"SW_XR submitted {cmd.Sequence} tick={cmd.Tick} resident={cmd.Target} object={cmd.Referent} v={cmd.ReferentVersion}");}
                }
            }
            string status=$"{session} app={active&&Application.isFocused} focus={focus} head={tracked} hand={hand} control={control}/{(int)buttons}/{trigger} valid={valid} ready={confirmation.Ready} held={confirmation.Held} selected={confirmation.Recipient} hit={hit}";
            report+=dt;
            if(status!=lastStatus||report>2)
            {
                Debug.Log($"SW_XR {status}");
                lastStatus=status;report=0;
            }
        }
        public void Dispose()
        {
            point.Dispose();signs.Dispose();geometry.Dispose();
            GeometryFactory.Release(cursor);GeometryFactory.Release(ring);GeometryFactory.Release(prompt.gameObject);
        }
    }
}
