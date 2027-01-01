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
        // SW-C01b: the player's point command. Available in clean and inspect modes; it is a player (giant)
        // command routed through Simulation.Enqueue, distinct from developer injection and from the C01a cue.
        SmallWonders.Presentation.GiantPointView pointView;
        public SmallWonders.Presentation.GiantPointView PointView=>pointView;
        // SW-C01f: provisional cues for what residents show in return. Both modes; reads Core records only.
        SmallWonders.Presentation.ResidentResponseView responseView;
        public SmallWonders.Presentation.ResidentResponseView ResponseView=>responseView;
        public bool PointMode { get; private set; }
        public LabCommand PendingPoint { get; private set; }
        VisualElement labArea;Label pointStatus;Button pointButton;
        const float PickRadius=40; // panel units at the 1280x720 reference
        int observationView;
        bool primitive;
        public void ToggleCharacters()
        {
            primitive=!primitive;
            presentation.ShowCharacters(!primitive);
        }
        // V04 comparisons. Neither reaches the simulation.
        bool still, hideMarks;
        public void ToggleExpression(){still=!still;presentation.Expressive=!still;}
        public void ToggleMarks(){hideMarks=!hideMarks;responseView.Marks=!hideMarks;}
        public void Observe(int view){observationView=view;turning=false;ApplyObservationView();}
        public SmallWonders.Presentation.SettlementPresentation View=>presentation;
        float faceYaw;bool turning;
        string tab="Agent",notice="No player input needed. All inhabitants choose their own work.";
        AppearanceReview review;
        public void ReviewAppearance()
        {
            if(review!=null) { review.Dispose();review=null; labArea.style.display=DisplayStyle.Flex;return; }
            if(!SmallWonders.Presentation.PopulationMesh.Available) return;
            var ids=World.Agents.Select(a=>a.Id).ToArray();
            presentation.Draw(0,Developer,false,false,(float)accumulator);
            review=new AppearanceReview(Root,ids,World.Agents.Select(a=>a.Name).ToArray(),World.Agents.Select(a=>a.Traits).ToArray(),Array.IndexOf(ids,Selected),ReviewAppearance);
            labArea.style.display=DisplayStyle.None;
        }
        void Start()
        {
            Application.runInBackground=true;catalog=Catalog.Load(Resources.Load<TextAsset>("actions").text);
            var doc=GetComponent<UIDocument>();if(!doc)doc=gameObject.AddComponent<UIDocument>();
            var panel=ScriptableObject.CreateInstance<PanelSettings>();panel.scaleMode=PanelScaleMode.ScaleWithScreenSize;panel.referenceResolution=new Vector2Int(1280,720);panel.themeStyleSheet=Resources.Load<ThemeStyleSheet>("LabTheme");doc.panelSettings=panel;
            Root=doc.rootVisualElement;Resources.Load<VisualTreeAsset>("Lab").CloneTree(Root);Root.styleSheets.Add(Resources.Load<StyleSheet>("Lab"));
            left=Root.Q("left");right=Root.Q("right");inspector=Root.Q<ScrollView>("inspector");footer=Root.Q<Label>("footer");
            labArea=Root.Q("lab");labArea.RegisterCallback<PointerDownEvent>(OnPointerDown);
            var tools=Root.Q("toolbar");Button(tools,"Pause / resume",TogglePause);Button(tools,"Step",StepOnce);foreach(int speed in new[]{1,4,16}){int value=speed;Button(tools,speed+"×",()=>SetSpeed(value));}Button(tools,"Observe / inspect",ToggleDeveloper);
            SmallWonders.Presentation.RuntimeProof.Verify(catalog,Path.Combine(Application.persistentDataPath,"B21/Desktop"));
            Reset(seed);BuildSidebar();RefreshInspector();ApplyObservationView();
            if(!Application.isEditor)ToggleDeveloper();
#if DEVELOPMENT_BUILD && UNITY_STANDALONE_WIN
            var args=Environment.GetCommandLineArgs();
            int album=Array.IndexOf(args,"-appearanceAlbum");
            if(album>=0 && album+1<args.Length) StartCoroutine(Album(args[album+1]));
#endif
        }
#if DEVELOPMENT_BUILD && UNITY_STANDALONE_WIN
        // Opt-in native evidence, for private local review only.
        System.Collections.IEnumerator Album(string folder)
        {
            if(Directory.Exists(folder)) throw new IOException("Use a fresh private album path");
            Directory.CreateDirectory(folder);
            var lens=Camera.main;
            var buffer=RenderTexture.GetTemporary(1600,900,24);
            var pixels=new Texture2D(1600,900,TextureFormat.RGB24,false);
            var start=Time.realtimeSinceStartupAsDouble;
            var times=new System.Text.StringBuilder();
            void Capture(string file)
            {
                var viewport=lens.rect;
                var previous=RenderTexture.active;
                try {
                    lens.targetTexture=buffer;
                    lens.rect=new Rect(0,0,1,1);
                    lens.Render();
                    RenderTexture.active=buffer;
                    pixels.ReadPixels(new Rect(0,0,1600,900),0,0,false);
                    times.AppendLine(FormattableString.Invariant($"{Path.GetFileName(file)},{Time.realtimeSinceStartupAsDouble-start:F5},{World.Tick}"));
                    File.WriteAllBytes(file,pixels.EncodeToPNG());
                }
                finally { RenderTexture.active=previous;lens.targetTexture=null;lens.rect=viewport; }
            }
            yield return null;
            ReviewAppearance();
            string[] groups={"Residents","Before-after","Structure","Contrast","Tonal","Growth","Family"};
            for(int i=0;i<groups.Length;i++)
            for(int angle=0;angle<3;angle++)
            {
                review.Show(i,angle,i>=1&&i<=4);
                yield return null; yield return new WaitForEndOfFrame();
                Capture(Path.Combine(folder,groups[i]+"-"+angle+".png"));
            }
            for(int i=0;i<4;i++)
            {
                review.Show(0,1,true,i);
                yield return null; yield return new WaitForEndOfFrame();
                Capture(Path.Combine(folder,"Portrait-"+i+".png"));
            }
            review.Show(2,0,false);
            yield return null; yield return new WaitForEndOfFrame();
            Capture(Path.Combine(folder,"Frames.png"));
            review.Show(0,1,false,0,true);
            yield return new WaitForSecondsRealtime(.32f);
            Capture(Path.Combine(folder,"Walk.png"));
            yield return null;ReviewAppearance();
            yield return new WaitForSecondsRealtime(1);
            Capture(Path.Combine(folder,"Habitat.png"));
            var frames=Directory.CreateDirectory(Path.Combine(folder,"frames"));
            for(int i=0;i<216;i++)
            {
                if(i==60 || i==138) { Select(i==60?1:3);observationView=3;ApplyObservationView(); }
                yield return new WaitForEndOfFrame();
                Capture(Path.Combine(frames.FullName,i.ToString("D4")+".png"));
                yield return null;
            }
            yield return new WaitForSecondsRealtime(1);
            File.WriteAllText(Path.Combine(folder,"cadence.csv"),times.ToString());
            Destroy(pixels);
            RenderTexture.ReleaseTemporary(buffer);
            Application.Quit();
        }
#endif
        void OnDestroy(){review?.Dispose();responseView?.Dispose();pointView?.Dispose();foodCues?.Dispose();presentation?.Dispose();}
        public void ToggleFoodCues(){FoodCuesEnabled=!FoodCuesEnabled;foodCues?.Draw(0,FoodCuesShown);RefreshInspector();}
        public void TogglePause(){Paused=!Paused;}
        public void SetSpeed(int value){if(value==1||value==4||value==16)Speed=value;}
        public void StepOnce(){Paused=true;World.Step();RefreshInspector();}
        public void Select(long id){if(World.Agent(id)!=null){Selected=id;RefreshInspector();}}
        public void ToggleDeveloper(){Developer=!Developer;right.style.display=Developer?DisplayStyle.Flex:DisplayStyle.None;var camera=Camera.main;if(camera)camera.rect=Developer?new Rect(.18f,.07f,.52f,.82f):new Rect(.18f,.07f,.81f,.82f);BuildSidebar();RefreshInspector();}
        public void Reset(ulong value)
        {
            seed=value;World=new Simulation(catalog,seed){TraceChoices=true};command=0;accumulator=0;
            responseView?.Dispose();pointView?.Dispose();foodCues?.Dispose();presentation?.Dispose();presentation=new SmallWonders.Presentation.SettlementPresentation(World,transform,Camera.main,false);
            if(primitive)presentation.ShowCharacters(false);
            presentation.Expressive=!still;
            foodCues=new SmallWonders.Presentation.FoodNeedCueView(World,presentation,Camera.main);
            pointView=new SmallWonders.Presentation.GiantPointView(World,presentation,Camera.main);responseView=new SmallWonders.Presentation.ResidentResponseView(World,presentation,Camera.main){Marks=!hideMarks};PendingPoint=null;
            notice="New disposable scenario; seed "+seed+". No production save modified.";
        }
        // Two entry points into the ordinary seed. No pre-submitted gestures or changes to resident state.
        public void StartObservation(bool diagnostic)
        {
            Paused=diagnostic;Speed=1;PointMode=diagnostic;Selected=1;observationView=0;
            Reset(42);
            if(diagnostic)World.Step(2);
            if(Developer)ToggleDeveloper();else BuildSidebar();
            ApplyObservationView();RefreshInspector();
        }
        void BuildSidebar()
        {
            left.Clear();agentButtons.Clear();
            if(SmallWonders.Presentation.PopulationMesh.Available) Button(left,"Appearance and expression review",ReviewAppearance);
            left.Add(Styled("INHABITANTS","section"));
            foreach(var a in World.Agents){long id=a.Id;var b=Button(left,a.Name,()=>Select(id));b.AddToClassList("agent");agentButtons.Add(b);}
            left.Add(Styled("Observe actions and movement. No jobs are assigned.","small"));
            left.Add(Styled("GIANT · POINT","section"));pointButton=Button(left,PointLabel(),TogglePointMode);
            left.Add(Styled("Click a resident to choose whom you mean, then click a habitat object. A point is a signal, not an order: nobody has to notice, understand or act on it.","small"));
            pointStatus=Styled("","small");left.Add(pointStatus);
            Button(left,"Change observation view",()=>{observationView=observationView>=3?0:(observationView+1)%3;ApplyObservationView();});
            Button(left,"Follow selected resident",()=>{observationView=3;ApplyObservationView();});
            if(SmallWonders.Presentation.PopulationMesh.Available)Button(left,"Face of selected resident",()=>{observationView=4;turning=false;ApplyObservationView();});
            Button(left,"Response marks on / off",ToggleMarks);
            Button(left,"Velunu / primitive",ToggleCharacters);
            if(!Developer)
            {
                Button(left,"Restart household",()=>StartObservation(false));
                Button(left,"Pointing study",()=>StartObservation(true));
                Button(left,"Export diagnostics",Export);
                return;
            }
            left.Add(Styled("DISPOSABLE SCENARIO","section"));seedField=new TextField("Seed"){value=seed.ToString()};left.Add(seedField);Button(left,"Reset from seed",()=>{if(ulong.TryParse(seedField.value,out ulong value))Reset(value);else notice="Enter an unsigned seed.";});
            Button(left,"Interrupt selected",()=>Inject(LabCommandKind.Interrupt,Selected));Button(left,"Force food shortage",()=>Inject(LabCommandKind.Shortage,0));Button(left,"Brief threat",()=>Inject(LabCommandKind.Threat,0));Button(left,"Export diagnostics",Export);
            Button(left,"Food-need cue (diagnostic) on/off",ToggleFoodCues);
            Button(left,"Expression (V04) on/off",ToggleExpression);
            var tabs=new VisualElement();tabs.AddToClassList("row");left.Add(tabs);foreach(string t in new[]{"Agent","World","Trace"}){string v=t;Button(tabs,t,()=>{tab=v;RefreshInspector();});}
        }
        string PointLabel()=>PointMode?"Point mode ON · click to stop":"Point at an object";
        public void TogglePointMode(){PointMode=!PointMode;if(pointButton!=null)pointButton.text=PointLabel();notice=PointMode?"Point mode: click a resident, then a habitat object.":"Point mode off.";RefreshInspector();}
        void OnPointerDown(PointerDownEvent e){if(e.target!=labArea||e.button!=0)return;if(ClickAt(e.position))e.StopPropagation();}
        // A click in the habitat view while pointing: a resident chooses the recipient, an object submits a point.
        public bool ClickAt(Vector2 panelPosition)
        {
            if(!PointMode||World==null)return false;
            long id=Pick(panelPosition,out bool resident);if(id==0){notice="Nothing to point at there.";return false;}
            if(resident){Select(id);notice="Pointing for "+World.Agent(id).Name+". Now click a habitat object.";return true;}
            return SubmitPoint(id);
        }
        // Tick-stamped like every lab command; carries the object version the player sees now. Core decides validity.
        public bool SubmitPoint(long referent)
        {
            var cmd=new LabCommand{Sequence=++command,Tick=World.Tick+1,Kind=LabCommandKind.Point,Target=Selected,Referent=referent,ReferentVersion=World.Item(referent)?.Version??0};
            bool ok=World.Enqueue(cmd);if(ok)PendingPoint=cmd;
            notice=ok?$"Player point #{cmd.Sequence} submitted for tick {cmd.Tick}: {World.Agent(Selected)?.Name} ← {World.Item(referent)?.Kind??"object"} #{referent}.":"Point refused at submission.";
            RefreshInspector();return ok;
        }
        public Vector2? PanelPosition(Vector3 worldPosition)
        {
            var eye=Camera.main;if(!eye||Root?.panel==null)return null;var screen=eye.WorldToScreenPoint(worldPosition);if(screen.z<=0)return null;
            return RuntimePanelUtils.ScreenToPanel(Root.panel,new Vector2(screen.x,Screen.height-screen.y)); // UI Toolkit screen origin is top-left
        }
        public Vector2? PanelPositionOf(long id,bool resident)
        {
            if(resident){var a=World.Agent(id);return a!=null&&!a.Offstage&&presentation.People.TryGetValue(id,out var rig)?PanelPosition(rig.Root.TransformPoint(Vector3.up*.8f)):null;}
            var o=World.Item(id);return o!=null&&o.Ownership!=Ownership.Retired&&presentation.Objects.TryGetValue(id,out var model)&&model.Root.gameObject.activeInHierarchy?PanelPosition(model.Root.TransformPoint(Vector3.up*.15f)):null;
        }
        // Screen-space nearest target: no colliders or physics. Residents first, then objects, in ID order for ties.
        public long Pick(Vector2 panelPosition,out bool resident)
        {
            long best=0;float bestDistance=PickRadius;resident=false;
            foreach(var a in World.Agents){var p=PanelPositionOf(a.Id,true);if(p==null)continue;float d=Vector2.Distance(p.Value,panelPosition);if(d<bestDistance){best=a.Id;bestDistance=d;resident=true;}}
            foreach(var o in World.Items){var p=PanelPositionOf(o.Id,false);if(p==null)continue;float d=Vector2.Distance(p.Value,panelPosition);if(d<bestDistance){best=o.Id;bestDistance=d;resident=false;}}
            return best;
        }
        string PointLine(GiantPoint p)=>$"#{p.Sequence} · tick {p.Tick} · for {World.Agent(p.Recipient)?.Name??"resident #"+p.Recipient} → {World.Item(p.Referent)?.Kind??"object"} #{p.Referent} · {p.Outcome}"+
            (p.Valid?"\n   perception: "+SmallWonders.Presentation.GiantPointView.Perception(p):"");
        // SW-C01d/e/f: inspector only. The sidebar and clean mode never state what a resident makes of a point or feels about it.
        string PointRecord(GiantPoint p)=>PointLine(p)+"\n   "+SmallWonders.Presentation.PointInterpretationText.Details(World,p).Replace("\n","\n   ")+"\n   "+SmallWonders.Presentation.PointWillingnessText.Details(p).Replace("\n","\n   ")+"\n   "+SmallWonders.Presentation.PointResponseText.Details(World,p).Replace("\n","\n   ");
        // SW-C01c: what would limit this resident's noticing a gesture right now (same rule order as Simulation.Attend).
        string AttentionNow(Agent a)=>a.Offstage?"away":a.Action?.Candidate.Def.Family=="Rest"&&a.Action.Stage==Stage.Perform?"asleep":
            World.ThreatUntil>World.Tick||a.Emergency>=0?"absorbed by an urgent need or threat":
            Simulation.Engaged(a)?$"engaged in {a.Action.Candidate.Def.Id}: would notice within {Simulation.PointGlanceRadius} cells, in view":$"watchful: would notice within {Simulation.PointNoticeRadius} cells, in view";
        public void Inject(LabCommandKind kind,long target){World.Enqueue(new LabCommand{Sequence=++command,Tick=World.Tick+1,Kind=kind,Target=target});notice="Developer command queued: "+kind;}
        public void Export()
        {
            try{string dir=Path.Combine(Application.persistentDataPath,"B21/LabExports");Directory.CreateDirectory(dir);string stem=Path.Combine(dir,"seed"+seed+"-tick"+World.Tick);File.WriteAllText(stem+"-state.txt",World.CanonicalState());File.WriteAllLines(stem+"-events.txt",World.Events.Select(e=>e.ToString()).ToArray());if(World.AppliedCommandCount==World.AppliedCommands.Count)File.WriteAllText(stem+"-replay.json",JsonUtility.ToJson(new CommandTrace{CoreVersion=Simulation.CoreVersion,Definitions=catalog.SourceHash,Seed=seed,Ticks=World.Tick,Commands=World.AppliedCommands.ToArray(),ExpectedHash=World.CanonicalHash()},true));notice="Exported diagnostics (not a loadable save): "+stem;}
            catch(Exception e){notice="Export failed: "+e.Message;}
        }
        void Update()
        {
            if(World==null)return;
            float frame=SmallWonders.Presentation.PresentationClock.Delta;
            if(review!=null){review.Tick(frame);return;}
            if(!Paused){accumulator+=frame*Speed;int steps=0;while(accumulator>=.25&&steps++<8*Speed){World.Step();accumulator-=.25;}}
            report+=frame;if(report>=3){report=0;if(seed==42)SmallWonders.Presentation.RuntimeProof.Export(World,Path.Combine(Application.persistentDataPath,"B21/Desktop"));}
            presentation.Draw(Paused?0:frame*Speed,Developer,false,false,(float)accumulator);foodCues.Draw(Paused?0:frame*Speed,FoodCuesShown);
            if(observationView>=3)ApplyObservationView();
            if(PendingPoint!=null&&World.Tick>=PendingPoint.Tick)PendingPoint=null;pointView.Draw(Paused?0:frame*Speed,PendingPoint,Developer);responseView.Draw(Paused?0:frame*Speed);refresh+=frame;if(refresh>.25){refresh=0;RefreshInspector();}
        }
        void RefreshInspector()
        {
            if(World==null||inspector==null)return;
            footer.text=$"seed {seed}  •  tick {World.Tick:N0}  •  activity {World.Tick/240.0:F1} min  •  {Speed}× {(Paused?"PAUSED":"RUNNING")}  •  food {World.Store}+{World.Source}  •  project {(World.Construction.Stage==3?"complete":"stage "+World.Construction.Stage)}{(PointMode?"  •  POINT MODE":"")}";
            for(int i=0;i<agentButtons.Count;i++){var a=World.Agents[i];agentButtons[i].text=a.Name+" · "+(a.Action?.Candidate.Def.Family??"Considering")+"\n"+(a.Offstage?"On expedition":a.Action?.Stage.ToString()??"Idle");agentButtons[i].EnableInClassList("selected",a.Id==Selected);}
            if(pointStatus!=null){var last=SmallWonders.Presentation.GiantPointView.Acknowledged(World);pointStatus.text=$"For: {World.Agent(Selected)?.Name}"+(PendingPoint!=null?(Developer?$"\nSubmitted #{PendingPoint.Sequence}, waiting for tick {PendingPoint.Tick}":"\nPointing…"):"")+(last==null?"":Developer?"\nLast: "+PointLine(last):$"\nLast: the {World.Item(last.Referent)?.Kind??"object"} for {World.Agent(last.Recipient)?.Name??"someone"}"+(last.Valid?last.Perception==PointPerception.Noticed?$" — {World.Agent(last.Recipient)?.Name} noticed":last.Perception==PointPerception.Unnoticed?$" — {World.Agent(last.Recipient)?.Name} didn't notice":"":" (didn't go through)"));} // clean mode: plain words, no IDs
            if(!Developer)return;inspector.Clear();
            if(tab=="World"){Header("COMMUNITY");Text($"Seed {seed} | Core {Simulation.CoreVersion}\nDefinition {catalog.SourceHash.Substring(0,16)}\nTick {World.Tick} | hash {World.CanonicalHash().Substring(0,16)}\nFood initial {World.FoodInitial} + produced {World.Produced} = stock {World.Store+World.Source} + carried {World.CarriedFood} + consumed {World.Consumed} + retired {World.RetiredFood}\nShelter {World.Shelter/10f:F1}% | protected fallbacks {World.Fallbacks}\nProject: cap dish/table, stage {World.Construction.Stage}, work {World.Construction.Progress}/{World.Construction.RequiredWork}\nContributors: {string.Join(",",World.Construction.Contributors)}");Header("TASK OPPORTUNITIES");foreach(var t in World.Tasks)Text($"{t.Id} {t.Kind} urgency {t.Urgency} claim {t.Claim} valid {t.Valid}");Header("OWNERSHIP / CLAIMS");foreach(var o in World.Items)Text($"{o.Id} {o.Kind}: {o.Ownership} owner {o.Owner} cell {o.Cell}");foreach(var c in World.Claims)Text($"resource {c.Resource} → action {c.Action} actor {c.Actor}, TTL {c.Expires-World.Tick}");Header("FOOD-NEED CUES · DIAGNOSTIC, NOT REQUESTS");Text(FoodCuesShown?"Projection "+FoodNeedProjection.Version+". Shows an existing food need and the referent of the resident's own Eat action. No request, response, credit or Core effect.":"Hidden.");if(FoodCuesShown)foreach(var cue in FoodNeedProjection.Observe(World))Text($"{cue.ResidentName} → {cue.ReferentName} #{cue.Referent} · {cue.Phase} · nourishment {cue.Nourishment/10f:F1}% ≤ {cue.Ceiling/10f:F1}% · {(cue.Critical?"critical":"ordinary")} · since tick {cue.Since}");Header("GIANT POINTS · PLAYER COMMANDS · PERCEPTION · INTERPRETATION · WILLINGNESS · RESPONSE");Text($"Contracts {Simulation.PointContract} + {Simulation.PerceptionContract} + {Simulation.InterpretationContract} + {Simulation.WillingnessContract} + {Simulation.ResponseContract} · {World.PointCount} processed, {World.ValidPointCount} valid · noticed {World.PointsNoticed}, unnoticed {World.PointsUnnoticed} · interpretations formed {World.PointsFormed}, ambiguous {World.PointsAmbiguous}, unclear {World.PointsUnclear} · willingness inclined {World.PointsInclined}, disinclined {World.PointsDisinclined}, undecided {World.PointsUndecided}, not applicable {World.PointsWithoutSuggestion} · responses {string.Join(", ",World.PointResponses.Select((n,i)=>(CommunicativeIntent)i+" "+n))}. The recipient may notice a valid point within {Simulation.PointHoldTicks} ticks (range {Simulation.PointNoticeRadius}, or {Simulation.PointGlanceRadius} while engaged; line of sight; awake, onstage, no threat or emergency). Noticing and interpreting are not understanding the player, consent or response: an interpretation comes from the resident's own circumstances, may be wrong, and changes no need, relationship, learning or resource. Willingness is the resident's own private disposition toward a suggested use: not an answer, and nobody acts on it. A response is what they chose to let the giant see, or a deliberate silence: not a promise, and it changes nothing.");foreach(var p in World.Points.Skip(Math.Max(0,World.Points.Count-8)).Reverse())Text(PointRecord(p));Header("RECENT EXPEDITIONS");foreach(var t in World.Trips)Text($"{t.Actor}: {t.Departure}→{t.Return} {t.Outcome}, committed {t.Committed}, cancelled {t.Cancelled}");}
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
                Header("PLAYER POINTS FOR THIS RESIDENT · PERCEPTION, INTERPRETATION, WILLINGNESS AND RESPONSE");Text("Attention now: "+AttentionNow(a)+"\nInterruptible now: "+SmallWonders.Presentation.PointResponseText.Interruptible(World.Hold(a,out var holdReason),holdReason,a.Action?.Candidate.Def.Id??""));var mine=World.Points.Where(q=>q.Recipient==a.Id).ToList();Text(mine.Count==0?"None recorded.":string.Join("\n",mine.Skip(Math.Max(0,mine.Count-3)).Select(PointRecord)));
                Header("FOOD-NEED CUE · DIAGNOSTIC, NOT A REQUEST");var foodCue=FoodNeedProjection.For(World,a,out string noCue);Text(!FoodCuesShown?"Hidden.":foodCue==null?"None: "+noCue:$"→ {foodCue.ReferentName} #{foodCue.Referent} ({foodCue.Phase}), nourishment {foodCue.Nourishment/10f:F1}% ≤ {foodCue.Ceiling/10f:F1}%, action {foodCue.Action} since tick {foodCue.Since}{(foodCue.Critical?", critical":"")}");
                if(presentation.Performance(a.Id) is SmallWonders.Presentation.Performance seen)
                {
                    Header("VISIBLE MANNER · PRESENTATION ONLY");
                    Text($"{seen.Expression} · looking: {seen.Look.Kind}{(seen.Look.Kind==SmallWonders.Presentation.LookAt.Resident?" "+World.Agent(seen.Look.Id)?.Name:seen.Look.Id>0?" #"+seen.Look.Id:"")}{(seen.Reply.HasValue?" · answering: "+seen.Reply:"")}\nDrawn from the state above. Core never reads it.");
                }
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
            if(observationView==3 && presentation.People.TryGetValue(Selected,out var rig) && rig.Root.gameObject.activeInHierarchy)
            {
                focus=rig.Root.position+Vector3.up*.55f;
                camera.orthographicSize=.84f;
                camera.transform.position=focus+new Vector3(.65f,.48f,1.65f);
                camera.transform.LookAt(focus);
                return;
            }
            if(observationView==4 && presentation.Eyes(Selected) is Vector3 eyes && !World.Agent(Selected).Offstage)
            {
                // Stay in front of the face, but come round slowly rather than swinging with every step or glance.
                float facing=presentation.People[Selected].Root.eulerAngles.y+24;
                if(!turning){faceYaw=facing;turning=true;}
                float off=Mathf.DeltaAngle(faceYaw,facing);
                if(Mathf.Abs(off)>34)faceYaw+=(Mathf.Abs(off)-34)*Mathf.Sign(off)*(1-Mathf.Exp(-SmallWonders.Presentation.PresentationClock.Delta*1.8f));
                camera.orthographicSize=.30f;
                camera.transform.rotation=Quaternion.Euler(7,faceYaw+180,0);
                camera.transform.position=eyes+Vector3.down*.03f-camera.transform.forward*.9f;
                return;
            }
            camera.orthographic=true;camera.orthographicSize=observationView==1?8.6f:5.8f;
            camera.transform.position=focus+(observationView==2?new Vector3(-8,12,-13):new Vector3(7,12,16));camera.transform.LookAt(focus);
        }
        void Text(string text){var label=new Label(text);label.AddToClassList("detail");inspector.Add(label);}
        static Label Styled(string text,string style){var l=new Label(text);l.AddToClassList(style);return l;}
        static Button Button(VisualElement parent,string text,Action action){var b=new Button(action){text=text};parent.Add(b);return b;}
    }
}
