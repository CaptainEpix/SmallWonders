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
        SpatialPoint pointing;bool suspended;
        string directory,configPath;DateTime configStamp;double accumulator,poll,report;Catalog catalog;
        [Serializable] sealed class Proof { public string platform,core,definitions,expected,actual;public bool il2cpp,passed;public long ticks;public double seconds; }
        [Serializable] sealed class Summary { public long tick;public string hash,core,definitions,anchor,capturedUtc;public Vector3 eyePosition,eyeEuler;public int population,food,consumed,carried,project,fallBacks;public string[] agents,completed;public bool xrRunning,replayAvailable;public int xrDisplays; }
        [Serializable] sealed class EventLine { public long sequence,tick,actor,target,cause;public string kind,detail; }
        void Start()
        {
            Application.runInBackground=true;
            directory=Path.Combine(Application.persistentDataPath,"B21");Directory.CreateDirectory(directory);configPath=Path.Combine(directory,"calibration.json");
            catalog=Catalog.Load(Resources.Load<TextAsset>("actions").text);
            SmallWonders.Presentation.RuntimeProof.Verify(catalog,directory);
            World=new Simulation(catalog,42){TraceChoices=true};
            if(!File.Exists(configPath))File.WriteAllText(configPath,JsonUtility.ToJson(calibration,true));
            ReadCalibration();presenter.Initialize(World,habitat,eye);
            pointing=new SpatialPoint(World,presenter,eye);
#if UNITY_ANDROID && !UNITY_EDITOR
            PXR_Manager.EnableVideoSeeThrough=true;
#endif
            UnityEngine.Debug.Log("SW_B21 started: authoritative B2.1 core "+Simulation.CoreVersion+" config="+catalog.SourceHash+" data="+directory);
            SaveReport();
        }
        void Update()
        {
            if(World==null)return;poll+=Time.unscaledDeltaTime;report+=Time.unscaledDeltaTime;
            if(poll>=.5){poll=0;ReadCalibration();}
            if(!suspended)
            {
                if(calibration.paused)
                {
                    if(World.Tick<calibration.advanceTo)World.Step((int)Math.Min(8,calibration.advanceTo-World.Tick));
                }
                else
                {
                    accumulator+=Time.unscaledDeltaTime*calibration.activitySpeed;
                    int steps=0;
                    while(accumulator>=.25&&steps++<8*calibration.activitySpeed){World.Step();accumulator-=.25;}
                }
            }
            presenter.Draw(calibration,(float)accumulator,suspended);
            pointing.Marks=calibration.marks;
            pointing.Draw(calibration.paused?0:Time.unscaledDeltaTime*calibration.activitySpeed,calibration.diagnostics,!suspended,calibration.controller);
            if(report>=3){report=0;SaveReport();}
        }
        void ReadCalibration()
        {
            DateTime stamp=File.GetLastWriteTimeUtc(configPath);if(stamp==configStamp)return;
            try{var next=JsonUtility.FromJson<HabitatCalibration>(File.ReadAllText(configPath));next.Validate();pointing?.Cancel();calibration=next;configStamp=stamp;habitat.position=new Vector3(next.x,next.y,next.z);habitat.rotation=Quaternion.Euler(0,next.yaw,0);habitat.localScale=Vector3.one*next.metresPerCell;UnityEngine.Debug.Log("SW_B21 calibration "+JsonUtility.ToJson(next));}
            catch(ArgumentException e){UnityEngine.Debug.LogWarning("SW_B21 rejected calibration: "+e.Message);}
        }
        void SaveReport()
        {
            if(World==null)return;
            var displays=new System.Collections.Generic.List<UnityEngine.XR.XRDisplaySubsystem>();SubsystemManager.GetSubsystems(displays);
            var result=new Summary{tick=World.Tick,hash=World.CanonicalHash(),core=Simulation.CoreVersion,definitions=catalog.SourceHash,population=World.Agents.Count,food=World.Store+World.Source,consumed=World.Consumed,carried=World.CarriedFood,project=World.Construction.Stage,fallBacks=World.Fallbacks,anchor=JsonUtility.ToJson(calibration),xrDisplays=displays.Count,xrRunning=displays.Exists(x=>x.running),agents=World.Agents.Select(a=>a.Name+"|"+a.Cell+"|"+(a.Action?.Candidate.Def.Family??"Idle")+"|"+(a.Action?.Stage.ToString()??"Idle")+"|offstage="+a.Offstage).ToArray(),completed=World.Agents.Select(a=>a.Name+"|"+string.Join(",",a.Completions.Select(c=>c.Key+"="+c.Value))).ToArray()};
            result.replayAvailable=pointing!=null&&pointing.CanExport;
            result.capturedUtc=DateTime.UtcNow.ToString("O");if(eye){result.eyePosition=eye.transform.position;result.eyeEuler=eye.transform.eulerAngles;}
            File.WriteAllText(Path.Combine(directory,"runtime.json"),JsonUtility.ToJson(result,true));
            File.WriteAllText(Path.Combine(directory,"state.txt"),World.CanonicalState());
            if(result.replayAvailable)SmallWonders.Presentation.RuntimeProof.Export(World,directory);
            else
            {
                // An applied-only replay cannot represent a queued command or an evicted prefix.
                File.Delete(Path.Combine(directory,"live-replay.json"));
                File.Delete(Path.Combine(directory,"live-state.txt"));
            }
            File.WriteAllLines(Path.Combine(directory,"events.jsonl"),World.Events.Select(e=>JsonUtility.ToJson(new EventLine{sequence=e.Sequence,tick=e.Tick,kind=e.Kind,actor=e.Actor,target=e.Target,cause=e.Cause,detail=e.Detail})).ToArray());
            UnityEngine.Debug.Log("SW_B21 tick="+World.Tick+" hash="+result.hash+" population="+result.population+" project="+result.project+" fallback="+result.fallBacks+" xr="+result.xrRunning);
        }
        void OnApplicationFocus(bool focused){if(!focused)pointing?.Cancel();}
        void OnApplicationPause(bool paused)
        {
            suspended=paused;pointing?.Cancel();
            if(paused)SaveReport();
#if UNITY_ANDROID && !UNITY_EDITOR
            else PXR_Manager.EnableVideoSeeThrough=true;
#endif
        }
        void OnDestroy()=>pointing?.Dispose();
        void OnApplicationQuit(){SaveReport();}
    }
}
