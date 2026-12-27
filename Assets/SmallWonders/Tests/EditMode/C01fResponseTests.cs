using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;
using SmallWonders.Validation;
namespace SmallWonders.Tests
{
    // SW-C01f: the same deterministic interruptibility and response fixtures as headless `c01f`, run under Unity Mono, plus
    // presentation-enabled versus presentation-disabled parity for the provisional cues. Checkpoint restore is .NET only.
    public sealed class C01fResponseTests
    {
        Catalog Catalog()=>SmallWonders.Core.Catalog.Load(Resources.Load<TextAsset>("actions").text);
        [Test]public void PlanEvidenceAndUrgency()=>TestContext.WriteLine(C01gAcceptance.Plans(Catalog()));
        [Test]public void IntegratedPointingStudy()=>TestContext.WriteLine(C01gAcceptance.Pipeline(Catalog()));
        [Test]public void ActivitiesDifferInWhatInterruptingThemCosts()=>TestContext.WriteLine(C01fAcceptance.Grades(Catalog()));
        [Test]public void LeisureIsAvailableAndCommitmentsAreNot()=>TestContext.WriteLine(C01fAcceptance.Availability(Catalog()));
        [Test]public void EveryKindOfAnswerHasItsReason()=>TestContext.WriteLine(C01fAcceptance.Answers(Catalog()));
        [Test]public void PrivateWillingnessIsNotTheOutwardAnswer()=>TestContext.WriteLine(C01fAcceptance.Differences(Catalog()));
        [Test]public void PlayerIntentionIsNeverAnInput()=>TestContext.WriteLine(C01fAcceptance.NoPlayerIntention(Catalog()));
        [Test]public void AnsweredOnceWhenNoticed()=>TestContext.WriteLine(C01fAcceptance.Timing(Catalog()));
        [Test]public void SilenceIsNotTheSameAsNeverNoticing()=>TestContext.WriteLine(C01fAcceptance.OnlyNoticed(Catalog()));
        [Test]public void RepeatedGesturesAreNotAnsweredTwice()=>TestContext.WriteLine(C01fAcceptance.Repeated(Catalog()));
        [Test]public void MultipleGesturesAnsweredInDeterministicOrder()=>TestContext.WriteLine(C01fAcceptance.Ordering(Catalog()));
        [Test]public void RecordsAreBounded()=>TestContext.WriteLine(C01fAcceptance.Bounded(Catalog()));
        [Test]public void NoAnswerChangesBehaviour()=>TestContext.WriteLine(C01fAcceptance.NoBehaviour(Catalog()));
        [Test]public void ScenariosReplayToPinnedAnswers()=>TestContext.WriteLine(C01fAcceptance.Replay(Catalog()));
        [Test]public void NoPlayerBaselineAndNoUnintendedEffects()=>TestContext.WriteLine(C01fAcceptance.NoSideEffects(Catalog()));
        [Test]public void PresentationEnabledAndDisabledSimulateIdentically()
        {
            var cat=Catalog();var drawn=new Simulation(cat,42);var bare=new Simulation(cat,42);var parent=new GameObject("Disposable C01f response view test");
            long seqDrawn=0,seqBare=0;var seen=new SortedDictionary<CommunicativeIntent,int>();int silent=0;
            using(var view=new SettlementPresentation(drawn,parent.transform,null,true))
            using(var cues=new ResidentResponseView(drawn,view,null))
            {
                var points=new GiantPointView(drawn,view,null);
                for(int i=0;i<6000;i++)
                {
                    C01eAcceptance.SubmitSuggestions(drawn,ref seqDrawn);C01eAcceptance.SubmitSuggestions(bare,ref seqBare);drawn.Step();bare.Step();
                    bool details=i%2==0;string before=drawn.CanonicalHash();view.Draw(.1f,true,false,false);points.Draw(.1f,null,details);cues.Draw(.1f);
                    var last=drawn.LastPoint;if(last!=null)PointResponseText.Details(drawn,last);
                    Assert.AreEqual(before,drawn.CanonicalHash(),"cues changed authority at tick "+drawn.Tick);
                    foreach(var a in drawn.Agents)
                    {
                        // The cue on screen is exactly what Core's records and tick call for.
                        var due=a.Offstage?null:drawn.Points.LastOrDefault(p=>p.Recipient==a.Id&&ResidentResponseView.StateOf(drawn,p)==CueState.Showing);
                        var shown=cues.Showing(a.Id);Assert.AreEqual(due?.Response.Intent,shown,a.Name+" cue at tick "+drawn.Tick);
                        if(shown!=null){seen.TryGetValue(shown.Value,out int n);seen[shown.Value]=n+1;}
                    }
                    if(last?.Response!=null&&!last.Response.Communicated){silent++;Assert.AreEqual(CueState.Silent,ResidentResponseView.StateOf(drawn,last));}
                    if(!details){StringAssert.DoesNotContain("RESPONSE",points.Text);StringAssert.DoesNotContain("silent",points.Text);}
                    if(i%240==0)Assert.IsTrue(drawn.CanonicalHash()==bare.CanonicalHash()&&drawn.EventDigest==bare.EventDigest,"presentation parity at tick "+drawn.Tick);
                }
                Assert.AreEqual(C01fAcceptance.SuggestionHash,bare.CanonicalHash(),"Mono scenario hash differs from the pinned .NET result");Assert.AreEqual(bare.CanonicalHash(),drawn.CanonicalHash());
                Assert.AreEqual(C01fAcceptance.SuggestionEvents,bare.EventDigest,"Mono event digest differs from the pinned .NET result");Assert.AreEqual(bare.EventDigest,drawn.EventDigest);
                // Under D07 the 375-point stream no longer elicits decline or disengagement.
                var study=new Simulation(cat,42);
                using(var home=new SettlementPresentation(study,parent.transform,null,true))
                using(var signs=new ResidentResponseView(study,home,null))
                {
                    C01gAcceptance.Study(study);study.Step(9);
                    foreach(int id in new[]{4,2})
                    {
                        if(id==2){study.Step(234);Assert.IsTrue(study.Enqueue(C01bAcceptance.Point(study,5,2,113)));study.Step(7);}
                        string hash=study.CanonicalHash();home.Draw(0,false,false,false);signs.Draw(0);
                        var expected=id==4?CommunicativeIntent.Decline:CommunicativeIntent.Disengage;
                        Assert.AreEqual(expected,signs.Showing(id));seen[expected]=1;
                        Assert.AreEqual(hash,study.CanonicalHash());
                    }
                }
                Assert.IsFalse(seen.ContainsKey(CommunicativeIntent.StaySilent),"silence was drawn");Assert.AreEqual(5,seen.Count,"not every cue was drawn");Assert.Greater(silent,0);
                points.Dispose();
            }
            UnityEngine.Object.DestroyImmediate(parent);
            TestContext.WriteLine($"cue ticks {string.Join(", ",seen.Select(x=>x.Key+" "+x.Value))}; deliberately silent ticks {silent}; hash {bare.CanonicalHash()}");
        }
    }
}
