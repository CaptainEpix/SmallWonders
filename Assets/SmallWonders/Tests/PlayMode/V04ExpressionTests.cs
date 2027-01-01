using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SmallWonders.Core;
using SmallWonders.Desktop;
using SmallWonders.Presentation;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SmallWonders.Tests
{
    public class V04ExpressionTests
    {
        // Equal frames, so a busy machine cannot decide what happens between two checks.
        [SetUp] public void FixedFrames()=>Time.captureDeltaTime=1f/60;
        [TearDown] public void RealFrames()=>Time.captureDeltaTime=0;
        static IEnumerator Open()
        {
            yield return SceneManager.LoadSceneAsync("Laboratory");
            yield return null;
        }
        static DesktopLab Lab()=>GameObject.Find("Laboratory").GetComponent<DesktopLab>();
        static SkinnedMeshRenderer Skin(DesktopLab lab,long id)=>lab.GetComponentsInChildren<SkinnedMeshRenderer>().Single(x=>x.transform.parent.name==lab.World.Agent(id).Name);
        static Transform Bone(SkinnedMeshRenderer skin,string name)=>skin.bones.Single(b=>b.name==name);
        static float[] Shapes(SkinnedMeshRenderer skin)=>Enumerable.Range(0,skin.sharedMesh.blendShapeCount).Select(skin.GetBlendShapeWeight).ToArray();
        static void Advance(DesktopLab lab,long tick){while(lab.World.Tick<tick)lab.StepOnce();}

        [UnityTest] public IEnumerator HouseholdStaysIdenticalWithExpressionOnOffAndReset()
        {
            if(!PopulationMesh.Available)yield break;
            yield return Open();
            var lab=Lab();
            lab.StartObservation(false);lab.SetSpeed(16);
            bool toggled=false;
            for(int f=0;f<900&&lab.World.Tick<480;f++)
            {
                yield return null;
                if(!toggled&&lab.World.Tick>200){toggled=true;lab.ToggleExpression();}
                else if(toggled&&lab.World.Tick>300&&!lab.View.Expressive)lab.ToggleExpression();
            }
            Assert.Greater(lab.World.Tick,300);
            var plain=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42);
            plain.Step((int)lab.World.Tick);
            Assert.AreEqual(plain.CanonicalHash(),lab.World.CanonicalHash());
            lab.StartObservation(true);
            yield return null;yield return new WaitForFixedUpdate();
            var first=Shapes(Skin(lab,1));
            lab.StartObservation(true);
            yield return null;yield return new WaitForFixedUpdate();
            // The idle clip advances by one real frame, so the gaze may differ by a fraction of a degree.
            var again=Shapes(Skin(lab,1));
            for(int i=0;i<first.Length;i++)Assert.AreEqual(first[i],again[i],1f,"Reset returns to the same face");
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator PausedFacesHoldStillAndInspectionLeavesThemAlone()
        {
            if(!PopulationMesh.Available)yield break;
            yield return Open();
            var lab=Lab();lab.StartObservation(false);
            for(int i=0;i<120;i++)yield return null;
            lab.TogglePause();
            yield return null;yield return new WaitForFixedUpdate();
            var skins=lab.World.Agents.Where(a=>!a.Offstage).Select(a=>Skin(lab,a.Id)).ToArray();
            var shapes=skins.Select(Shapes).ToArray();
            var heads=skins.Select(s=>Bone(s,"Head").rotation).ToArray();
            for(int i=0;i<25;i++)yield return null;
            yield return new WaitForFixedUpdate();
            for(int i=0;i<skins.Length;i++)
            {
                CollectionAssert.AreEqual(shapes[i],Shapes(skins[i]));
                Assert.Less(Quaternion.Angle(heads[i],Bone(skins[i],"Head").rotation),.1f);
            }
            var hash=lab.World.CanonicalHash();
            lab.ReviewAppearance();
            for(int i=0;i<20;i++)yield return null;
            Assert.IsNotEmpty(GameObject.Find("Appearance review").GetComponentsInChildren<SkinnedMeshRenderer>());
            lab.ReviewAppearance();
            yield return null;yield return new WaitForFixedUpdate();
            for(int i=0;i<skins.Length;i++)CollectionAssert.AreEqual(shapes[i],Shapes(skins[i]));
            Assert.AreEqual(hash,lab.World.CanonicalHash());
            LogAssert.NoUnexpectedReceived();
        }

        // The real D08 group: Pip acknowledges, Tern keeps silent, Moss shows interest, Wren declines.
        [UnityTest] public IEnumerator PointedResidentsGlanceAlikeThenAnswerWithTheirBodies()
        {
            if(!PopulationMesh.Available)yield break;
            yield return Open();
            var lab=Lab();
            var replies=new HashSet<CommunicativeIntent>();
            int silent=0;
            for(long id=1;id<=4;id++)
            {
                lab.StartObservation(true); // paused at tick 2
                lab.Select(id);Assert.IsTrue(lab.SubmitPoint(113));
                var still=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42);
                GiantPoint point=null;
                for(int i=0;i<12&&(point==null||point.Perception!=PointPerception.Noticed);i++){lab.StepOnce();point=lab.World.Points.LastOrDefault();}
                if(point?.Perception!=PointPerception.Noticed)continue;
                yield return null;yield return new WaitForFixedUpdate();
                Assert.AreEqual(LookAt.Gesture,lab.View.Performance(id).Look.Kind);
                Assert.IsNull(lab.View.Performance(id).Reply);
                var camera=Camera.main;
                Advance(lab,point.PerceivedTick+ResidentResponseView.BeatTicks+2);
                yield return null;yield return new WaitForFixedUpdate();
                var reply=lab.View.Performance(id).Reply;
                if(!point.Response.Communicated)
                {
                    silent++;Assert.IsNull(reply);Assert.AreNotEqual(LookAt.Giant,lab.View.Performance(id).Look.Kind);
                }
                else
                {
                    Assert.AreEqual(point.Response.Intent,reply);replies.Add(reply.Value);
                    // Once an answer has begun, moving the camera does not move the head.
                    var head=Bone(Skin(lab,id),"Head");var before=head.rotation;
                    camera.transform.position+=new Vector3(-14,3,-20);
                    lab.TogglePause();yield return null;lab.TogglePause();yield return null;yield return new WaitForFixedUpdate();
                    Assert.Less(Quaternion.Angle(before,head.rotation),9,"The head followed the camera");
                }
                lab.ToggleMarks();yield return null;
                Assert.IsNull(lab.ResponseView.Showing(id));lab.ToggleMarks();
                Advance(lab,point.PerceivedTick+ResidentResponseView.BeatTicks+ResidentResponseView.CueTicks+1);
                yield return null;
                Assert.IsNull(lab.View.Performance(id).Reply,"Back to their own affairs");
                still.Enqueue(lab.World.AppliedCommands.Single());still.Step((int)lab.World.Tick);
                Assert.AreEqual(still.CanonicalHash(),lab.World.CanonicalHash());
            }
            TestContext.WriteLine("answers "+string.Join(", ",replies)+" · silent "+silent);
            Assert.GreaterOrEqual(replies.Count,2);Assert.Greater(silent,0);
            LogAssert.NoUnexpectedReceived();
        }

        // Two identical bodies, one with every upper-body channel busy. Feet and carrying hands must agree.
        [UnityTest] public IEnumerator ExpressionNeverMovesFeetOrTheThingCarried()
        {
            if(!PopulationMesh.Available)yield break;
            var stage=new GameObject("V04 pair");
            foreach(var (pose,speed) in new[]{(HabitatPose.Walking,1.7f),(HabitatPose.Carrying,1.7f),(HabitatPose.Carrying,0f),(HabitatPose.Sitting,0f)})
            {
                var plain=new ExpressionPreview(stage.transform,3,Appearance.For(3),null,Vector3.zero,0);
                var busy=new ExpressionPreview(stage.transform,3,Appearance.For(3),null,Vector3.zero,0);
                SkinnedMeshRenderer a=plain.Root.GetComponentInChildren<SkinnedMeshRenderer>(),b=busy.Root.GetComponentInChildren<SkinnedMeshRenderer>();
                string[] fixedBones=pose==HabitatPose.Carrying?new[]{"Left_Toes","Right_Toes","Hips","Left_Hand","Right_Hand"}:new[]{"Left_Toes","Right_Toes","Hips"};
                float worst=0,turned=0;
                for(int f=0;f<70;f++)
                {
                    float dt=Time.deltaTime>0?Time.deltaTime:.016f;
                    plain.Performance.Clear();busy.Performance.Clear();
                    busy.Show(Expression.Uncertain);busy.Performance[Channel.Lean]=12;busy.Performance[Channel.Shrug]=1;busy.Performance[Channel.Palm]=1;busy.Performance[Channel.Turn]=8;
                    plain.Tick(dt,pose,speed);busy.Tick(dt,pose,speed,new Vector3(2,1,1));
                    yield return null;yield return new WaitForFixedUpdate();
                    if(f<45)continue; // hold and seat weights have arrived
                    foreach(var n in fixedBones)worst=Mathf.Max(worst,Vector3.Distance(Bone(a,n).position,Bone(b,n).position));
                    turned=Mathf.Max(turned,Quaternion.Angle(Bone(a,"Head").rotation,Bone(b,"Head").rotation));
                }
                TestContext.WriteLine($"{pose} {speed}: contact difference {worst*1000:F2} mm-per-cell, head {turned:F0}°");
                Assert.Less(worst,.012f,pose.ToString());Assert.Greater(turned,20);
                Object.Destroy(plain.Root.gameObject);Object.Destroy(busy.Root.gameObject);
                yield return null;
            }
            Object.Destroy(stage);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator BlinksAreUnevenIndependentAndEyesKeepTheirRange()
        {
            if(!PopulationMesh.Available)yield break;
            var stage=new GameObject("V04 blinking");
            var models=Enumerable.Range(1,4).Select(i=>new ExpressionPreview(stage.transform,i,Appearance.For(i),null,Vector3.right*i,0)).ToArray();
            var skins=models.Select(m=>m.Root.GetComponentInChildren<SkinnedMeshRenderer>()).ToArray();
            yield return null;
            var starts=models.Select(_=>new List<float>()).ToArray();var shut=new bool[4];
            // 40 s of face time in quick steps. Targets sweep past the limits and up close.
            for(int f=0;f<1200;f++)
            {
                const float dt=1f/30;float t=f*dt;
                for(int i=0;i<4;i++)
                {
                    models[i].Performance.Clear();models[i].Show((Expression)(f/150%8));
                    var target=f<700?(Vector3?)null:models[i].Root.TransformPoint(Mathf.Sin(t)*2.5f,.9f+Mathf.Sin(t*.7f),.25f+Mathf.Abs(Mathf.Sin(t*.3f))*2);
                    models[i].Tick(dt,HabitatPose.Standing,0,target);
                }
                // The lids advance with the face clock. Poses need a frame, sampled every eighth step.
                for(int i=0;i<4;i++){bool now=models[i].Blink>.9f;if(now&&!shut[i])starts[i].Add(t);shut[i]=now;}
                if(f%8!=0)continue;
                yield return null;
                for(int i=0;i<4;i++)
                {
                    var w=Shapes(skins[i]);
                    Assert.IsTrue(w.All(x=>x>=0&&x<=100.01f),"Shape weight outside its checked range");
                    var eyes=models[i].EyeAngles;Assert.LessOrEqual(Mathf.Abs(eyes.x),20.5f);Assert.LessOrEqual(Mathf.Abs(eyes.y),16f);
                    Assert.LessOrEqual(Quaternion.Angle(Bone(skins[i],"Head").localRotation,Quaternion.identity),75);
                }
            }
            var all=starts.Select((l,i)=>l.Select(x=>(x,i))).SelectMany(x=>x).ToArray();
            foreach(var l in starts)
            {
                Assert.That(l.Count,Is.InRange(5,25));
                var gaps=l.Zip(l.Skip(1),(a,b)=>b-a).ToArray();
                Assert.Greater(gaps.Max()-gaps.Min(),1f,"Uneven intervals");
            }
            int together=all.Count(a=>all.Any(b=>b.i!=a.i&&Mathf.Abs(a.x-b.x)<.05f));
            TestContext.WriteLine("blinks per 40 s "+string.Join(", ",starts.Select(l=>l.Count))+" · coinciding "+together);
            Assert.Less(together,all.Length/2);
            Object.Destroy(stage);
            LogAssert.NoUnexpectedReceived();
        }
    }
}
