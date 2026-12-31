using NUnit.Framework;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;
namespace SmallWonders.Tests
{
    public class PresentationTests
    {
        [Test]
        public void NavigationStraddlesCommitWithoutChangingAuthority()
        {
            var catalog=Catalog.Load(Resources.Load<TextAsset>("actions").text);
            var sim=new Simulation(catalog,42);
            var reference=new Simulation(catalog,42);
            var parent=new GameObject("Route sampling");
            try {
                using var view=new SettlementPresentation(sim,parent.transform,null,false);
                int steady=0,turns=0,offstage=0;
                for(int tick=1;tick<=300;tick++)
                {
                    sim.Step();
                    for(int frame=0;frame<5;frame++)
                    {
                        var root=view.People[1].Root;
                        var position=root.localPosition;
                        var rotation=root.localRotation;
                        bool active=root.gameObject.activeSelf;
                        view.Draw(.05f,false,false,false,frame*.05f);
                        var a=sim.Agent(1);
                        if(a.Offstage) { Assert.IsFalse(root.gameObject.activeSelf); offstage++; continue; }
                        if(active) {
                            float angle=Quaternion.Angle(rotation,root.localRotation);
                            Assert.LessOrEqual(angle,23.3f);
                            if(angle>1)turns++;
                        }
                        Assert.LessOrEqual(Vector3.Distance(root.localPosition,view.Cell(a.Cell)),.501f);
                        var x=a.Action;
                        if(x?.Stage==Stage.Navigate && x.PathIndex>1 && x.PathIndex<x.Candidate.Path.Length)
                        {
                            Assert.AreEqual(.10f,Vector3.Distance(position,root.localPosition),.002f);
                            steady++;
                        }
                        position=root.localPosition;
                        view.Draw(0,false,false,false);
                        Assert.AreEqual(position,root.localPosition,"Pause must hold mid-step");
                    }
                }
                Assert.Greater(steady,40);
                Assert.Greater(turns,10);
                Assert.Greater(offstage,0);
                reference.Step(300);
                Assert.AreEqual(reference.CanonicalHash(),sim.CanonicalHash());
            }
            finally { Object.DestroyImmediate(parent); }
        }

        [Test] public void SharedPresentationIsReadOnlyAndPhysicsFree()
        {
            var catalog=Catalog.Load(Resources.Load<TextAsset>("actions").text);var sim=new Simulation(catalog,42);var parent=new GameObject("Disposable presentation test");
            using(var view=new SettlementPresentation(sim,parent.transform,null,true)){
                for(int i=0;i<100;i++){sim.Step(16);string hash=sim.CanonicalHash();view.Draw(.1f,false,false,false);Assert.AreEqual(hash,sim.CanonicalHash(),"Presentation changed authoritative state/RNG");}
                Assert.AreEqual(sim.Items.Count,view.Objects.Count);Assert.AreEqual(4,view.People.Count);Assert.IsEmpty(parent.GetComponentsInChildren<Collider>(true));Assert.IsEmpty(parent.GetComponentsInChildren<Rigidbody>(true));
                view.ShowCharacters(false);Assert.Greater(view.Triangles,0);Assert.Less(view.Triangles,50000);Assert.Less(view.Renderers,400);
            }Object.DestroyImmediate(parent);
        }
        [Test] public void DebugLayersToggleIndependentlyAndPoseFollowsAuthority()
        {
            var sim=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42);var parent=new GameObject("Disposable pose test");
            using(var view=new SettlementPresentation(sim,parent.transform,null,true)){
                view.Draw(0,true,false,false);Assert.IsTrue(view.Labels.gameObject.activeSelf);Assert.IsFalse(view.Footprint.gameObject.activeSelf);Assert.IsFalse(view.Diagnostics.gameObject.activeSelf);
                view.Draw(0,false,true,false);Assert.IsFalse(view.Labels.gameObject.activeSelf);Assert.IsTrue(view.Footprint.gameObject.activeSelf);Assert.IsFalse(view.Diagnostics.gameObject.activeSelf);
                view.Draw(0,false,false,true);Assert.IsFalse(view.Labels.gameObject.activeSelf);Assert.IsFalse(view.Footprint.gameObject.activeSelf);Assert.IsTrue(view.Diagnostics.gameObject.activeSelf);
                var a=sim.Agents[0];a.Action=new ActionState{Stage=Stage.Perform,Candidate=new Candidate{Def=sim.Catalog.Actions.Find(x=>x.Id=="nap"),Cell=a.Cell,Target=1000}};Assert.AreEqual(HabitatPose.Sleeping,view.Pose(a));
                a.Action.Stage=Stage.Navigate;Assert.AreEqual(HabitatPose.Walking,view.Pose(a));a.Action.Carrying=true;Assert.AreEqual(HabitatPose.Carrying,view.Pose(a));
                a.Offstage=true;view.Draw(0,true,false,false);Assert.IsFalse(view.People[a.Id].Root.gameObject.activeSelf);Assert.IsFalse(view.Labels.Find(a.Name).gameObject.activeSelf);
                var card=sim.Item(107);card.Decoration=1;view.Draw(0,false,false,false);Assert.IsTrue(view.Objects[107].Decorated.gameObject.activeSelf);Assert.IsFalse(view.Objects[107].Plain.gameObject.activeSelf);
            }Object.DestroyImmediate(parent);
        }
    }
}
