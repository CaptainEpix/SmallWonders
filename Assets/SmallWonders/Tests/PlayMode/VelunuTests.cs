using System.Collections;
using System.Linq;
using NUnit.Framework;
using SmallWonders.Core;
using SmallWonders.Desktop;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SmallWonders.Tests
{
    public class VelunuTests
    {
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
                Assert.AreSame(Resources.Load<GameObject>("Velunu/Adult"+a.Id).GetComponent<SkinnedMeshRenderer>().sharedMesh,skin.sharedMesh);
                Assert.AreEqual(63,skin.bones.Length);
                Assert.AreEqual(34431,skin.sharedMesh.GetIndexCount(0)/3);
                Assert.AreEqual(1,skin.sharedMaterials.Length);
                Assert.IsTrue(skin.sharedMaterial.shader.isSupported);
                Assert.IsFalse(skin.GetComponent<Animator>().applyRootMotion);
                Assert.AreEqual(1.08f,skin.transform.localScale.y*skin.sharedMesh.bounds.size.y,.001f);
                Assert.AreEqual(0,skin.sharedMesh.bounds.min.y,.002f);
                meshBytes+=Profiler.GetRuntimeMemorySizeLong(skin.sharedMesh);
                textureBytes+=Profiler.GetRuntimeMemorySizeLong(skin.sharedMaterial.GetTexture("_BaseMap"));
            }
            TestContext.WriteLine($"V01 skinned meshes {meshBytes} bytes, palettes {textureBytes} bytes");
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
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator SampleHouseholdCounters()
        {
            yield return SceneManager.LoadSceneAsync("Laboratory");
            yield return null;
            var lab = GameObject.Find("Laboratory").GetComponent<DesktopLab>();
            using var cpu = ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread");
            using var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
            using var tris = ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count");
            using var gpu = ProfilerRecorder.StartNew(ProfilerCategory.Render,"GPU Frame Time");
            foreach (bool primitive in new[]{false,true})
            {
                if (primitive) lab.ToggleCharacters();
                lab.StartObservation(false);
                for (int frame=0;frame<12;frame++) yield return null;
                long c=0,d=0,t=0,g=0;
                for (int frame=0;frame<60;frame++)
                {
                    yield return null;
                    c+=cpu.LastValue;
                    d+=draws.LastValue;
                    t+=tris.LastValue;
                    if (gpu.Valid) g+=gpu.LastValue;
                }
                TestContext.WriteLine($"V01 primitive={primitive} tick={lab.World.Tick} CPU(ns)={c/60} GPU(ns)={g/60} draws={d/60} triangles={t/60} allocated={Profiler.GetTotalAllocatedMemoryLong()}");
            }
        }
    }
}
