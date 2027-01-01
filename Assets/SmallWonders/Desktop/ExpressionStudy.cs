using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;

namespace SmallWonders.Desktop
{
    // V04 pages of the appearance review. Everything here is staged by hand and labelled as a preview.
    internal sealed class ExpressionStudy : IDisposable
    {
        sealed class Actor
        {
            public ExpressionPreview Model;
            public TextMesh Label;
            public GameObject Place;
            public Action<float,float,Actor> Play; // time, delta
        }
        static readonly Expression[] Vocabulary=(Expression[])Enum.GetValues(typeof(Expression));
        static readonly Color Ink=new Color(.94f,.91f,.79f);
        readonly List<Actor> actors=new List<Actor>();
        readonly GeometryFactory geometry=new GeometryFactory(null);
        readonly Transform stage;
        readonly Camera camera;
        readonly TextMesh banner;
        readonly GameObject marker;
        readonly float turn;
        readonly bool close;
        float time;
        public readonly string Caption;

        public ExpressionStudy(Transform parent,Camera lens,int page,long[] ids,string[] names,int[][] traits,int index,int angle,bool portrait)
        {
            stage=parent;camera=lens;close=portrait;
            stage.position=new Vector3(-40,0,0);
            turn=angle==2?90:angle*38;
            banner=Text("",.018f);
            marker=geometry.Sphere("Gaze target",stage,Vector3.zero,Vector3.one*.035f,new Color(.96f,.63f,.20f));
            marker.SetActive(false);
            var self=Appearance.For(ids[index]);
            int across=4, rows=1;
            static float Gap(int rows)=>rows==1?.43f:.50f;
            static float Stride(int columns)=>columns==6?.58f:.74f;
            Actor Add(long id,Appearance g,int[] temperament,int column,int columns,int row,string label,Action<float,float,Actor> play,float day=21)
            {
                // Two portrait rows: the near row stands lower, so its bodies never cover the faces behind.
                float gap=close?Gap(rows):Stride(columns), height=close?.835f*g.Scale(day).y:0;
                var at=new Vector3(((columns-1)*.5f-column)*gap,-height-row*.56f,row*1.2f);
                var actor=new Actor{Model=new ExpressionPreview(stage,id,g,temperament,at,turn,day),Play=play,Label=Text(label,.013f)};
                actor.Label.transform.localPosition=new Vector3(at.x,(close?-.232f:-.10f)-row*.56f,2.4f);
                actors.Add(actor);
                return actor;
            }
            switch(page)
            {
                case 0:
                    Caption=names[index]+". One resident, the whole vocabulary.";rows=2;
                    for(int i=0;i<8;i++) { var e=Vocabulary[i];Add(ids[index],self,traits[index],i%4,4,i/4,Name(e),(t,dt,a)=>{a.Model.Show(e);a.Model.Tick(dt);}); }
                    break;
                case 1:
                    Caption="The same expression on every resident, each at their own strength.";
                    for(int i=0;i<ids.Length;i++) { int who=i;Add(ids[i],Appearance.For(ids[i]),traits[i],i,ids.Length,0,names[i],(t,dt,a)=>{
                        var e=Turn(t);a.Model.Show(e);a.Label.text=names[who]+"\n"+Name(e);a.Model.Tick(dt); }); }
                    break;
                case 2:
                {
                    Caption="Frames, eye sizes and ages. Illustrative fits, not residents.";rows=2;
                    var fits=new[]{self,self,self,self};
                    fits[0].frame=1;fits[0].chin=.41f;fits[1].frame=-1;fits[1].chin=1;fits[2].eye=.88f;fits[3].eye=1.12f;
                    string[] what={"broad","tapered","small eyes","large eyes","day 7","day 14","day 21","day 72"};
                    float[] days={7,14,21,72};
                    for(int i=0;i<8;i++) { string name=what[i];Add(ids[index],i<4?fits[i]:self,traits[index],i%4,4,i/4,name,(t,dt,a)=>{
                        var e=Turn(t);a.Model.Show(e);banner.text="DIAGNOSTIC PREVIEW · ACROSS VARIANTS · "+Name(e).ToUpperInvariant();a.Model.Tick(dt); },i<4?21:days[i-4]); }
                    break;
                }
                case 3:
                    Caption="Each resident follows the same marker. Eyes lead, the head follows part of the way.";
                    marker.SetActive(true);
                    for(int i=0;i<ids.Length;i++)Add(ids[i],Appearance.For(ids[i]),traits[i],i,ids.Length,0,names[i],(t,dt,a)=>{
                        a.Model.Show(Expression.Attentive,.5f);a.Model.Tick(dt,HabitatPose.Standing,0,Gaze(t,a)); });
                    break;
                case 4:
                    Caption="Above: natural cadence. Below: slow closure while looking left, up, right and down.";rows=2;
                    for(int i=0;i<ids.Length;i++)Add(ids[i],Appearance.For(ids[i]),traits[i],i,ids.Length,0,names[i],(t,dt,a)=>{a.Model.Show(Expression.Relaxed,1);a.Model.Tick(dt);});
                    for(int i=0;i<4;i++) {
                        var look=new[]{Look.Away(-34,0),Look.Away(0,-26),Look.Away(34,0),Look.Away(0,28)}[i];
                        string name=new[]{"their left","up","their right","down"}[i];
                        int who=i%ids.Length;
                        Add(ids[who],Appearance.For(ids[who]),traits[who],i,4,1,name,(t,dt,a)=>{
                            float c=Mathf.PingPong(t*.4f,1.2f)-.1f;
                            a.Model.Performance.Look=look;a.Model.Lids(c);
                            a.Label.text=$"{name}\n{Mathf.Clamp01(c)*100:F0}% closed";a.Model.Tick(dt); });
                    }
                    break;
                case 5:
                {
                    Caption=names[index]+". The same first glance, then each sign. The marker is the place pointed at.";
                    across=6;
                    var order=new[]{CommunicativeIntent.Acknowledge,CommunicativeIntent.ShowInterest,CommunicativeIntent.ShowUncertainty,CommunicativeIntent.Decline,CommunicativeIntent.Disengage,CommunicativeIntent.StaySilent};
                    string[] what={"acknowledge","interest","uncertainty","decline","disengage","silence"};
                    for(int i=0;i<6;i++) { var intent=order[i];string name=what[i];Add(ids[index],self,traits[index],i,6,0,name,(t,dt,a)=>{
                        float s=Mathf.Repeat(t,6.5f)-.7f;
                        var place=a.Model.Root.TransformPoint(new Vector3(.75f,.5f,1.3f));
                        if(!a.Place)a.Place=geometry.Sphere("Pointed place",stage,Vector3.zero,Vector3.one*.035f,new Color(.96f,.63f,.20f));
                        a.Place.transform.position=place;a.Place.SetActive(s>=0&&s<5);
                        var giant=a.Model.Root.position+new Vector3(0,2.6f,6);
                        var target=s<0?null:a.Model.Answer(intent,s,place,giant);
                        a.Label.text=name+(s<0?"\n":s<1?"\nnoticed":a.Model.Performance.Reply.HasValue?"\nsign":"\nown affairs");
                        a.Model.Tick(dt,HabitatPose.Standing,0,target); }); }
                    break;
                }
                case 6:
                    Caption="Expression and gaze on top of locomotion, carrying and sitting. Walking on the spot.";
                    across=5;
                    for(int i=0;i<5;i++) {
                        int mode=i,who=i%ids.Length;
                        string name=new[]{"walking\nlooking aside","carrying\nacknowledging","seated\nwatching","walking\npleased","walking\nthen uncertain"}[i];
                        var actor=Add(ids[who],Appearance.For(ids[who]),traits[who],i,5,0,name,(t,dt,a)=>{
                            var p=a.Model.Performance;
                            float s=Mathf.Repeat(t,6.5f)-.7f;
                            var side=a.Model.Root.TransformPoint(new Vector3(Mathf.Sin(t*.8f)*2.2f,.85f,1.1f));
                            var giant=a.Model.Root.position+new Vector3(0,2.6f,6);
                            if(mode==0){a.Model.Show(Expression.Attentive);a.Model.Tick(dt,HabitatPose.Walking,1.7f,side);}
                            if(mode==1){var at=s<0?null:a.Model.Answer(CommunicativeIntent.Acknowledge,s,a.Model.Root.TransformPoint(.75f,.5f,1.3f),giant);a.Model.Tick(dt,HabitatPose.Carrying,1.7f,at);}
                            if(mode==2){a.Model.Show(Expression.Interested,.7f);a.Model.Tick(dt,HabitatPose.Sitting,0,side);}
                            if(mode==3){a.Model.Show(Expression.Pleased);a.Model.Tick(dt,HabitatPose.Walking,1.7f);}
                            if(mode==4){var at=s<0?null:a.Model.Answer(CommunicativeIntent.ShowUncertainty,s,a.Model.Root.TransformPoint(.75f,.5f,1.3f),giant);a.Model.Tick(dt,HabitatPose.Walking,s>.6f&&s<5?0:1.7f,at);}
                        });
                        if(i==1)geometry.Sphere("Carried serving",actor.Model.Root,new Vector3(0,.63f,.35f),Vector3.one*.16f,new Color(.70f,.25f,.13f));
                        if(i==2)new HouseholdModel(geometry,actor.Model.Root,"stool","Preview stool");
                    }
                    break;
                default:
                {
                    Caption="Recovered CE mouth shapes, relaxed above and pleased below. No audio and no timing.";rows=2;across=5;
                    var visemes=new (string,float,float,float)[]{("m",0,.22f,0),("a",.85f,.05f,.16f),("e",.32f,0,.85f),("o",.65f,.78f,0),("u",.28f,1,0)};
                    for(int i=0;i<10;i++) { var (name,open,round,spread)=visemes[i%5];bool pleased=i>=5;
                        Add(ids[index],self,traits[index],i%5,5,i/5,name+(pleased?" · pleased":""),(t,dt,a)=>{
                            float on=Mathf.Clamp01(1.4f*Mathf.Sin(t*2.4f)+.35f);
                            a.Model.Speak(open*on,round*on,spread*on);
                            a.Model.Show(pleased?Expression.Pleased:Expression.Relaxed);a.Model.Tick(dt); }); }
                    break;
                }
            }
            float width=close?Gap(rows):Stride(across);
            float tall=close?.30f*rows+(rows==2?.02f:0):.66f;
            camera.orthographicSize=Mathf.Max(tall,width*across*.53f/Mathf.Max(1.35f,camera.aspect));
            float middle=close?-.28f*(rows-1):.50f;
            camera.transform.SetPositionAndRotation(new Vector3(-40,middle,6),Quaternion.Euler(0,180,0));
            banner.transform.localPosition=new Vector3(0,middle+camera.orthographicSize*.93f,2.4f);
            banner.text="DIAGNOSTIC PREVIEW · "+new[]{"EXPRESSIONS","ACROSS RESIDENTS","ACROSS VARIANTS","GAZE","BLINKING","RESPONSES","WHILE MOVING","MOUTH SHAPES"}[page];
            banner.characterSize=.012f*camera.orthographicSize/.5f;
            foreach(var a in actors)a.Label.characterSize=.0105f*Mathf.Sqrt(camera.orthographicSize/.5f);
            Tick(0);
        }
        static string Name(Expression e)=>e==Expression.Displeased?"mildly displeased":e.ToString().ToLowerInvariant();
        static Expression Turn(float t)=>Vocabulary[(int)(t/2.6f)%8];
        Vector3? Gaze(float t,Actor a)
        {
            // Held stations, then a slow arc and one close approach.
            Vector3[] stops={new Vector3(0,.0f,2.5f),new Vector3(1.9f,.1f,1.6f),new Vector3(-1.9f,.1f,1.6f),new Vector3(0,1.5f,2),new Vector3(0,-1.1f,1.5f),new Vector3(1.4f,1.0f,1.6f),new Vector3(-1.4f,-.7f,1.6f)};
            float k=Mathf.Repeat(t,15.5f);
            Vector3 v=k<10.5f?stops[(int)(k/1.5f)]:k<13.2f?new Vector3(Mathf.Sin((k-10.5f)*2.33f)*1.9f,.05f,1.7f):new Vector3(0,-.02f,Mathf.Lerp(2.2f,.24f,Mathf.PingPong((k-13.2f)/1.1f,1)));
            var eyes=a.Model.Root.TransformPoint(Vector3.up*.9f);
            var at=eyes+Quaternion.Euler(0,turn,0)*v;
            if(a==actors[0])marker.transform.position=eyes+Quaternion.Euler(0,turn,0)*v.normalized*.3f;
            return at;
        }
        TextMesh Text(string text,float size)
        {
            var t=GeometryFactory.Group("Preview label",stage).gameObject.AddComponent<TextMesh>();
            t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.GetComponent<MeshRenderer>().sharedMaterial=t.font.material;
            t.fontSize=48;t.characterSize=size;t.anchor=TextAnchor.UpperCenter;t.alignment=TextAlignment.Center;t.color=Ink;t.text=text;
            t.transform.localRotation=Quaternion.Euler(0,180,0);
            return t;
        }
        public void Tick(float dt)
        {
            time+=dt;
            foreach(var a in actors) { a.Model.Performance.Clear();a.Play(time,dt,a); }
        }
        public void Dispose()=>geometry.Dispose();
    }
}
