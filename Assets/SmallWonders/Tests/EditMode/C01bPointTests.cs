using NUnit.Framework;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;
using SmallWonders.Validation;
namespace SmallWonders.Tests
{
    // SW-C01b: the same deterministic player-point fixtures as headless `c01b`, run under Unity Mono, plus
    // presentation-enabled versus presentation-disabled parity for the point acknowledgment.
    public sealed class C01bPointTests
    {
        Catalog Catalog()=>SmallWonders.Core.Catalog.Load(Resources.Load<TextAsset>("actions").text);
        [Test]public void ValidRecipientAndReferentAreRecordedWithoutEffect()=>TestContext.WriteLine(C01bAcceptance.Valid(Catalog()));
        [Test]public void InvalidUnavailableStaleAndOffstageTargetsAreRecordedInvalid()=>TestContext.WriteLine(C01bAcceptance.Invalid(Catalog()));
        [Test]public void DuplicateSubmissionsAreRefusedOrMarkedDuplicate()=>TestContext.WriteLine(C01bAcceptance.Duplicates(Catalog()));
        [Test]public void MultipleCommandsProcessInTickThenSequenceOrder()=>TestContext.WriteLine(C01bAcceptance.Ordering(Catalog()));
        [Test]public void ScenarioReplaysToPinnedLedgerAndHash()=>TestContext.WriteLine(C01bAcceptance.Replay(Catalog()));
        [Test]public void NoPlayerBaselineAndNoUnintendedEffects()=>TestContext.WriteLine(C01bAcceptance.NoSideEffects(Catalog()));
        [Test]public void PresentationEnabledAndDisabledSimulateIdentically()
        {
            var cat=Catalog();var drawn=new Simulation(cat,42);var bare=new Simulation(cat,42);var parent=new GameObject("Disposable C01b point view test");
            long seqDrawn=0,seqBare=0;int pending=0,valid=0,invalid=0;
            using(var view=new SettlementPresentation(drawn,parent.transform,null,true))
            {
                var points=new GiantPointView(drawn,view,null);
                for(int i=0;i<6000;i++)
                {
                    var submitted=C01bAcceptance.SubmitScenario(drawn,ref seqDrawn);C01bAcceptance.SubmitScenario(bare,ref seqBare);
                    string before=drawn.CanonicalHash();view.Draw(.1f,true,false,false);points.Draw(.1f,submitted,true);
                    Assert.AreEqual(before,drawn.CanonicalHash(),"point view changed authority at tick "+drawn.Tick);
                    if(submitted!=null){Assert.AreEqual(GiantPointView.State.Pending,points.Shown,"submitted point not acknowledged as pending");Assert.AreEqual(submitted.Sequence,points.ShownSequence);pending++;}
                    drawn.Step();bare.Step();points.Draw(.1f,null,false);
                    var last=drawn.LastPoint;bool fresh=last!=null&&drawn.Tick-last.Tick<GiantPointView.AcknowledgeTicks;
                    bool anyValid=last!=null&&drawn.Points.Exists(q=>q.Tick==last.Tick&&q.Valid);
                    Assert.AreEqual(fresh?(anyValid?GiantPointView.State.Valid:GiantPointView.State.Invalid):GiantPointView.State.None,points.Shown,"acknowledgment must follow the authoritative record");
                    if(fresh&&last.Tick==drawn.Tick){if(anyValid)valid++;else invalid++;}
                    if(fresh&&last.Outcome==PointOutcome.Duplicate&&anyValid)Assert.AreEqual(GiantPointView.State.Valid,points.Shown,"a same-tick duplicate must not hide the valid point");
                    if(i%240==0)Assert.IsTrue(drawn.CanonicalHash()==bare.CanonicalHash()&&drawn.EventDigest==bare.EventDigest,"presentation parity at tick "+drawn.Tick);
                }
                Assert.AreEqual(bare.CanonicalHash(),drawn.CanonicalHash());Assert.AreEqual(bare.EventDigest,drawn.EventDigest);
                Assert.AreEqual(C01bAcceptance.ScenarioHash,C01bAcceptance.C01bHash(drawn),"Mono scenario hash (C01b view) differs from the pinned .NET result");
                Assert.IsTrue(pending>0&&valid>0&&invalid>0,"view never showed every state");
                Assert.IsEmpty(parent.GetComponentsInChildren<Collider>(true));Assert.IsEmpty(parent.GetComponentsInChildren<Rigidbody>(true));
                points.Dispose();
            }
            Object.DestroyImmediate(parent);
            TestContext.WriteLine($"pending {pending}, valid ticks {valid}, invalid ticks {invalid}; hash {bare.CanonicalHash()}");
        }
    }
}
