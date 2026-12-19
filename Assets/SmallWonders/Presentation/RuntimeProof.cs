using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using UnityEngine;
using SmallWonders.Core;
namespace SmallWonders.Presentation
{
    public static class RuntimeProof
    {
        [Serializable] sealed class Proof { public string platform,core,definitions,expected,actual;public bool il2cpp,passed;public long ticks;public double seconds; }
        public static void Verify(Catalog catalog,string directory)
        {
            Directory.CreateDirectory(directory);
            foreach(int ticks in new[]{1200,6000}){
                var fixture=JsonUtility.FromJson<CommandTrace>(Resources.Load<TextAsset>("B21/replay-"+ticks).text);
                if(fixture.CoreVersion!=Simulation.CoreVersion||fixture.Definitions!=catalog.SourceHash)throw new InvalidOperationException("Versioned replay fixture mismatch");
                var watch=Stopwatch.StartNew();var sim=new Simulation(catalog,fixture.Seed);foreach(var c in fixture.Commands)if(!sim.Enqueue(c))throw new InvalidOperationException("Invalid fixture command");sim.Step(ticks);watch.Stop();
                var p=new Proof{platform=Application.platform.ToString(),core=Simulation.CoreVersion,definitions=catalog.SourceHash,expected=fixture.ExpectedHash,actual=sim.CanonicalHash(),ticks=ticks,seconds=watch.Elapsed.TotalSeconds};p.passed=p.actual==p.expected;
#if ENABLE_IL2CPP
                p.il2cpp=true;
#endif
                File.WriteAllText(Path.Combine(directory,"replay-"+ticks+".json"),JsonUtility.ToJson(p,true));if(!p.passed)throw new InvalidOperationException("Cross-runtime replay mismatch");
            }
        }
        public static void Export(Simulation sim,string directory)
        {
            Directory.CreateDirectory(directory);File.WriteAllText(Path.Combine(directory,"live-state.txt"),sim.CanonicalState());File.WriteAllText(Path.Combine(directory,"live-replay.json"),JsonUtility.ToJson(new CommandTrace{CoreVersion=Simulation.CoreVersion,Definitions=sim.Catalog.SourceHash,Seed=42,Ticks=sim.Tick,Commands=sim.AppliedCommands.ToArray(),ExpectedHash=sim.CanonicalHash()},true));
        }
    }
}
