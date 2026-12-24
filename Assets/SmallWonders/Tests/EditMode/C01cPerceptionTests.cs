using NUnit.Framework;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;
using SmallWonders.Validation;
namespace SmallWonders.Tests
{
    // SW-C01c: the same deterministic resident-perception fixtures as headless `c01c`, run under Unity Mono, plus
    // presentation-enabled versus presentation-disabled parity for the perception wording and attention cue.
    // Checkpoint restore is .NET only (the lab checkpoint codec lives in Headless).
    public sealed class C01cPerceptionTests
    {
        Catalog Catalog()=>SmallWonders.Core.Catalog.Load(Resources.Load<TextAsset>("actions").text);
        [Test]public void ValidPointNoticedWithoutEffect()=>TestContext.WriteLine(C01cAcceptance.Perceived(Catalog()));
        [Test]public void DistanceObstructionAttentionSleepAndAbsorptionDecideNoticing()=>TestContext.WriteLine(C01cAcceptance.Constraints(Catalog()));
        [Test]public void InvalidAndDuplicatePointsAreNeverPerceived()=>TestContext.WriteLine(C01cAcceptance.InvalidAndDuplicates(Catalog()));
        [Test]public void MultipleGesturesPerceivedInDeterministicOrder()=>TestContext.WriteLine(C01cAcceptance.Ordering(Catalog()));
        [Test]public void StaleOrUnavailableParticipantsAndReferents()=>TestContext.WriteLine(C01cAcceptance.Stale(Catalog()));
        [Test]public void BoundedLedgerCountsEveryValidPointOnce()=>TestContext.WriteLine(C01cAcceptance.Bounded(Catalog()));
        [Test]public void ScenarioReplaysToPinnedPerception()=>TestContext.WriteLine(C01cAcceptance.Replay(Catalog()));
        [Test]public void NoPlayerBaselineAndNoUnintendedEffects()=>TestContext.WriteLine(C01cAcceptance.NoSideEffects(Catalog()));
        [Test]public void PresentationEnabledAndDisabledSimulateIdentically()
        {
            var cat=Catalog();var drawn=new Simulation(cat,42);var bare=new Simulation(cat,42);var parent=new GameObject("Disposable C01c perception view test");
            long seqDrawn=0,seqBare=0;int attending=0,noticedShown=0,unnoticedShown=0;
            using(var view=new SettlementPresentation(drawn,parent.transform,null,true))
            {
                var points=new GiantPointView(drawn,view,null);
                for(int i=0;i<6000;i++)
                {
                    var submitted=C01bAcceptance.SubmitScenario(drawn,ref seqDrawn);C01bAcceptance.SubmitScenario(bare,ref seqBare);
                    drawn.Step();bare.Step();
                    string before=drawn.CanonicalHash();
                    view.Draw(.1f,true,false,false);points.Draw(.1f,null,i%2==0);
                    Assert.AreEqual(before,drawn.CanonicalHash(),"perception view changed authority at tick "+drawn.Tick);
                    var p=GiantPointView.Acknowledged(drawn);bool fresh=p!=null&&drawn.Tick-p.Tick<GiantPointView.AcknowledgeTicks;
                    Assert.AreEqual(fresh?p.Perception:PointPerception.NotApplicable,points.ShownPerception,"shown perception must follow the authoritative record");
                    bool expectAttention=fresh&&p.Perception==PointPerception.Noticed&&!drawn.Agent(p.Recipient).Offstage&&drawn.Tick-p.PerceivedTick<GiantPointView.AttentionTicks;
                    Assert.AreEqual(expectAttention,points.AttentionShown,"attention cue must follow Core's Noticed record at tick "+drawn.Tick);
                    if(expectAttention){attending++;Assert.AreNotEqual(Quaternion.identity,view.People[p.Recipient].Head.localRotation,"head not turned toward the point");}
                    if(fresh&&p.Valid&&p.Perception==PointPerception.Noticed){noticedShown++;StringAssert.Contains(drawn.Agent(p.Recipient).Name+" noticed",points.Text);}
                    if(fresh&&p.Valid&&p.Perception==PointPerception.Unnoticed){unnoticedShown++;StringAssert.Contains("didn't notice",points.Text);}
                    if(i%240==0)Assert.IsTrue(drawn.CanonicalHash()==bare.CanonicalHash()&&drawn.EventDigest==bare.EventDigest,"presentation parity at tick "+drawn.Tick);
                }
                Assert.AreEqual(bare.CanonicalHash(),drawn.CanonicalHash());Assert.AreEqual(bare.EventDigest,drawn.EventDigest);
                Assert.AreEqual(C01cAcceptance.ScenarioHash,C01cAcceptance.C01cHash(drawn),"Mono scenario hash (C01c view) differs from the pinned .NET result");
                Assert.AreEqual(C01cAcceptance.ScenarioPerception,C01cAcceptance.PerceptionDigest(drawn),"Mono perception digest differs from the pinned .NET result");
                Assert.IsTrue(attending>0&&noticedShown>0&&unnoticedShown>0,"view never showed every perception state");
                Assert.IsEmpty(parent.GetComponentsInChildren<Collider>(true));Assert.IsEmpty(parent.GetComponentsInChildren<Rigidbody>(true));
                points.Dispose();
            }
            Object.DestroyImmediate(parent);
            TestContext.WriteLine($"attention ticks {attending}, noticed label ticks {noticedShown}, unnoticed label ticks {unnoticedShown}; hash {bare.CanonicalHash()}");
        }
    }
}
