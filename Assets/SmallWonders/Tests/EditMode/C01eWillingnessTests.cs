using NUnit.Framework;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;
using SmallWonders.Validation;
namespace SmallWonders.Tests
{
    // SW-C01e: the same deterministic willingness fixtures as headless `c01e`, run under Unity Mono, plus presentation-enabled
    // versus presentation-disabled parity for the inspect-mode wording. Checkpoint restore is .NET only (the lab checkpoint
    // codec lives in Headless).
    public sealed class C01eWillingnessTests
    {
        Catalog Catalog()=>SmallWonders.Core.Catalog.Load(Resources.Load<TextAsset>("actions").text);
        [Test]public void ResidentsFeelDifferentlyAboutTheSameSuggestion()=>TestContext.WriteLine(C01eAcceptance.Contrast(Catalog()));
        [Test]public void ChangedCircumstancesChangeTheSameResident()=>TestContext.WriteLine(C01eAcceptance.Circumstances(Catalog()));
        [Test]public void UrgentNeedsAreWeighedNotRanked()=>TestContext.WriteLine(C01eAcceptance.Urgent(Catalog()));
        [Test]public void WillingIsNotAbleAndAbleIsNotWilling()=>TestContext.WriteLine(C01eAcceptance.Feasibility(Catalog()));
        [Test]public void NothingSuggestedOrUnderstoodIsNotUnwillingness()=>TestContext.WriteLine(C01eAcceptance.NotApplicable(Catalog()));
        [Test]public void PlayerIntentionIsNeverAnInput()=>TestContext.WriteLine(C01eAcceptance.NoPlayerIntention(Catalog()));
        [Test]public void CircumstancesAreWeighedOnceWhenNoticed()=>TestContext.WriteLine(C01eAcceptance.Timing(Catalog()));
        [Test]public void InvalidDuplicateAndUnnoticedPointsAreNeverWeighed()=>TestContext.WriteLine(C01eAcceptance.OnlyNoticed(Catalog()));
        [Test]public void MultipleGesturesWeighedInDeterministicOrder()=>TestContext.WriteLine(C01eAcceptance.Ordering(Catalog()));
        [Test]public void RecordsAreBounded()=>TestContext.WriteLine(C01eAcceptance.Bounded(Catalog()));
        [Test]public void NoDispositionChangesBehaviour()=>TestContext.WriteLine(C01eAcceptance.NoBehaviour(Catalog()));
        [Test]public void EveryDispositionArisesUnscripted()=>TestContext.WriteLine(C01eAcceptance.Natural(Catalog()));
        [Test]public void ScenarioReplaysToPinnedWillingness()=>TestContext.WriteLine(C01eAcceptance.Replay(Catalog()));
        [Test]public void SuggestionsReplayToPinnedDispositions()=>TestContext.WriteLine(C01eAcceptance.ReplaySuggestions(Catalog()));
        [Test]public void NoPlayerBaselineAndNoUnintendedEffects()=>TestContext.WriteLine(C01eAcceptance.NoSideEffects(Catalog()));
        [Test]public void PresentationEnabledAndDisabledSimulateIdentically()
        {
            var cat=Catalog();var drawn=new Simulation(cat,42);var bare=new Simulation(cat,42);var parent=new GameObject("Disposable C01e willingness view test");
            long seqDrawn=0,seqBare=0;int inspected=0,clean=0;
            using(var view=new SettlementPresentation(drawn,parent.transform,null,true))
            {
                var points=new GiantPointView(drawn,view,null);
                for(int i=0;i<6000;i++)
                {
                    C01eAcceptance.SubmitSuggestions(drawn,ref seqDrawn);C01eAcceptance.SubmitSuggestions(bare,ref seqBare);drawn.Step();bare.Step();
                    bool details=i%2==0;string before=drawn.CanonicalHash();view.Draw(.1f,true,false,false);points.Draw(.1f,null,details);
                    var p=GiantPointView.Acknowledged(drawn);if(p!=null)PointWillingnessText.Details(p);
                    Assert.AreEqual(before,drawn.CanonicalHash(),"willingness wording changed authority at tick "+drawn.Tick);
                    bool fresh=p!=null&&drawn.Tick-p.Tick<GiantPointView.AcknowledgeTicks,read=fresh&&p.Willingness!=null;
                    if(read&&details){inspected++;StringAssert.Contains(PointWillingnessText.Summary(p),points.Text);}
                    else{if(read)clean++;StringAssert.DoesNotContain("WILLINGNESS",points.Text,"clean mode or an unweighed point revealed willingness at tick "+drawn.Tick);}
                    if(i%240==0)Assert.IsTrue(drawn.CanonicalHash()==bare.CanonicalHash()&&drawn.EventDigest==bare.EventDigest,"presentation parity at tick "+drawn.Tick);
                }
                Assert.AreEqual(bare.CanonicalHash(),drawn.CanonicalHash());Assert.AreEqual(bare.EventDigest,drawn.EventDigest);
                // SW-C01f adds a response to the same records, so the full state is pinned there; the C01e pin is checked on the C01e view
                // by SuggestionsReplayToPinnedDispositions above.
                Assert.AreEqual(C01fAcceptance.SuggestionHash,drawn.CanonicalHash(),"Mono scenario hash differs from the pinned .NET result");
                Assert.AreEqual(C01fAcceptance.SuggestionEvents,drawn.EventDigest,"Mono event digest differs from the pinned .NET result");
                Assert.IsTrue(inspected>0&&clean>0,"view never showed a weighed point in both modes");
                points.Dispose();
            }
            Object.DestroyImmediate(parent);
            TestContext.WriteLine($"inspect ticks {inspected}, clean ticks {clean}; hash {bare.CanonicalHash()}");
        }
    }
}
