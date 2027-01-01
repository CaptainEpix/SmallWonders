using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using SmallWonders.Presentation;

namespace SmallWonders.Desktop
{
    // A temporary stage outside the habitat. No world, agents, clocks or input adapters.
    internal sealed class AppearanceReview : IDisposable
    {
        readonly Camera camera;
        readonly Rect rect;
        readonly Vector3 position;
        readonly Quaternion rotation;
        readonly float size;
        readonly VisualElement overlay,menu;
        readonly Label title,caption;
        readonly Light key;

        readonly string[] names;
        readonly long[] ids;
        GameObject stage;
        ExpressionStudy study;
        public void Tick(float dt)=>study?.Tick(dt);
        int page,angle,index;
        bool portrait=true,walk;
        static readonly string[] Pages={"Household","D09 and D10","Frame study","Light and dark","Close tones","Growth","Family study",
            "Expressions","Across residents","Across variants","Gaze","Blinking","Responses","While moving","Mouth shapes"};
        public const int FirstPreview=7;
        readonly int[][] traits;
        static readonly string[] Angles={"Front","Three-quarter","Profile"};

        public AppearanceReview(VisualElement root,long[] residents,string[] labels,int[][] temperament,int selected,Action close)
        {
            names=labels;ids=residents;traits=temperament;index=selected;
            camera=Camera.main; rect=camera.rect; position=camera.transform.position;
            rotation=camera.transform.rotation; size=camera.orthographicSize;
            camera.rect=new Rect(.19f,0,.81f,1);
            key=new GameObject("Portrait fill").AddComponent<Light>();
            key.type=LightType.Directional; key.color=new Color(1,.93f,.84f); key.intensity=1.4f;
            key.transform.rotation=Quaternion.LookRotation(new Vector3(.35f,-.32f,-1));
            overlay=new VisualElement();
            overlay.style.position=Position.Absolute;
            overlay.style.top=overlay.style.bottom=overlay.style.left=overlay.style.right=0;
            root.Add(overlay);
            menu=new ScrollView();
            menu.AddToClassList("left");menu.style.top=12;menu.style.bottom=12;overlay.Add(menu);
            title=Label("","section");
            caption=Label("","detail");
            Button("Return to household",close);
            Label("RESIDENT","section");
            for(int i=0;i<names.Length;i++) {
                int choice=i;
                Button(names[i],()=>{index=choice;if(page<FirstPreview){page=0;portrait=true;}Refresh();});
            }
            Label("COMPARISONS","section");
            for(int i=0;i<Pages.Length;i++) {
                int choice=i;
                if(i==FirstPreview) Label("EXPRESSION · DIAGNOSTIC PREVIEWS","section");
                Button(Pages[i],()=>Show(choice,angle,choice>=1&&choice<=4||choice>=FirstPreview,index));
            }
            var strip=new VisualElement();strip.AddToClassList("row");strip.style.position=Position.Absolute;
            strip.style.bottom=16;strip.style.left=new Length(31,LengthUnit.Percent);overlay.Add(strip);
            for(int i=0;i<Angles.Length;i++) {
                int choice=i;
                strip.Add(new Button(()=>{angle=choice;Refresh();}){text=Angles[i]});
            }
            strip.Add(new Button(()=>{portrait=!portrait;Refresh();}){text="Face / full length"});
            strip.Add(new Button(()=>{walk=!walk;portrait=false;Refresh();}){text="Idle / walk"});
            Refresh();
        }
        Label Label(string text,string style)
        {
            var label=new Label(text);label.AddToClassList(style);menu.Add(label);return label;
        }
        void Button(string text,Action action)=>menu.Add(new Button(action){text=text});
        public void Show(int group,int view,bool face,int who=0,bool walking=false)
        {
            page=group;angle=view;portrait=face;index=who;walk=walking;Refresh();
        }
        void Refresh()
        {
            if(stage) {stage.SetActive(false);UnityEngine.Object.Destroy(stage);}
            stage=new GameObject("Appearance review");
            study?.Dispose();study=null;
            if(page>=FirstPreview)
            {
                study=new ExpressionStudy(stage.transform,camera,page-FirstPreview,ids,names,traits,index,angle,portrait);
                title.text=Pages[page].ToUpperInvariant();
                caption.text="DIAGNOSTIC PREVIEW. Hand-picked poses, not household behaviour.\n"+study.Caption+"\n"+Angles[angle];
                return;
            }
            var g=Appearance.For(ids[index]);
            var samples=new[]{g};
            string description=names[index];
            float[] days={7,14,21,72};
            switch(page)
            {
                case 0:
                    if(!portrait) { samples=ids.Select(Appearance.For).ToArray(); description=string.Join("   /   ",names); }
                    break;
                case 1: samples=new[]{g,g};description=names[index]+"   /   D09 left, D10 right";break;
                case 2:
                    samples=new[]{g,g};
                    samples[0].frame=1;samples[0].chin=.41f;samples[0].cheek=-.25f;
                    samples[1].frame=-1;samples[1].chin=.98f;samples[1].cheek=.52f;
                    description="Broad to tapered   /   same hair and wardrobe";break;
                case 3:case 4:
                    samples=new[]{g,g,g};
                    for(int i=0;i<3;i++) {
                        samples[i].style=i;samples[i].skin=i*.5f;
                        samples[i].hair=page==3?1-i*.5f:i*.5f;
                    }
                    description="Original   /   cropped   /   swept";break;
                case 5: samples=new[]{g,g,g,g};description="Days 7, 14, 21, 72   /   scale study only";break;
                case 6:
                    var b=Appearance.For(ids[(index+1)%ids.Length]);
                    samples=new[]{g,Appearance.FamilySample(g,b,81),Appearance.FamilySample(g,b,82),b};
                    description="Parents at edges   /   two adult offspring   /   illustrative";break;
            }
            title.text=Pages[page].ToUpperInvariant();
            caption.text=description+"\n"+Angles[angle]+(page==5?" · still":walk?" · walk":" · idle");
            bool close=portrait && page!=5;
            float spacing=close?.55f:.73f;
            float height=close?.835f*g.Scale(21).y:.54f;
            camera.orthographicSize=Mathf.Max(close?.235f:.74f,spacing*samples.Length*.54f/Mathf.Max(1.35f,camera.aspect));
            camera.transform.SetPositionAndRotation(new Vector3(-40,height,4),Quaternion.Euler(0,180,0));
            for(int i=0;i<samples.Length;i++)
            {
                bool legacy=page==1&&i==0;
                var model=PopulationMesh.Create(stage.transform,ids[index],samples[i],page==5?days[i]:21,legacy);
                if(!model)continue;
                float offset=close?height-.835f*model.transform.localScale.y:0;
                model.transform.SetPositionAndRotation(new Vector3(-40+((samples.Length-1)*.5f-i)*spacing,offset,0),
                    Quaternion.Euler(0,angle==2?90:angle*38,0));
                var animator=model.GetComponent<Animator>();
                animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                animator.Play(walk&&page!=5?"Walk":"Idle",0,0);
                animator.Update(0);
                animator.speed=page==5||close?0:1;
            }
        }
        public void Dispose()
        {
            overlay.RemoveFromHierarchy();
            study?.Dispose();
            UnityEngine.Object.Destroy(stage);
            UnityEngine.Object.Destroy(key.gameObject);
            if(camera){camera.rect=rect;camera.orthographicSize=size;camera.transform.SetPositionAndRotation(position,rotation);}
        }
    }
}
