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
            Primitive("Habitat",PrimitiveType.Cube,new Vector3(7.5f,-.2f,5.5f),new Vector3(16,.3f,12),new Color(.22f,.31f,.3f));
            for(int i=0;i<4;i++){var b=Primitive(new[]{"Pip","Tern","Moss","Wren"}[i],PrimitiveType.Capsule,new Vector3(5+i*2,.6f,5),new Vector3(.45f,.55f,.45f),Color.HSVToRGB(i*.23f,.55f,.85f));Primitive("Head",PrimitiveType.Sphere,new Vector3(5+i*2,1.25f,5),Vector3.one*.5f,Color.HSVToRGB(i*.23f,.3f,1)).transform.SetParent(b.transform,true);}
            new GameObject("Laboratory").AddComponent<BootstrapLab>();
            Directory.CreateDirectory("Assets/SmallWonders/Scenes"); EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(),"Assets/SmallWonders/Scenes/Laboratory.unity");
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/SmallWonders/Scenes/Laboratory.unity",true)}; PlayerSettings.companyName="SpaceProgram";PlayerSettings.productName="Small Wonders Laboratory";PlayerSettings.runInBackground=true;
            AssetDatabase.SaveAssets();
        }
        public static GameObject Primitive(string name,PrimitiveType type,Vector3 pos,Vector3 scale,Color color) { var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.position=pos;g.transform.localScale=scale;var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=color;g.GetComponent<Renderer>().sharedMaterial=m;return g; }
        public static void Build() { var r=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"Builds/Desktop/SmallWonders.exe",BuildTarget.StandaloneWindows64,BuildOptions.Development); if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("Desktop build failed: "+r.summary.result); }
    }
}
