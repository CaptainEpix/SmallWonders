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
    // SW-C01e: in the desktop Laboratory one unscripted moment (seed 42, tick 3) gives three residents who each notice the same
    // gesture at a stool three dispositions of their own, and later the same resident feels differently once they are free.
    // Inspect mode explains each; clean mode reveals none of it. The run replays identically without presentation. The first
    // point uses synthetic UI Toolkit pointer events through the live panel; the others use the Laboratory's own submission.
    // SW-C01f (owner-approved correction): Tern is only sitting quietly at tick 3, which no longer counts as being busy, so they
    // are inclined where C01e recorded Undecided/Preoccupied. Practising at tick 166 is still a claim.
    public class LaboratoryTestsC01eWillingness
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
        [UnityTest] public IEnumerator LaboratoryExplainsWillingnessOnlyToTheDeveloper()
        {
            logs.Clear();Application.logMessageReceived+=Record;
            try{
            yield return SceneManager.LoadSceneAsync("Laboratory");yield return null;
            var lab=GameObject.Find("Laboratory").GetComponent<DesktopLab>();if(!lab.Paused)lab.TogglePause();lab.Reset(42);
            while(lab.World.Tick<2)lab.StepOnce();yield return null;
            lab.TogglePointMode();lab.Select(2);
            Click(lab,lab.PanelPositionOf(113,false).Value);yield return null;Assert.IsTrue(lab.PendingPoint!=null&&lab.PendingPoint.Target==2&&lab.PendingPoint.Referent==113,"stool not pointed at");
            lab.Select(3);Assert.IsTrue(lab.SubmitPoint(113));lab.Select(4);Assert.IsTrue(lab.SubmitPoint(113));
            lab.StepOnce();yield return null;
            var felt=lab.World.Points.Select(p=>p.Willingness).ToArray();
            Assert.AreEqual("Inclined/OwnReasons quiet-sit, Inclined/OwnReasons relax, Disinclined/Unappealing quiet-sit",string.Join(", ",felt.Select(w=>w?.Disposition+"/"+w?.Grounds+" "+w?.Use)));
            StringAssert.Contains("WILLINGNESS disinclined to quiet-sit: only reasons against it",lab.PointView.Text);StringAssert.Contains("noticing is not understanding",lab.PointView.Text);
            foreach(var (id,text) in new[]{(2L,"willingness: INCLINED to quiet-sit (object #113) at tick 3"),(3L,"willingness: INCLINED to relax (object #113) at tick 3"),(4L,"willingness: DISINCLINED to quiet-sit (object #113) at tick 3")})
            {lab.Select(id);yield return null;string shown=Shown(lab);StringAssert.Contains(text,shown);foreach(string part in new[]{"interpretation: FORMED at tick 3","   for: ","   against: ","   competing: ","   unresolved: ","private: not communicated"})StringAssert.Contains(part,shown);}
            // Clean observation: the C01c acknowledgment stays, the disposition is nowhere on screen.
            lab.ToggleDeveloper();yield return null;
            StringAssert.Contains("Wren noticed",lab.PointView.Text);Assert.IsTrue(lab.PointView.AttentionShown);
            foreach(string private_ in new[]{"illing","ILLING","nclined","ndecided","competing","temperament","INTERPRET"}){StringAssert.DoesNotContain(private_,lab.PointView.Text);StringAssert.DoesNotContain(private_,Shown(lab));}
            lab.ToggleDeveloper();yield return null;
            // The same gesture for Tern, first while they are busy, then two ticks later when they are not.
            while(lab.World.Tick<166)lab.StepOnce();lab.Select(2);Assert.IsTrue(lab.SubmitPoint(114));lab.StepOnce();var busy=lab.World.LastPoint.Willingness;
            while(lab.World.Tick<168)lab.StepOnce();Assert.IsTrue(lab.SubmitPoint(114));lab.StepOnce();yield return null;var free=lab.World.LastPoint.Willingness;
            Assert.IsTrue(busy?.Disposition==Disposition.Undecided&&(busy.Competing&Motive.CurrentActivity)!=0,"busy Tern "+busy);Assert.IsTrue(free?.Disposition==Disposition.Inclined&&free.Use==busy.Use,"free Tern "+free);
            // Shown the cap: noticed and understood, but nothing is suggested, so there is nothing to be willing about.
            lab.Select(3);Assert.IsTrue(lab.SubmitPoint(108));lab.StepOnce();yield return null;
            Assert.AreEqual(WillingnessBasis.ShownSomething,lab.World.LastPoint.Willingness?.Basis,"cap "+lab.World.LastPoint.PerceptionText+" "+lab.World.LastPoint.Willingness);
            StringAssert.Contains("WILLINGNESS not applicable",lab.PointView.Text);StringAssert.Contains("this is not unwillingness",Shown(lab));
            // The exit for Tern: never noticed, so nothing to weigh.
            lab.Select(2);Assert.IsTrue(lab.SubmitPoint(109));for(int i=0;i<Simulation.PointHoldTicks;i++)lab.StepOnce();yield return null;
            Assert.IsTrue(lab.World.LastPoint.Perception==PointPerception.Unnoticed&&lab.World.LastPoint.Willingness==null,"exit "+lab.World.LastPoint.PerceptionText);
            StringAssert.DoesNotContain("WILLINGNESS",lab.PointView.Text);StringAssert.Contains("willingness: none, never noticed",Shown(lab));
            lab.TogglePointMode();
            var twin=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42){TraceChoices=true};
            foreach(var c in lab.World.AppliedCommands)Assert.IsTrue(twin.Enqueue(c));twin.Step((int)lab.World.Tick);
            Assert.AreEqual(twin.CanonicalHash(),lab.World.CanonicalHash(),"presentation-disabled replay differs");Assert.AreEqual(twin.EventDigest,lab.World.EventDigest);
            }finally{Application.logMessageReceived-=Record;}
            Assert.IsEmpty(logs,"unexpected log output during C01e Laboratory check");
        }
    }
}
