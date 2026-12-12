using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;
using SmallWonders.Core;
using ByteDance.PICO.XR;

namespace SmallWonders.Spatial
{
    public sealed class SettlementRuntime : MonoBehaviour
    {
        public Transform habitat;
        public Camera eye;
        public SettlementPresenter presenter;
        public HabitatCalibration calibration=new HabitatCalibration();
        public Simulation World { get; private set; }
        string directory,configPath;DateTime configStamp;double accumulator,poll,report;Catalog catalog;
        [Serializable] sealed class Proof { public string platform,core,definitions,expected,actual;public bool il2cpp,passed;public long ticks;public double seconds; }
        [Serializable] sealed class Summary { public long tick;public string hash,core,definitions,anchor,capturedUtc;public Vector3 eyePosition,eyeEuler;public int population,food,consumed,carried,project,fallBacks;public string[] agents,completed;public bool xrRunning;public int xrDisplays; }
        [Serializable] sealed class EventLine { public long sequence,tick,actor,target,cause;public string kind,detail; }
        void Start()
        {
            Application.runInBackground=true;
            directory=Path.Combine(Application.persistentDataPath,"B12");Directory.CreateDirectory(directory);configPath=Path.Combine(directory,"calibration.json");
            catalog=Catalog.Load(Resources.Load<TextAsset>("actions").text);
            VerifyReplay(1200,false,"423a162fc67cfe4e505506afba5f1dd289bc46aa44c7569ec249dada3ebab296");
            VerifyReplay(6000,true,"3ed7531493b687e750a9e83caa3583c27e0bcc11aff806dabe1f00b10a95e3f5");
            World=new Simulation(catalog,42){TraceChoices=true};
            if(!File.Exists(configPath))File.WriteAllText(configPath,JsonUtility.ToJson(calibration,true));
            ReadCalibration();presenter.Initialize(World,habitat,eye);
#if UNITY_ANDROID && !UNITY_EDITOR
            PXR_Manager.EnableVideoSeeThrough=true;
#endif
            UnityEngine.Debug.Log("SW_B12 started: authoritative B1 core "+Simulation.CoreVersion+" config="+catalog.SourceHash+" data="+directory);
            SaveReport();
        }
        void VerifyReplay(int ticks,bool commands,string expected)
        {
            var watch=Stopwatch.StartNew();var sim=new Simulation(catalog,42);
            if(commands){sim.Enqueue(new LabCommand{Sequence=1,Tick=100,Kind=LabCommandKind.Interrupt,Target=1});sim.Enqueue(new LabCommand{Sequence=2,Tick=200,Kind=LabCommandKind.BlockCell,Target=70});sim.Enqueue(new LabCommand{Sequence=3,Tick=500,Kind=LabCommandKind.UnblockCell,Target=70});}
            sim.Step(ticks);watch.Stop();var proof=new Proof{platform=Application.platform.ToString(),core=Simulation.CoreVersion,definitions=catalog.SourceHash,expected=expected,actual=sim.CanonicalHash(),ticks=ticks,passed=sim.CanonicalHash()==expected,seconds=watch.Elapsed.TotalSeconds};
#if ENABLE_IL2CPP
            proof.il2cpp=true;
#endif
            File.WriteAllText(Path.Combine(directory,"replay-"+ticks+".json"),JsonUtility.ToJson(proof,true));
            UnityEngine.Debug.Log("SW_B12 replay "+ticks+" passed="+proof.passed+" hash="+proof.actual);
            if(!proof.passed)throw new InvalidOperationException("B1 cross-runtime replay mismatch");
        }
        void Update()
        {
            if(World==null)return;poll+=Time.unscaledDeltaTime;report+=Time.unscaledDeltaTime;
            if(poll>=.5){poll=0;ReadCalibration();}
            accumulator+=Time.unscaledDeltaTime*calibration.activitySpeed;int steps=0;
            while(accumulator>=.25&&steps++<8*calibration.activitySpeed){World.Step();accumulator-=.25;}
            presenter.Draw(calibration);
            if(report>=3){report=0;SaveReport();}
        }
        void ReadCalibration()
        {
            DateTime stamp=File.GetLastWriteTimeUtc(configPath);if(stamp==configStamp)return;
            try{var next=JsonUtility.FromJson<HabitatCalibration>(File.ReadAllText(configPath));next.Validate();calibration=next;configStamp=stamp;habitat.position=new Vector3(next.x,next.y,next.z);habitat.rotation=Quaternion.Euler(0,next.yaw,0);habitat.localScale=Vector3.one*next.metresPerCell;UnityEngine.Debug.Log("SW_B12 calibration "+JsonUtility.ToJson(next));}
            catch(ArgumentException e){UnityEngine.Debug.LogWarning("SW_B12 rejected calibration: "+e.Message);}
        }
        void SaveReport()
        {
            if(World==null)return;
            var displays=new System.Collections.Generic.List<UnityEngine.XR.XRDisplaySubsystem>();SubsystemManager.GetSubsystems(displays);
            var result=new Summary{tick=World.Tick,hash=World.CanonicalHash(),core=Simulation.CoreVersion,definitions=catalog.SourceHash,population=World.Agents.Count,food=World.Store+World.Source,consumed=World.Consumed,carried=World.CarriedFood,project=World.Construction.Stage,fallBacks=World.Fallbacks,anchor=JsonUtility.ToJson(calibration),xrDisplays=displays.Count,xrRunning=displays.Exists(x=>x.running),agents=World.Agents.Select(a=>a.Name+"|"+a.Cell+"|"+(a.Action?.Candidate.Def.Family??"Idle")+"|"+(a.Action?.Stage.ToString()??"Idle")+"|offstage="+a.Offstage).ToArray(),completed=World.Agents.Select(a=>a.Name+"|"+string.Join(",",a.Completions.Select(c=>c.Key+"="+c.Value))).ToArray()};
            result.capturedUtc=DateTime.UtcNow.ToString("O");if(eye){result.eyePosition=eye.transform.position;result.eyeEuler=eye.transform.eulerAngles;}
            File.WriteAllText(Path.Combine(directory,"runtime.json"),JsonUtility.ToJson(result,true));
            File.WriteAllText(Path.Combine(directory,"state.txt"),World.CanonicalState());
            File.WriteAllLines(Path.Combine(directory,"events.jsonl"),World.Events.Select(e=>JsonUtility.ToJson(new EventLine{sequence=e.Sequence,tick=e.Tick,kind=e.Kind,actor=e.Actor,target=e.Target,cause=e.Cause,detail=e.Detail})).ToArray());
            UnityEngine.Debug.Log("SW_B12 tick="+World.Tick+" hash="+result.hash+" population="+result.population+" project="+result.project+" fallback="+result.fallBacks+" xr="+result.xrRunning);
        }
        void OnApplicationPause(bool paused){if(paused)SaveReport();}
        void OnApplicationQuit(){SaveReport();}
    }
}
