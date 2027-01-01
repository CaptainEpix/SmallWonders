using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace SmallWonders.Presentation
{
    // Owned by a single rig instance. Only the immutable numerical source is shared.
    public sealed class PopulationMesh : MonoBehaviour
    {
        sealed class Part
        {
            public Vector3[] rest, normals, fields;
            public Vector3[][] cuts, targets;
            public int[] faces, ids, loop;
            public BoneWeight[] weights;

            public Part(BinaryReader r,int row)
            {
                int count=r.ReadInt32(), indices=r.ReadInt32(), variants=r.ReadInt32(), poses=r.ReadInt32();
                rest=Vectors(r,count);
                faces=Indices(r,indices);
                weights=new BoneWeight[count];
                for(int i=0;i<count;i++) weights[i]=new BoneWeight {
                    boneIndex0=r.ReadUInt16(),boneIndex1=r.ReadUInt16(),boneIndex2=r.ReadUInt16(),boneIndex3=r.ReadUInt16()};
                for(int i=0;i<count;i++) {
                    weights[i].weight0=r.ReadSingle(); weights[i].weight1=r.ReadSingle();
                    weights[i].weight2=r.ReadSingle(); weights[i].weight3=r.ReadSingle();
                }
                normals=Vectors(r,count);
                if(row<9) { fields=Vectors(r,count*3); ids=Indices(r,count); }
                cuts=new Vector3[variants+1][]; cuts[0]=rest;
                for(int i=1;i<=variants;i++) cuts[i]=Vectors(r,count);
                targets=new Vector3[poses][];
                for(int i=0;i<poses;i++) targets[i]=Vectors(r,count);
            }
            public static int[] Indices(BinaryReader r,int count)
            {
                var values=new int[count];
                for(int i=0;i<count;i++) values[i]=r.ReadInt32();
                return values;
            }
            static Vector3[] Vectors(BinaryReader r,int count)
            {
                var values=new Vector3[count];
                for(int i=0;i<count;i++) values[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                return values;
            }
        }

        static Part[] source;
        static Part[] Read(TextAsset asset)
        {
            using var r=new BinaryReader(new MemoryStream(asset.bytes));
            if(new string(r.ReadChars(4))!="SW02") throw new InvalidDataException("Unsupported appearance revision");
            var parts=new Part[19];
            for(int row=0;row<parts.Length;row++) parts[row]=new Part(r,row);
            foreach(int row in new[]{9,14}) parts[row].loop=Part.Indices(r,parts[row].rest.Length/2);
            if(r.BaseStream.Position!=r.BaseStream.Length) throw new InvalidDataException("Unexpected population payload");
            return parts;
        }

        // Recovered CE speech targets: sparse jaw-open, round and spread for skin, lips and mouth interior.
        static Dictionary<int,Vector3>[,] speech;
        static Dictionary<int,Vector3>[,] ReadSpeech(TextAsset asset)
        {
            var result=new Dictionary<int,Vector3>[3,3];
            for(int part=0;part<3;part++) for(int k=0;k<3;k++) result[part,k]=new Dictionary<int,Vector3>();
            if(!asset) return result; // D10 private art alone keeps every other expression
            using var r=new BinaryReader(new MemoryStream(asset.bytes));
            if(new string(r.ReadChars(4))!="SW04") throw new InvalidDataException("Unsupported face revision");
            foreach(var moved in result)
                for(int n=r.ReadInt32();n>0;n--)
                    moved.Add(r.ReadInt32(),new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle()));
            if(r.BaseStream.Position!=r.BaseStream.Length) throw new InvalidDataException("Unexpected face payload");
            return result;
        }

        // Blend shape layout, for VelunuFace. Side 0 is the resident's left (Unity -X), 1 their right.
        // Each eye: eight gaze targets, then five lid targets. Each brow: four. Then the mouth.
        public const int GazeTargets=8, UpperHalf=16, UpperClosed=17, UpperWide=18, LowerHalf=19, LowerClosed=20, LidTargets=5,
            BrowRaise=26, BrowLower=27, BrowInner=28, BrowKnit=29, BrowTargets=4,
            Open=34, Round=35, Spread=36, Smile=37, Frown=38, ShapeCount=39;
        static readonly string[] Gaze={"Right","Left","Up","Down","RightUp","RightDown","LeftUp","LeftDown"};
        static readonly string[] Mouth={"Open","Round","Spread","Smile","Frown"};

        // CE's bilinear gaze. The eye stops short of the folded lid above and settles towards the middle as the lids close.
        public static void Look(float[] weights,int first,float h,float v,float closure)
        {
            v=Min(v,.8f)*(1-.4f*closure);
            float x=Abs(h), y=Abs(v);
            weights[first+(h>=0?0:1)]=x*(1-y);
            weights[first+(v>=0?2:3)]=y*(1-x);
            weights[first+4+(h<0?2:0)+(v<0?1:0)]=x*y;
        }
        // Corners of the mouth, in source bind space. One smooth field moves skin, lips and interior together.
        static Vector3 Corner(Vector3 p,bool smile)
        {
            if(p.z<.05f) return Vector3.zero;
            float ax=Abs(p.x);
            float corner=Exp(-Pow((ax-.030f)/.0135f,2)-Pow((p.y-.777f)/.0115f,2));
            float middle=Exp(-Pow(ax/.014f,2)-Pow((p.y-.777f)/.009f,2));
            float cheek=Exp(-Pow((ax-.050f)/.018f,2)-Pow((p.y-.797f)/.014f,2));
            return smile
                ? new Vector3(Sign(p.x)*.0046f*corner,.0098f*corner-.0024f*middle+.0026f*cheek,-.0026f*corner+.0030f*cheek)
                : new Vector3(-Sign(p.x)*.0016f*corner,-.0098f*corner+.0026f*middle,-.0010f*corner);
        }

        Mesh mesh;
        Material material;
        Texture2D atlas;
        public Appearance Traits { get; private set; }
        public int LockTriangles { get; private set; }
        public static bool Available=>Resources.Load<TextAsset>("Velunu/Population")!=null;
        public static GameObject Create(Transform parent,long id,Appearance traits,float day=21,bool legacy=false)
        {
            bool fit=!legacy && Available;
            var prefab=Resources.Load<GameObject>("Velunu/Adult"+(fit?1:id));
            if(!prefab) return null;
            var model=Instantiate(prefab,parent,false);
            var skin=model.GetComponent<SkinnedMeshRenderer>();
            if(fit)
            {
                source??=Read(Resources.Load<TextAsset>("Velunu/Population"));
                speech??=ReadSpeech(Resources.Load<TextAsset>("Velunu/Face"));
                model.AddComponent<PopulationMesh>().Build(skin,traits,day);
                model.transform.localScale=traits.Scale(day);
            }
            else model.transform.localScale=Vector3.one*(HumanoidRig.StandingHeight/skin.sharedMesh.bounds.size.y);
            return model;
        }

        void OnDestroy()
        {
            GeometryFactory.Release(mesh);
            GeometryFactory.Release(material);
            GeometryFactory.Release(atlas);
        }

        // CE body region 0 also contains hair tufts. Label faces in neutral space,
        // before ear length, cheek, age or hair style can move the boundary.
        static bool Lock(Vector3 p)
        {
            float x=Abs(p.x), y=p.y, z=p.z;
            // Behind the lobe the curls continue below the scalp component.
            if(y<.804f) return y>.742f && z<-.018f && (x>.048f || z<-.034f);
            if(x>.135f)return false; // ear tips reach the same height as the crown
            if(y>.892f || (y>.879f && x<.131f && z>-.026f)) return true;
            if(x>.118f || (x>.099f && z<.013f && y<.873f)) return false;
            if(z<-.019f) return x<.100f || y>.876f;
            if(z<.014f) return y>.865f;
            return y>.873f+Max(0,z-.066f)*.68f || (x>.093f && y>.822f && z<.054f);
        }

        static Vector3 Reflect(Vector3 p)=>new Vector3(-p.x,p.y,p.z);
        static Color Rgb(int a,int b,int c)=>new Color32((byte)a,(byte)b,(byte)c,255);
        static Color Ramp(float x,Color a,Color b,Color c,Color d)
        {
            float f=x*3;
            return f<1?Color.Lerp(a,b,f):f<2?Color.Lerp(b,c,f-1):Color.Lerp(c,d,f-2);
        }
        void Palette(Appearance g,float day)
        {
            Color skin=Ramp(g.skin,Rgb(240,193,146),Rgb(205,157,92),Rgb(159,104,65),Rgb(91,54,43));
            Color hair=Ramp(g.hair,Rgb(184,127,63),Rgb(68,112,111),Rgb(119,61,76),Rgb(54,37,34));
            hair=Color.Lerp(hair,Rgb(185,185,178),.78f*Clamp01((day-36)/44));
            Color iris=Ramp(g.iris,Rgb(97,155,170),Rgb(127,151,86),Rgb(156,111,62),Rgb(76,48,39));
            var tops=new[]{Rgb(225,213,185),Rgb(190,163,119),Rgb(213,177,83),Rgb(72,139,132),Rgb(166,81,61)};
            var legs=new[]{Rgb(91,112,128),Rgb(100,113,74),Rgb(98,75,113),Rgb(102,72,47),Rgb(55,81,91)};
            atlas=new Texture2D(64,128,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            atlas.SetPixels(new Color[64*128]);
            void Row(int row,params Color[] swatches)
            {
                for(int i=0;i<4;i++) { var c=swatches[Min(i,swatches.Length-1)];c.a=1;atlas.SetPixel(i,row,c); }
            }
            Row(0,skin,skin*new Color(.92f,.86f,.82f),hair,hair*.63f);
            Row(1,tops[g.cloth]); Row(2,legs[g.cloth]); Row(3,hair);
            Row(4,skin*new Color(.87f,.68f,.72f)); Row(5,Rgb(46,24,26)); Row(6,hair);
            Row(7,tops[g.cloth]); Row(8,legs[g.cloth]);
            foreach(int i in new[]{9,14}) {
                Row(i,skin); Row(i+1,Rgb(224,213,186));
                Row(i+2,iris);
                Row(i+3,skin*.62f,skin*.89f,skin); Row(i+4,skin*.78f,skin*.94f,skin);
            }
            // The patch moves with gaze. Keep the glint, dark limbus and pupil inside it.
            for(int y=0;y<64;y++) for(int x=0;x<64;x++) {
                float u=(x-31.5f)/30,v=(y-31.5f)/30,r=Sqrt(u*u+v*v);
                float glow=Clamp01(1-r*.52f-v*.26f);
                Color c=iris*(.58f+glow);
                c=Color.Lerp(c,iris*.36f,SmoothStep(0,1,(r-.79f)/.16f));
                c=Color.Lerp(Rgb(31,23,23),c,SmoothStep(0,1,(r-.48f)/.06f));
                c=Color.Lerp(c,Rgb(255,250,226),1-SmoothStep(0,1,(new Vector2(u+.27f,v-.32f).magnitude-.112f)/.042f));
                c.a=1;atlas.SetPixel(x,y+21,c);
            }
            // A folded hem, contrast binding and running stitch in the same atlas.
            for(int y=0;y<42;y++) for(int x=0;x<64;x++) {
                Color top=tops[g.cloth], edging=Color.Lerp(legs[g.cloth],top,.28f);
                Color c=y<4||y>=38?edging:top;
                if((y==2||y==38)&&x%5<3) c=Color.Lerp(top,Rgb(245,207,138),.7f);
                if(y==5||y==36) c=Color.Lerp(top,edging,.54f);
                atlas.SetPixel(x,86+y,c);
            }
            atlas.Apply(false,true);
        }

        static int Shade(Part p,int row,int i,Appearance g)
        {
            if(row==0) {
                var v=p.rest[i];
                uint h=unchecked((uint)(p.ids[i]+19)*2654435761u);
                if(v.y>=.78f && v.y<=.84f && v.z>=.06f && Abs(v.x)<=.095f && h/4294967296f<g.freckle*.24f) return 1;
            }

            if(row==12||row==17) return Min(2,i/33);
            if(row==13||row==18) return Min(2,8-i/33);
            return 0;
        }

        void Build(SkinnedMeshRenderer skin,Appearance g,float day)
        {
            Traits=g;
            Palette(g,day);
            var vertices=new List<Vector3>(19000);
            var normals=new List<Vector3>(19000);
            var weights=new List<BoneWeight>(19000);
            var uv=new List<Vector2>(19000);
            var indices=new List<int>(104000);
            var seam=new Dictionary<int,int>();
            var starts=new int[source.Length];
            var bind=new Vector3[source.Length][]; // before the individual fit, for facial targets
            for(int row=0;row<source.Length;row++)
            {
                var p=source[row];
                var cut=p.cuts[row==6?g.style:row==7?g.shirt:row==8?g.trousers:0];
                int n=cut.Length,start=starts[row]=vertices.Count;
                bind[row]=new Vector3[n];
                for(int i=0;i<n;i++)
                {
                    Vector3 v=cut[i];
                    if(p.fields!=null) v+=p.fields[i]*g.nose+p.fields[n+i]*g.flat+p.fields[2*n+i]*g.chin;
                    if(row==10||row==15) {
                        // End the cap under the lids. CE's original full disc peeks
                        // around their outside edges in three-quarter views.
                        float rim=Clamp01((Abs(i/33-10)-7)/3f);
                        v.y=Lerp(v.y,.832f,.15f*rim);
                        v.z-=.004f*rim;
                    }
                    // Sink the fixed lid rim into the collar to close the oblique slit.
                    if(((row==12||row==17)&&i/33==8)||((row==13||row==18)&&i/33==0)) {
                        v.y=.832f+(v.y-.832f)*1.09f;
                        v.z-=.0034f;
                    }
                    // A little fuller everywhere else, so a raised iris passes behind the folded lid.
                    else if(row==12||row==13||row==17||row==18) v.z+=.0018f;
                    bind[row][i]=v;
                    bool join=p.loop!=null && i<p.loop.Length;
                    vertices.Add(join?vertices[p.loop[i]]:Reflect(g.Fit(v,day)));
                    normals.Add(join?normals[p.loop[i]]:Reflect(p.normals[i]));
                    weights.Add(p.weights[i]);
                    Vector2 coord=new Vector2((Shade(p,row,i,g)+.5f)/64,(row+.5f)/128);
                    if(row==11||row==16) {
                        float u=(v.x-(row==11?.048f:-.048f))/(.0245f*.645f);
                        float t=(v.y-.832f)/(.0175f*.79f);
                        coord=new Vector2((32+30*u)/64,(53+30*t)/128);
                    }
                    if(row==1||row==7) coord=new Vector2(Clamp01(.5f+v.x*2.65f),(86.5f+41*InverseLerp(.473f,.717f,v.y))/128);
                    uv.Add(coord);
                }
                for(int t=0;t<p.faces.Length;t+=3)
                {
                    bool tuft=row==0 && Lock((p.rest[p.faces[t]]+p.rest[p.faces[t+1]]+p.rest[p.faces[t+2]])/3);
                    if(tuft) LockTriangles++;
                    for(int k=0;k<3;k++) {
                        int j=start+p.faces[t+k];
                        if(!tuft) {indices.Add(j);continue;}
                        // Dedicated UV at the same position and weights. No gradient through skin texels.
                        if(!seam.TryGetValue(j,out int duplicate)) {
                            seam[j]=duplicate=vertices.Count;
                            vertices.Add(vertices[j]); normals.Add(normals[j]); weights.Add(weights[j]);
                            uv.Add(new Vector2(2.5f/64,.5f/128));
                        }
                        indices.Add(duplicate);
                    }
                }
            }
            // Two tapered strips. Sample the fitted forehead rather than floating a straight line
            // across the sockets. Follow the same head joint as the caps.
            var forehead=new List<int>();
            var body=source[0].faces;
            for(int t=0;t<body.Length;t+=3) {
                var a=vertices[body[t]];
                if(a.y>.79f && a.y<.94f && a.z>.015f && Abs(a.x)<.135f) forehead.Add(t);
            }
            // Bounds first. Ten strips ask about far more triangles than they touch.
            var reach=new float[4*forehead.Count];
            for(int k=0;k<forehead.Count;k++) {
                Vector3 a=vertices[body[forehead[k]]], b=vertices[body[forehead[k]+1]], c=vertices[body[forehead[k]+2]];
                reach[4*k]=Min(a.x,Min(b.x,c.x))-1e-4f; reach[4*k+1]=Max(a.x,Max(b.x,c.x))+1e-4f;
                reach[4*k+2]=Min(a.y,Min(b.y,c.y))-1e-4f; reach[4*k+3]=Max(a.y,Max(b.y,c.y))+1e-4f;
            }
            float Surface(float x,float y)
            {
                float z=0;
                for(int k=0;k<reach.Length;k+=4) {
                    if(x<reach[k] || x>reach[k+1] || y<reach[k+2] || y>reach[k+3]) continue;
                    int t=forehead[k/4];
                    var a=vertices[body[t]];
                    var b=vertices[body[t+1]]-a; var c=vertices[body[t+2]]-a;
                    float det=b.x*c.y-b.y*c.x;
                    if(Abs(det)<1e-10f)continue;
                    float u=((x-a.x)*c.y-(y-a.y)*c.x)/det, v=((y-a.y)*b.x-(x-a.x)*b.y)/det;
                    if(u>=0 && v>=0 && u+v<=1)z=Max(z,a.z+u*b.z+v*c.z);
                }
                return z;
            }
            // pose -1 is the D10 resting brow. The others slide the same strip over the same forehead.
            Vector3[] Brow(int side,int pose)
            {
                var strip=new Vector3[26];
                for(int i=0;i<=12;i++) {
                    float t=i/12f, arch=Sin(PI*t), inner=(1-t)*(1-t);
                    float y=.8555f+(.008f-.003f*g.frame)*arch-.003f*t+.002f*g.frame*(t-.5f);
                    float half=(.0038f+.0012f*g.frame)*(.14f+.86f*Pow(arch<0?0:arch,.5f));
                    float x=Lerp(.023f,.076f,t), dx=0, dy=0;
                    if(pose==0) dy=.0085f+.0035f*arch;
                    if(pose==1) dy=-.0044f-.0040f*arch;
                    if(pose==2) { dy=.0135f*inner-.0046f*t;dx=-.0016f*inner; }
                    if(pose==3) { dy=-.0092f*inner+.0042f*t*t-.0016f*arch;dx=-.0052f*inner; }
                    for(int k=0;k<2;k++) {
                        float edge=k==0?-half:half;
                        var v=g.Fit(new Vector3(side*(x+dx),y+dy+edge,.09f),day);
                        // The bottom edge sometimes crosses the cut socket loop.
                        float surface=Max(Surface(v.x,v.y),Surface(v.x,v.y+.003f));
                        if(pose>=0) {
                            // A lowered brow rests on the closed socket rim instead of dipping into it.
                            var rest=g.Fit(new Vector3(side*x,y+edge,.09f),day);
                            surface=Max(surface,Max(Surface(rest.x,rest.y),Surface(rest.x,rest.y+.003f))-.0012f);
                        }
                        if(surface>.03f)v.z=surface+.0032f;
                        strip[2*i+k]=v;
                    }
                }
                return strip;
            }
            var brows=new[]{vertices.Count,vertices.Count+26};
            for(int side=-1;side<=1;side+=2) {
                int start=vertices.Count;
                foreach(var v in Brow(side,-1)) {
                    vertices.Add(v); normals.Add(Vector3.forward);
                    weights.Add(new BoneWeight{boneIndex0=6,weight0=1});
                    uv.Add(new Vector2(3.5f/64,.5f/128));
                }
                for(int j=start+2;j<start+26;j+=2) indices.AddRange(new[]{j-2,j-1,j,j,j-1,j+1});
            }
            mesh=new Mesh{name="Velunu V04"};
            mesh.SetVertices(vertices); mesh.SetNormals(normals); mesh.SetUVs(0,uv); mesh.SetTriangles(indices,0);
            mesh.boneWeights=weights.ToArray(); mesh.bindposes=skin.sharedMesh.bindposes;
            var delta=new Vector3[vertices.Count];
            Vector3 Moved(int row,int i,Vector3 offset)=>offset==Vector3.zero?Vector3.zero:
                Reflect(g.Fit(bind[row][i]+offset,day))-vertices[starts[row]+i];
            void Frame(string name)
            {
                mesh.AddBlendShapeFrame(name,100,delta,null,null);
                Array.Clear(delta,0,delta.Length);
            }
            // CE's independent ocular targets, one set for each eye and lid.
            void Ocular(int row,int target,float amount)
            {
                var p=source[row];
                for(int i=0;i<p.rest.Length;i++) {
                    var d=p.targets[target][i];
                    if(d==Vector3.zero) continue;
                    if(row!=11&&row!=16) d.z+=.0027f; // the closing lid clears the iris at every gaze
                    delta[starts[row]+i]=(Reflect(g.Fit(p.rest[i]+d,day))-vertices[starts[row]+i])*amount;
                }
            }
            string[] sides={"Left ","Right "};
            for(int side=0;side<2;side++)
                for(int k=0;k<GazeTargets;k++) { Ocular(11+5*side,k,1);Frame(sides[side]+"eye "+Gaze[k]); }
            for(int side=0;side<2;side++) {
                Ocular(12+5*side,1,1);Frame(sides[side]+"upper Half");
                Ocular(12+5*side,0,1);Frame(sides[side]+"upper Closed");
                Ocular(12+5*side,1,-.46f);Frame(sides[side]+"upper Wide");
                Ocular(13+5*side,1,1);Frame(sides[side]+"lower Half");
                Ocular(13+5*side,0,1);Frame(sides[side]+"lower Closed");
            }
            string[] poses={"Raise","Lower","Inner","Knit"};
            for(int side=0;side<2;side++) for(int k=0;k<BrowTargets;k++) {
                var strip=Brow(2*side-1,k);
                for(int i=0;i<26;i++) delta[brows[side]+i]=strip[i]-vertices[brows[side]+i];
                Frame(sides[side]+"brow "+poses[k]);
            }
            int[] oral={0,4,5};
            for(int k=0;k<Mouth.Length;k++) {
                for(int part=0;part<3;part++) {
                    int row=oral[part];
                    if(k<3) foreach(var d in speech[part,k]) delta[starts[row]+d.Key]=Moved(row,d.Key,d.Value);
                    else for(int i=0;i<bind[row].Length;i++) {
                        var d=Corner(source[row].rest[i],k==3);
                        if(d.sqrMagnitude>1e-9f) delta[starts[row]+i]=Moved(row,i,d);
                    }
                }
                // Socket collars share their outer ring with the skin. Keep it closed.
                foreach(int row in new[]{9,14}) for(int i=0;i<source[row].loop.Length;i++)
                    delta[starts[row]+i]=delta[source[row].loop[i]];
                Frame(Mouth[k]);
            }
            material=new Material(skin.sharedMaterial);
            material.SetTexture("_BaseMap",atlas);
            skin.sharedMesh=mesh; skin.sharedMaterial=material;
        }
    }
}
