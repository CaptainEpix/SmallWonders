using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace SmallWonders.Desktop.Editor
{
    public static class LabProject
    {
        [MenuItem("Small Wonders/Create B0 Laboratory")]
        public static void Create()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("Lab Camera").AddComponent<Camera>(); camera.tag="MainCamera"; camera.transform.position=new Vector3(8,15,-10);camera.transform.LookAt(new Vector3(8,0,6));camera.orthographic=true;camera.orthographicSize=9;camera.backgroundColor=new Color(.1f,.14f,.18f);camera.clearFlags=CameraClearFlags.SolidColor;
            camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
            var light=new GameObject("Daylight").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.6f;light.transform.rotation=Quaternion.Euler(50,-30,0); RenderSettings.ambientLight=new Color(.6f,.65f,.7f);
            Primitive("Habitat",PrimitiveType.Cube,new Vector3(7.5f,-.15f,5.5f),new Vector3(16,.3f,12),new Color(.22f,.31f,.3f));
            for(int i=0;i<4;i++){var b=Primitive(new[]{"Pip","Tern","Moss","Wren"}[i],PrimitiveType.Capsule,new Vector3(5+i*2,.6f,5),new Vector3(.45f,.55f,.45f),Color.HSVToRGB(i*.23f,.55f,.85f));Primitive("Head",PrimitiveType.Sphere,new Vector3(5+i*2,1.25f,5),Vector3.one*.5f,Color.HSVToRGB(i*.23f,.3f,1)).transform.SetParent(b.transform,true);}
            new GameObject("Laboratory").AddComponent<BootstrapLab>();
            Directory.CreateDirectory("Assets/SmallWonders/Scenes"); EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(),"Assets/SmallWonders/Scenes/Laboratory.unity");
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/SmallWonders/Scenes/Laboratory.unity",true)}; PlayerSettings.companyName="SpaceProgram";PlayerSettings.productName="Small Wonders Laboratory";PlayerSettings.runInBackground=true;
            AssetDatabase.SaveAssets();
        }
        public static GameObject Primitive(string name,PrimitiveType type,Vector3 pos,Vector3 scale,Color color) { var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.position=pos;g.transform.localScale=scale;Directory.CreateDirectory("Assets/SmallWonders/Desktop/Materials");string path="Assets/SmallWonders/Desktop/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=color;AssetDatabase.CreateAsset(m,path);}g.GetComponent<Renderer>().sharedMaterial=m;return g; }
        [MenuItem("Small Wonders/Create B1 Laboratory")]
        public static void CreateBehaviorLab()
        {
            Create();foreach(string name in new[]{"Pip","Tern","Moss","Wren"})Object.DestroyImmediate(GameObject.Find(name));var old=GameObject.Find("Laboratory").GetComponent<BootstrapLab>();Object.DestroyImmediate(old);GameObject.Find("Laboratory").AddComponent<DesktopLab>();
            var c=Camera.main;c.rect=new Rect(.18f,.07f,.52f,.82f);c.transform.position=new Vector3(7.5f,18,-4);c.transform.LookAt(new Vector3(7.5f,0,5.5f));c.orthographicSize=8.8f;
            for(int i=0;i<4;i++)Primitive("Rest space "+(i+1),PrimitiveType.Cube,new Vector3(4+i,.08f,1),new Vector3(.7f,.12f,.9f),new Color(.53f,.36f,.27f));
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());AssetDatabase.SaveAssets();
        }
        public static void Build() { var r=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"Builds/Desktop/SmallWonders.exe",BuildTarget.StandaloneWindows64,BuildOptions.Development); if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("Desktop build failed: "+r.summary.result); }
    }
}
