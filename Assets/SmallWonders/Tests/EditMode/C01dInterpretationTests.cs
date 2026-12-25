using NUnit.Framework;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;
using SmallWonders.Validation;
namespace SmallWonders.Tests
{
    // SW-C01d: the same deterministic interpretation fixtures as headless `c01d`, run under Unity Mono, plus
    // presentation-enabled versus presentation-disabled parity for the inspect-mode wording. Checkpoint restore is .NET
    // only (the lab checkpoint codec lives in Headless).
    public sealed class C01dInterpretationTests
    {
        Catalog Catalog()=>SmallWonders.Core.Catalog.Load(Resources.Load<TextAsset>("actions").text);
        [Test]public void NoticedPointsGetPlausibleContextualReadings()=>TestContext.WriteLine(C01dAcceptance.Plausible(Catalog()));
        [Test]public void IdenticalGesturesDifferByCircumstance()=>TestContext.WriteLine(C01dAcceptance.Circumstances(Catalog()));
        [Test]public void EquallySupportedReadingsStayAmbiguous()=>TestContext.WriteLine(C01dAcceptance.Ambiguous(Catalog()));
        [Test]public void InsignificantUnfamiliarOrMissingReferentsAreUnclear()=>TestContext.WriteLine(C01dAcceptance.Unclear(Catalog()));
        [Test]public void PlayerIntentionIsNeverAnInput()=>TestContext.WriteLine(C01dAcceptance.NoPlayerIntention(Catalog()));
        [Test]public void ContextIsReadOnceWhenNoticed()=>TestContext.WriteLine(C01dAcceptance.Timing(Catalog()));
        [Test]public void InvalidDuplicateAndUnnoticedPointsAreNeverInterpreted()=>TestContext.WriteLine(C01dAcceptance.OnlyNoticed(Catalog()));
        [Test]public void MultipleGesturesInterpretedInDeterministicOrder()=>TestContext.WriteLine(C01dAcceptance.Ordering(Catalog()));
        [Test]public void RecordsAreBounded()=>TestContext.WriteLine(C01dAcceptance.Bounded(Catalog()));
        [Test]public void EveryReadingArisesUnscripted()=>TestContext.WriteLine(C01dAcceptance.Natural(Catalog()));
        [Test]public void ScenarioReplaysToPinnedInterpretation()=>TestContext.WriteLine(C01dAcceptance.Replay(Catalog()));
        [Test]public void NoPlayerBaselineAndNoUnintendedEffects()=>TestContext.WriteLine(C01dAcceptance.NoSideEffects(Catalog()));
        [Test]public void PresentationEnabledAndDisabledSimulateIdentically()
        {
            var cat=Catalog();var drawn=new Simulation(cat,42);var bare=new Simulation(cat,42);var parent=new GameObject("Disposable C01d interpretation view test");
            long seqDrawn=0,seqBare=0;int inspected=0,clean=0;
            using(var view=new SettlementPresentation(drawn,parent.transform,null,true))
            {
                var points=new GiantPointView(drawn,view,null);
                for(int i=0;i<6000;i++)
                {
                    C01bAcceptance.SubmitScenario(drawn,ref seqDrawn);C01bAcceptance.SubmitScenario(bare,ref seqBare);drawn.Step();bare.Step();
                    bool details=i%2==0;string before=drawn.CanonicalHash();view.Draw(.1f,true,false,false);points.Draw(.1f,null,details);
                    var p=GiantPointView.Acknowledged(drawn);if(p!=null)PointInterpretationText.Details(drawn,p);
                    Assert.AreEqual(before,drawn.CanonicalHash(),"interpretation wording changed authority at tick "+drawn.Tick);
                    bool fresh=p!=null&&drawn.Tick-p.Tick<GiantPointView.AcknowledgeTicks,read=fresh&&p.Interpretation!=null;
                    if(read&&details){inspected++;StringAssert.Contains(PointInterpretationText.Summary(drawn,p),points.Text);}
                    else{if(read)clean++;StringAssert.DoesNotContain("INTERPRETATION",points.Text,"clean mode or an uninterpreted point revealed an interpretation at tick "+drawn.Tick);}
                    if(i%240==0)Assert.IsTrue(drawn.CanonicalHash()==bare.CanonicalHash()&&drawn.EventDigest==bare.EventDigest,"presentation parity at tick "+drawn.Tick);
                }
                Assert.AreEqual(bare.CanonicalHash(),drawn.CanonicalHash());Assert.AreEqual(bare.EventDigest,drawn.EventDigest);
                Assert.AreEqual(C01dAcceptance.ScenarioHash,C01dAcceptance.C01dHash(drawn),"Mono scenario hash (C01d view) differs from the pinned .NET result");
                Assert.AreEqual(C01dAcceptance.ScenarioInterpretation,C01dAcceptance.Digest(drawn),"Mono interpretation digest differs from the pinned .NET result");
                Assert.IsTrue(inspected>0&&clean>0,"view never showed an interpreted point in both modes");
                points.Dispose();
            }
            Object.DestroyImmediate(parent);
            TestContext.WriteLine($"inspect ticks {inspected}, clean ticks {clean}; hash {bare.CanonicalHash()}");
        }
    }
}
