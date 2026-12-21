using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using SmallWonders.Core;
namespace SmallWonders.Desktop
{
    public sealed class DesktopLab : MonoBehaviour
    {
        public Simulation World { get; private set; }
        public VisualElement Root { get; private set; }
        public bool Paused { get; private set; }
        public int Speed { get; private set; }=1;
        public long Selected { get; private set; }=1;
        public bool Developer { get; private set; }=true;
        Catalog catalog; double accumulator,refresh,report; ulong seed=42; long command;
        VisualElement left,right;ScrollView inspector;Label footer;TextField seedField;
        readonly List<Button> agentButtons=new List<Button>();
        SmallWonders.Presentation.SettlementPresentation presentation;
        // SW-C01a: read-only diagnostic food-need projection, shown only in inspect mode. Not a request.
        SmallWonders.Presentation.FoodNeedCueView foodCues;
        public SmallWonders.Presentation.FoodNeedCueView FoodCues=>foodCues;
        public bool FoodCuesEnabled { get; private set; }=true;
        public bool FoodCuesShown=>Developer&&FoodCuesEnabled;
        public bool FoodCueVisible(long resident)=>foodCues!=null&&foodCues.Root.gameObject.activeInHierarchy&&foodCues.Visible(resident);
        int observationView;
        string tab="Agent",notice="No player input needed. All inhabitants choose their own work.";
        void Start()
        {
            Application.runInBackground=true;catalog=Catalog.Load(Resources.Load<TextAsset>("actions").text);
            var doc=GetComponent<UIDocument>();if(!doc)doc=gameObject.AddComponent<UIDocument>();
            var panel=ScriptableObject.CreateInstance<PanelSettings>();panel.scaleMode=PanelScaleMode.ScaleWithScreenSize;panel.referenceResolution=new Vector2Int(1280,720);panel.themeStyleSheet=Resources.Load<ThemeStyleSheet>("LabTheme");doc.panelSettings=panel;
            Root=doc.rootVisualElement;Resources.Load<VisualTreeAsset>("Lab").CloneTree(Root);Root.styleSheets.Add(Resources.Load<StyleSheet>("Lab"));
            left=Root.Q("left");right=Root.Q("right");inspector=Root.Q<ScrollView>("inspector");footer=Root.Q<Label>("footer");
            var tools=Root.Q("toolbar");Button(tools,"Pause / resume",TogglePause);Button(tools,"Step",StepOnce);foreach(int speed in new[]{1,4,16}){int value=speed;Button(tools,speed+"×",()=>SetSpeed(value));}Button(tools,"Observe / inspect",ToggleDeveloper);
            SmallWonders.Presentation.RuntimeProof.Verify(catalog,Path.Combine(Application.persistentDataPath,"B21/Desktop"));
            Reset(seed);BuildSidebar();RefreshInspector();ApplyObservationView();
        }
        void OnDestroy(){foodCues?.Dispose();presentation?.Dispose();}
        public void ToggleFoodCues(){FoodCuesEnabled=!FoodCuesEnabled;foodCues?.Draw(0,FoodCuesShown);RefreshInspector();}
        public void TogglePause(){Paused=!Paused;}
        public void SetSpeed(int value){if(value==1||value==4||value==16)Speed=value;}
        public void StepOnce(){Paused=true;World.Step();RefreshInspector();}
        public void Select(long id){if(World.Agent(id)!=null){Selected=id;RefreshInspector();}}
        public void ToggleDeveloper(){Developer=!Developer;right.style.display=Developer?DisplayStyle.Flex:DisplayStyle.None;var camera=Camera.main;if(camera)camera.rect=Developer?new Rect(.18f,.07f,.52f,.82f):new Rect(.18f,.07f,.81f,.82f);BuildSidebar();}
        public void Reset(ulong value)
        {
            seed=value;World=new Simulation(catalog,seed){TraceChoices=true};command=0;accumulator=0;
            foodCues?.Dispose();presentation?.Dispose();presentation=new SmallWonders.Presentation.SettlementPresentation(World,transform,Camera.main,false);
            foodCues=new SmallWonders.Presentation.FoodNeedCueView(World,presentation,Camera.main);
            notice="New disposable scenario; seed "+seed+". No production save modified.";
        }
        void BuildSidebar()
        {
            left.Clear();agentButtons.Clear();left.Add(Styled("INHABITANTS","section"));
            foreach(var a in World.Agents){long id=a.Id;var b=Button(left,a.Name,()=>Select(id));b.AddToClassList("agent");agentButtons.Add(b);}
            left.Add(Styled("Observe actions and movement. No jobs are assigned. Giant interaction is deferred to C1.","small"));
            Button(left,"Change observation view",()=>{observationView=(observationView+1)%3;ApplyObservationView();});
            if(!Developer)return;
            left.Add(Styled("DISPOSABLE SCENARIO","section"));seedField=new TextField("Seed"){value=seed.ToString()};left.Add(seedField);Button(left,"Reset from seed",()=>{if(ulong.TryParse(seedField.value,out ulong value))Reset(value);else notice="Enter an unsigned seed.";});
            Button(left,"Interrupt selected",()=>Inject(LabCommandKind.Interrupt,Selected));Button(left,"Force food shortage",()=>Inject(LabCommandKind.Shortage,0));Button(left,"Brief threat",()=>Inject(LabCommandKind.Threat,0));Button(left,"Export diagnostics",Export);
            Button(left,"Food-need cue (diagnostic) on/off",ToggleFoodCues);
            var tabs=new VisualElement();tabs.AddToClassList("row");left.Add(tabs);foreach(string t in new[]{"Agent","World","Trace"}){string v=t;Button(tabs,t,()=>{tab=v;RefreshInspector();});}
        }
        public void Inject(LabCommandKind kind,long target){World.Enqueue(new LabCommand{Sequence=++command,Tick=World.Tick+1,Kind=kind,Target=target});notice="Developer command queued: "+kind;}
        public void Export()
        {
            try{string dir=Path.Combine(Application.persistentDataPath,"B21/LabExports");Directory.CreateDirectory(dir);string stem=Path.Combine(dir,"seed"+seed+"-tick"+World.Tick);File.WriteAllText(stem+"-state.txt",World.CanonicalState());File.WriteAllLines(stem+"-events.txt",World.Events.Select(e=>e.ToString()).ToArray());if(World.AppliedCommandCount==World.AppliedCommands.Count)File.WriteAllText(stem+"-replay.json",JsonUtility.ToJson(new CommandTrace{CoreVersion=Simulation.CoreVersion,Definitions=catalog.SourceHash,Seed=seed,Ticks=World.Tick,Commands=World.AppliedCommands.ToArray(),ExpectedHash=World.CanonicalHash()},true));notice="Exported diagnostics (not a loadable save): "+stem;}
            catch(Exception e){notice="Export failed: "+e.Message;}
        }
        void Update()
        {
            if(World==null)return;
            if(!Paused){accumulator+=Time.unscaledDeltaTime*Speed;int steps=0;while(accumulator>=.25&&steps++<8*Speed){World.Step();accumulator-=.25;}}
            report+=Time.unscaledDeltaTime;if(report>=3){report=0;if(seed==42)SmallWonders.Presentation.RuntimeProof.Export(World,Path.Combine(Application.persistentDataPath,"B21/Desktop"));}
            presentation.Draw(Paused?0:Time.unscaledDeltaTime*Speed,Developer,false,false);foodCues.Draw(Paused?0:Time.unscaledDeltaTime*Speed,FoodCuesShown);refresh+=Time.unscaledDeltaTime;if(refresh>.25){refresh=0;RefreshInspector();}
        }
        void RefreshInspector()
        {
            if(World==null||inspector==null)return;
            footer.text=$"seed {seed}  •  tick {World.Tick:N0}  •  activity {World.Tick/240.0:F1} min  •  {Speed}× {(Paused?"PAUSED":"RUNNING")}  •  food {World.Store}+{World.Source}  •  project {(World.Construction.Stage==3?"complete":"stage "+World.Construction.Stage)}";
            for(int i=0;i<agentButtons.Count;i++){var a=World.Agents[i];agentButtons[i].text=a.Name+" · "+(a.Action?.Candidate.Def.Family??"Considering")+"\n"+(a.Offstage?"On expedition":a.Action?.Stage.ToString()??"Idle");agentButtons[i].EnableInClassList("selected",a.Id==Selected);}
            if(!Developer)return;inspector.Clear();
            if(tab=="World"){Header("COMMUNITY");Text($"Seed {seed} | Core {Simulation.CoreVersion}\nDefinition {catalog.SourceHash.Substring(0,16)}\nTick {World.Tick} | hash {World.CanonicalHash().Substring(0,16)}\nFood initial {World.FoodInitial} + produced {World.Produced} = stock {World.Store+World.Source} + carried {World.CarriedFood} + consumed {World.Consumed} + retired {World.RetiredFood}\nShelter {World.Shelter/10f:F1}% | protected fallbacks {World.Fallbacks}\nProject: cap dish/table, stage {World.Construction.Stage}, work {World.Construction.Progress}/{World.Construction.RequiredWork}\nContributors: {string.Join(",",World.Construction.Contributors)}");Header("TASK OPPORTUNITIES");foreach(var t in World.Tasks)Text($"{t.Id} {t.Kind} urgency {t.Urgency} claim {t.Claim} valid {t.Valid}");Header("OWNERSHIP / CLAIMS");foreach(var o in World.Items)Text($"{o.Id} {o.Kind}: {o.Ownership} owner {o.Owner} cell {o.Cell}");foreach(var c in World.Claims)Text($"resource {c.Resource} → action {c.Action} actor {c.Actor}, TTL {c.Expires-World.Tick}");Header("FOOD-NEED CUES · DIAGNOSTIC, NOT REQUESTS");Text(FoodCuesShown?"Projection "+FoodNeedProjection.Version+". Shows an existing food need and the referent of the resident's own Eat action. No request, response, credit or Core effect.":"Hidden.");if(FoodCuesShown)foreach(var cue in FoodNeedProjection.Observe(World))Text($"{cue.ResidentName} → {cue.ReferentName} #{cue.Referent} · {cue.Phase} · nourishment {cue.Nourishment/10f:F1}% ≤ {cue.Ceiling/10f:F1}% · {(cue.Critical?"critical":"ordinary")} · since tick {cue.Since}");Header("RECENT EXPEDITIONS");foreach(var t in World.Trips)Text($"{t.Actor}: {t.Departure}→{t.Return} {t.Outcome}, committed {t.Committed}, cancelled {t.Cancelled}");}
            else if(tab=="Trace"){Header("EVENT TRACE · BOUNDED TO 512");Text(notice);foreach(var e in World.Events.Skip(Math.Max(0,World.Events.Count-60)).Reverse())Text(e.ToString());}
            else {
                var a=World.Agent(Selected);Header(a.Name.ToUpperInvariant()+" · "+a.Id);Text("Traits adventurous / sociable / inventive / playful / altruistic / assertive\n"+string.Join(" / ",a.Traits.Select(n=>(n/10f).ToString("F0"))));Text("Drives: "+string.Join(", ",a.Drives)+"\nValues: "+string.Join(", ",a.Values)+"\nSkills craft/forage/ingenuity/social/athletics/care\n"+string.Join(" / ",a.Skills.Select(n=>(n/10f).ToString("F0"))));
                for(int i=0;i<6;i++){int value=a.Needs[i];var bar=new ProgressBar{title=((Need)i)+" "+(value/10f).ToString("F1"),lowValue=0,highValue=1000,value=value};bar.style.marginBottom=4;inspector.Add(bar);}
                var life=a.Life;
                Header("EXPERIENCE · PER 1000");
                Text($"{life.Mood} {life.Intensity}  {life.Cause}  {Math.Max(0,life.Until-World.Tick)/4f:F1}s remaining\nIntention: {(life.Intention==""?"open":life.Intention)}");
                Text("Skill gains: "+string.Join(" / ",a.Skills.Select((n,i)=>n-life.InitialSkills[i]))+"\nTemperament offsets: "+string.Join(" / ",life.Offset));
                Text("Profile: "+string.Join(", ",a.PreferenceTags.Select((tag,i)=>tag+" "+a.PreferenceWeights[i])));
                Text("Learned: "+string.Join(", ",life.Tastes.Select(t=>t.Tag+" "+t.Data.Value)));
                Text("Expected outcomes (samples): "+string.Join(", ",life.Expectations.Select(t=>t.Tag+" "+t.Data.Value+" ("+t.Data.Count+")")));
                Text($"Observed clip uses {life.ObservedUses} · learned by watching {life.Discoveries}");
                Header("OUTGOING BONDS · AFFINITY / FAMILIARITY / SUPPORT");
                foreach(var peer in World.Agents)if(peer!=a){var bond=life.Bonds[peer.Id];Text($"{peer.Name}  {bond.Affinity} / {bond.Familiarity} / {bond.Support}");}
                Text($"Giant F/S/A/R  {life.Familiarity} / {life.Safety} / {life.Affection} / {life.Reliability}");
                Header("FOOD-NEED CUE · DIAGNOSTIC, NOT A REQUEST");var foodCue=FoodNeedProjection.For(World,a,out string noCue);Text(!FoodCuesShown?"Hidden.":foodCue==null?"None: "+noCue:$"→ {foodCue.ReferentName} #{foodCue.Referent} ({foodCue.Phase}), nourishment {foodCue.Nourishment/10f:F1}% ≤ {foodCue.Ceiling/10f:F1}%, action {foodCue.Action} since tick {foodCue.Since}{(foodCue.Critical?", critical":"")}");
                Header("CURRENT ACTION");var x=a.Action;Text(x==null?"Idle / choosing":$"{x.Candidate.Def.Id} → {x.Candidate.Target}\n{x.Stage}, remaining {x.Remaining/4f:F1}s\nPath {x.PathIndex}/{x.Candidate.Path.Length}, cell {a.Cell}\n{a.Decision}");Text("Known uses: "+string.Join(", ",a.KnownUses)+"\nPerceived IDs: "+string.Join(", ",a.Perceived));
                Header("REAL LAST DECISION · INTEGER / 1000");Text("N needs · D drive · V value · P preference · K skill · C communal · S social · H intention · R risk · E effort · Q repeat");
                foreach(var candidate in a.Candidates.Where(c=>c.Rejection==null).OrderByDescending(c=>c.Score.Utility).Take(5))Text(candidate.Key+"\n"+candidate.Score);
                Header("REJECTED CANDIDATES");foreach(var candidate in a.Candidates.Where(c=>c.Rejection!=null))Text(candidate.Key+": "+candidate.Rejection);
                Header("COMPLETED FAMILIES");Text(string.Join(" · ",a.Completions.Select(k=>k.Key+" "+k.Value)));Header("MEMORIES · VALENCE / STRENGTH");
                foreach(var e in life.Memories.OrderByDescending(m=>m.Strength(World.Tick)))
                    Text($"{(e.Highlight?"* ":"")}t{e.Tick} {(e.Witness?"saw ":"")}{World.Agent(e.Actor).Name} · {e.Use} → {e.Target}  {e.Valence} / {e.Strength(World.Tick)}");
            }
        }
        void Header(string text){var label=new Label(text);label.AddToClassList("section");inspector.Add(label);}
        void ApplyObservationView()
        {
            var camera=Camera.main;if(!camera)return;var focus=new Vector3(7.5f,0,5.5f);
            camera.orthographic=true;camera.orthographicSize=observationView==1?8.6f:5.8f;
            camera.transform.position=focus+(observationView==2?new Vector3(-8,12,-13):new Vector3(7,12,16));camera.transform.LookAt(focus);
        }
        void Text(string text){var label=new Label(text);label.AddToClassList("detail");inspector.Add(label);}
        static Label Styled(string text,string style){var l=new Label(text);l.AddToClassList(style);return l;}
        static Button Button(VisualElement parent,string text,Action action){var b=new Button(action){text=text};parent.Add(b);return b;}
    }
}
