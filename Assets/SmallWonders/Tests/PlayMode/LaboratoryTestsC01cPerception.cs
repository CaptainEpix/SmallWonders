using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using SmallWonders.Core;
using SmallWonders.Desktop;
using SmallWonders.Presentation;
namespace SmallWonders.Tests
{
    // SW-C01c: in the desktop Laboratory a valid point is shown as noticed (head turn and pale mark, plain words) or
    // not noticed (plain reason), in both clean and inspect modes, following Core's perception record alone; the
    // run replays identically without presentation. Uses UI Toolkit pointer events dispatched through the live
    // panel, as the C01b test does. Named to sort after the accepted Laboratory tests.
    public class LaboratoryTestsC01cPerception
    {
        const string RelaySignature="Failed to collect Windows signature for ";
        readonly List<string> logs=new List<string>();
        void Record(string message,string stack,LogType type){if(!(type==LogType.Warning&&message.StartsWith(RelaySignature)&&message.Contains("relay")))logs.Add(type+": "+message);}
        static void Click(DesktopLab lab,Vector2 panelPosition)
        {
            var e=new Event{type=EventType.MouseDown,mousePosition=panelPosition,button=0,clickCount=1};
            using(var down=PointerDownEvent.GetPooled(e))lab.Root.panel.visualTree.SendEvent(down);
            var u=new Event{type=EventType.MouseUp,mousePosition=panelPosition,button=0,clickCount=1};
            using(var up=PointerUpEvent.GetPooled(u))lab.Root.panel.visualTree.SendEvent(up);
        }
        static string Status(DesktopLab lab)=>lab.Root.Query<Label>().ToList().Find(l=>l.text.StartsWith("For: "))?.text;
        [UnityTest] public IEnumerator LaboratoryShowsWhetherTheRecipientNoticed()
        {
            logs.Clear();Application.logMessageReceived+=Record;
            try{
            yield return SceneManager.LoadSceneAsync("Laboratory");yield return null;
            var lab=GameObject.Find("Laboratory").GetComponent<DesktopLab>();if(!lab.Paused)lab.TogglePause();lab.Reset(42);
            while(lab.World.Tick<169)lab.StepOnce();yield return null;
            lab.TogglePointMode();
            Click(lab,lab.PanelPositionOf(2,true).Value);yield return null;Assert.AreEqual(2,lab.Selected);
            Click(lab,lab.PanelPositionOf(105,false).Value);yield return null;Assert.IsNotNull(lab.PendingPoint,"point not submitted");
            lab.StepOnce();yield return null;
            // Noticed in the processing tick (the headless Perceived fixture): Tern is watchful, 2 cells, in view.
            var p=lab.World.LastPoint;Assert.IsTrue(p.Valid&&p.Perception==PointPerception.Noticed&&p.PerceptionReason==PerceptionReason.Watchful&&p.PerceivedTick==170,"record "+p.PerceptionText);
            Assert.AreEqual(PointPerception.Noticed,lab.PointView.ShownPerception);Assert.IsTrue(lab.PointView.AttentionShown,"attention cue missing");
            StringAssert.Contains("Tern noticed",lab.PointView.Text);StringAssert.Contains("PERCEPTION noticed tick 170",lab.PointView.Text);StringAssert.Contains("noticing is not understanding",lab.PointView.Text);
            lab.ToggleDeveloper();yield return null;
            Assert.IsTrue(lab.PointView.AttentionShown,"attention cue belongs to clean observation too");
            StringAssert.Contains("Tern noticed",lab.PointView.Text);StringAssert.DoesNotContain("PERCEPTION",lab.PointView.Text);StringAssert.DoesNotContain("#",lab.PointView.Text);
            StringAssert.Contains("Tern noticed",Status(lab));StringAssert.DoesNotContain("#",Status(lab));
            for(int i=0;i<GiantPointView.AttentionTicks;i++)lab.StepOnce();yield return null;
            Assert.IsFalse(lab.PointView.AttentionShown,"attention cue outlived its window");StringAssert.Contains("Tern noticed",lab.PointView.Text);
            // Unnoticed: the exit is far from Tern, who is heading for food at the other side of the habitat.
            Assert.IsTrue(lab.SubmitPoint(109));lab.StepOnce();yield return null;
            var q=lab.World.LastPoint;Assert.IsTrue(q.Valid&&q.Referent==109&&q.Perception==PointPerception.Pending,"pending "+q.PerceptionText);
            Assert.AreEqual(PointPerception.Pending,lab.PointView.ShownPerception);StringAssert.DoesNotContain("notice",lab.PointView.Text,"clean mode says nothing while perception is undecided");
            for(int i=0;i<Simulation.PointHoldTicks;i++)lab.StepOnce();yield return null;
            Assert.AreEqual(PointPerception.Unnoticed,q.Perception,"exit point "+q.PerceptionText);
            StringAssert.Contains("Tern didn't notice — "+GiantPointView.Reason(q.PerceptionReason),lab.PointView.Text);Assert.IsFalse(lab.PointView.AttentionShown);
            StringAssert.Contains("didn't notice",Status(lab));
            lab.ToggleDeveloper();yield return null;
            StringAssert.Contains("PERCEPTION unnoticed tick "+q.PerceivedTick,lab.PointView.Text);
            lab.TogglePointMode();
            var twin=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42){TraceChoices=true};
            foreach(var c in lab.World.AppliedCommands)Assert.IsTrue(twin.Enqueue(c));twin.Step((int)lab.World.Tick);
            Assert.AreEqual(twin.CanonicalHash(),lab.World.CanonicalHash(),"presentation-disabled replay differs");Assert.AreEqual(twin.EventDigest,lab.World.EventDigest);
            Assert.AreEqual(1,twin.PointsNoticed);Assert.AreEqual(1,twin.PointsUnnoticed);
            }finally{Application.logMessageReceived-=Record;}
            Assert.IsEmpty(logs,"unexpected log output during C01c Laboratory check");
        }
    }
}
