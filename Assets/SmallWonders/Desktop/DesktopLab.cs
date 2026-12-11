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
        Catalog catalog; double accumulator,refresh; ulong seed=42; long command;
        VisualElement left,right;ScrollView inspector;Label footer;TextField seedField;
        readonly List<Button> agentButtons=new List<Button>();
        readonly Dictionary<long,GameObject> bodies=new Dictionary<long,GameObject>(),props=new Dictionary<long,GameObject>();
        readonly Dictionary<long,Transform[]> limbs=new Dictionary<long,Transform[]>();
        readonly Dictionary<long,GameObject> foodProps=new Dictionary<long,GameObject>();
        readonly Dictionary<long,TextMesh> labels=new Dictionary<long,TextMesh>();
        string tab="Agent",notice="No player input needed. All inhabitants choose their own work.";
        void Start()
        {
            Application.runInBackground=true;catalog=Catalog.Load(Resources.Load<TextAsset>("actions").text);
            var doc=GetComponent<UIDocument>();if(!doc)doc=gameObject.AddComponent<UIDocument>();
            var panel=ScriptableObject.CreateInstance<PanelSettings>();panel.scaleMode=PanelScaleMode.ScaleWithScreenSize;panel.referenceResolution=new Vector2Int(1280,720);panel.themeStyleSheet=Resources.Load<ThemeStyleSheet>("LabTheme");doc.panelSettings=panel;
            Root=doc.rootVisualElement;Resources.Load<VisualTreeAsset>("Lab").CloneTree(Root);Root.styleSheets.Add(Resources.Load<StyleSheet>("Lab"));
            left=Root.Q("left");right=Root.Q("right");inspector=Root.Q<ScrollView>("inspector");footer=Root.Q<Label>("footer");
            var tools=Root.Q("toolbar");Button(tools,"Pause / resume",TogglePause);Button(tools,"Step",StepOnce);foreach(int speed in new[]{1,4,16}){int value=speed;Button(tools,speed+"×",()=>SetSpeed(value));}Button(tools,"Observe / inspect",ToggleDeveloper);
            Reset(seed);BuildSidebar();RefreshInspector();
        }
        void OnDestroy(){foreach(var p in props.Values)if(p)Destroy(p);foreach(var b in bodies.Values)if(b)Destroy(b);}
        public void TogglePause(){Paused=!Paused;}
        public void SetSpeed(int value){if(value==1||value==4||value==16)Speed=value;}
        public void StepOnce(){Paused=true;World.Step();RefreshInspector();}
        public void Select(long id){if(World.Agent(id)!=null){Selected=id;RefreshInspector();}}
        public void ToggleDeveloper(){Developer=!Developer;right.style.display=Developer?DisplayStyle.Flex:DisplayStyle.None;BuildSidebar();}
        public void Reset(ulong value)
        {
            seed=value;World=new Simulation(catalog,seed){TraceChoices=true};command=0;accumulator=0;
            foreach(var b in bodies.Values)if(b)Destroy(b);foreach(var p in props.Values)if(p)Destroy(p);bodies.Clear();props.Clear();limbs.Clear();labels.Clear();foodProps.Clear();
            foreach(var a in World.Agents)CreateBody(a);foreach(var o in World.Items)CreateProp(o);notice="New disposable scenario; seed "+seed+". No production save modified.";
        }
        void BuildSidebar()
        {
            left.Clear();agentButtons.Clear();left.Add(Styled("INHABITANTS","section"));
            foreach(var a in World.Agents){long id=a.Id;var b=Button(left,a.Name,()=>Select(id));b.AddToClassList("agent");agentButtons.Add(b);}
            left.Add(Styled("Observe actions and movement. No jobs are assigned. Giant interaction is deferred to C1.","small"));
            if(!Developer)return;
            left.Add(Styled("DISPOSABLE SCENARIO","section"));seedField=new TextField("Seed"){value=seed.ToString()};left.Add(seedField);Button(left,"Reset from seed",()=>{if(ulong.TryParse(seedField.value,out ulong value))Reset(value);else notice="Enter an unsigned seed.";});
            Button(left,"Interrupt selected",()=>Inject(LabCommandKind.Interrupt,Selected));Button(left,"Force food shortage",()=>Inject(LabCommandKind.Shortage,0));Button(left,"Brief threat",()=>Inject(LabCommandKind.Threat,0));Button(left,"Export diagnostics",Export);
            var tabs=new VisualElement();tabs.AddToClassList("row");left.Add(tabs);foreach(string t in new[]{"Agent","World","Trace"}){string v=t;Button(tabs,t,()=>{tab=v;RefreshInspector();});}
        }
        public void Inject(LabCommandKind kind,long target){World.Enqueue(new LabCommand{Sequence=++command,Tick=World.Tick+1,Kind=kind,Target=target});notice="Developer command queued: "+kind;}
        public void Export()
        {
            try{string dir=Path.Combine(Application.persistentDataPath,"LabExports");Directory.CreateDirectory(dir);string stem=Path.Combine(dir,"seed"+seed+"-tick"+World.Tick);File.WriteAllText(stem+"-state.txt",World.CanonicalState());File.WriteAllLines(stem+"-events.txt",World.Events.Select(e=>e.ToString()).ToArray());if(World.AppliedCommandCount==World.AppliedCommands.Count)File.WriteAllText(stem+"-replay.json",JsonUtility.ToJson(new CommandTrace{CoreVersion=Simulation.CoreVersion,Definitions=catalog.SourceHash,Seed=seed,Ticks=World.Tick,Commands=World.AppliedCommands.ToArray(),ExpectedHash=World.CanonicalHash()},true));notice="Exported diagnostics (not a loadable save): "+stem;}
            catch(Exception e){notice="Export failed: "+e.Message;}
        }
        void Update()
        {
            if(World==null)return;
            if(!Paused){accumulator+=Time.unscaledDeltaTime*Speed;int steps=0;while(accumulator>=.25&&steps++<8*Speed){World.Step();accumulator-=.25;}}
            Render();refresh+=Time.unscaledDeltaTime;if(refresh>.25){refresh=0;RefreshInspector();}
        }
        void RefreshInspector()
        {
            if(World==null||inspector==null)return;
            footer.text=$"seed {seed}  •  tick {World.Tick:N0}  •  activity {World.Tick/240.0:F1} min  •  {Speed}× {(Paused?"PAUSED":"RUNNING")}  •  food {World.Store}+{World.Source}  •  project {(World.Construction.Stage==3?"complete":"stage "+World.Construction.Stage)}";
            for(int i=0;i<agentButtons.Count;i++){var a=World.Agents[i];agentButtons[i].text=a.Name+" · "+(a.Action?.Candidate.Def.Family??"Considering")+"\n"+(a.Offstage?"On expedition":a.Action?.Stage.ToString()??"Idle");agentButtons[i].EnableInClassList("selected",a.Id==Selected);}
            if(!Developer)return;inspector.Clear();
            if(tab=="World"){Header("COMMUNITY");Text($"Seed {seed} | Core {Simulation.CoreVersion}\nDefinition {catalog.SourceHash.Substring(0,16)}\nTick {World.Tick} | hash {World.CanonicalHash().Substring(0,16)}\nFood initial {World.FoodInitial} + produced {World.Produced} = stock {World.Store+World.Source} + carried {World.CarriedFood} + consumed {World.Consumed} + retired {World.RetiredFood}\nShelter {World.Shelter/10f:F1}% | protected fallbacks {World.Fallbacks}\nProject: cap dish/table, stage {World.Construction.Stage}, work {World.Construction.Progress}/{World.Construction.RequiredWork}\nContributors: {string.Join(",",World.Construction.Contributors)}");Header("TASK OPPORTUNITIES");foreach(var t in World.Tasks)Text($"{t.Id} {t.Kind} urgency {t.Urgency} claim {t.Claim} valid {t.Valid}");Header("OWNERSHIP / CLAIMS");foreach(var o in World.Items)Text($"{o.Id} {o.Kind}: {o.Ownership} owner {o.Owner} cell {o.Cell}");foreach(var c in World.Claims)Text($"resource {c.Resource} → action {c.Action} actor {c.Actor}, TTL {c.Expires-World.Tick}");Header("RECENT EXPEDITIONS");foreach(var t in World.Trips)Text($"{t.Actor}: {t.Departure}→{t.Return} {t.Outcome}, committed {t.Committed}, cancelled {t.Cancelled}");}
            else if(tab=="Trace"){Header("EVENT TRACE · BOUNDED TO 512");Text(notice);foreach(var e in World.Events.Skip(Math.Max(0,World.Events.Count-60)).Reverse())Text(e.ToString());}
            else {
                var a=World.Agent(Selected);Header(a.Name.ToUpperInvariant()+" · "+a.Id);Text("Traits adventurous / sociable / inventive / playful / altruistic / assertive\n"+string.Join(" / ",a.Traits.Select(n=>(n/10f).ToString("F0"))));Text("Drives: "+string.Join(", ",a.Drives)+"\nValues: "+string.Join(", ",a.Values)+"\nSkills craft/forage/ingenuity/social/athletics/care\n"+string.Join(" / ",a.Skills.Select(n=>(n/10f).ToString("F0"))));
                for(int i=0;i<6;i++){int value=a.Needs[i];var bar=new ProgressBar{title=((Need)i)+" "+(value/10f).ToString("F1"),lowValue=0,highValue=1000,value=value};bar.style.marginBottom=4;inspector.Add(bar);}
                Header("CURRENT ACTION");var x=a.Action;Text(x==null?"Idle / choosing":$"{x.Candidate.Def.Id} → {x.Candidate.Target}\n{x.Stage}, remaining {x.Remaining/4f:F1}s\nPath {x.PathIndex}/{x.Candidate.Path.Length}, cell {a.Cell}\n{a.Decision}");Text("Known uses: "+string.Join(", ",a.KnownUses)+"\nPerceived IDs: "+string.Join(", ",a.Perceived));
                Header("REAL LAST DECISION · INTEGER / 1000");Text("N needs · D drive · V value · P preference · K skill · C communal · S social · H intention · R risk · E effort · Q repeat");
                foreach(var candidate in a.Candidates.Where(c=>c.Rejection==null).OrderByDescending(c=>c.Score.Utility).Take(5))Text(candidate.Key+"\n"+candidate.Score);
                Header("REJECTED CANDIDATES");foreach(var candidate in a.Candidates.Where(c=>c.Rejection!=null))Text(candidate.Key+": "+candidate.Rejection);
                Header("COMPLETED FAMILIES");Text(string.Join(" · ",a.Completions.Select(k=>k.Key+" "+k.Value)));Text("Memories, learning, bonds, affect and signals: deferred to B2/C1. Life clock and offline catch-up: C2.");
            }
        }
        void Header(string text){var label=new Label(text);label.AddToClassList("section");inspector.Add(label);}
        void Text(string text){var label=new Label(text);label.AddToClassList("detail");inspector.Add(label);}
        static Label Styled(string text,string style){var l=new Label(text);l.AddToClassList(style);return l;}
        static Button Button(VisualElement parent,string text,Action action){var b=new Button(action){text=text};parent.Add(b);return b;}
        static Vector3 Cell(int c)=>new Vector3(c%16,0,c/16);
        static GameObject Shape(string name,PrimitiveType type,Transform parent,Vector3 local,Vector3 scale,Color color)
        {
            var g=GameObject.CreatePrimitive(type);g.name=name;if(parent)g.transform.SetParent(parent,false);g.transform.localPosition=local;g.transform.localScale=scale;var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=color;g.GetComponent<Renderer>().sharedMaterial=m;Destroy(g.GetComponent<Collider>());return g;
        }
        void CreateBody(Agent a)
        {
            var root=new GameObject(a.Name);bodies[a.Id]=root;root.transform.position=Cell(a.Cell);Color color=Color.HSVToRGB((a.Id-1)*.23f,.55f,.88f);
            Shape("Body",PrimitiveType.Capsule,root.transform,new Vector3(0,.48f,0),new Vector3(.32f,.28f,.25f),color);
            Shape("Head",PrimitiveType.Sphere,root.transform,new Vector3(0,.92f,0),Vector3.one*.32f,new Color(.91f,.82f,.66f));
            Shape("Facing",PrimitiveType.Cube,root.transform,new Vector3(0,.94f,.16f),new Vector3(.12f,.04f,.04f),new Color(.1f,.17f,.19f));
            var parts=new Transform[4];for(int i=0;i<4;i++)parts[i]=Shape(i<2?"Leg":"Arm",PrimitiveType.Capsule,root.transform,new Vector3((i%2==0?-1:1)*(i<2?.1f:.23f),i<2?.18f:.5f,0),new Vector3(.09f,i<2?.16f:.17f,.09f),color).transform;limbs[a.Id]=parts;
            var label=new GameObject("Name").AddComponent<TextMesh>();label.transform.SetParent(root.transform,false);label.transform.localPosition=new Vector3(0,1.35f,0);label.characterSize=.1f;label.fontSize=36;label.anchor=TextAnchor.MiddleCenter;label.color=Color.white;labels[a.Id]=label;foodProps[a.Id]=Shape("Carried servings",PrimitiveType.Sphere,root.transform,new Vector3(0,.6f,.3f),Vector3.one*.22f,new Color(.9f,.4f,.2f));foodProps[a.Id].SetActive(false);
        }
        void CreateProp(Item o)
        {
            PrimitiveType type=o.Kind=="bead"?PrimitiveType.Sphere:o.Kind=="cap"||o.Kind=="spool"||o.Kind=="source"?PrimitiveType.Cylinder:PrimitiveType.Cube;
            Color color=o.Kind=="food"||o.Kind=="source"?new Color(.8f,.42f,.25f):o.Kind=="bead"?new Color(.4f,.7f,.95f):o.Kind=="cap"?new Color(.94f,.73f,.3f):new Color(.68f,.72f,.61f);
            var root=Shape(o.Kind+" #"+o.Id,type,null,Cell(o.Cell)+Vector3.up*.14f,o.Kind=="card"?new Vector3(.8f,.06f,.55f):o.Kind=="shelter"?new Vector3(1.4f,.3f,.9f):new Vector3(.6f,.16f,.6f),color);props[o.Id]=root;
            var label=new GameObject("Prop name").AddComponent<TextMesh>();label.transform.SetParent(root.transform,false);label.transform.localScale=new Vector3(1/.6f,1/.16f,1/.6f);label.transform.localPosition=Vector3.up*3;label.text=o.Kind;label.characterSize=.09f;label.fontSize=32;label.anchor=TextAnchor.MiddleCenter;label.color=new Color(.85f,.92f,.85f);label.transform.rotation=Camera.main.transform.rotation;
        }
        void Render()
        {
            foreach(var a in World.Agents)
            {
                foodProps[a.Id].SetActive((a.Action?.CarriedFood??0)>0);var root=bodies[a.Id];root.SetActive(!a.Offstage);if(a.Offstage)continue;Vector3 target=Cell(a.Cell)+new Vector3((a.Id%2)*.16f,0,(a.Id%3)*.1f);Vector3 delta=target-root.transform.position;root.transform.position=Vector3.Lerp(root.transform.position,target,Mathf.Min(1,Time.unscaledDeltaTime*12));if(delta.sqrMagnitude>.02f)root.transform.rotation=Quaternion.LookRotation(delta.normalized);
                string family=a.Action?.Candidate.Def.Family??"Idle";bool walk=a.Action?.Stage==Stage.Navigate;float phase=Time.unscaledTime*7+(float)a.Id;float swing=walk?Mathf.Sin(phase)*30:0;
                var p=limbs[a.Id];for(int i=0;i<4;i++)p[i].localRotation=Quaternion.Euler(swing*(i%2==0?1:-1)+(i>=2&&(family=="Assemble"||family=="Maintain")?Mathf.Sin(phase)*30-40:i>=2&&family=="Eat"?-75:0),0,0);
                bool rest=family=="Rest"&&a.Action?.Stage==Stage.Perform;root.transform.localScale=new Vector3(1,rest?.6f:1,1);
                labels[a.Id].text=a.Name+"\n"+family;labels[a.Id].transform.rotation=Camera.main.transform.rotation;
            }
            foreach(var o in World.Items)
            {
                if(!props.ContainsKey(o.Id))CreateProp(o);var p=props[o.Id];p.SetActive(o.Ownership!=Ownership.Retired);if(o.Ownership==Ownership.CarriedByAgent){var actor=World.Agent(o.Owner);p.transform.position=bodies[actor.Id].transform.position+Vector3.up*.65f+Vector3.forward*.25f;}else p.transform.position=Cell(o.Cell)+Vector3.up*(o.Ownership==Ownership.InstalledInProject?.4f:.14f);
            }
        }
    }
}
