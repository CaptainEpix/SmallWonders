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
    // SW-C01f: in the desktop Laboratory four residents notice the same gesture in one unscripted moment (seed 42, tick 3) and
    // answer in four different ways, one of them with a deliberate silence although they privately like the idea. Later moments
    // give the two remaining cues. Clean mode shows the cues and none of the reasons; inspect mode explains both. The run replays
    // identically without presentation. The first point uses synthetic UI Toolkit pointer events; the others the Laboratory's own
    // submission. No physical mouse is involved.
    public class LaboratoryTestsC01fResponse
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
        static string Cues(DesktopLab lab)=>string.Join(", ",lab.World.Agents.Select(a=>a.Name+" "+(lab.ResponseView.Showing(a.Id)?.ToString()??"-")));
        static void Until(DesktopLab lab,long tick){while(lab.World.Tick<tick)lab.StepOnce();}
        static void Clean(DesktopLab lab)
        {
            string all=lab.PointView.Text+"\n"+Shown(lab);
            foreach(string private_ in new[]{"illing","ILLING","nclined","ndecided","competing","temperament","INTERPRET","RESPONSE","response:","silent","declines","nterruptible","acknowledges","uncertainty"})StringAssert.DoesNotContain(private_,all);
        }
        [UnityTest] public IEnumerator CleanStudyRestartsAndRoutesConcurrentClicks()
        {
            yield return SceneManager.LoadSceneAsync("Laboratory");yield return null;
            var lab=GameObject.Find("Laboratory").GetComponent<DesktopLab>();
            lab.StartObservation(true);yield return null;
            Assert.IsTrue(lab.Paused&&lab.PointMode&&!lab.Developer&&lab.World.Tick==2);
            var hash=lab.World.CanonicalHash();
            foreach(var a in lab.World.Agents)
            {
                lab.Select(a.Id);Click(lab,lab.PanelPositionOf(113,false).Value);yield return null;
                Assert.AreEqual(a.Id,lab.PendingPoint.Target);
            }
            Until(lab,11);yield return null;
            Assert.AreEqual("Pip Acknowledge, Tern -, Moss ShowInterest, Wren Decline",Cues(lab));Clean(lab);
            var groups=lab.ResponseView.Root.Cast<Transform>().Where(t=>t.gameObject.activeInHierarchy).ToArray();
            Assert.AreEqual(3,groups.Length);
            foreach(var group in groups)foreach(var other in groups.Where(t=>t!=group))
            {
                var d=Camera.main.transform.InverseTransformVector(group.position-other.position);
                Assert.IsTrue(Mathf.Abs(d.x)>=1.09f||Mathf.Abs(d.y)>=.64f,"projected anchors overlap");
            }
            lab.StartObservation(true);yield return null;
            Assert.AreEqual(hash,lab.World.CanonicalHash());Assert.IsNull(lab.PendingPoint);
            lab.StartObservation(false);
            Assert.IsTrue(!lab.Paused&&!lab.PointMode&&!lab.Developer&&lab.Speed==1&&lab.World.Tick==0);
        }

        [UnityTest] public IEnumerator LaboratoryShowsAnswersAndKeepsReasonsPrivate()
        {
            logs.Clear();Application.logMessageReceived+=Record;
            try{
            yield return SceneManager.LoadSceneAsync("Laboratory");yield return null;
            var lab=GameObject.Find("Laboratory").GetComponent<DesktopLab>();if(!lab.Paused)lab.TogglePause();lab.Reset(42);
            Until(lab,2);yield return null;lab.TogglePointMode();lab.Select(1);
            Click(lab,lab.PanelPositionOf(113,false).Value);yield return null;Assert.IsTrue(lab.PendingPoint!=null&&lab.PendingPoint.Target==1&&lab.PendingPoint.Referent==113,"stool not pointed at");
            foreach(long id in new[]{2L,3L,4L}){lab.Select(id);Assert.IsTrue(lab.SubmitPoint(113));}
            lab.StepOnce();yield return null;
            Assert.AreEqual("Acknowledge/Sociable, StaySilent/KeptPrivate, ShowInterest/LikesTheIdea, Decline/Frank",string.Join(", ",lab.World.Points.Select(p=>p.Response?.Intent+"/"+p.Response?.Reason)));
            Assert.AreEqual(Disposition.Inclined,lab.World.Points[1].Willingness.Disposition,"Tern privately likes the idea");
            // First they are seen to notice; the sign follows a beat later.
            Assert.AreEqual("Pip -, Tern -, Moss -, Wren -",Cues(lab));StringAssert.Contains("RESPONSE declines: it is not for them now, and they are frank",lab.PointView.Text);
            Until(lab,3+ResidentResponseView.BeatTicks);yield return null;
            Assert.AreEqual("Pip Acknowledge, Tern -, Moss ShowInterest, Wren Decline",Cues(lab));
            foreach(var (id,parts) in new[]{(1L,new[]{"response: ACKNOWLEDGES at tick 3","willingness: NOT APPLICABLE"}),(2L,new[]{"response: DELIBERATELY SILENT at tick 3","willingness: INCLINED","cue: none, they chose to show nothing"}),
                (3L,new[]{"response: SHOWS INTEREST at tick 3","willingness: INCLINED","cue: showing, ticks 7 to 22"}),(4L,new[]{"response: DECLINES at tick 3","willingness: DISINCLINED","interruptible then: freely"})})
            {lab.Select(id);yield return null;string shown=Shown(lab);foreach(string part in parts)StringAssert.Contains(part,shown);StringAssert.Contains("Interruptible now: ",shown);}
            // Clean observation: the same cues, one neutral fact, no reasons.
            lab.ToggleDeveloper();yield return null;
            Assert.AreEqual("Pip Acknowledge, Tern -, Moss ShowInterest, Wren Decline",Cues(lab));StringAssert.Contains("Wren noticed and gave a sign",lab.PointView.Text);Clean(lab);
            // Reading the scene, not the label: cues end by themselves on Core time.
            Until(lab,3+ResidentResponseView.BeatTicks+ResidentResponseView.CueTicks);yield return null;Assert.AreEqual("Pip -, Tern -, Moss -, Wren -",Cues(lab));
            lab.ToggleDeveloper();yield return null;
            // An activity the household depends on, and later something Moss cannot make sense of.
            Until(lab,245);foreach(long id in new[]{2L,3L,4L}){lab.Select(id);Assert.IsTrue(lab.SubmitPoint(113));}
            Until(lab,246+ResidentResponseView.BeatTicks);yield return null;
            Assert.AreEqual("Pip -, Tern Disengage, Moss Acknowledge, Wren ShowInterest",Cues(lab));lab.Select(2);yield return null;StringAssert.Contains("what they are doing matters more",Shown(lab));
            Until(lab,271);foreach(long id in new[]{3L,2L}){lab.Select(id);Assert.IsTrue(lab.SubmitPoint(108));}
            Until(lab,272+ResidentResponseView.BeatTicks);lab.Select(3);yield return null;
            Assert.AreEqual("Pip -, Tern -, Moss ShowUncertainty, Wren -",Cues(lab));StringAssert.Contains("they do not understand it",Shown(lab));
            // Tern noticed the cap too, and shows nothing: clean mode says only that they noticed.
            Assert.IsTrue(lab.World.LastPoint.Recipient==2&&lab.World.LastPoint.Response?.Communicated==false,"Tern "+lab.World.LastPoint.PerceptionText+" "+lab.World.LastPoint.Response);
            lab.ToggleDeveloper();yield return null;StringAssert.Contains("Tern noticed",lab.PointView.Text);StringAssert.DoesNotContain("sign",lab.PointView.Text);Clean(lab);
            lab.ToggleDeveloper();yield return null;
            // The exit for Tern: never noticed. No answer was made, which is not the same as silence.
            lab.Select(2);Assert.IsTrue(lab.SubmitPoint(109));for(int i=0;i<Simulation.PointHoldTicks;i++)lab.StepOnce();yield return null;
            Assert.IsTrue(lab.World.LastPoint.Perception==PointPerception.Unnoticed&&lab.World.LastPoint.Response==null,"exit "+lab.World.LastPoint.PerceptionText);StringAssert.Contains("never noticed; this is not silence",Shown(lab));
            lab.TogglePointMode();
            var twin=new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),42){TraceChoices=true};
            foreach(var c in lab.World.AppliedCommands)Assert.IsTrue(twin.Enqueue(c));twin.Step((int)lab.World.Tick);
            Assert.AreEqual(twin.CanonicalHash(),lab.World.CanonicalHash(),"presentation-disabled replay differs");Assert.AreEqual(twin.EventDigest,lab.World.EventDigest);
            // Restarting takes the old cues away with the old world.
            lab.Reset(42);yield return null;Assert.AreEqual(1,Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Count(t=>t.name.StartsWith("C01f resident responses")));
            }finally{Application.logMessageReceived-=Record;}
            Assert.IsEmpty(logs,"unexpected log output during C01f Laboratory check");
        }
    }
}
