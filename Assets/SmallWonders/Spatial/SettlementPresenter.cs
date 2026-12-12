using System.Collections.Generic;
using UnityEngine;
using SmallWonders.Core;

namespace SmallWonders.Spatial
{
    // Geometry/animation only. Reads B1 state; never calls rules or edits authoritative positions.
    public sealed class SettlementPresenter : MonoBehaviour
    {
        public Material materialTemplate;
        public Font labelFont;
        readonly Dictionary<long,Transform> people=new Dictionary<long,Transform>(),pivots=new Dictionary<long,Transform>(),objects=new Dictionary<long,Transform>();
        readonly Dictionary<long,Transform[]> limbs=new Dictionary<long,Transform[]>();
        readonly Dictionary<long,TextMesh> names=new Dictionary<long,TextMesh>();
        readonly Dictionary<long,GameObject> food=new Dictionary<long,GameObject>();
        readonly List<Material> materials=new List<Material>();
        readonly List<Transform> frames=new List<Transform>();
        Simulation world;Transform anchor;Camera eye;TextMesh status;
        public void Initialize(Simulation simulation,Transform habitat,Camera camera)
        {
            world=simulation;anchor=habitat;eye=camera;
            foreach(var a in world.Agents)CreatePerson(a);
            foreach(var o in world.Items)CreateObject(o);
            for(int i=0;i<4;i++){
                float x=i%2==0?-8:8,z=i<2?-6:6;
                frames.Add(Shape("Calibration corner",PrimitiveType.Cube,anchor,new Vector3(x,.015f,z),new Vector3(.18f,.03f,.18f),new Color(.95f,.73f,.3f)).transform);
            }
            for(int i=0;i<4;i++){
                var bed=Shape("Rest space "+(i+1),PrimitiveType.Cube,anchor,new Vector3(4+i-7.5f,.07f,1-5.5f),new Vector3(.7f,.14f,1),new Color(.45f,.28f,.17f));
                Shape("Bedding",PrimitiveType.Cube,bed.transform,new Vector3(0,.6f,0),new Vector3(.9f,.2f,.85f),new Color(.72f,.8f,.58f));
            }
            status=Label("Settlement status",anchor,new Vector3(0,1,-6.5f),.12f);
        }
        public void Draw(HabitatCalibration calibration)
        {
            foreach(var frame in frames)frame.gameObject.SetActive(calibration.frame);
            foreach(var a in world.Agents)
            {
                var root=people[a.Id];root.gameObject.SetActive(!a.Offstage);if(a.Offstage)continue;
                Vector3 target=calibration.LogicalPosition(a.Cell)+new Vector3((a.Id%2)*.13f,0,(a.Id%3)*.09f);
                Vector3 delta=target-root.localPosition;
                root.localPosition=Vector3.Lerp(root.localPosition,target,Mathf.Min(1,Time.unscaledDeltaTime*12));
                if(delta.sqrMagnitude>.02f)root.localRotation=Quaternion.LookRotation(delta.normalized,Vector3.up);
                string family=a.Action?.Candidate.Def.Family??"Considering";
                bool walking=a.Action?.Stage==Stage.Navigate;
                bool resting=family=="Rest"&&a.Action?.Stage==Stage.Perform;
                pivots[a.Id].localRotation=resting?Quaternion.Euler(90,0,0):Quaternion.identity;
                pivots[a.Id].localPosition=resting?new Vector3(0,.28f,-.4f):Vector3.zero;
                float phase=Time.unscaledTime*7+(float)a.Id;
                for(int i=0;i<4;i++){
                    float swing=walking?Mathf.Sin(phase)*30*(i%2==0?1:-1):0;
                    if(i>=2&&family=="Eat")swing=-75;
                    if(i>=2&&(family=="Assemble"||family=="Maintain"))swing=-40+Mathf.Sin(phase)*30;
                    if(i>=2&&(family=="Inspect"||family=="Experiment"))swing=-35;
                    limbs[a.Id][i].localRotation=Quaternion.Euler(swing,0,0);
                }
                food[a.Id].SetActive((a.Action?.CarriedFood??0)>0||(family=="Eat"&&a.Action?.Stage==Stage.Perform));
                names[a.Id].gameObject.SetActive(calibration.labels);names[a.Id].text=a.Name+"\n"+family;Billboard(names[a.Id]);
            }
            foreach(var o in world.Items)
            {
                if(!objects.ContainsKey(o.Id))CreateObject(o);
                var p=objects[o.Id];p.gameObject.SetActive(o.Ownership!=Ownership.Retired);
                if(o.Ownership==Ownership.CarriedByAgent){var actor=people[o.Owner];p.localPosition=actor.localPosition+actor.localRotation*new Vector3(0,.65f,.32f);}
                else p.localPosition=calibration.LogicalPosition(o.Cell)+Vector3.up*(o.Ownership==Ownership.InstalledInProject?.3f:.1f);
            }
            status.text=$"SMALL WONDERS · B1.2\nTick {world.Tick} · {calibration.activitySpeed}x · food {world.Store+world.Source}\nProject {(world.Construction.Stage==3?"complete":"stage "+world.Construction.Stage)} · {calibration.StandingHeightMetres*100:F1} cm people";
            Billboard(status);
        }
        void CreatePerson(Agent a)
        {
            var root=new GameObject(a.Name).transform;root.SetParent(anchor,false);root.localPosition=new HabitatCalibration().LogicalPosition(a.Cell);people[a.Id]=root;
            var body=new GameObject("Posture").transform;body.SetParent(root,false);pivots[a.Id]=body;
            Color colour=Color.HSVToRGB((a.Id-1)*.23f,.6f,.9f);
            Shape("Body",PrimitiveType.Capsule,body,new Vector3(0,.48f,0),new Vector3(.32f,.28f,.25f),colour);
            Shape("Head",PrimitiveType.Sphere,body,new Vector3(0,.92f,0),Vector3.one*.32f,new Color(.92f,.81f,.63f));
            Shape("Facing",PrimitiveType.Cube,body,new Vector3(0,.94f,.16f),new Vector3(.12f,.04f,.04f),new Color(.08f,.13f,.15f));
            var parts=new Transform[4];for(int i=0;i<4;i++)parts[i]=Shape(i<2?"Leg":"Arm",PrimitiveType.Capsule,body,new Vector3((i%2==0?-1:1)*(i<2?.1f:.23f),i<2?.18f:.5f,0),new Vector3(.09f,i<2?.16f:.17f,.09f),colour).transform;limbs[a.Id]=parts;
            food[a.Id]=Shape("Serving proxy",PrimitiveType.Sphere,root,new Vector3(0,.62f,.34f),Vector3.one*.2f,new Color(.95f,.4f,.19f));food[a.Id].SetActive(false);
            names[a.Id]=Label("Observable action",root,new Vector3(0,1.35f,0),.1f);
        }
        void CreateObject(Item o)
        {
            Vector3 point=new HabitatCalibration().LogicalPosition(o.Cell)+Vector3.up*.1f;
            var kind=o.Kind;PrimitiveType primitive=kind=="bead"?PrimitiveType.Sphere:kind=="cap"||kind=="spool"||kind=="source"?PrimitiveType.Cylinder:PrimitiveType.Cube;
            Vector3 size=kind=="card"?new Vector3(.8f,.05f,.55f):kind=="clip"?new Vector3(.15f,.08f,.7f):kind=="shelter"?new Vector3(1.25f,.3f,.9f):new Vector3(.55f,.14f,.55f);
            Color colour=kind=="bead"?new Color(.3f,.7f,.95f):kind=="cap"?new Color(.95f,.7f,.2f):kind=="food"||kind=="source"?new Color(.9f,.4f,.2f):new Color(.65f,.72f,.56f);
            var obj=Shape(kind+" #"+o.Id,primitive,anchor,point,size,colour);objects[o.Id]=obj.transform;
            if(kind=="spool")Shape("Thread",PrimitiveType.Cylinder,obj.transform,Vector3.zero,new Vector3(.7f,1.8f,.7f),new Color(.65f,.3f,.35f));
            if(kind=="cap")Shape("Dish centre",PrimitiveType.Cylinder,obj.transform,new Vector3(0,.55f,0),new Vector3(.8f,.08f,.8f),new Color(.4f,.28f,.1f));
        }
        GameObject Shape(string name,PrimitiveType type,Transform parent,Vector3 point,Vector3 scale,Color colour)
        {
            var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=point;g.transform.localScale=scale;
            var m=new Material(materialTemplate);m.color=colour;materials.Add(m);g.GetComponent<Renderer>().sharedMaterial=m;Destroy(g.GetComponent<Collider>());return g;
        }
        TextMesh Label(string name,Transform parent,Vector3 point,float size)
        {
            var text=new GameObject(name).AddComponent<TextMesh>();text.transform.SetParent(parent,false);text.transform.localPosition=point;text.font=labelFont;text.GetComponent<Renderer>().sharedMaterial=labelFont.material;text.fontSize=56;text.characterSize=size;text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.color=Color.white;return text;
        }
        void Billboard(TextMesh text){if(eye)text.transform.rotation=eye.transform.rotation;}
        void OnDestroy(){foreach(var m in materials)if(m)Destroy(m);}
    }
}
