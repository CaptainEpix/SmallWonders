using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using SmallWonders.Core;

static class IdentityTests
{
    static void Require(bool ok,string why){if(!ok)throw new Exception(why);}
    static ActionState Start(Simulation s,Agent a,string id)
    {
        var candidate=s.Candidates(a).FirstOrDefault(c=>c.Def.Id==id&&c.Rejection==null);
        Require(candidate!=null&&s.TryBegin(a,candidate),"cannot start "+id);
        return a.Action;
    }
    static void Finish(Simulation s,ActionState x)
    {
        for(int i=0;i<600&&x.Stage!=Stage.Complete;i++)s.Step();
        Require(x.Stage==Stage.Complete,"unfinished "+x.Candidate.Def.Id);
    }
    // One real experience per matched trial. Return both actors to the same
    // choice context, removing need, recent-history, position and cooldown effects.
    static Agent History(Catalog cat,ulong seed,string use)
    {
        var s=new Simulation(cat,seed,1);var a=s.Agents[0];
        a.Needs[4]=a.Needs[5]=180;
        Finish(s,Start(s,a,use));
        var probe=new Simulation(cat,seed,1).Agents[0];
        probe.Life=a.Life;probe.Skills=a.Skills;
        probe.Life.Advance(1000);
        return probe;
    }
    static int Choices(Catalog cat,Agent a,ulong seed)
    {
        var world=new Simulation(cat,seed,1);
        world.Agents[0]=a;a.Needs[4]=a.Needs[5]=530;a.Cell=89;
        var choices=world.Candidates(a).FindAll(c=>(c.Def.Id=="practice"&&c.Target==111||c.Def.Id=="play")&&c.Rejection==null);
        Require(choices.Count==2,"paired opportunity");
        var rng=new Pcg32(seed,54);int count=0;
        for(int i=0;i<1000;i++)if(Utility.Select(choices,rng,out _)?.Def.Id=="practice")count++;
        return count;
    }
    static Simulation Witness(Catalog cat,bool blocked,ulong seed=51)
    {
        var s=new Simulation(cat,seed,2);var a=s.Agents[0];var b=s.Agents[1];
        a.Cell=90;b.Cell=88;
        // Hold a stationary observer through the discovery. The three prior failures
        // exercise the content's guaranteed fourth attempt in a controlled fixture.
        a.ExperimentFailures=3;s.Blocked[89]=blocked;
        Start(s,b,"observe");Finish(s,Start(s,a,"experiment"));
        Require(a.KnownUses.Contains("clip-hook"),"actor discovery");
        return s;
    }
    static void Reject(byte[] data,Catalog cat)
    {
        try{Simulation.LoadLab(cat,data);}
        catch(Exception e)when(e is InvalidDataException||e is JsonException||e is InvalidOperationException){return;}
        throw new Exception("accepted invalid checkpoint");
    }
    public static void Run(Catalog cat,string path)
    {
        var log=new List<string>();
        void Report(string line){Console.WriteLine(line);log.Add(line);}
        var life=new Experience();
        for(int i=1;i<=500;i++)life.Remember(new Episode{Id=i,Tick=i,Highlight=i<=8,Salience=i==9?980:310});
        life.Remember(new Episode{Id=500,Tick=501,Highlight=true});
        life.Remember(new Episode{Id=501,Tick=502,Salience=249});
        Require(life.Memories.Count==32&&life.Memories.Count(m=>m.Highlight)==8&&life.Memories.Any(m=>m.Id==9)&&
            life.Memories.All(m=>m.Id!=10&&m.Id!=501)&&life.Memories.Select(m=>m.Id).Distinct().Count()==32,"eviction");
        Require(life.Memories.First(m=>m.Id==9).Strength(9+3*Units.CycleTicks)==490,"half life");
        foreach(var mood in new[]{Affect.Irritated,Affect.Anxious,Affect.Sad})
        {
            life.Feel(mood,1000,0,"fixture",0);life.Advance(120);Require(life.Intensity==500,"decay");
            life.Advance(240);Require(life.Mood==Affect.Content&&life.Intensity==0,"recovery");
        }
        var seen=Witness(cat,false).Agents[1];var unseen=Witness(cat,true).Agents[1];
        Require(seen.Life.ObservedUses==1&&unseen.Life.ObservedUses==0&&!unseen.KnownUses.Contains("clip-hook")&&
            seen.Life.Memories.Any(m=>m.Witness)&&!unseen.Life.Memories.Any(m=>m.Witness)&&
            Experience.Find(unseen.Life.Expectations,"experiment")==null&&seen.Skills.SequenceEqual(unseen.Skills),"visibility");
        // Compare the real eligible options after sighted vs occluded success.
        int sighted=0,occluded=0,acquired=0;
        for(ulong seed=1;seed<=20;seed++)
        {
            int Probe(bool wall)
            {
                var w=Witness(cat,wall,seed);var b=w.Agents[1];
                foreach(var actor in w.Agents)w.Cancel(actor,"end matched exposure");
                w.Blocked[89]=false;b.Life.Advance(w.Tick+300);
                if(b.KnownUses.Contains("clip-hook"))acquired++;
                var choices=w.Candidates(b).FindAll(c=>c.Rejection==null&&(c.Def.Id=="experiment"||c.Def.Id=="inspect"));
                Require(choices.Count>0,"observation probe");
                var rng=new Pcg32(seed,54);int trials=0;
                for(int i=0;i<1000;i++)if(Utility.Select(choices,rng,out _)?.Def.Id=="experiment")trials++;
                return trials;
            }
            sighted+=Probe(false);occluded+=Probe(true);
        }
        Require(acquired>0&&occluded>sighted,"observed knowledge must alter choices");
        Report($"B08 experiment choices sighted/occluded {sighted}/{occluded} of 20000 each, observed acquisitions {acquired}/20");
        bool failure=false,success=false;
        for(ulong seed=1;seed<=50&&!(failure&&success);seed++)
        {
            var attempt=new Simulation(cat,seed,1);var a=attempt.Agents[0];a.Cell=90;
            int before=a.Skills[2];var x=Start(attempt,a,"experiment");Finish(attempt,x);
            bool won=x.LockedOutcome==1;
            var expectation=Experience.Find(a.Life.Expectations,"experiment");
            Require(won?expectation.Value>0&&a.Skills[2]-before==2:expectation.Value<0&&a.Skills[2]-before==1,"failure appraisal");
            if(!won)
            {
                Require(a.Life.Mood==Affect.Irritated&&a.Life.Intention=="experiment","failure response");
                a.Life.Advance(attempt.Tick+240);Require(a.Life.Intensity==0&&expectation.Value<0,"transient vs durable");
            }
            success|=won;failure|=!won;
        }
        Require(success&&failure,"both experiment outcomes");
        var contact=new Simulation(cat,2,1);contact.Agents[0].Cell=101;contact.CalmPresenceCell=101;
        Start(contact,contact.Agents[0],"quiet-sit");contact.Step(80);
        Require(contact.Agents[0].Life.Familiarity==60,"calm presence");
        contact.CalmPresenceCell=-1;contact.Step(400);Require(contact.Agents[0].Life.Familiarity==60,"absence");
        int craft=0,play=0;
        for(ulong seed=1;seed<=20;seed++)
        {
            var a=History(cat,seed,"practice");var b=History(cat,seed,"play");
            Require(a.Traits.SequenceEqual(b.Traits)&&a.Skills[0]>b.Skills[0]&&a.Skills[4]<b.Skills[4],"skill specificity");
            int x=Choices(cat,a,seed),y=Choices(cat,b,seed);craft+=x;play+=y;
            Report($"seed={seed} practice choices after craft/play {x}/{y}");
        }
        Require(craft>play,"counterfactual");
        Report($"B08 matched choices {craft}/{play} of 20000 each, sight, recovery, memory and local contact passed");
        // Stress only the bounded tables with more keys than authored content.
        var stress=new Simulation(cat,1,1).Agents[0];
        for(int i=1;i<=200;i++)
        {
            var def=new Definition{Id="tag"+i,Preference="pref"+i,Family="Play",ReliefNeed=5};
            stress.Life.Appraise(stress,stress,new Candidate{Def=def},i,i,true,false,false);
        }
        Require(stress.Life.Tastes.Count==24&&stress.Life.Expectations.Count==48,"table stress");
        Report("B08 table stress 200 fixture keys, 24 tastes and 48 associations retained. Experiment success +2, failure +1 ingenuity. Irritation recovered, expectation persisted.");
        int discoveries=0,chats=0,asymmetric=0;
        for(ulong seed=1;seed<=20;seed++)
        {
            var s=new Simulation(cat,seed);s.Step(Units.CycleTicks*2);
            int learned=0,talk=0,pairs=0;
            foreach(var a in s.Agents)
            {
                var l=a.Life;learned+=l.Discoveries;talk+=(int)a.Completions.GetValueOrDefault("Chat");
                foreach(var b in s.Agents)if(a.Id<b.Id&&l.Bonds[b.Id].Affinity!=b.Life.Bonds[a.Id].Affinity)pairs++;
                Require(l.Memories.Count<=32&&l.Tastes.Count<=24&&l.Expectations.Count<=48&&l.Offset.All(n=>Math.Abs(n)<=150)&&
                    l.Tastes.Concat(l.Expectations).All(e=>Math.Abs(e.Data.Value)<=1000)&&a.Skills.All(n=>n<=1000),"bounds");
            }
            Report($"autonomous seed={seed} chats={talk} asymmetric pairs={pairs} observed discoveries={learned}");
            discoveries+=learned;chats+=talk;asymmetric+=pairs;
        }
        Report($"B08 autonomous chats={chats} asymmetric pairs={asymmetric} observed discoveries={discoveries}");
        Require(chats>0&&asymmetric>0&&discoveries>0,"autonomy");
        foreach(int size in new[]{4,8})
        {
            var s=new Simulation(cat,42,size);
            s.Enqueue(new LabCommand{Tick=6001,Sequence=1,Kind=LabCommandKind.Threat});
            foreach(int tick in new[]{0,4,175,1200,6000,12000})
            {
                s.Step(tick-(int)s.Tick);var bytes=s.SaveLab();var copy=Simulation.LoadLab(cat,bytes);
                Require(s.CanonicalHash()==copy.CanonicalHash(),"round trip "+tick);
                Report($"B09 {size} agents tick={tick} claims={s.Claims.Count} bytes={bytes.Length}");
                int steps=tick==0?1:tick==4?100:tick==175?500:800;
                s.Step(steps);copy.Step(steps);
                Require(s.CanonicalHash()==copy.CanonicalHash()&&s.EventDigest==copy.EventDigest,"continuation "+tick);
                if(tick==4)
                {
                    var e=JsonSerializer.Deserialize<Simulation.Envelope>(bytes);
                    Reject(JsonSerializer.SerializeToUtf8Bytes(e with {Checksum="broken"}),cat);
                    var active=s.Agents.First(a=>a.Action!=null).Action.Candidate;
                    long target=active.Target;active.Target=999999;Reject(s.SaveLab(),cat);active.Target=target;
                    var claim=s.Claims.First();long actor=claim.Actor;claim.Actor=999;Reject(s.SaveLab(),cat);claim.Actor=actor;
                    s.Claims.Add(claim);Reject(s.SaveLab(),cat);s.Claims.RemoveAt(s.Claims.Count-1);
                }
            }
        }
        Report("B09 canonical equality, RNG continuation, invalid target and owner, duplicate claims and checksum passed");
        File.WriteAllLines(Path.Combine(path,"identity.txt"),log);
    }
}
