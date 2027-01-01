using System.Collections;
using System.Linq;
using NUnit.Framework;
using SmallWonders.Core;
using SmallWonders.Desktop;
using SmallWonders.Presentation;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SmallWonders.Tests
{
    public class VelunuTests
    {
        [TearDown] public void RealFrames()=>Time.captureDeltaTime=0;

        [UnityTest]
        public IEnumerator WalkSurvivesPauseInspectionAndSpeedChanges()
        {
            if(!PopulationMesh.Available)yield break;
            Time.captureDeltaTime=1f/60; // equal frames on a busy machine
            yield return SceneManager.LoadSceneAsync("Laboratory");
            yield return null;
            var lab=GameObject.Find("Laboratory").GetComponent<DesktopLab>();
            lab.StartObservation(false);
            yield return null;
            var skin=lab.GetComponentsInChildren<SkinnedMeshRenderer>().Single(x=>x.transform.parent.name==lab.World.Agent(1).Name);
            var foot=skin.bones.Single(x=>x.name=="Left_Toes");
            var animator=skin.GetComponent<Animator>();
            float deadline=Time.realtimeSinceStartup+15;
            var chest=skin.bones.Single(x=>x.name=="Chest");
            while(lab.World.Tick<6 && Time.realtimeSinceStartup<deadline) {
                yield return null;
                Assert.Less(Quaternion.Angle(chest.localRotation,Quaternion.identity),30,
                    "Posture must not accumulate on constant Animator curves");
            }
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"));
            lab.TogglePause();
            yield return null;
            var hash=lab.World.CanonicalHash();
            yield return new WaitForFixedUpdate();
            var position=foot.position;
            float phase=animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
            for(int i=0;i<10;i++)yield return null;
            yield return new WaitForFixedUpdate();
            Assert.Less(Vector3.Distance(foot.position,position),.001f);
            lab.ReviewAppearance();
            for(int i=0;i<4;i++)yield return null;
            lab.ReviewAppearance();
            yield return new WaitForFixedUpdate();
            Assert.Less(Quaternion.Angle(chest.localRotation,Quaternion.identity),30);
            Assert.AreEqual(hash,lab.World.CanonicalHash());
            Assert.AreEqual(phase,animator.GetCurrentAnimatorStateInfo(0).normalizedTime,.001f);
            lab.TogglePause();
            yield return null;
            yield return null;
            Assert.Greater(animator.GetCurrentAnimatorStateInfo(0).normalizedTime,phase);
            while(lab.World.Tick<9 && Time.realtimeSinceStartup<deadline)yield return null;
            // Sample after LateUpdate and before the next Update restores clip values.
            yield return new WaitForFixedUpdate();
            var seated=lab.GetComponentsInChildren<SkinnedMeshRenderer>().Single(x=>x.transform.parent.name==lab.World.Agent(3).Name);
            Assert.AreEqual("Relax",lab.World.Agent(3).Action.Candidate.Def.Family);
            var hips=seated.bones.Single(x=>x.name=="Hips");
            var root=seated.transform.parent;
            Assert.AreEqual(.39f,root.InverseTransformPoint(hips.position).y,.01f);
            foreach(var leg in seated.bones.Where(x=>x.name.EndsWith("_Foot")))
                Assert.Greater(root.InverseTransformPoint(leg.position).z,.28f,"Clear the front of the stool");
            var point=lab.PanelPositionOf(1,true);
            Assert.IsTrue(point.HasValue);
            Assert.AreEqual(1,lab.Pick(point.Value,out bool resident));
            Assert.IsTrue(resident);
            foreach(int speed in new[]{4,16,1}) {
                lab.SetSpeed(speed);
                for(int i=0;i<20;i++)yield return null;
            }
            var reference=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42);
            reference.Step((int)lab.World.Tick);
            Assert.AreEqual(reference.CanonicalHash(),lab.World.CanonicalHash());
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator LiveAdultsFollowTheHousehold()
        {
            yield return SceneManager.LoadSceneAsync("Laboratory");
            yield return null;
            var lab = GameObject.Find("Laboratory").GetComponent<DesktopLab>();
            lab.StartObservation(true);
            yield return null;
            var skins = lab.GetComponentsInChildren<SkinnedMeshRenderer>();
            if (skins.Length==0)
            {
                Assert.IsNull(Resources.Load<GameObject>("Velunu/Adult1"),"Present but not instantiated");
                Assert.IsNotEmpty(lab.GetComponentsInChildren<MeshRenderer>());
                yield break; // public checkout without the private bake
            }
            Assert.AreEqual(4,skins.Length);
            long meshBytes=0,textureBytes=0;
            foreach (var a in lab.World.Agents)
            {
                var skin = skins.Single(x=>x.transform.parent.name==a.Name);
                var fit=skin.GetComponent<PopulationMesh>();
                if(PopulationMesh.Available) {
                    Assert.AreEqual(Appearance.For(a.Id),fit.Traits);
                    Assert.Greater(fit.LockTriangles,0);
                    Assert.AreEqual(PopulationMesh.ShapeCount,skin.sharedMesh.blendShapeCount);
                    Assert.AreEqual(fit.Traits.Scale(21),skin.transform.localScale);
                }
                else Assert.AreSame(Resources.Load<GameObject>("Velunu/Adult"+a.Id).GetComponent<SkinnedMeshRenderer>().sharedMesh,skin.sharedMesh);
                Assert.AreEqual(63,skin.bones.Length);
                Assert.AreEqual(fit?34479:34431,skin.sharedMesh.GetIndexCount(0)/3);
                Assert.AreEqual(1,skin.sharedMaterials.Length);
                Assert.IsTrue(skin.sharedMaterial.shader.isSupported);
                Assert.IsFalse(skin.GetComponent<Animator>().applyRootMotion);
                Assert.That(skin.transform.localScale.y*skin.sharedMesh.bounds.size.y,Is.InRange(.90f,1.23f));
                Assert.AreEqual(0,skin.sharedMesh.bounds.min.y,.002f);
                meshBytes+=Profiler.GetRuntimeMemorySizeLong(skin.sharedMesh);
                textureBytes+=Profiler.GetRuntimeMemorySizeLong(skin.sharedMaterial.GetTexture("_BaseMap"));
            }
            TestContext.WriteLine($"V02 skinned meshes {meshBytes} bytes, palettes {textureBytes} bytes");
            var idle = skins[0].GetComponent<Animator>();
            float time = idle.GetCurrentAnimatorStateInfo(0).normalizedTime;
            var hash = lab.World.CanonicalHash();
            yield return null;
            Assert.AreEqual(time,idle.GetCurrentAnimatorStateInfo(0).normalizedTime,.001f);
            lab.ToggleCharacters();
            yield return null;
            Assert.IsEmpty(lab.GetComponentsInChildren<SkinnedMeshRenderer>());
            Assert.AreEqual(hash,lab.World.CanonicalHash());
            lab.ToggleCharacters();
            lab.TogglePause();
            var initial = skins.Select(s=>s.transform.position).ToArray();
            bool walked=false, moved=false, standing=false, advanced=false;
            var previous = new float[skins.Length];
            var baseline = new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42);
            float deadline=Time.realtimeSinceStartup+20;
            while (lab.World.Tick<36 && Time.realtimeSinceStartup<deadline)
            {
                yield return null;
                for (int i=0; i<skins.Length; i++)
                {
                    var state = skins[i].GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
                    if (state.IsName("Walk"))
                    {
                        walked=true;
                        advanced |= previous[i]>0 && state.normalizedTime>previous[i];
                        previous[i]=state.normalizedTime;
                    }
                    standing |= state.IsName("Idle");
                    moved |= skins[i].transform.position!=initial[i];
                }
            }
            Assert.GreaterOrEqual(lab.World.Tick,36);
            baseline.Step((int)lab.World.Tick);
            Assert.AreEqual(baseline.CanonicalHash(),lab.World.CanonicalHash());
            Assert.IsTrue(walked && advanced && moved && standing,"Expected autonomous movement and both clips");
            lab.StartObservation(false);
            yield return null;
            Assert.IsTrue(skins.All(x=>!x),"Reset must dispose all old models");
            Assert.AreEqual(4,lab.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            if(PopulationMesh.Available) {
                foreach(var a in lab.World.Agents)
                    Assert.AreEqual(Appearance.For(a.Id),lab.GetComponentsInChildren<PopulationMesh>().Single(x=>x.transform.parent.name==a.Name).Traits);
            }
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator AppearanceIsIndependentOfDrawOrderAndInspection()
        {
            var catalog=Catalog.Load(Resources.Load<TextAsset>("actions").text);
            var sim=new Simulation(catalog,42);
            var hash=sim.CanonicalHash();
            var first=sim.Agents.Select(a=>Appearance.For(a.Id)).ToArray();
            Assert.AreEqual(4,first.Distinct().Count());
            Assert.AreEqual(3,first.Select(g=>g.style).Distinct().Count());
            for(int i=0;i<256;i++) {
                var g=Appearance.For(i+1);
                Assert.That(g.style,Is.InRange(0,2));
                Assert.That(g.cloth,Is.InRange(0,4));
                Assert.That(g.ear,Is.InRange(.8f,1.22f));
                Assert.Less(g.Scale(7).y,g.Scale(14).y);
                Assert.Less(g.Scale(14).y,g.Scale(21).y);
            }
            CollectionAssert.AreEqual(first,sim.Agents.AsEnumerable().Reverse().Select(a=>Appearance.For(a.Id)).ToArray().Reverse());
            Assert.AreEqual(hash,sim.CanonicalHash());
            if(!PopulationMesh.Available)yield break;
            yield return SceneManager.LoadSceneAsync("Laboratory");
            yield return null;
            var lab=GameObject.Find("Laboratory").GetComponent<DesktopLab>();
            lab.StartObservation(true);
            yield return null;
            var before=lab.World.CanonicalHash();
            var camera=Camera.main;
            var pose=camera.transform.position;
            lab.ReviewAppearance();
            yield return null;
            Assert.AreEqual(before,lab.World.CanonicalHash());
            lab.ReviewAppearance();
            yield return null;
            Assert.AreEqual(pose,camera.transform.position);
            Assert.AreEqual(before,lab.World.CanonicalHash());
            var holder=new GameObject("Appearance fixtures");
            var timer=new System.Diagnostics.Stopwatch();
            for(int i=0;i<12;i++) {
                timer.Start();
                var old=PopulationMesh.Create(holder.transform,i%4+1,default,21,true);
                timer.Stop();
                Object.Destroy(old);
                yield return null;
            }
            TestContext.WriteLine($"V01 twelve prefab instances {timer.Elapsed.TotalMilliseconds:F2} ms");
            timer.Reset();
            for(int style=0;style<3;style++) for(int tone=0;tone<4;tone++) {
                var g=first[style];
                g.style=style;g.skin=tone%2;g.hair=tone/2;
                timer.Start();
                var model=PopulationMesh.Create(holder.transform,1,g);
                timer.Stop();
                var mesh=model.GetComponent<SkinnedMeshRenderer>().sharedMesh;
                Assert.AreEqual(34479,mesh.GetIndexCount(0)/3);
                Assert.IsTrue(mesh.vertices.All(p=>p.sqrMagnitude<2));
                Assert.Greater(mesh.uv.Count(u=>u.y<1f/128 && u.x==2.5f/64),0);
                Object.Destroy(model);
                yield return null;
            }
            TestContext.WriteLine($"V02 twelve warm fits (instantiate + mesh + palette) {timer.Elapsed.TotalMilliseconds:F2} ms");
            Object.Destroy(holder);
            Assert.AreEqual(before,lab.World.CanonicalHash());
            lab.ToggleCharacters();
            for(int i=0;i<12;i++)lab.StepOnce();
            sim.Step((int)lab.World.Tick);
            Assert.AreEqual(sim.CanonicalHash(),lab.World.CanonicalHash());
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator SampleHouseholdCounters()
        {
            yield return SceneManager.LoadSceneAsync("Laboratory");
            yield return null;
            var lab = GameObject.Find("Laboratory").GetComponent<DesktopLab>();
            using var contact = ProfilerRecorder.StartNew(ProfilerCategory.Scripts,"Velunu.Contact");
            using var face = ProfilerRecorder.StartNew(ProfilerCategory.Scripts,"Velunu.Face");
            using var cpu = ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread");
            using var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
            using var tris = ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count");
            using var gpu = ProfilerRecorder.StartNew(ProfilerCategory.Render,"GPU Frame Time");
            foreach (var (primitive,expressive) in new[]{(false,true),(false,false),(true,true)})
            {
                if (primitive) lab.ToggleCharacters();
                if (lab.View.Expressive!=expressive) lab.ToggleExpression();
                lab.StartObservation(false);
                for (int frame=0;frame<12;frame++) yield return null;
                long c=0,d=0,t=0,g=0;
                var correction=new long[60];var expression=new long[60]; // medians, so a busy machine does not decide
                for (int frame=0;frame<60;frame++)
                {
                    yield return null;
                    if(contact.Valid) correction[frame]=contact.LastValue;
                    if(face.Valid) expression[frame]=face.LastValue;
                    c+=cpu.LastValue;
                    d+=draws.LastValue;
                    t+=tris.LastValue;
                    if (gpu.Valid) g+=gpu.LastValue;
                }
                System.Array.Sort(correction);System.Array.Sort(expression);
                TestContext.WriteLine($"V04 primitive={primitive} expressive={expressive} tick={lab.World.Tick} CPU(ns)={c/60} Contact median(ns)={correction[30]} including Face median(ns)={expression[30]} GPU(ns)={g/60} draws={d/60} triangles={t/60} allocated={Profiler.GetTotalAllocatedMemoryLong()}");
            }
        }
    }
}
