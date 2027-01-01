using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;

namespace SmallWonders.Tests
{
    public class V04BodyLanguageTests
    {
        static Simulation World(ulong seed=42)=>new Simulation(Catalog.Load(Resources.Load<TextAsset>("actions").text),seed);
        static HabitatPose Pose(Simulation s,Agent a)
        {
            // The poses that steer attention. SettlementPresentation.Pose is the full map.
            var x=a.Action;
            if(x==null)return s.Claims.Any(c=>c.Resource==10000+a.Id&&c.Actor!=a.Id)?HabitatPose.Chatting:HabitatPose.Quiet;
            if(x.Carrying||x.CarriedFood>0)return HabitatPose.Carrying;
            if(x.Stage==Stage.Navigate)return HabitatPose.Walking;
            if(x.Stage!=Stage.Perform)return HabitatPose.Standing;
            return x.Candidate.Def.Family switch {"Rest"=>HabitatPose.Sleeping,"Eat"=>HabitatPose.Eating,"Observe"=>HabitatPose.Observing,"Chat"=>HabitatPose.Chatting,
                "Relax"=>HabitatPose.Sitting,"Quiet"=>HabitatPose.Sitting,_=>HabitatPose.Inspecting};
        }
        static Performance Direct(Simulation s,Agent a,float fraction=0)
        {
            var p=new Performance();
            BodyLanguage.Direct(s,a,Pose(s,a),fraction,Manner.For(a.Id,a.Traits),p);
            return p;
        }
        static string Text(Performance p)=>p.Expression+"|"+p.Look.Kind+"|"+p.Look.Id+"|"+p.Look.Cell+"|"+p.Look.Yaw+"|"+p.Look.Pitch+"|"+p.Reply+"|"+string.Join(",",p.Pose);

        [Test] public void DirectingReadsTheHouseholdAndChangesNothing()
        {
            foreach(ulong seed in new ulong[]{42,7})
            {
                var shown=World(seed);var plain=World(seed);
                for(int i=0;i<1600;i++)
                {
                    shown.Step();plain.Step();
                    foreach(var a in shown.Agents)
                    {
                        var first=Text(Direct(shown,a,.4f));
                        if(i%50==0)Assert.AreEqual(first,Text(Direct(shown,a,.4f)),"Same tick, same manner");
                    }
                    if(i%200==0)Assert.AreEqual(plain.CanonicalState(),shown.CanonicalState());
                }
                Assert.AreEqual(plain.CanonicalHash(),shown.CanonicalHash());
            }
        }

        [Test] public void MannerDependsOnlyOnTheCurrentTick()
        {
            // A restored, replayed or late-joining view shows what an uninterrupted one shows.
            var watched=World();
            for(int i=0;i<700;i++){watched.Step();foreach(var a in watched.Agents)Direct(watched,a);}
            var joined=World();joined.Step(700);
            foreach(var a in watched.Agents)Assert.AreEqual(Text(Direct(watched,a)),Text(Direct(joined,joined.Agent(a.Id))));
        }

        [Test] public void ResidentsLookOnlyAtWhatTheyMayKnowAndNeverStare()
        {
            var seen=new HashSet<LookAt>();var expressions=new HashSet<Expression>();
            int peers=0,returned=0,total=0;
            foreach(ulong seed in new ulong[]{42,5,11})
            {
                var s=World(seed);var held=new Dictionary<long,(long id,int ticks)>();
                for(int i=0;i<2500;i++)
                {
                    s.Step();
                    var looks=new Dictionary<long,Look>();
                    foreach(var a in s.Agents)
                    {
                        if(a.Offstage)continue;
                        var pose=Pose(s,a);var p=Direct(s,a);var look=p.Look;looks[a.Id]=look;seen.Add(look.Kind);expressions.Add(p.Expression);total++;
                        Assert.That(look.Kind,Is.Not.EqualTo(LookAt.Giant).And.Not.EqualTo(LookAt.Gesture),"Nobody pointed");
                        Assert.IsNull(p.Reply);
                        for(int c=0;c<Expressions.Channels;c++)Assert.IsFalse(float.IsNaN(p.Pose[c])||Mathf.Abs(p.Pose[c])>22.01f);
                        Assert.Zero(p[Channel.Open]+p[Channel.Round]+p[Channel.Spread],"Speech shapes stay dormant");
                        if(pose==HabitatPose.Sleeping){Assert.AreEqual(Expression.Asleep,p.Expression);Assert.AreEqual(1,p[Channel.Droop]);continue;}
                        if(look.Kind==LookAt.Resident)
                        {
                            peers++;
                            Assert.AreNotEqual(a.Id,look.Id);
                            if(pose!=HabitatPose.Chatting)Assert.IsTrue(s.Visible(a,s.Agent(look.Id).Cell,5),$"{a.Name} cannot see them at {s.Tick}");
                        }
                        if(look.Kind==LookAt.Object)
                            Assert.IsTrue(a.Perceived.Contains(look.Id)||a.Action?.Candidate.Target==look.Id,$"{a.Name} does not know #{look.Id}");
                        held.TryGetValue(a.Id,out var last);
                        bool same=look.Kind==LookAt.Resident&&last.id==look.Id;
                        held[a.Id]=(look.Kind==LookAt.Resident?look.Id:0,same?last.ticks+1:1);
                        Assert.Less(held[a.Id].ticks,24,$"{a.Name} stares at tick {s.Tick}");
                    }
                    foreach(var l in looks)if(l.Value.Kind==LookAt.Resident&&looks.TryGetValue(l.Value.Id,out var back)&&back.Kind==LookAt.Resident&&back.Id==l.Key)returned++;
                }
            }
            TestContext.WriteLine($"looks {string.Join(",",seen)} · expressions {string.Join(",",expressions)} · at a peer {100f*peers/total:F1}% · returned {100f*returned/Math.Max(1,peers):F1}%");
            CollectionAssert.IsSubsetOf(new[]{LookAt.Resident,LookAt.Object,LookAt.Aside,LookAt.Cell},seen);
            CollectionAssert.IsSubsetOf(new[]{Expression.Relaxed,Expression.Attentive,Expression.Interested,Expression.Asleep},expressions);
            Assert.That((float)peers/total,Is.InRange(.03f,.45f));
            Assert.Greater(returned,0);
        }

        static GiantPoint Point(Simulation s,Agent a,CommunicativeIntent intent,long age)
        {
            var p=new GiantPoint{Sequence=1,Tick=s.Tick-age,Recipient=a.Id,Referent=113,ReferentCell=s.Item(113).Cell,Perception=PointPerception.Noticed,PerceivedTick=s.Tick-age,
                Response=new PointResponse{Intent=intent,Tick=s.Tick-age,Cell=s.Item(113).Cell}};
            s.Points.Clear();s.Points.Add(p);return p;
        }
        [Test] public void SilenceLooksLikeNoticingAndNothingElse()
        {
            var s=World();s.Step(20);
            foreach(var a in s.Agents)
            {
                if(Pose(s,a)==HabitatPose.Sleeping)continue;
                s.Points.Clear();
                var ordinary=Text(Direct(s,a,.5f));
                for(int age=0;age<ResidentResponseView.BeatTicks;age++)
                {
                    // Before the beat ends a viewer cannot tell a silence from any answer.
                    var all=Enum.GetValues(typeof(CommunicativeIntent)).Cast<CommunicativeIntent>().Select(i=>{Point(s,a,i,age);return Text(Direct(s,a,.5f));}).Distinct().ToArray();
                    Assert.AreEqual(1,all.Length,a.Name+" age "+age);
                    StringAssert.Contains("Gesture",all[0]);
                }
                for(int age=ResidentResponseView.BeatTicks;age<30;age++)
                {
                    var p=Point(s,a,CommunicativeIntent.StaySilent,age);
                    Assert.AreEqual(ordinary,Text(Direct(s,a,.5f)),$"{a.Name} gives their silence away at {age}");
                    foreach(ResponseReason reason in Enum.GetValues(typeof(ResponseReason)))
                    {
                        p.Response.Reason=reason;p.Response.Unrepeated=CommunicativeIntent.Decline;
                        Assert.AreEqual(ordinary,Text(Direct(s,a,.5f)),"A private reason reached the body");
                    }
                }
            }
        }

        [Test] public void EachCommunicatedAnswerIsDistinctBriefAndPrivateAboutItsReason()
        {
            var s=World();s.Step(20);
            var answers=new[]{CommunicativeIntent.Acknowledge,CommunicativeIntent.ShowInterest,CommunicativeIntent.ShowUncertainty,CommunicativeIntent.Decline,CommunicativeIntent.Disengage};
            foreach(var a in s.Agents)
            {
                if(Pose(s,a)==HabitatPose.Sleeping)continue;
                s.Points.Clear();var ordinary=Text(Direct(s,a));
                var phrases=new HashSet<string>();
                foreach(var intent in answers)
                {
                    string phrase="";bool shown=false;
                    for(int age=4;age<20;age++)
                    {
                        var p=Point(s,a,intent,age);var now=Direct(s,a);phrase+=Text(now)+"\n";
                        Assert.AreEqual(intent,now.Reply);shown|=Text(now)!=ordinary;
                        if(intent==CommunicativeIntent.Acknowledge)Assert.LessOrEqual(now[Channel.Smile],Direct0(s,a)+.02f,"An acknowledgment does not smile");
                        p.Response.Reason=ResponseReason.Withdraws;p.Interpretation=new PointInterpretation();
                        Assert.AreEqual(Text(now),Text(Direct(s,a)),"Only the communicated intent is visible");
                    }
                    Assert.IsTrue(shown);Assert.IsTrue(phrases.Add(phrase));
                    Point(s,a,intent,20);
                    Assert.AreEqual(ordinary,Text(Direct(s,a)),"Back to their own affairs");
                }
                s.Points.Clear();
            }
        }
        // The resident's own resting smile, without any point.
        static float Direct0(Simulation s,Agent a)
        {
            var keep=s.Points.ToArray();s.Points.Clear();float v=Direct(s,a)[Channel.Smile];s.Points.AddRange(keep);return v;
        }

        [Test] public void UnnoticedPendingAndInvalidPointsNeverTurnAHead()
        {
            var s=World();s.Step(20);var a=s.Agent(1);
            var ordinary=Text(Direct(s,a));
            foreach(PointPerception perception in Enum.GetValues(typeof(PointPerception)))
            {
                if(perception==PointPerception.Noticed)continue;
                var p=Point(s,a,CommunicativeIntent.Acknowledge,1);p.Perception=perception;
                Assert.AreEqual(ordinary,Text(Direct(s,a)),perception.ToString());
            }
            Point(s,a,CommunicativeIntent.Decline,5);
            foreach(var other in s.Agents.Where(x=>x!=a))Assert.AreNotEqual(CommunicativeIntent.Decline,Direct(s,other).Reply,"Only the recipient answers");
        }

        [Test] public void MannersAreStableModestAndDifferent()
        {
            var all=Enumerable.Range(1,200).Select(i=>Manner.For(i)).ToArray();
            foreach(var m in all)
            {
                Assert.AreEqual(m,Manner.For(m.Id));
                Assert.That(m.Amplitude,Is.InRange(.78f,1.2f));Assert.That(m.Blink,Is.InRange(.8f,1.25f));Assert.That(m.HeadShare,Is.InRange(.58f,.8f));
            }
            Assert.AreEqual(200,all.Select(m=>m.Blink).Distinct().Count());
            long last=long.MinValue;
            for(double t=0;t<4000;t+=.37)
            {
                long n=Manner.Beat(t,13,3,70,out float within);
                Assert.That(within,Is.InRange(0f,1f));Assert.GreaterOrEqual(n,last);if(last!=long.MinValue)Assert.LessOrEqual(n-last,1);last=n;
            }
        }

        // Geometry, read straight from the finished blend shapes of every fitted face shape.
        [Test] public void EyesLidsAndBrowsClearEachOtherOnEveryFit()
        {
            if(!PopulationMesh.Available)Assert.Ignore("Private art not present");
            var holder=new GameObject("V04 fits");
            try
            {
                var fits=new List<(string,Appearance,float)>();
                for(int id=1;id<=4;id++)fits.Add(("resident "+id,Appearance.For(id),21));
                foreach(float eye in new[]{.88f,1.12f})foreach(float frame in new[]{-1f,1f}){var g=Appearance.For(1);g.eye=eye;g.frame=frame;fits.Add(($"eye {eye} frame {frame}",g,21));}
                foreach(float day in new[]{7f,14f,72f})fits.Add(("day "+day,Appearance.For(2),day));
                float worstClosed=1,worstHalf=1,worstBrow=1;
                foreach(var (name,g,day) in fits)
                {
                    var model=PopulationMesh.Create(holder.transform,1,g,day);
                    var mesh=model.GetComponent<SkinnedMeshRenderer>().sharedMesh;
                    Assert.AreEqual(PopulationMesh.ShapeCount,mesh.blendShapeCount);
                    var rest=mesh.vertices;var faces=mesh.triangles;var uv=mesh.uv;
                    var shapes=Enumerable.Range(0,mesh.blendShapeCount).Select(i=>{var d=new Vector3[rest.Length];mesh.GetBlendShapeFrameVertices(i,0,d,null,null);return d;}).ToArray();
                    var touched=shapes.Select(d=>Enumerable.Range(0,d.Length).Where(i=>d[i]!=Vector3.zero).ToArray()).ToArray();
                    Vector3[] Pose(params (int shape,float weight)[] set)
                    {
                        var v=(Vector3[])rest.Clone();
                        foreach(var (shape,weight) in set)foreach(int i in touched[shape])v[i]+=shapes[shape][i]*weight;
                        return v;
                    }
                    HashSet<int> Moved(params int[] which)=>new HashSet<int>(Enumerable.Range(0,rest.Length).Where(i=>which.Any(k=>shapes[k][i].sqrMagnitude>1e-10f)));
                    for(int side=0;side<2;side++)
                    {
                        int eye=8*side,lid=5*side;
                        var iris=Moved(eye+0,eye+2).ToArray();
                        var lids=Moved(PopulationMesh.UpperHalf+lid,PopulationMesh.UpperClosed+lid,PopulationMesh.LowerHalf+lid,PopulationMesh.LowerClosed+lid);
                        Assert.AreEqual(0,iris.Count(lids.Contains));
                        Assert.Greater(iris.Length,20);
                        var tris=new List<int>();for(int t=0;t<faces.Length;t+=3)if(lids.Contains(faces[t])||lids.Contains(faces[t+1])||lids.Contains(faces[t+2]))tris.Add(t);
                        // Distance of the lid in front of each iris point it covers. NaN where it covers nothing.
                        float Over(Vector3[] v,Vector3 p)
                        {
                            float best=float.NaN;
                            foreach(int t in tris)
                            {
                                var a=v[faces[t]];var b=v[faces[t+1]]-a;var c=v[faces[t+2]]-a;float det=b.x*c.y-b.y*c.x;if(Mathf.Abs(det)<1e-11f)continue;
                                float u=((p.x-a.x)*c.y-(p.y-a.y)*c.x)/det,w=((p.y-a.y)*b.x-(p.x-a.x)*b.y)/det;
                                if(u<-1e-3f||w<-1e-3f||u+w>1.001f)continue;
                                float gap=a.z+u*b.z+w*c.z-p.z;if(float.IsNaN(best)||gap>best)best=gap;
                            }
                            return best;
                        }
                        var samples=iris.Where((_,n)=>n%11==0).ToArray();
                        foreach(float h in new[]{-1f,-.5f,0,.5f,1f})foreach(float up in new[]{-1f,-.5f,0,.5f,1f})
                        {
                            // The weights the face itself would use, at every closure.
                            (int,float)[] Look(float closure)
                            {
                                var w=new float[8];PopulationMesh.Look(w,0,h,up,closure);
                                return w.Select((x,k)=>(eye+k,x)).Where(x=>x.x>0).ToArray();
                            }
                            string gaze=$"{h} {up}";
                            var closed=Pose(Look(1).Concat(new[]{(PopulationMesh.UpperClosed+lid,1f),(PopulationMesh.LowerClosed+lid,1f)}).ToArray());
                            foreach(int i in samples){float gap=Over(closed,closed[i]);Assert.IsFalse(float.IsNaN(gap),$"{name} side {side} gaze {gaze}: iris uncovered with lids shut");worstClosed=Mathf.Min(worstClosed,gap);}
                            foreach(float c in new[]{0f,.25f,.5f,.75f})
                            {
                                var half=Pose(Look(c).Concat(c<=.5f?new[]{(PopulationMesh.UpperHalf+lid,2*c),(PopulationMesh.LowerHalf+lid,2*c),(PopulationMesh.UpperWide+lid,.3f*Mathf.Max(0,up)*(1-2*c))}:
                                    new[]{(PopulationMesh.UpperHalf+lid,2-2*c),(PopulationMesh.UpperClosed+lid,2*c-1),(PopulationMesh.LowerHalf+lid,2-2*c),(PopulationMesh.LowerClosed+lid,2*c-1)}).ToArray());
                                foreach(int i in samples){float gap=Over(half,half[i]);if(!float.IsNaN(gap))worstHalf=Mathf.Min(worstHalf,gap);}
                            }
                        }
                        // Brows stay on the face and above the open eye.
                        int brow=PopulationMesh.BrowRaise+4*side;
                        var strip=Moved(brow).ToArray();Assert.AreEqual(26,strip.Length);
                        for(int k=0;k<4;k++)
                        {
                            var v=Pose((brow+k,1f));
                            foreach(int i in strip)Assert.Less(Vector3.Distance(v[i],rest[i]),.028f,name);
                            worstBrow=Mathf.Min(worstBrow,strip.Min(i=>v[i].y)-iris.Max(i=>rest[i].y));
                        }
                        Assert.AreEqual(1,strip.Select(i=>uv[i]).Distinct().Count(),"One inherited hair colour");
                    }
                    GeometryFactory.Release(model);
                }
                TestContext.WriteLine($"closed lid over iris min {worstClosed*1000:F2}, partial {worstHalf*1000:F2}, brow above iris {worstBrow*1000:F2} (per mille of height)");
                Assert.Greater(worstClosed,0);Assert.Greater(worstHalf,0);Assert.Greater(worstBrow,-.004f);
            }
            finally{GeometryFactory.Release(holder);}
        }

        [Test] public void MouthTargetsKeepSkinLipsAndSocketsTogether()
        {
            if(!PopulationMesh.Available)Assert.Ignore("Private art not present");
            var model=PopulationMesh.Create(null,1,Appearance.For(1));
            try
            {
                var mesh=model.GetComponent<SkinnedMeshRenderer>().sharedMesh;var rest=mesh.vertices;
                string[] names=Enumerable.Range(0,mesh.blendShapeCount).Select(mesh.GetBlendShapeName).ToArray();
                Assert.AreEqual(names.Length,names.Distinct().Count());
                Assert.AreEqual("Smile",names[PopulationMesh.Smile]);Assert.AreEqual("Open",names[PopulationMesh.Open]);Assert.AreEqual("Right brow Knit",names[PopulationMesh.BrowKnit+4]);
                foreach(int shape in new[]{PopulationMesh.Open,PopulationMesh.Round,PopulationMesh.Spread,PopulationMesh.Smile,PopulationMesh.Frown})
                {
                    var d=new Vector3[rest.Length];mesh.GetBlendShapeFrameVertices(shape,0,d,null,null);
                    Assert.Greater(d.Count(x=>x!=Vector3.zero),20,names[shape]);
                    Assert.Less(d.Max(x=>x.magnitude),.03f);
                    // Coincident vertices (part seams, socket rings) must move as one.
                    foreach(var g in Enumerable.Range(0,rest.Length).Where(i=>rest[i].z>.05f).GroupBy(i=>rest[i]))
                        Assert.Less(g.Max(i=>(d[i]-d[g.First()]).magnitude),.0006f,names[shape]+" opens a seam");
                }
            }
            finally{GeometryFactory.Release(model);}
        }
    }
}
