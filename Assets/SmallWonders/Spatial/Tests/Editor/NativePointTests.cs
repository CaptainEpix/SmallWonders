using NUnit.Framework;
using SmallWonders.Core;
using UnityEngine;
using SmallWonders.Presentation;

namespace SmallWonders.Spatial.Tests
{
    public sealed class NativePointTests
    {
        static Simulation Home()
        {
            var s=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42);
            s.Step(2);return s;
        }

        static LabCommand Pinch(PointConfirmation c,Simulation s,long target)
        {
            for(int i=0;i<3;i++)Assert.IsNull(c.Sample(s,true,.1f,.06f,target));
            Assert.IsNull(c.Sample(s,true,.1f,.01f,target));
            Assert.IsTrue(c.Held);
            return c.Sample(s,true,.1f,.06f,target);
        }

        [Test] public void NativeSelectionsUseTheSameLedger()
        {
            var s=Home();var c=new PointConfirmation();
            for(long id=1;id<=4;id++)
            {
                Assert.IsNull(Pinch(c,s,id));
                var cmd=Pinch(c,s,113);
                Assert.AreEqual(s.Item(113).Version,cmd.ReferentVersion);
                Assert.AreEqual(3,cmd.Tick);Assert.AreEqual(id,cmd.Target);
                cmd.Sequence=id;Assert.IsTrue(s.Enqueue(cmd));
            }
            s.Step(9);
            Assert.AreEqual("c3fc39f306e6dcadca1a24af484e911016a522fe9f8f1f84cd1682464b43ab4d",s.CanonicalHash());
            Assert.AreEqual(CommunicativeIntent.StaySilent,s.Points[1].Response.Intent);
            Assert.AreEqual(Disposition.Inclined,s.Points[1].Willingness.Disposition);
        }

        [Test] public void UnfinishedAndOverlongHoldsDoNotSubmit()
        {
            var s=Home();
            foreach(int frames in new[]{0,22})
            {
                var c=new PointConfirmation();Pinch(c,s,1);
                for(int i=0;i<3;i++)c.Sample(s,true,.1f,.06f,113);
                for(int i=0;i<=frames;i++)Assert.IsNull(c.Sample(s,true,.1f,.01f,113));
                Assert.IsNull(c.Sample(s,true,.01f,.06f,113));
                Assert.AreEqual(0,c.Recipient);
            }
            var expired=new PointConfirmation();Pinch(expired,s,1);
            for(int i=0;i<125;i++)Assert.IsNull(expired.Sample(s,true,.1f,.06f,113));
            Assert.AreEqual(0,expired.Recipient);
        }

        [Test] public void InterruptedPinchRequiresFreshSelection()
        {
            Assert.IsFalse(SpatialPoint.HeadReady(true,true,0));
            Assert.IsFalse(SpatialPoint.HeadReady(false,true,1.65f));
            Assert.IsFalse(SpatialPoint.HeadReady(true,false,1.65f));
            foreach(string cause in new[]{"tracking","gap","miss","moved","version","focus"})
            {
                var s=Home();var c=new PointConfirmation();
                for(int i=0;i<6;i++)Assert.IsNull(c.Sample(s,true,.1f,.01f,2));
                Assert.IsFalse(c.Ready);
                Pinch(c,s,2);
                for(int i=0;i<3;i++)c.Sample(s,true,.1f,.06f,113);
                c.Sample(s,true,.1f,.01f,113);
                if(cause=="version")s.Item(113).Version++;
                if(cause=="focus")c.Clear();
                Assert.IsNull(c.Sample(s,cause!="tracking",cause=="gap"?.5f:.1f,.06f,cause=="miss"?0:cause=="moved"?114:113),cause);
                Assert.AreEqual(0,c.Recipient,cause);
                Assert.IsFalse(c.Held);
            }
        }

        [Test] public void EmulatorTraceMatchesEditor()
        {
            var trace=JsonUtility.FromJson<CommandTrace>(System.IO.File.ReadAllText("Evidence/C02a/live-replay.json"));
            var s=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),trace.Seed);
            Assert.AreEqual(Simulation.CoreVersion,trace.CoreVersion);
            Assert.AreEqual(s.Catalog.SourceHash,trace.Definitions);
            Assert.AreEqual(4,trace.Commands.Length);
            foreach(var cmd in trace.Commands)Assert.IsTrue(s.Enqueue(cmd));
            s.Step(checked((int)trace.Ticks));
            Assert.AreEqual(trace.ExpectedHash,s.CanonicalHash());
        }

        [Test] public void CalibratedRayAndDrawingLeaveWorldUntouched()
        {
            var s=Home();string before=s.CanonicalHash();
            var root=new GameObject("C02a test");root.transform.position=new Vector3(0,.85f,2.6f);
            root.transform.localScale=Vector3.one*.085f;
            root.transform.rotation=Quaternion.Euler(0,16,0);
            var camera=root.AddComponent<Camera>();
            var presenter=root.AddComponent<SettlementPresenter>();
            presenter.Initialize(s,root.transform,camera);
            var v=presenter.View;var eye=new Vector3(0,1.65f,0);
            using(var input=new SpatialPoint(s,presenter,camera))
            {
                Vector3 center=v.Objects[113].Root.TransformPoint(Vector3.up*.15f);
                Assert.AreEqual(113,SpatialPoint.Pick(s,v,new Ray(eye,center-eye),false,out _));
                center=v.People[2].Root.TransformPoint(Vector3.up*.75f);
                Assert.AreEqual(2,SpatialPoint.Pick(s,v,new Ray(eye,center-eye),true,out _));
                Assert.AreEqual(0,SpatialPoint.Pick(s,v,new Ray(eye,Vector3.back),true,out _));
                input.Draw(.1f,false,false);input.Draw(.1f,true,false);
                Assert.AreEqual(before,s.CanonicalHash());
            }
            Object.DestroyImmediate(root);
        }
    }
}
