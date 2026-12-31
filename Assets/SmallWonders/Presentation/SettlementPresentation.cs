using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SmallWonders.Core;
using Grid=SmallWonders.Core.Grid;

namespace SmallWonders.Presentation
{
    // Read-only presentation shared by desktop and XR. Interpolation/poses have no core authority.
    public sealed class SettlementPresentation : IDisposable
    {
        public readonly Transform Root,Labels,Footprint,Diagnostics;
        public readonly Dictionary<long,HumanoidRig> People=new Dictionary<long,HumanoidRig>();
        public readonly Dictionary<long,HouseholdModel> Objects=new Dictionary<long,HouseholdModel>();
        readonly Dictionary<long,TextMesh> names=new Dictionary<long,TextMesh>();
        readonly Dictionary<long,GameObject> food=new Dictionary<long,GameObject>();
        readonly Dictionary<long,VelunuView> characters=new Dictionary<long,VelunuView>();
        public void ShowCharacters(bool enabled)
        {
            foreach(var character in characters.Values) character.Show(enabled);
        }
        readonly HouseholdModel[] beds;readonly Simulation world;readonly GeometryFactory geometry;readonly Camera eye;readonly bool centered;readonly Font font;readonly TextMesh status;float clock;
        public SettlementPresentation(Simulation simulation,Transform parent,Camera camera,bool center,Material material=null,Font labelFont=null)
        {
            world=simulation;eye=camera;centered=center;font=labelFont?labelFont:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");geometry=new GeometryFactory(material);
            Root=GeometryFactory.Group("Shared household presentation",parent);Labels=GeometryFactory.Group("Developer labels",Root);Footprint=GeometryFactory.Group("Calibration footprint",Root);Diagnostics=GeometryFactory.Group("Diagnostic text",Root);
            foreach(var a in world.Agents)
            {
                var rig=new HumanoidRig(geometry,Root,a.Name,(int)a.Id-1);
                People.Add(a.Id,rig);
                rig.Root.localPosition=Cell(a.Cell);
                names.Add(a.Id,Label(a.Name,Labels,.11f));
                var character=new VelunuView(rig,a.Id);
                characters.Add(a.Id,character);
                character.Show(true);
                food.Add(a.Id,geometry.Sphere("Authoritative serving proxy",rig.CarryPoint,Vector3.zero,Vector3.one*.16f,new Color(.70f,.25f,.13f)));
            }
            foreach(var item in world.Items)Objects.Add(item.Id,new HouseholdModel(geometry,Root,item.Kind,item.Kind+" #"+item.Id));
            beds=new HouseholdModel[world.Agents.Count];for(int i=0;i<beds.Length;i++){beds[i]=new HouseholdModel(geometry,Root,"bed","Claimed matchbox bed "+(i+1));beds[i].Root.localPosition=Cell(HabitatLayout.Bed(i));}
            foreach(var v in new[]{new Vector3(-.5f,.02f,-.5f),new Vector3(15.5f,.02f,-.5f),new Vector3(15.5f,.02f,11.5f),new Vector3(-.5f,.02f,11.5f)})geometry.Box("Footprint corner",Footprint,v-(centered?new Vector3(7.5f,0,5.5f):Vector3.zero),new Vector3(.14f,.04f,.14f),new Color(.9f,.65f,.2f));
            status=Label("Settlement diagnostics",Diagnostics,.12f);status.transform.localPosition=Cell(8)+new Vector3(0,1.5f,-1);
            Draw(0,false,false,false);
        }
        public Vector3 Cell(int cell)=>new Vector3(cell%Grid.Width-(centered?7.5f:0),0,cell/Grid.Width-(centered?5.5f:0));
        TextMesh Label(string name,Transform parent,float size){var t=GeometryFactory.Group(name,parent).gameObject.AddComponent<TextMesh>();t.font=font;t.GetComponent<MeshRenderer>().sharedMaterial=font.material;t.fontSize=40;t.characterSize=size;t.anchor=TextAnchor.MiddleCenter;t.color=new Color(.94f,.91f,.79f);return t;}
        public void Draw(float activityDelta,bool labels,bool footprint,bool diagnostics,float remainder=0)
        {
            clock+=Mathf.Max(0,activityDelta);Labels.gameObject.SetActive(labels);Footprint.gameObject.SetActive(footprint);Diagnostics.gameObject.SetActive(diagnostics);
            foreach(var a in world.Agents){
                var rig=People[a.Id];
                var character=characters[a.Id];
                rig.Root.gameObject.SetActive(!a.Offstage);
                names[a.Id].gameObject.SetActive(!a.Offstage);
                if(a.Offstage) { rig.LastTick=-1;character.Suspend();continue; }
                var pose=Pose(a);
                Vector3 target=Cell(a.Cell);
                Place(a,rig,activityDelta,remainder,out float distance);
                rig.Apply(pose,distance>0,clock,(int)a.Id);
                character.Draw(rig,distance,activityDelta);
                if(pose!=HabitatPose.Sleeping)
                {
                    var life=a.Life;
                    float strength=life.Intensity*.001f;
                    float nod=Mathf.Sin(clock*5+a.Id);
                    float pitch=life.Mood==Affect.Sad?23:life.Mood==Affect.Joyful?-12+nod*12:
                        life.Mood==Affect.Anxious?-16:life.Mood==Affect.Curious?-10:0;
                    float yaw=life.Mood==Affect.Irritated?nod*22:0;
                    if(life.Focus!=0&&world.Tick-life.Onset<24&&pose!=HabitatPose.Chatting)
                    {
                        var peer=world.Agent(life.Focus);
                        if(peer!=null&&world.Visible(a,peer.Cell,5))
                        {
                            var local=Quaternion.Inverse(rig.Root.localRotation)*(Cell(peer.Cell)-target);
                            yaw+=Mathf.Clamp(Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg,-52,52);
                        }
                    }
                    rig.Head.localRotation*=Quaternion.Euler(pitch*strength,yaw*strength,life.Mood==Affect.Curious?16*strength:0);
                }
                food[a.Id].SetActive((a.Action?.CarriedFood??0)>0||(a.Action?.Stage==Stage.Perform&&a.Action.Candidate.Def.Family=="Eat"));
                var label=names[a.Id];label.transform.localPosition=rig.Root.localPosition+Vector3.up*1.35f;label.text=a.Name+"\n"+(a.Action?.Candidate.Def.Id??"considering")+" / "+a.Life.Mood;Billboard(label);
            }
            foreach(var item in world.Items){if(!Objects.ContainsKey(item.Id))Objects.Add(item.Id,new HouseholdModel(geometry,Root,item.Kind,item.Kind+" #"+item.Id));var model=Objects[item.Id];model.Root.gameObject.SetActive(item.Ownership!=Ownership.Retired);model.Root.localRotation=Quaternion.identity;
                if(item.Ownership==Ownership.CarriedByAgent&&People.TryGetValue(item.Owner,out var owner)){model.Root.position=owner.CarryPoint.position;model.Root.rotation=owner.CarryPoint.rotation;}
                else {model.Root.localPosition=Cell(item.Cell);if(item.Kind=="cap"&&world.Construction.Stage==2)model.Root.localRotation=Quaternion.Euler(0,0,Mathf.Lerp(48,0,(float)world.Construction.Progress/world.Construction.RequiredWork));}
                model.Update(item.Kind=="food"?world.Store:item.Kind=="source"?world.Source:item.Quantity,item.Decoration);
            }
            for(int i=0;i<beds.Length;i++)beds[i].Update(0,0,world.BedUntidy[i]);
            if(diagnostics){status.text=$"tick {world.Tick} | food {world.Store}+{world.Source} | project {world.Construction.Stage}\n{world.CanonicalHash().Substring(0,16)}";Billboard(status);}
        }
        // A route edge takes two 250 ms ticks. Straddle its commit by one tick
        // on either side, so the last edge ends as Perform begins. Never seek
        // past the adjacent cell, even when several ticks arrived in one frame.
        void Place(Agent a, HumanoidRig rig, float dt, float remainder, out float distance)
        {
            var action=a.Action;
            var path=action?.Candidate.Path;
            var root=rig.Root;
            var start=root.localPosition;
            distance=0;
            bool reset=rig.LastTick<0 || world.Tick-rig.LastTick>3;
            if(!reset && dt==0 && rig.LastTick==world.Tick)return;
            if(dt==0)characters[a.Id].Suspend();
            if(a.Cell!=rig.LastCell || reset) {
                rig.PreviousCell=reset?a.Cell:rig.LastCell;
                rig.LastCell=a.Cell;
            }
            rig.LastTick=world.Tick;
            Vector3 pos=Cell(a.Cell);
            Vector3 face=Vector3.zero;
            bool moving=false;
            if(action?.Stage==Stage.Navigate && path!=null && path.Length>0)
            {
                bool committed=action.MoveTick==0;
                int edge=action.PathIndex-(committed?1:0);
                if(edge>=0 && edge<path.Length)
                {
                    var from=Cell(!committed?a.Cell:edge>0?path[edge-1]:rig.PreviousCell);
                    var to=Cell(path[edge]);
                    float t=(committed ? .5f : 0)+Mathf.Clamp(remainder,0,.25f)*2;
                    // Ease only the ends of a journey. Interior cells share velocity.
                    float u=t;
                    if(edge==0 && t<.5f)u=t*t*(4-4*t);
                    if(edge==path.Length-1 && t>.5f)u=1-4*t*(1-t)*(1-t);
                    pos=Vector3.Lerp(from,to,u);
                    face=to-from;
                    if(face.sqrMagnitude>0 && edge+1<path.Length && t>.68f)
                        face=Vector3.Slerp(face,Cell(path[edge+1])-to,(t-.68f)*1.56f);
                    moving=true;
                }
            }
            if(!moving) {
                if(path!=null && action.PathIndex<path.Length &&
                    (action.Stage==Stage.Reserved || action.Stage==Stage.Navigate))
                    face=Cell(path[action.PathIndex])-pos;
                else if(Pose(a)==HabitatPose.Sleeping)face=Vector3.forward;
                else if(action!=null || rig.Pose==HabitatPose.Chatting)face=Target(a)-pos;
                // Release a cancelled half-step without walking on the spot.
                if(!reset && dt>0)pos=Vector3.MoveTowards(start,pos,dt*2.3f);
            }
            root.localPosition=pos;
            if(moving && !reset)distance=Vector3.Distance(start,pos);
            face.y=0;
            if(face.sqrMagnitude>.001f) {
                var look=Quaternion.LookRotation(face);
                root.localRotation=reset || dt==0?look:Quaternion.RotateTowards(root.localRotation,look,dt*465);
            }
        }

        void Billboard(TextMesh text){if(eye)text.transform.rotation=eye.transform.rotation;}
        Vector3 Target(Agent a)
        {
            var c=a.Action?.Candidate;if(c==null){var social=world.Claims.FirstOrDefault(x=>x.Resource==10000+a.Id&&x.Actor!=a.Id);if(social!=null)return Cell(world.Agent(social.Actor).Cell);return Cell(a.Cell)+Vector3.forward;}
            if(c.Def.Family=="Relax"){var company=world.Agents.Where(x=>x.Id!=a.Id&&!x.Offstage&&Grid.Distance(x.Cell,a.Cell)<=3).OrderBy(x=>Grid.Distance(x.Cell,a.Cell)).ThenBy(x=>x.Id).FirstOrDefault();if(company!=null)return Cell(company.Cell);}
            var other=world.Agent(c.Target);if(other!=null&&other.Id!=a.Id)return Cell(other.Cell);
            var item=world.Items.FirstOrDefault(x=>x.Id==c.Target);if(item!=null)return Cell(item.Cell);
            if(c.Def.Family=="Rest")return Cell(a.Cell)+Vector3.back;
            if(c.Def.Family=="Assemble"||c.Def.Family=="Deliver")return Cell(world.Construction.Cell);
            if(c.Def.Family=="Tend"&&c.Target>=1000&&c.Target<1008)return Cell(HabitatLayout.Bed((int)c.Target-1000));
            return Cell(c.Cell)+Vector3.forward;
        }
        public HabitatPose Pose(Agent a)
        {
            var action=a.Action;if(action==null)return world.Claims.Any(x=>x.Resource==10000+a.Id&&x.Actor!=a.Id)?HabitatPose.Chatting:HabitatPose.Quiet;
            if(action.Carrying||action.CarriedFood>0)return HabitatPose.Carrying;
            if(action.Stage==Stage.Navigate)return HabitatPose.Walking;if(action.Stage!=Stage.Perform)return HabitatPose.Standing;
            switch(action.Candidate.Def.Family){case "Rest":return HabitatPose.Sleeping;case "Eat":return HabitatPose.Eating;case "Observe":return HabitatPose.Observing;case "Gather":return HabitatPose.Gathering;case "Assemble":case "Maintain":return HabitatPose.Constructing;case "Practice":return HabitatPose.Practicing;case "Decorate":return HabitatPose.Decorating;case "Tend":return HabitatPose.Tending;case "Chat":return HabitatPose.Chatting;case "Relax":case "Quiet":return HabitatPose.Sitting;case "Play":case "Inspect":case "Experiment":return HabitatPose.Inspecting;default:return HabitatPose.Quiet;}
        }
        public int Renderers=>Root.GetComponentsInChildren<Renderer>().Count(x=>x.enabled&&x.gameObject.activeInHierarchy);
        public int Triangles=>Root.GetComponentsInChildren<MeshFilter>().Where(x=>x.GetComponent<MeshRenderer>().enabled&&x.gameObject.activeInHierarchy).Sum(x=>x.sharedMesh.triangles.Length/3)
            +Root.GetComponentsInChildren<SkinnedMeshRenderer>().Where(x=>x.enabled).Sum(x=>(int)x.sharedMesh.GetIndexCount(0)/3);
        public void Dispose(){GeometryFactory.Release(Root.gameObject);geometry.Dispose();}
    }
}
