using NUnit.Framework;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;
using SmallWonders.Validation;
namespace SmallWonders.Tests
{
    // SW-C01a: the same deterministic fixtures as headless `c01a`, run under Unity Mono, plus the
    // read-only diagnostic overlay used by the desktop Laboratory.
    public sealed class C01aFoodCueTests
    {
        Catalog Catalog()=>SmallWonders.Core.Catalog.Load(Resources.Load<TextAsset>("actions").text);
        [Test]public void PositiveCueIsGroundedAndPinned()=>TestContext.WriteLine(C01aAcceptance.Positive(Catalog()));
        [Test]public void NoNeedInvalidAndStaleReferentsNeverCue()=>TestContext.WriteLine(C01aAcceptance.Negative(Catalog()));
        [Test]public void CuesClearWhenActionOrReferentEnds()=>TestContext.WriteLine(C01aAcceptance.Clearing(Catalog()));
        [Test]public void ObserverEnabledAndDisabledReplayIdentically()=>TestContext.WriteLine(C01aAcceptance.Parity(Catalog()));
        [Test]public void OverlayIsReadOnlyAndHidesStaleMarkers()
        {
            var sim=new Simulation(Catalog(),42);var off=new Simulation(Catalog(),42);var parent=new GameObject("Disposable C01a overlay test");
            using(var view=new SettlementPresentation(sim,parent.transform,null,true))
            {
                var cues=new FoodNeedCueView(sim,view,null);int shown=0;bool sawFirst=false,clearedFirst=false;
                for(int i=0;i<400;i++)
                {
                    sim.Step();off.Step();string hash=sim.CanonicalHash();view.Draw(.1f,false,false,false);cues.Draw(.1f,true);
                    Assert.AreEqual(hash,sim.CanonicalHash(),"Overlay changed authoritative state/RNG");
                    foreach(var a in sim.Agents)
                    {
                        bool live=FoodNeedProjection.For(sim,a,out string _)!=null;Assert.AreEqual(live,cues.Visible(a.Id),"marker visibility must follow the live cue for "+a.Name);
                        if(live)shown++;
                    }
                    if(sim.Tick==C01aAcceptance.FirstTick){Assert.IsTrue(cues.Visible(C01aAcceptance.FirstResident));sawFirst=true;}
                    if(sawFirst&&!cues.Visible(C01aAcceptance.FirstResident))clearedFirst=true;
                }
                Assert.IsTrue(sawFirst&&clearedFirst,"first pinned cue must appear and clear");Assert.Greater(shown,0);
                cues.Draw(0,false);foreach(var a in sim.Agents)Assert.IsFalse(cues.Visible(a.Id),"disabled overlay must hide all markers");Assert.IsEmpty(cues.Current);
                Assert.AreEqual(off.CanonicalHash(),sim.CanonicalHash(),"observed and unobserved runs diverged");Assert.AreEqual(off.EventDigest,sim.EventDigest);
                Assert.IsEmpty(parent.GetComponentsInChildren<Collider>(true));Assert.IsEmpty(parent.GetComponentsInChildren<Rigidbody>(true));
                cues.Dispose();
            }
            Object.DestroyImmediate(parent);
        }
    }
}
