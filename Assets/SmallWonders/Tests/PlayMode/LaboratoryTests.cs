using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using SmallWonders.Desktop;
namespace SmallWonders.Tests
{
    public class LaboratoryTests
    {
        [UnityTest] public IEnumerator LaboratoryAdapterControlsAndLayout()
        {
            yield return SceneManager.LoadSceneAsync("Laboratory");yield return null;
            var lab=GameObject.Find("Laboratory").GetComponent<DesktopLab>();Assert.IsNotNull(lab.World);Assert.AreEqual(4,lab.World.Agents.Count);Assert.IsNotNull(lab.Root.Q("inspector"));
            var pause=lab.Root.Query<Button>().ToList().Find(b=>b.text=="Pause / resume");bool before=lab.Paused;using(var submit=NavigationSubmitEvent.GetPooled()){submit.target=pause;pause.SendEvent(submit);}Assert.AreNotEqual(before,lab.Paused,"pause button not bound");
            if(!lab.Paused)lab.TogglePause();long tick=lab.World.Tick;yield return new WaitForSecondsRealtime(.3f);Assert.AreEqual(tick,lab.World.Tick,"pause advanced simulation");
            lab.StepOnce();Assert.AreEqual(tick+1,lab.World.Tick);lab.Select(2);Assert.AreEqual(2,lab.Selected);lab.SetSpeed(16);Assert.AreEqual(16,lab.Speed);
            var sidebar=lab.Root.Q<ScrollView>("left");Assert.IsNotNull(sidebar,"sidebar must scroll on a 720p window");var export=lab.Root.Query<Button>().ToList().Find(b=>b.text=="Export diagnostics");sidebar.ScrollTo(export);yield return null;Assert.LessOrEqual(export.worldBound.yMax,sidebar.worldBound.yMax+1,"export control clipped");
            lab.ToggleDeveloper();Assert.AreEqual(DisplayStyle.None,lab.Root.Q("right").resolvedStyle.display);lab.ToggleDeveloper();yield return null;Assert.Greater(lab.Root.Q("right").resolvedStyle.width,300);
            lab.Reset(123);Assert.AreEqual(123UL,lab.World.Seed);Assert.AreEqual(0,lab.World.Tick);Assert.AreEqual(4,lab.World.Agents.Count);lab.TogglePause();yield return new WaitForSecondsRealtime(.3f);Assert.Greater(lab.World.Tick,0,"activity never advanced");
            LogAssert.NoUnexpectedReceived();
        }
    }
}
