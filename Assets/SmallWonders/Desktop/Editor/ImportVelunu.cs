using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace SmallWonders.Editor
{
    // Bake the pinned CE09 adult data once. No source payload or decoder in the player.
    public static class ImportVelunu
    {
        const string Folder = "Assets/SmallWonders/Content/Resources/Velunu/";
#pragma warning disable CS0649 // JsonUtility fields
        [Serializable] class Pack { public string[] names; public int[] parents; public float[] pivots; public MotionData[] clips; public Adult[] adults; }
        [Serializable] class MotionData { public int frames; public float duration; public string matrices; }
        [Serializable] class Adult { public Part[] parts; }
        [Serializable] class Part { public string v,n,j,w,f,c; public float[] tint; }
#pragma warning restore CS0649

        public static void Run()
        {
            var pack = JsonUtility.FromJson<Pack>(File.ReadAllText("Evidence/Raw/D09/adults.json"));
            if (Directory.Exists(Folder)) throw new IOException("Use an empty destination for private Velunu assets");
            Directory.CreateDirectory(Folder);
            AssetDatabase.Refresh();
            var controller = AnimatorController.CreateAnimatorControllerAtPath(Folder+"Adult.controller");
            var root = new GameObject("Adult");
            try
            {
                var bones = new Transform[pack.names.Length];
                for (int i=0; i<bones.Length; i++)
                {
                    var t = bones[i] = new GameObject(pack.names[i]).transform;
                    t.SetParent(pack.parents[i]<0 ? root.transform : bones[pack.parents[i]], false);
                    t.position = Point(pack.pivots, i);
                }
                BakeClip(pack, bones, controller, 0, "Idle");
                BakeClip(pack, bones, controller, 1, "Walk");
                var animator = root.AddComponent<Animator>();
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
                var skin = root.AddComponent<SkinnedMeshRenderer>();
                skin.bones = bones;
                skin.quality = SkinQuality.Bone4;
                skin.shadowCastingMode = ShadowCastingMode.Off;
                skin.receiveShadows = false;
                for (int i=0; i<pack.adults.Length; i++)
                {
                    string path = Folder+"Adult"+(i+1);
                    BakeMesh(pack.adults[i], bones, skin, path);
                    PrefabUtility.SaveAsPrefabAsset(root, path+".prefab", out bool saved);
                    if (!saved) throw new IOException(path);
                }
                AssetDatabase.SaveAssets();
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        static T[] Decode<T>(string data, int size)
        {
            var bytes = Convert.FromBase64String(data);
            var result = new T[bytes.Length/size];
            Buffer.BlockCopy(bytes,0,result,0,bytes.Length);
            return result;
        }

        // CE09 is +Y up, +Z front, anatomical left +X. Mirror X into Unity.
        static Vector3 Point(float[] v,int i) => new Vector3(-v[3*i],v[3*i+1],v[3*i+2]);

        static void BakeMesh(Adult adult, Transform[] bones, SkinnedMeshRenderer skin, string path)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var weights = new List<BoneWeight>();
            var indices = new List<int>();
            var uv = new List<Vector2>();
            // Source has region tints and up to four vertex shades per part, no diffuse bitmap.
            var atlas = new Texture2D(4,adult.parts.Length,TextureFormat.RGBA32,false);
            atlas.wrapMode = TextureWrapMode.Clamp;
            for (int row=0; row<adult.parts.Length; row++)
            {
                var p = adult.parts[row];
                var v = Decode<float>(p.v,4);
                var n = Decode<float>(p.n,4);
                var j = Decode<ushort>(p.j,2);
                var w = Decode<float>(p.w,4);
                var colors = string.IsNullOrEmpty(p.c) ? null : Decode<float>(p.c,4);
                var shades = new List<Color>();
                int start = vertices.Count;
                foreach (int index in Decode<int>(p.f,4)) indices.Add(start+index);
                for (int i=0; i<v.Length/3; i++)
                {
                    vertices.Add(Point(v,i));
                    normals.Add(Point(n,i));
                    int k = 4*i;
                    weights.Add(new BoneWeight {
                        boneIndex0=j[k],boneIndex1=j[k+1],boneIndex2=j[k+2],boneIndex3=j[k+3],
                        weight0=w[k],weight1=w[k+1],weight2=w[k+2],weight3=w[k+3] });
                    var color = new Color(p.tint[0],p.tint[1],p.tint[2]);
                    if (colors!=null) color *= new Color(colors[3*i],colors[3*i+1],colors[3*i+2]);
                    if (!shades.Contains(color)) shades.Add(color);
                    if (shades.Count>atlas.width) throw new InvalidDataException("Too many vertex shades");
                    uv.Add(new Vector2((shades.IndexOf(color)+.5f)/atlas.width,(row+.5f)/atlas.height));
                }
                for (int col=0; col<atlas.width; col++) atlas.SetPixel(col,row,shades[Math.Min(col,shades.Count-1)]);
            }
            atlas.Apply(false,true);
            AssetDatabase.CreateAsset(atlas,path+"Palette.asset");
            var material = new Material(Resources.Load<Material>("HouseholdTemplate"));
            material.SetTexture("_BaseMap",atlas);
            material.SetFloat("_Cull",0); // open clothing and ocular surfaces
            AssetDatabase.CreateAsset(material,path+".mat");
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(indices,0);
            mesh.boneWeights = weights.ToArray();
            mesh.bindposes = bones.Select(b=>b.worldToLocalMatrix).ToArray();
            mesh.RecalculateTangents();
            AssetDatabase.CreateAsset(mesh,path+".asset");
            skin.sharedMesh = mesh;
            skin.sharedMaterial = material;
            skin.localBounds = new Bounds(Vector3.up*.5f,new Vector3(1.2f,1.3f,1.2f));
            Debug.Log($"Velunu {path} vertices={vertices.Count} triangles={indices.Count/3} bounds={mesh.bounds}");
        }

        static void BakeClip(Pack pack, Transform[] bones, AnimatorController controller, int index, string name)
        {
            var src = pack.clips[index];
            var data = Decode<float>(src.matrices,4);
            var clip = new AnimationClip {name=name, frameRate=(src.frames-1)/src.duration};
            var mirror = Matrix4x4.Scale(new Vector3(-1,1,1));
            string[] fields = {"localPosition.x","localPosition.y","localPosition.z",
                               "localRotation.x","localRotation.y","localRotation.z","localRotation.w"};
            for (int i=0; i<bones.Length; i++)
            {
                var curves = fields.Select(_=>new AnimationCurve()).ToArray();
                for (int f=0; f<src.frames; f++)
                {
                    Matrix4x4 Pose(int joint)
                    {
                        var skin = new Matrix4x4();
                        for (int k=0; k<16; k++) skin[k]=data[(f*bones.Length+joint)*16+k];
                        return mirror*skin*mirror*bones[joint].localToWorldMatrix;
                    }
                    // Stored matrices map bind vertices to posed world positions.
                    int parent = pack.parents[i];
                    var local = parent<0 ? Pose(i) : Pose(parent).inverse*Pose(i);
                    var q = local.rotation;
                    float time = src.duration*f/(src.frames-1);
                    for (int k=0; k<7; k++) curves[k].AddKey(time,k<3 ? local[k,3] : q[k-3]);
                }
                string path = AnimationUtility.CalculateTransformPath(bones[i],bones[0].parent);
                for (int k=0; k<7; k++) clip.SetCurve(path,typeof(Transform),fields[k],curves[k]);
            }
            clip.EnsureQuaternionContinuity();
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip,settings);
            AssetDatabase.CreateAsset(clip,Folder+name+".anim");
            controller.AddMotion(clip);
        }
    }
}
