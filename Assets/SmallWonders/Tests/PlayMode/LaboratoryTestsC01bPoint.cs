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
    // SW-C01b: in the desktop Laboratory the player chooses a resident and points at a habitat object with real
    // UI Toolkit pointer events (dispatched through the panel to whatever element is under the pointer). The
    // command goes through Simulation.Enqueue, is acknowledged as pending, then as the authoritative record, in
    // both clean and inspect modes, and the run replays identically without presentation. Named to sort after
    // the accepted LaboratoryTests (see Milestone-C SW-C01a notes on test ordering).
    public class LaboratoryTestsC01bPoint
    {
        // Known external Editor warning from the Unity AI MCP relay identity check; every other log fails.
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
        [UnityTest] public IEnumerator LaboratoryPlayerPointsAtHabitatObject()
        {
            logs.Clear();Application.logMessageReceived+=Record;
            try{
            yield return SceneManager.LoadSceneAsync("Laboratory");yield return null;
            var lab=GameObject.Find("Laboratory").GetComponent<DesktopLab>();if(!lab.Paused)lab.TogglePause();lab.Reset(42);
            while(lab.World.Tick<169)lab.StepOnce();yield return null;
            var tern=lab.PanelPositionOf(2,true);var spool=lab.PanelPositionOf(105,false);
            Assert.IsTrue(tern.HasValue&&spool.HasValue,"targets not on screen");
            string untouched=lab.World.CanonicalHash();
            Click(lab,spool.Value);yield return null;
            Assert.AreEqual(untouched,lab.World.CanonicalHash(),"click outside point mode changed authority");Assert.AreEqual(0,lab.World.PointCount);
            lab.TogglePointMode();Assert.IsTrue(lab.PointMode);
            Click(lab,tern.Value);yield return null;Assert.AreEqual(2,lab.Selected,"clicking a resident in point mode must choose the recipient");
            Assert.AreEqual(untouched,lab.World.CanonicalHash(),"choosing a recipient changed authority");
            Click(lab,spool.Value);yield return null;
            var cmd=lab.PendingPoint;Assert.IsNotNull(cmd,"point not submitted");
            Assert.IsTrue(cmd.Kind==LabCommandKind.Point&&cmd.Target==2&&cmd.Referent==105&&cmd.Tick==170,"submitted command");
            Assert.AreEqual(0,lab.World.PointCount,"submission must wait for its tick");
            Assert.AreEqual(GiantPointView.State.Pending,lab.PointView.Shown,"pending acknowledgment");
            lab.StepOnce();yield return null;
            var p=lab.World.LastPoint;Assert.IsTrue(p!=null&&p.Valid&&p.Sequence==cmd.Sequence&&p.Recipient==2&&p.Referent==105&&p.Tick==170,"authoritative record: "+p);
            Assert.AreEqual(GiantPointView.State.Valid,lab.PointView.Shown);StringAssert.Contains("You pointed at the spool for Tern",lab.PointView.Text);StringAssert.Contains("noticing is not understanding",lab.PointView.Text); // SW-C01c: perception is now modelled, nothing beyond it
            Assert.IsTrue(lab.FoodCueVisible(2),"C01a diagnostic cue remains its own overlay");
            lab.ToggleDeveloper();yield return null;
            Assert.AreEqual(GiantPointView.State.Valid,lab.PointView.Shown,"player acknowledgment belongs to clean observation too");
            Assert.IsFalse(lab.FoodCueVisible(2),"diagnostic cue leaked into clean mode");StringAssert.DoesNotContain("PLAYER POINT #",lab.PointView.Text);
            var status=lab.Root.Query<Label>().ToList().Find(l=>l.text.StartsWith("For: "));Assert.IsNotNull(status,"point status");StringAssert.DoesNotContain("#",status.text,"clean-mode status must not show IDs");StringAssert.Contains("the spool for Tern",status.text);
            lab.ToggleDeveloper();yield return null;
            // An invalid point: an object ID that does not exist.
            Assert.IsTrue(lab.SubmitPoint(999));lab.StepOnce();yield return null;
            Assert.AreEqual(PointOutcome.UnknownReferent,lab.World.LastPoint.Outcome);Assert.AreEqual(GiantPointView.State.Invalid,lab.PointView.Shown);
            for(int i=0;i<GiantPointView.AcknowledgeTicks;i++)lab.StepOnce();yield return null;
            Assert.AreEqual(GiantPointView.State.None,lab.PointView.Shown,"stale acknowledgment persisted");
            // A double click: two submissions for the same tick record Valid then Duplicate, and still read as "you pointed".
            var spoolNow=lab.PanelPositionOf(105,false).Value;Click(lab,spoolNow);Click(lab,spoolNow);lab.StepOnce();yield return null;
            int n=lab.World.Points.Count;Assert.IsTrue(lab.World.Points[n-2].Valid&&lab.World.Points[n-1].Outcome==PointOutcome.Duplicate,"double click ledger");
            Assert.AreEqual(GiantPointView.State.Valid,lab.PointView.Shown,"a duplicate must not hide the valid point");
            lab.TogglePointMode();Assert.IsFalse(lab.PointMode);
            // The same applied trace without any presentation reproduces the Laboratory run.
            var twin=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42){TraceChoices=true}; // the Laboratory traces decisions
            foreach(var c in lab.World.AppliedCommands)Assert.IsTrue(twin.Enqueue(c));twin.Step((int)lab.World.Tick);
            Assert.AreEqual(twin.CanonicalHash(),lab.World.CanonicalHash(),"presentation-disabled replay differs");Assert.AreEqual(twin.EventDigest,lab.World.EventDigest);
            }finally{Application.logMessageReceived-=Record;}
            Assert.IsEmpty(logs,"unexpected log output during C01b Laboratory check");
        }
    }
}
