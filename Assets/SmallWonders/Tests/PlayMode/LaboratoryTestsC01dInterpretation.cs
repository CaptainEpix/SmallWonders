using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    // SW-C01d: in the desktop Laboratory one unscripted moment (seed 42, tick 171) gives three residents three readings of
    // the same gesture at the loose cap. Inspect mode explains each; clean mode shows only that they noticed. The run replays
    // identically without presentation. The first point uses synthetic UI Toolkit pointer events through the live panel, as
    // the C01b test does; the others use the Laboratory's own submission. Named to sort after the accepted Laboratory tests.
    public class LaboratoryTestsC01dInterpretation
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
        static string Shown(DesktopLab lab)=>string.Join("\n",lab.Root.Query<Label>().ToList().Where(l=>{for(VisualElement v=l;v!=null;v=v.parent)if(v.resolvedStyle.display==DisplayStyle.None)return false;return true;}).Select(l=>l.text));
        [UnityTest] public IEnumerator LaboratoryExplainsInterpretationOnlyToTheDeveloper()
        {
            logs.Clear();Application.logMessageReceived+=Record;
            try{
            yield return SceneManager.LoadSceneAsync("Laboratory");yield return null;
            var lab=GameObject.Find("Laboratory").GetComponent<DesktopLab>();if(!lab.Paused)lab.TogglePause();lab.Reset(42);
            while(lab.World.Tick<170)lab.StepOnce();yield return null;
            lab.TogglePointMode();
            Click(lab,lab.PanelPositionOf(2,true).Value);yield return null;Assert.AreEqual(2,lab.Selected);
            Click(lab,lab.PanelPositionOf(108,false).Value);yield return null;Assert.IsTrue(lab.PendingPoint!=null&&lab.PendingPoint.Referent==108,"cap not pointed at");
            lab.Select(3);Assert.IsTrue(lab.SubmitPoint(108));lab.Select(4);Assert.IsTrue(lab.SubmitPoint(108));
            lab.StepOnce();yield return null;
            var tern=lab.World.Points[0].Interpretation;var moss=lab.World.Points[1].Interpretation;var wren=lab.World.Points[2].Interpretation;
            Assert.IsTrue(tern?.Reading?.Meaning==GestureMeaning.SuggestingUse&&tern.Reading.Use=="deliver","Tern "+tern);
            Assert.IsTrue(moss?.Reading?.Meaning==GestureMeaning.ShowingObject,"Moss "+moss);
            Assert.IsTrue(wren?.Reading?.Meaning==GestureMeaning.RelevantToActivity&&wren.Reading.Use=="admire","Wren "+wren);
            StringAssert.Contains("INTERPRETATION may mean: about their own activity (admire) with the cap #108",lab.PointView.Text);StringAssert.Contains("noticing is not understanding",lab.PointView.Text);
            foreach(var (id,text) in new[]{(2L,"selected: suggesting a use (deliver) of the cap #108"),(3L,"selected: showing them the cap #108"),(4L,"selected: about their own activity (admire) with the cap #108")})
            {lab.Select(id);yield return null;string shown=Shown(lab);StringAssert.Contains(text,shown);StringAssert.Contains("interpretation: FORMED at tick 171",shown);StringAssert.Contains("uncertainty:",shown);StringAssert.Contains("context then:",shown);}
            // Clean observation: the C01c acknowledgment stays, the interpretation is nowhere on screen.
            lab.ToggleDeveloper();yield return null;
            StringAssert.Contains("Wren noticed",lab.PointView.Text);Assert.IsTrue(lab.PointView.AttentionShown);
            foreach(string private_ in new[]{"nterpret","INTERPRET","suggesting","showing them","may mean","own activity"}){StringAssert.DoesNotContain(private_,lab.PointView.Text);StringAssert.DoesNotContain(private_,Shown(lab));}
            lab.ToggleDeveloper();yield return null;
            // The matchbox for Moss: noticed, known, and not understood.
            lab.Select(3);Assert.IsTrue(lab.SubmitPoint(110));lab.StepOnce();yield return null;
            var box=lab.World.LastPoint;Assert.IsTrue(box.Perception==PointPerception.Noticed&&box.Interpretation?.Unclear==UnclearReason.NoKnownSignificance,"matchbox "+box.PerceptionText+" "+box.Interpretation);
            StringAssert.Contains("INTERPRETATION unclear",lab.PointView.Text);StringAssert.Contains("uncertainty: does not understand it",Shown(lab));
            // The exit for Tern: too far away, never noticed, so nothing to interpret.
            lab.Select(2);Assert.IsTrue(lab.SubmitPoint(109));for(int i=0;i<Simulation.PointHoldTicks;i++)lab.StepOnce();yield return null;
            Assert.IsTrue(lab.World.LastPoint.Perception==PointPerception.Unnoticed&&lab.World.LastPoint.Interpretation==null,"exit "+lab.World.LastPoint.PerceptionText);
            StringAssert.DoesNotContain("INTERPRETATION",lab.PointView.Text);StringAssert.Contains("interpretation: none, never noticed",Shown(lab));
            lab.TogglePointMode();
            var twin=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42){TraceChoices=true};
            foreach(var c in lab.World.AppliedCommands)Assert.IsTrue(twin.Enqueue(c));twin.Step((int)lab.World.Tick);
            Assert.AreEqual(twin.CanonicalHash(),lab.World.CanonicalHash(),"presentation-disabled replay differs");Assert.AreEqual(twin.EventDigest,lab.World.EventDigest);
            }finally{Application.logMessageReceived-=Record;}
            Assert.IsEmpty(logs,"unexpected log output during C01d Laboratory check");
        }
    }
}
