using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using SmallWonders.Core;
using SmallWonders.Desktop;
namespace SmallWonders.Tests
{
    // SW-C01a: the desktop Laboratory shows the pinned diagnostic food-need cue in inspect mode only,
    // clears it when the resident's own meal ends and never changes authority. Named to run after the
    // accepted LaboratoryTests, preserving that test's baseline timing (see Milestone-C SW-C01a notes).
    public class LaboratoryTestsC01aFoodCue
    {
        // Known external Editor warning from the Unity AI MCP relay identity check, emitted when a
        // project-scoped MCP client attaches during a batch run. Not game output; every other log fails.
        const string RelaySignature="Failed to collect Windows signature for ";
        readonly List<string> logs=new List<string>();
        void Record(string message,string stack,LogType type){if(!(type==LogType.Warning&&message.StartsWith(RelaySignature)&&message.Contains("relay")))logs.Add(type+": "+message);}
        [UnityTest] public IEnumerator LaboratoryShowsDiagnosticFoodNeedCue()
        {
            logs.Clear();Application.logMessageReceived+=Record;
            try{
            yield return SceneManager.LoadSceneAsync("Laboratory");yield return null;
            var lab=GameObject.Find("Laboratory").GetComponent<DesktopLab>();if(!lab.Paused)lab.TogglePause();lab.Reset(42);
            Assert.IsTrue(lab.Developer&&lab.FoodCuesShown,"Laboratory opens in inspect mode with diagnostic cues on");
            while(lab.World.Tick<170)lab.StepOnce();yield return null;
            var cue=FoodNeedProjection.For(lab.World,lab.World.Agent(2),out string reason);
            Assert.IsNotNull(cue,"pinned seed-42 cue missing: "+reason);Assert.AreEqual(101,cue.Referent);Assert.IsTrue(lab.FoodCueVisible(2),"cue marker not drawn");
            string hash=lab.World.CanonicalHash();yield return null;yield return null;Assert.AreEqual(hash,lab.World.CanonicalHash(),"paused Laboratory drawing changed authority");
            lab.ToggleDeveloper();yield return null;Assert.IsFalse(lab.FoodCueVisible(2),"diagnostic cue leaked into clean observation mode");
            lab.ToggleDeveloper();yield return null;Assert.IsTrue(lab.FoodCueVisible(2));
            lab.ToggleFoodCues();yield return null;Assert.IsFalse(lab.FoodCueVisible(2),"cue toggle off");lab.ToggleFoodCues();yield return null;
            while(lab.World.Tick<242)lab.StepOnce();yield return null;
            Assert.IsNull(FoodNeedProjection.For(lab.World,lab.World.Agent(2),out string _));Assert.IsFalse(lab.FoodCueVisible(2),"stale cue marker persisted after the meal completed");
            }finally{Application.logMessageReceived-=Record;}
            Assert.IsEmpty(logs,"unexpected log output during C01a Laboratory check");
        }
    }
}
