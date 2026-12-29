using NUnit.Framework;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;
namespace SmallWonders.Tests
{
    public class PresentationTests
    {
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
