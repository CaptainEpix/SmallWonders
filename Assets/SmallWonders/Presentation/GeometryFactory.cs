using System;
using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;

namespace SmallWonders.Presentation
{
    // Original, inexpensive procedural placeholders. No physics, textures or downloaded assets.
    public sealed class GeometryFactory : IDisposable
    {
        static Mesh cube,cylinder,sphere,ring;
        readonly Material template;
        readonly Dictionary<uint,Material> materials=new Dictionary<uint,Material>();
        readonly List<Mesh> combined=new List<Mesh>();
        public int MaterialCount=>materials.Count;
        public GeometryFactory(Material source){template=source?source:Resources.Load<Material>("HouseholdTemplate");}
        public static Transform Group(string name,Transform parent,Vector3 point=default)
        {
            var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=point;return t;
        }
        public GameObject Box(string name,Transform parent,Vector3 p,Vector3 size,Color color)=>Shape(name,parent,p,size,color,Cube());
        public GameObject Cylinder(string name,Transform parent,Vector3 p,Vector3 size,Color color)=>Shape(name,parent,p,size,color,CylinderMesh());
        public GameObject Sphere(string name,Transform parent,Vector3 p,Vector3 size,Color color)=>Shape(name,parent,p,size,color,SphereMesh());
        public GameObject Ring(string name,Transform parent,Vector3 p,Vector3 size,Color color)=>Shape(name,parent,p,size,color,RingMesh());
        GameObject Shape(string name,Transform parent,Vector3 p,Vector3 scale,Color color,Mesh mesh)
        {
            var t=Group(name,parent,p);t.localScale=scale;t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=t.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=Material(color);renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;return t.gameObject;
        }
        Material Material(Color color)
        {
            Color32 c=color;uint key=(uint)(c.r<<24|c.g<<16|c.b<<8|c.a);
            if(materials.TryGetValue(key,out var material))return material;
            material=template?new Material(template):new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name="Household placeholder "+key.ToString("x8");material.color=color;material.enableInstancing=true;material.SetFloat("_Smoothness",.12f);materials.Add(key,material);return material;
        }
        public void Wire(string name,Transform parent,Vector3[] points,float radius,Color color)
        {
            for(int i=1;i<points.Length;i++){Vector3 delta=points[i]-points[i-1];var g=Cylinder(name,parent,(points[i]+points[i-1])*.5f,new Vector3(radius*2,delta.magnitude,radius*2),color);g.transform.localRotation=Quaternion.FromToRotation(Vector3.up,delta.normalized);}
        }
        // Only rigid subassemblies: animated bones and changeable bedding/food remain separate.
        public void Combine(Transform root)
        {
            var groups=new Dictionary<Material,List<CombineInstance>>();var sources=root.GetComponentsInChildren<MeshFilter>();
            foreach(var f in sources){var r=f.GetComponent<MeshRenderer>();if(!r||!r.enabled)continue;var m=r.sharedMaterial;if(!groups.TryGetValue(m,out var list)){list=new List<CombineInstance>();groups.Add(m,list);}list.Add(new CombineInstance{mesh=f.sharedMesh,transform=root.worldToLocalMatrix*f.transform.localToWorldMatrix});r.enabled=false;}
            foreach(var pair in groups){var mesh=new Mesh{name="Combined household detail"};mesh.CombineMeshes(pair.Value.ToArray(),true,true);combined.Add(mesh);var node=Group(pair.Key.name,root);node.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=node.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=pair.Key;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;}
        }
        public static void Release(Object value){if(!value)return;if(Application.isPlaying)Object.Destroy(value);else Object.DestroyImmediate(value);}
        public void Dispose(){foreach(var m in materials.Values)Release(m);foreach(var m in combined)Release(m);materials.Clear();combined.Clear();}
        static Mesh Finish(string name,List<Vector3> vertices,List<int> triangles,List<Vector3> normals=null)
        {
            var m=new Mesh{name=name,hideFlags=HideFlags.DontSave};m.SetVertices(vertices);m.SetTriangles(triangles,0);if(normals!=null)m.SetNormals(normals);else m.RecalculateNormals();m.RecalculateBounds();return m;
        }
        static Mesh Cube()
        {
            if(cube)return cube;var v=new List<Vector3>();var t=new List<int>();var n=new List<Vector3>();
            foreach(var normal in new[]{Vector3.up,Vector3.down,Vector3.right,Vector3.left,Vector3.forward,Vector3.back}){
                Vector3 u=Mathf.Abs(normal.y)>.5f?Vector3.right:Vector3.up,b=Vector3.Cross(normal,u);int start=v.Count;
                foreach(var corner in new[]{-u-b,u-b,u+b,-u+b}){v.Add((normal+corner)*.5f);n.Add(normal);}t.AddRange(new[]{start,start+1,start+2,start,start+2,start+3});
            }return cube=Finish("Procedural box",v,t,n);
        }
        static Mesh CylinderMesh()
        {
            if(cylinder)return cylinder;const int sides=12;var v=new List<Vector3>();var t=new List<int>();
            for(int i=0;i<=sides;i++){float a=i*2*Mathf.PI/sides;v.Add(new Vector3(Mathf.Cos(a)*.5f,-.5f,Mathf.Sin(a)*.5f));v.Add(new Vector3(Mathf.Cos(a)*.5f,.5f,Mathf.Sin(a)*.5f));}
            int bottom=v.Count;v.Add(Vector3.down*.5f);int top=v.Count;v.Add(Vector3.up*.5f);
            for(int i=0;i<sides;i++){int a=i*2,b=a+2;t.AddRange(new[]{a,a+1,b,b,a+1,b+1,bottom,a,b,top,b+1,a+1});}return cylinder=Finish("Twelve sided cylinder",v,t);
        }
        static Mesh SphereMesh()
        {
            if(sphere)return sphere;const int rows=6,columns=10;var v=new List<Vector3>();var t=new List<int>();var n=new List<Vector3>();
            for(int y=0;y<=rows;y++)for(int x=0;x<=columns;x++){float p=y*Mathf.PI/rows,a=x*2*Mathf.PI/columns;var point=new Vector3(Mathf.Sin(p)*Mathf.Cos(a),Mathf.Cos(p),Mathf.Sin(p)*Mathf.Sin(a));v.Add(point*.5f);n.Add(point);}
            for(int y=0;y<rows;y++)for(int x=0;x<columns;x++){int a=y*(columns+1)+x,b=a+columns+1;t.AddRange(new[]{a,a+1,b,a+1,b+1,b});}return sphere=Finish("Low polygon rounded joint",v,t,n);
        }
        static Mesh RingMesh()
        {
            if(ring)return ring;const int sides=16,tube=5;var v=new List<Vector3>();var t=new List<int>();var n=new List<Vector3>();
            for(int i=0;i<=sides;i++)for(int j=0;j<=tube;j++){float a=i*2*Mathf.PI/sides,b=j*2*Mathf.PI/tube;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));var normal=radial*Mathf.Cos(b)+Vector3.up*Mathf.Sin(b);v.Add(radial*.34f+normal*.12f);n.Add(normal);}
            for(int i=0;i<sides;i++)for(int j=0;j<tube;j++){int a=i*(tube+1)+j,b=a+tube+1;t.AddRange(new[]{a,a+1,b,a+1,b+1,b});}return ring=Finish("Hollow ring",v,t,n);
        }
    }
}
