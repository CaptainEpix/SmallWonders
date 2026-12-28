using System;
using System.IO;
using SmallWonders.Core;
using SmallWonders.Validation;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text.Json;
using System.Linq;
class Program
{
    static string EvidenceRoot="Evidence";
    static int Main(string[] args)
    {
        try {
            EvidenceRoot=Environment.GetEnvironmentVariable("SMALL_WONDERS_EVIDENCE")??"Evidence";
            var r=new Pcg32(42,54); foreach(uint n in new uint[]{0xa15c02b7,0x7b47f409,0xba1d3330,0x83d2f293,0xbfa4784b,0xcbed606e}) if(n!=r.Next()) throw new Exception("PCG vector");
            var cat=Catalog.Load(File.ReadAllText("Assets/SmallWonders/Content/Resources/actions.txt"));
            string first=Run(cat), second=Run(cat); if(first!=second) throw new Exception("Replay mismatch");
            Console.WriteLine("B0 PASS: PCG published vector, validated definitions, 1000 fixed ticks replay. hash="+first+" config="+cat.SourceHash);
            if(args.Length==0||args[0]=="b0")return 0;
            Directory.CreateDirectory(EvidenceRoot);
            if(args[0]=="b21"){Simulation.SocialTests(cat,EvidenceRoot);return 0;}
            if(args[0]=="b22"){Simulation.Study(cat,args);return 0;}
            if(args[0]=="social"){Simulation.Study(cat,args);return 0;}
            if(args[0]=="b2"){IdentityTests.Run(cat,EvidenceRoot);return 0;}
            if(args[0]=="goldens"){foreach(int ticks in new[]{1200,6000}){var sim=new Simulation(cat,42);var commands=ticks==6000?new[]{new LabCommand{Sequence=1,Tick=100,Kind=LabCommandKind.Interrupt,Target=1},new LabCommand{Sequence=2,Tick=200,Kind=LabCommandKind.BlockCell,Target=70},new LabCommand{Sequence=3,Tick=500,Kind=LabCommandKind.UnblockCell,Target=70}}:new LabCommand[0];foreach(var c in commands)sim.Enqueue(c);sim.Step(ticks);var trace=new CommandTrace{CoreVersion=Simulation.CoreVersion,Definitions=cat.SourceHash,ExpectedHash=sim.CanonicalHash(),Seed=42,Ticks=ticks,Commands=commands};File.WriteAllText(Path.Combine(EvidenceRoot,"replay-"+ticks+".json"),JsonSerializer.Serialize(trace,new JsonSerializerOptions{IncludeFields=true,WriteIndented=true}));Console.WriteLine(ticks+" "+trace.ExpectedHash);}return 0;}
            if(args[0]=="trace"){Trace(cat);return 0;}
            if(args[0]=="diagnose") { var sim=new Simulation(cat,args.Length>1?ulong.Parse(args[1]):5);for(int i=0;i<Units.CycleTicks*10;i++){int falls=sim.Fallbacks;sim.Step();if(sim.Fallbacks>falls){Console.WriteLine("FALLBACK tick="+sim.Tick);foreach(var a in sim.Agents){Console.WriteLine(a.Name+" needs="+string.Join(",",a.Needs)+" decision="+a.Decision);foreach(var x in a.Candidates)Console.WriteLine(x.Key+" "+x.Rejection);}foreach(var e in sim.Events)if(e.Tick>sim.Tick-100)Console.WriteLine(e);break;}}return 0; }
            if(args[0]=="bench"){Bench(cat);return 0;}
            if(args[0]=="b11"){var results=new List<object>();foreach(var check in new Func<Catalog,string>[] {B11Acceptance.Practice,B11Acceptance.Decoration,B11Acceptance.Bedding,B11Acceptance.Company,B11Acceptance.BoundedCandidates}){string detail=check(cat);Console.WriteLine("B11 PASS "+detail);results.Add(new{test=check.Method.Name,result="PASS",detail});}File.WriteAllText(Path.Combine(EvidenceRoot,"b11-activities.json"),JsonSerializer.Serialize(results,new JsonSerializerOptions{WriteIndented=true}));return 0;}
            if(args[0]=="c01a"){var results=new List<object>();foreach(var check in new Func<Catalog,string>[]{C01aAcceptance.Positive,C01aAcceptance.Negative,C01aAcceptance.Clearing,C01aAcceptance.Parity}){string detail=check(cat);Console.WriteLine("C01a PASS "+check.Method.Name+": "+detail);results.Add(new{test=check.Method.Name,result="PASS",detail});}File.WriteAllText(Path.Combine(EvidenceRoot,"c01a-food-need-cue.json"),JsonSerializer.Serialize(new{core=Simulation.CoreVersion,projection=FoodNeedProjection.Version,config=cat.SourceHash,runtime=Environment.Version.ToString(),results},new JsonSerializerOptions{WriteIndented=true}));return 0;}
            if(args[0]=="c01b"){var results=new List<object>();foreach(var check in new Func<Catalog,string>[]{C01bAcceptance.Valid,C01bAcceptance.Invalid,C01bAcceptance.Duplicates,C01bAcceptance.Ordering,C01bAcceptance.Replay,C01bAcceptance.NoSideEffects,PointPersistence}){string detail=check(cat);Console.WriteLine("C01b PASS "+check.Method.Name+": "+detail);results.Add(new{test=check.Method.Name,result="PASS",detail});}File.WriteAllText(Path.Combine(EvidenceRoot,"c01b-player-point.json"),JsonSerializer.Serialize(new{core=Simulation.CoreVersion,contract=Simulation.PointContract,config=cat.SourceHash,runtime=Environment.Version.ToString(),results},new JsonSerializerOptions{WriteIndented=true}));return 0;}
            if(args[0]=="c01c"){var results=new List<object>();foreach(var check in new Func<Catalog,string>[]{C01cAcceptance.Perceived,C01cAcceptance.Constraints,C01cAcceptance.InvalidAndDuplicates,C01cAcceptance.Ordering,C01cAcceptance.Stale,C01cAcceptance.Bounded,C01cAcceptance.Replay,C01cAcceptance.NoSideEffects,PerceptionPersistence,C01bExportCompatibility}){string detail=check(cat);Console.WriteLine("C01c PASS "+check.Method.Name+": "+detail);results.Add(new{test=check.Method.Name,result="PASS",detail});}File.WriteAllText(Path.Combine(EvidenceRoot,"c01c-resident-perception.json"),JsonSerializer.Serialize(new{core=Simulation.CoreVersion,contract=Simulation.PerceptionContract,pointContract=Simulation.PointContract,config=cat.SourceHash,runtime=Environment.Version.ToString(),results},new JsonSerializerOptions{WriteIndented=true}));return 0;}
            if(args[0]=="c01d"){var results=new List<object>();foreach(var check in new Func<Catalog,string>[]{C01dAcceptance.Plausible,C01dAcceptance.Circumstances,C01dAcceptance.Ambiguous,C01dAcceptance.Unclear,C01dAcceptance.NoPlayerIntention,C01dAcceptance.Timing,C01dAcceptance.OnlyNoticed,C01dAcceptance.Ordering,C01dAcceptance.Bounded,C01dAcceptance.Natural,C01dAcceptance.Replay,C01dAcceptance.NoSideEffects,InterpretationPersistence,C01cExportCompatibility}){string detail=check(cat);Console.WriteLine("C01d PASS "+check.Method.Name+": "+detail);results.Add(new{test=check.Method.Name,result="PASS",detail});}File.WriteAllText(Path.Combine(EvidenceRoot,"c01d-gesture-interpretation.json"),JsonSerializer.Serialize(new{core=Simulation.CoreVersion,contract=Simulation.InterpretationContract,perceptionContract=Simulation.PerceptionContract,pointContract=Simulation.PointContract,config=cat.SourceHash,runtime=Environment.Version.ToString(),results},new JsonSerializerOptions{WriteIndented=true}));return 0;}
            if(args[0]=="c01e"){var results=new List<object>();foreach(var check in new Func<Catalog,string>[]{C01eAcceptance.Contrast,C01eAcceptance.Circumstances,C01eAcceptance.Urgent,C01eAcceptance.Feasibility,C01eAcceptance.NotApplicable,C01eAcceptance.NoPlayerIntention,C01eAcceptance.Timing,C01eAcceptance.OnlyNoticed,C01eAcceptance.Ordering,C01eAcceptance.Bounded,C01eAcceptance.NoBehaviour,C01eAcceptance.Natural,C01eAcceptance.Replay,C01eAcceptance.ReplaySuggestions,C01eAcceptance.NoSideEffects,WillingnessPersistence,C01dExportCompatibility}){string detail=check(cat);Console.WriteLine("C01e PASS "+check.Method.Name+": "+detail);results.Add(new{test=check.Method.Name,result="PASS",detail});}File.WriteAllText(Path.Combine(EvidenceRoot,"c01e-independent-willingness.json"),JsonSerializer.Serialize(new{core=Simulation.CoreVersion,contract=Simulation.WillingnessContract,interpretationContract=Simulation.InterpretationContract,perceptionContract=Simulation.PerceptionContract,pointContract=Simulation.PointContract,config=cat.SourceHash,runtime=Environment.Version.ToString(),results},new JsonSerializerOptions{WriteIndented=true}));return 0;}
            if(args[0]=="c01g-survey"){CommunicationSurvey.Write(cat,EvidenceRoot);return 0;}
            if(args[0]=="c01g")
            {
                Console.WriteLine(C01gAcceptance.Plans(cat));
                Console.WriteLine(C01gAcceptance.Pipeline(cat));
                var s=new Simulation(cat,42);C01gAcceptance.Study(s);
                var pending=Simulation.LoadLab(cat,s.SaveLab());s.Step();pending.Step();
                var restored=Simulation.LoadLab(cat,s.SaveLab());
                foreach(var world in new[]{s,pending,restored})
                {
                    if(!world.Enqueue(C01bAcceptance.Point(world,5,3,113)))throw new Exception("study repeat");
                    world.Step();
                    if(!world.Enqueue(C01bAcceptance.Point(world,6,3,113)))throw new Exception("study repeat 2");
                    world.Step(39);
                    if(world.LastPoint.Response?.Earlier!=5||world.EventDigest!=s.EventDigest||world.CanonicalState()!=s.CanonicalState())
                        throw new Exception("study restore");
                }
                // Even an internally checksummed legacy payload must not acquire D07 plan evidence on load.
                var envelope=JsonSerializer.Deserialize<Simulation.Envelope>(s.SaveLab());
                var old=System.Text.Json.Nodes.JsonNode.Parse(envelope.Payload).AsObject();
                if(!old.Remove("Weighing"))throw new Exception("missing contract");
                string payload=old.ToJsonString();
                var legacy=JsonSerializer.SerializeToUtf8Bytes(envelope with{Payload=payload,Checksum=Units.Hash(payload)});
                try{Simulation.LoadLab(cat,legacy);throw new Exception("unversioned responses accepted");}
                catch(InvalidDataException){}
                Console.WriteLine("C01g PASS pending, answered and repeated, unversioned refused "+s.CanonicalHash());
                var stream=new Simulation(cat,42);long seq=0;bool witnessed=false;
                for(int i=0;i<6000;i++)
                {
                    C01eAcceptance.SubmitSuggestions(stream,ref seq);stream.Step();
                    if(!witnessed&&stream.Points.Any(p=>p.Willingness?.Plan==PlanBasis.Ordinary))
                    {
                        var copy=Simulation.LoadLab(cat,stream.SaveLab());
                        if(stream.CanonicalState()!=copy.CanonicalState())throw new Exception("lost ordinary plan");
                        stream=copy;witnessed=true;
                    }
                }
                if(!witnessed||stream.Points.Count!=Simulation.PointLedgerLimit||stream.CanonicalHash()!=C01fAcceptance.SuggestionHash||
                    stream.EventDigest!=C01fAcceptance.SuggestionEvents)throw new Exception("plan restore through eviction");
                Console.WriteLine("C01g PASS plan restore through eviction "+stream.CanonicalHash());
                return 0;
            }
            if(args[0]=="c01f"){var results=new List<object>();foreach(var check in new Func<Catalog,string>[]{C01fAcceptance.Grades,C01fAcceptance.Availability,C01fAcceptance.Answers,C01fAcceptance.Differences,C01fAcceptance.NoPlayerIntention,C01fAcceptance.Timing,C01fAcceptance.OnlyNoticed,C01fAcceptance.Repeated,C01fAcceptance.Ordering,C01fAcceptance.Bounded,C01fAcceptance.NoBehaviour,C01fAcceptance.MatchedSurvey,C01fAcceptance.Replay,C01fAcceptance.NoSideEffects,ResponsePersistence,C01eExportCompatibility}){string detail=check(cat);Console.WriteLine("C01f PASS "+check.Method.Name+": "+detail);results.Add(new{test=check.Method.Name,result="PASS",detail});}File.WriteAllText(Path.Combine(EvidenceRoot,"c01f-communicated-response.json"),JsonSerializer.Serialize(new{core=Simulation.CoreVersion,contract=Simulation.ResponseContract,willingnessContract=Simulation.WillingnessContract,interpretationContract=Simulation.InterpretationContract,perceptionContract=Simulation.PerceptionContract,pointContract=Simulation.PointContract,config=cat.SourceHash,runtime=Environment.Version.ToString(),results},new JsonSerializerOptions{WriteIndented=true}));return 0;}
            if(args[0]=="c01f-survey"){File.WriteAllText(Path.Combine(EvidenceRoot,"c01f-survey.json"),JsonSerializer.Serialize(new{method="Hypothetical gestures: every 20 ticks of one activity cycle, every object, every resident. Before = the same recorded motives under the c01e-willing-1 activity claim.",matched=C01fAcceptance.Survey(cat,42,7),otherSeeds=C01fAcceptance.Survey(cat,1,2,3,4,5,6,8,9)},new JsonSerializerOptions{WriteIndented=true,IncludeFields=true,Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping}));return 0;}
            if(args[0]=="c02a")
            {
                var trace=JsonSerializer.Deserialize<CommandTrace>(File.ReadAllText(args[1]),new JsonSerializerOptions{IncludeFields=true});
                if(trace.CoreVersion!=Simulation.CoreVersion||trace.Definitions!=cat.SourceHash||trace.Commands.Length==0)
                    throw new Exception("Expected an Android pointing trace with matching Core and definitions");
                var sim=new Simulation(cat,trace.Seed);
                foreach(var group in trace.Commands.GroupBy(c=>c.Tick))
                {
                    sim.Step(checked((int)(group.Key-sim.Tick-1)));
                    foreach(var c in group)
                        if(c.Kind!=LabCommandKind.Point||!sim.Enqueue(c))throw new Exception("Unexpected command");
                    var pending=Simulation.LoadLab(cat,sim.SaveLab());
                    if(pending.CanonicalHash()!=sim.CanonicalHash())throw new Exception("Pending restore mismatch");
                    sim.Step();pending.Step();
                    if(pending.CanonicalHash()!=sim.CanonicalHash())throw new Exception("Application mismatch");
                    sim=Simulation.LoadLab(cat,pending.SaveLab());
                }
                sim.Step(checked((int)(trace.Ticks-sim.Tick)));
                if(sim.Tick!=trace.Ticks||sim.CanonicalHash()!=trace.ExpectedHash)throw new Exception("Continuation mismatch");
                foreach(var p in sim.Points)
                    Console.WriteLine($"{p.Sequence} tick={p.Tick} resident={p.Recipient} {p.Outcome} {p.Perception} {p.Willingness?.Disposition} {p.Response?.Intent}");
                Console.WriteLine($"C02a PASS pending and processed lab restores {sim.CanonicalHash()}");
                return 0;
            }
            if(args[0]=="replay") { var input=JsonSerializer.Deserialize<CommandTrace>(File.ReadAllText(args[1]),new JsonSerializerOptions{IncludeFields=true});if(input.CoreVersion!=Simulation.CoreVersion||input.Definitions!=cat.SourceHash)throw new Exception("Replay core/content version mismatch");var replay=new Simulation(cat,input.Seed);foreach(var command in input.Commands)if(!replay.Enqueue(command))throw new Exception("Invalid replay command");replay.Step(checked((int)input.Ticks));if(replay.CanonicalHash()!=input.ExpectedHash)throw new Exception("Replay hash mismatch "+replay.CanonicalHash());Console.WriteLine("Replay PASS "+replay.CanonicalHash());return 0; }
            var reports=new List<object>();int fails=0;
            for(int i=1;i<=7;i++)
            {
                if(args[0]!="all"&&args[0]!="B0"+i)continue;
                var watch=Stopwatch.StartNew();try{string detail="";switch(i){case 1:detail=Acceptance.B01(cat);break;case 2:detail=Acceptance.B02(cat);break;case 3:detail=Acceptance.B03(cat);break;case 4:detail=Acceptance.B04(cat);break;case 5:detail=Acceptance.B05(cat);break;case 6:detail=Acceptance.B06(cat,out string csv,out string cycles);File.WriteAllText(Path.Combine(EvidenceRoot,"soak.csv"),csv);File.WriteAllText(Path.Combine(EvidenceRoot,"cycles.csv"),cycles);break;case 7:detail=Acceptance.B07(cat);break;}
                reports.Add(new{test="B0"+i,result="PASS",milliseconds=watch.Elapsed.TotalMilliseconds,detail});Console.WriteLine("B0"+i+" PASS "+detail);
                }catch(Exception e){fails++;reports.Add(new{test="B0"+i,result="FAIL",milliseconds=watch.Elapsed.TotalMilliseconds,detail=e.ToString()});Console.WriteLine("B0"+i+" FAIL "+e.Message);}
            }
            File.WriteAllText(Path.Combine(EvidenceRoot,"headless-"+args[0]+".json"),JsonSerializer.Serialize(new{core=Simulation.CoreVersion,config=cat.SourceHash,runtime=Environment.Version.ToString(),results=reports},new JsonSerializerOptions{WriteIndented=true}));return fails==0?0:1;
        } catch(Exception e) { Console.Error.WriteLine(e);return 1; }
    }
    // SW-C01b: the exported trace survives JSON as the Laboratory writes it, and a lab checkpoint taken with
    // points pending and recorded resumes to the same final state (.NET only; Checkpoint.cs is headless).
    static string PointPersistence(Catalog cat)
    {
        var live=C01bAcceptance.RunScenario(cat,42,6000);var trace=new CommandTrace{CoreVersion=Simulation.CoreVersion,Definitions=cat.SourceHash,Seed=42,Ticks=live.Tick,Commands=live.AppliedCommands.ToArray(),ExpectedHash=live.CanonicalHash()};
        var options=new JsonSerializerOptions{IncludeFields=true};var read=JsonSerializer.Deserialize<CommandTrace>(JsonSerializer.Serialize(trace,options),options);
        var replay=new Simulation(cat,read.Seed);foreach(var c in read.Commands)if(!replay.Enqueue(c))throw new Exception("C01b JSON replay enqueue");replay.Step((int)read.Ticks);
        if(replay.CanonicalHash()!=read.ExpectedHash)throw new Exception("C01b JSON trace replay mismatch");
        var part=new Simulation(cat,42);long seq=0;for(int i=0;i<3000;i++){C01bAcceptance.SubmitScenario(part,ref seq);part.Step();}
        part.Enqueue(C01bAcceptance.Point(part,++seq,1,105));if(part.PointCount==0)throw new Exception("C01b checkpoint fixture has no points");
        var resumed=Simulation.LoadLab(cat,part.SaveLab());if(resumed.CanonicalHash()!=part.CanonicalHash())throw new Exception("C01b checkpoint not canonical");
        var straight=new Simulation(cat,42);long s2=0;for(int i=0;i<3000;i++){C01bAcceptance.SubmitScenario(straight,ref s2);straight.Step();}straight.Enqueue(C01bAcceptance.Point(straight,++s2,1,105));
        for(int i=0;i<3000;i++){C01bAcceptance.SubmitScenario(resumed,ref seq);resumed.Step();C01bAcceptance.SubmitScenario(straight,ref s2);straight.Step();}
        if(resumed.CanonicalHash()!=straight.CanonicalHash()||resumed.EventDigest!=straight.EventDigest)throw new Exception("C01b checkpoint resume diverged");
        return "JSON trace "+read.Commands.Length+" commands replays "+replay.CanonicalHash().Substring(0,16)+"; checkpoint at tick 3000 with "+part.PointCount+" points and 1 pending resumes to "+resumed.CanonicalHash().Substring(0,16);
    }
    // SW-C01c: a lab checkpoint taken while a perception is pending resumes and decides it exactly once, matching an
    // uninterrupted run; a checkpoint taken after the decision never repeats it (.NET only; Checkpoint.cs is headless).
    static string PerceptionPersistence(Catalog cat)
    {
        Simulation Setup()
        {
            var s=new Simulation(cat,42);s.Step(12);var a=s.Agent(2);s.Cancel(a,"C01c fixture");a.Cell=170;
            var c=s.Candidates(a).Find(x=>x.Def.Id=="observe");if(c==null||c.Rejection!=null||!s.TryBegin(a,c))throw new Exception("C01c checkpoint fixture");
            for(int i=0;i<40&&a.Action.Stage!=Stage.Perform;i++)s.Step();
            long t=s.Tick+1;
            s.Enqueue(new LabCommand{Sequence=1,Tick=t,Kind=LabCommandKind.BlockCell,Target=122});
            s.Enqueue(C01bAcceptance.Point(s,2,2,105));
            s.Enqueue(new LabCommand{Sequence=3,Tick=t+3,Kind=LabCommandKind.UnblockCell,Target=122});
            return s;
        }
        var straight=Setup();long at=straight.Tick+1;straight.Step(20);
        var decided=straight.Points.Find(p=>p.Sequence==2);
        if(decided.Perception!=PointPerception.Noticed||decided.PerceivedTick!=at+3||straight.PointsNoticed!=1)throw new Exception("C01c checkpoint baseline "+C01cAcceptance.Line(decided));
        var notes=new List<string>();
        foreach(int saveAfter in new[]{1,2,5,12})
        {
            var part=Setup();part.Step(saveAfter);var before=part.Points.Find(p=>p.Sequence==2);string state=before==null?"queued":before.Perception.ToString();
            // The event ring is diagnostic and not checkpointed: count perception events before the save and after resume.
            int beforeSave=part.Events.Count(e=>(e.Kind=="PointNoticed"||e.Kind=="PointUnnoticed")&&e.Cause==2);
            var resumed=Simulation.LoadLab(cat,part.SaveLab());
            if(resumed.CanonicalHash()!=part.CanonicalHash())throw new Exception("C01c checkpoint not canonical at +"+saveAfter);
            resumed.Step(20-saveAfter);
            int events=beforeSave+resumed.Events.Count(e=>(e.Kind=="PointNoticed"||e.Kind=="PointUnnoticed")&&e.Cause==2);
            if(resumed.CanonicalHash()!=straight.CanonicalHash()||resumed.EventDigest!=straight.EventDigest||resumed.PointsNoticed!=1||events!=1)
                throw new Exception("C01c checkpoint resume diverged at +"+saveAfter);
            notes.Add($"saved +{saveAfter} ({state}) → resumed {resumed.CanonicalHash().Substring(0,16)}, PointNoticed {beforeSave} before save + {events-beforeSave} after resume");
        }
        return string.Join("; ",notes)+$"; uninterrupted {straight.CanonicalHash().Substring(0,16)} decided at t+3";
    }
    // The C01b live Laboratory export (Evidence/C01b) still replays: its world and point ledger are unchanged, and
    // its recorded hash equals the C01b view of the replayed state (canonical state less the perception section).
    static string C01bExportCompatibility(Catalog cat)
    {
        const string file="Evidence/C01b/lab-export-seed42-tick231-replay.json";
        var input=JsonSerializer.Deserialize<CommandTrace>(File.ReadAllText(file),new JsonSerializerOptions{IncludeFields=true});
        var replay=new Simulation(cat,input.Seed);foreach(var c in input.Commands)if(!replay.Enqueue(c))throw new Exception("C01c export enqueue");replay.Step((int)input.Ticks);
        if(C01bAcceptance.C01bHash(replay)!=input.ExpectedHash)throw new Exception("C01b export C01b-view hash "+C01bAcceptance.C01bHash(replay));
        return $"{file}: C01b view {input.ExpectedHash.Substring(0,16)} reproduced; full hash now {replay.CanonicalHash().Substring(0,16)} with perception "+string.Join(",",replay.Points.Where(p=>p.Valid).Select(p=>p.Perception+"/"+p.PerceptionReason));
    }
    // SW-C01d: a lab checkpoint taken before, while and after a point is noticed resumes to the uninterrupted run with exactly
    // one interpretation, records intact. A checkpoint holding a noticed point without its interpretation (as written before
    // SW-C01d) is refused rather than interpreted late (.NET only; Checkpoint.cs is headless).
    static string InterpretationPersistence(Catalog cat)
    {
        Simulation Setup()
        {
            var s=C01cAcceptance.Fresh(cat);C01cAcceptance.Hold(s,3,"observe",-1,170);
            s.Enqueue(C01cAcceptance.Lab(s,1,LabCommandKind.BlockCell,122));s.Enqueue(C01bAcceptance.Point(s,2,3,105));s.Enqueue(C01cAcceptance.Lab(s,3,LabCommandKind.UnblockCell,122,4));return s;
        }
        int Count(Simulation s)=>s.Events.Count(e=>e.Kind=="PointInterpreted"&&e.Cause==2);
        var straight=Setup();straight.Step(20);string expected=C01dAcceptance.Line(straight.Points.Find(p=>p.Sequence==2));var notes=new List<string>();
        if(straight.PointsNoticed!=1||Count(straight)!=1)throw new Exception("C01d checkpoint baseline "+expected);
        foreach(int saveAfter in new[]{0,1,3,4,5,12})
        {
            var part=Setup();part.Step(saveAfter);int before=Count(part);var resumed=Simulation.LoadLab(cat,part.SaveLab());
            if(resumed.CanonicalState()!=part.CanonicalState())throw new Exception("C01d checkpoint not canonical at +"+saveAfter);
            resumed.Step(20-saveAfter);int after=Count(resumed);
            if(resumed.CanonicalHash()!=straight.CanonicalHash()||resumed.EventDigest!=straight.EventDigest||before+after!=1||C01dAcceptance.Line(resumed.Points.Find(p=>p.Sequence==2))!=expected)throw new Exception("C01d checkpoint resume diverged at +"+saveAfter);
            notes.Add($"+{saveAfter}: {before} before save, {after} after resume");
        }
        var old=Setup();old.Step(12);old.Points.Find(p=>p.Sequence==2).Interpretation=null;old.PointsFormed=old.PointsAmbiguous=old.PointsUnclear=0;bool refused=false;
        try{Simulation.LoadLab(cat,old.SaveLab());}catch(InvalidOperationException){refused=true;}
        if(!refused)throw new Exception("C01d accepted a noticed point without its interpretation");
        return expected+"; "+string.Join("; ",notes)+$"; all resume to {straight.CanonicalHash().Substring(0,16)}; pre-C01d noticed record refused";
    }
    // The C01c live Laboratory export still replays: its hash equals the C01c view of the replayed state.
    static string C01cExportCompatibility(Catalog cat)
    {
        const string file="Evidence/C01c/lab-export-seed42-tick191-replay.json";
        var input=JsonSerializer.Deserialize<CommandTrace>(File.ReadAllText(file),new JsonSerializerOptions{IncludeFields=true});
        var replay=new Simulation(cat,input.Seed);foreach(var c in input.Commands)if(!replay.Enqueue(c))throw new Exception("C01d export enqueue");replay.Step((int)input.Ticks);
        if(C01cAcceptance.C01cHash(replay)!=input.ExpectedHash)throw new Exception("C01c export C01c-view hash "+C01cAcceptance.C01cHash(replay));
        return $"{file}: C01c view {input.ExpectedHash.Substring(0,16)} reproduced; full hash now {replay.CanonicalHash().Substring(0,16)}; "+string.Join(" ; ",replay.Points.Select(C01dAcceptance.Line));
    }
    // SW-C01e: a lab checkpoint taken before, while and after a point is noticed resumes to the uninterrupted run with exactly
    // one weighing. A checkpoint holding an interpreted point without its willingness (as written before SW-C01e) is refused
    // rather than given an invented one (.NET only; Checkpoint.cs is headless).
    static string WillingnessPersistence(Catalog cat)
    {
        Simulation Setup()
        {
            var s=C01cAcceptance.Fresh(cat);var a=C01cAcceptance.Hold(s,3,"observe",-1,170);for(int i=0;i<6;i++)a.Needs[i]=i==5?300:700;a.Life.Intention="";
            s.Enqueue(C01cAcceptance.Lab(s,1,LabCommandKind.BlockCell,122));s.Enqueue(C01bAcceptance.Point(s,2,3,105));s.Enqueue(C01cAcceptance.Lab(s,3,LabCommandKind.UnblockCell,122,4));return s;
        }
        int Count(Simulation s)=>s.Events.Count(e=>e.Kind=="PointWeighed"&&e.Cause==2);
        var straight=Setup();straight.Step(20);string expected=C01eAcceptance.Line(straight.Points.Find(p=>p.Sequence==2));var notes=new List<string>();
        if(straight.PointsUndecided!=1||Count(straight)!=1)throw new Exception("C01e checkpoint baseline "+expected);
        foreach(int saveAfter in new[]{0,1,3,4,5,12})
        {
            var part=Setup();part.Step(saveAfter);int before=Count(part);var resumed=Simulation.LoadLab(cat,part.SaveLab());
            if(resumed.CanonicalState()!=part.CanonicalState())throw new Exception("C01e checkpoint not canonical at +"+saveAfter);
            resumed.Step(20-saveAfter);int after=Count(resumed);
            if(resumed.CanonicalHash()!=straight.CanonicalHash()||resumed.EventDigest!=straight.EventDigest||before+after!=1||C01eAcceptance.Line(resumed.Points.Find(p=>p.Sequence==2))!=expected)throw new Exception("C01e checkpoint resume diverged at +"+saveAfter);
            notes.Add($"+{saveAfter}: {before} before save, {after} after resume");
        }
        bool Refused(Action<Simulation> edit){var old=Setup();old.Step(12);edit(old);try{Simulation.LoadLab(cat,old.SaveLab());return false;}catch(InvalidOperationException e){return e.Message.StartsWith("Willingness");}}
        if(!Refused(s=>{s.Points.Find(p=>p.Sequence==2).Willingness=null;s.PointsUndecided=0;}))throw new Exception("C01e accepted an interpreted point without its willingness");
        if(!Refused(s=>s.PointsInclined++))throw new Exception("C01e accepted wrong totals");
        return expected+"; "+string.Join("; ",notes)+$"; all resume to {straight.CanonicalHash().Substring(0,16)}; pre-C01e interpreted record and wrong totals refused";
    }
    // The C01d live Laboratory export still replays: its hash equals the C01d view of the replayed state.
    static string C01dExportCompatibility(Catalog cat)
    {
        const string file="Evidence/C01d/lab-export-seed42-tick348-replay.json";
        var input=JsonSerializer.Deserialize<CommandTrace>(File.ReadAllText(file),new JsonSerializerOptions{IncludeFields=true});
        var replay=new Simulation(cat,input.Seed);foreach(var c in input.Commands)if(!replay.Enqueue(c))throw new Exception("C01e export enqueue");replay.Step((int)input.Ticks);
        if(C01dAcceptance.C01dHash(replay)!=input.ExpectedHash)throw new Exception("C01d export C01d-view hash "+C01dAcceptance.C01dHash(replay));
        return $"{file}: C01d view {input.ExpectedHash.Substring(0,16)} reproduced; full hash now {replay.CanonicalHash().Substring(0,16)}; "+string.Join(" ; ",replay.Points.Select(C01eAcceptance.Line));
    }
    // SW-C01f: a lab checkpoint taken before, while and after a point is noticed resumes to the uninterrupted run with exactly one
    // answer, and still knows what was already answered. A checkpoint holding a weighed point without its response (as written
    // before SW-C01f) is refused rather than given an invented one (.NET only; Checkpoint.cs is headless).
    static string ResponsePersistence(Catalog cat)
    {
        Simulation Setup()
        {
            var s=C01cAcceptance.Fresh(cat);var a=C01cAcceptance.Hold(s,3,"observe",-1,170);for(int i=0;i<6;i++)a.Needs[i]=i==5?600:700;a.Life.Intention="";
            s.Enqueue(C01cAcceptance.Lab(s,1,LabCommandKind.BlockCell,122));s.Enqueue(C01bAcceptance.Point(s,2,3,105));s.Enqueue(C01cAcceptance.Lab(s,3,LabCommandKind.UnblockCell,122,4));
            var again=C01bAcceptance.Point(s,4,3,105);again.Tick=s.Tick+11;s.Enqueue(again);return s;
        }
        int Count(Simulation s)=>s.Events.Count(e=>e.Kind=="PointAnswered"&&e.Cause==2);
        string Lines(Simulation s)=>string.Join(" ; ",s.Points.Select(C01fAcceptance.Line));
        var straight=Setup();straight.Step(20);string expected=Lines(straight);var notes=new List<string>();
        if(Count(straight)!=1||straight.Points[1].Response?.Reason!=ResponseReason.AlreadyAnswered||straight.Points[1].Response.Earlier!=2)throw new Exception("C01f checkpoint baseline "+expected);
        foreach(int saveAfter in new[]{0,1,3,4,5,10,11,12})
        {
            var part=Setup();part.Step(saveAfter);int before=Count(part);var resumed=Simulation.LoadLab(cat,part.SaveLab());
            if(resumed.CanonicalState()!=part.CanonicalState())throw new Exception("C01f checkpoint not canonical at +"+saveAfter);
            resumed.Step(20-saveAfter);int after=Count(resumed);
            if(resumed.CanonicalHash()!=straight.CanonicalHash()||resumed.EventDigest!=straight.EventDigest||before+after!=1||Lines(resumed)!=expected)throw new Exception("C01f checkpoint resume diverged at +"+saveAfter);
            notes.Add($"+{saveAfter}: {before} before save, {after} after resume");
        }
        bool Refused(Action<Simulation> edit){var old=Setup();old.Step(12);edit(old);try{Simulation.LoadLab(cat,old.SaveLab());return false;}catch(InvalidOperationException e){return e.Message.StartsWith("Response");}}
        if(!Refused(s=>{foreach(var p in s.Points)p.Response=null;Array.Clear(s.PointResponses);}))throw new Exception("C01f accepted a weighed point without its response");
        if(!Refused(s=>s.PointResponses[0]++))throw new Exception("C01f accepted wrong totals");
        return expected+"; "+string.Join("; ",notes)+$"; all resume to {straight.CanonicalHash().Substring(0,16)}; pre-C01f weighed record and wrong totals refused";
    }
    // The C01e live Laboratory export still replays: its hash equals the C01e view of the replayed state.
    static string C01eExportCompatibility(Catalog cat)
    {
        const string file="Evidence/C01e/lab-export-seed42-tick170-replay.json";
        var input=JsonSerializer.Deserialize<CommandTrace>(File.ReadAllText(file),new JsonSerializerOptions{IncludeFields=true});
        var replay=new Simulation(cat,input.Seed);var tally=new C01eAcceptance.C01eTally();foreach(var c in input.Commands)if(!replay.Enqueue(c))throw new Exception("C01f export enqueue");while(replay.Tick<input.Ticks){replay.Step();tally.Observe(replay);}
        if(tally.Hash(replay)!=input.ExpectedHash)throw new Exception("C01e export C01e-view hash "+tally.Hash(replay));
        return $"{file}: C01e view {input.ExpectedHash.Substring(0,16)} reproduced; full hash now {replay.CanonicalHash().Substring(0,16)}; "+string.Join(" ; ",replay.Points.Select(p=>$"#{p.Sequence} {replay.Agent(p.Recipient).Name} {C01eAcceptance.AsC01e(p.Willingness).Disposition} → {p.Willingness.Disposition}, {p.Response.Intent}/{p.Response.Reason}"));
    }
    static string Run(Catalog cat) { var c=new ClockContract(); var r=new Pcg32(42,54); for(int i=0;i<1000;i++){c.Step();r.Next();} return new BootstrapSnapshot(c,r,cat.SourceHash).Hash; }
    static void Bench(Catalog cat)
    {
        var results=new List<object>();foreach(int count in new[]{4,8}){
            var warm=new Simulation(cat,42,count);warm.Step(1000);GC.Collect();long bytes=GC.GetAllocatedBytesForCurrentThread();var s=new Simulation(cat,42,count);var cpu=Process.GetCurrentProcess().TotalProcessorTime;var watch=Stopwatch.StartNew();s.Step(Units.CycleTicks*10);watch.Stop();var cpuElapsed=Process.GetCurrentProcess().TotalProcessorTime-cpu;bytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
            var record=new{agents=count,ticks=s.Tick,seconds=watch.Elapsed.TotalSeconds,microsecondsPerTick=watch.Elapsed.TotalMilliseconds*1000/s.Tick,cpuMilliseconds=cpuElapsed.TotalMilliseconds,cpuMicrosecondsPerTick=cpuElapsed.TotalMilliseconds*1000/s.Tick,allocatedBytes=bytes,allocatedBytesPerTick=(double)bytes/s.Tick,checkpointBytes=s.SaveLab().Length,episodes=s.Agents.ConvertAll(a=>a.Life.Memories.Count),canonicalDiagnosticBytes=System.Text.Encoding.UTF8.GetByteCount(s.CanonicalState()),eventRing=s.Events.Count,fallback=s.Fallbacks,hash=s.CanonicalHash(),workingSetBytes=Process.GetCurrentProcess().WorkingSet64};results.Add(record);Console.WriteLine(JsonSerializer.Serialize(record));}
        File.WriteAllText(Path.Combine(EvidenceRoot,"performance.json"),JsonSerializer.Serialize(new{machine=Environment.MachineName,os=Environment.OSVersion.ToString(),runtime=Environment.Version.ToString(),logicalProcessors=Environment.ProcessorCount,results},new JsonSerializerOptions{WriteIndented=true}));
    }
    static void Trace(Catalog cat)
    {
        var s=new Simulation(cat,42){TraceChoices=true};var lines=new List<string>();for(int i=0;i<1200;i++){long seq=s.EventSequence;s.Step();foreach(var e in s.Events)if(e.Sequence>seq)lines.Add(e.ToString());}File.WriteAllLines(Path.Combine(EvidenceRoot,"seed42-trace.txt"),lines);File.WriteAllText(Path.Combine(EvidenceRoot,"seed42-state.txt"),s.CanonicalState());File.WriteAllText(Path.Combine(EvidenceRoot,"replay-seed42.json"),JsonSerializer.Serialize(new CommandTrace{CoreVersion=Simulation.CoreVersion,Definitions=cat.SourceHash,Seed=42,Ticks=s.Tick,Commands=new LabCommand[0],ExpectedHash=s.CanonicalHash()},new JsonSerializerOptions{IncludeFields=true,WriteIndented=true}));Console.WriteLine("seed42 ticks="+s.Tick+" hash="+s.CanonicalHash()+" events="+lines.Count);
    }
}
