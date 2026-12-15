using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEditor.XR.Management;
using UnityEngine;
using SmallWonders.Core;
namespace SmallWonders.Spatial.Editor
{
    public static class B11Build
    {
        public static object Configure()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode first");
            SettlementBuild.ConfigureAndroid();PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.spaceprogram.smallwonders.b11");PlayerSettings.Android.bundleVersionCode=110;PlayerSettings.bundleVersion="0.2.0";
            var desktop=XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Standalone);desktop.InitManagerOnStart=false;EditorUtility.SetDirty(desktop);
            Directory.CreateDirectory("Assets/SmallWonders/Content/Resources");const string template="Assets/SmallWonders/Content/Resources/HouseholdTemplate.mat";
            if(!AssetDatabase.LoadAssetAtPath<Material>(template)){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(m,template);}
            AssetDatabase.SaveAssets();return SettlementBuild.ReadConfiguration();
        }
        public static object UpdateScenes()
        {
            if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Stop Play and save scene first");
            var scene=EditorSceneManager.OpenScene(SettlementBuild.DesktopScene);
            foreach(var root in scene.GetRootGameObjects())if(root.name.StartsWith("Rest space",StringComparison.Ordinal))Undo.DestroyObjectImmediate(root);
            EditorSceneManager.SaveScene(scene);
            scene=EditorSceneManager.OpenScene(SettlementBuild.PicoScene);var runtime=UnityEngine.Object.FindFirstObjectByType<SettlementRuntime>();Undo.RecordObject(runtime,"B1.1 clean observation defaults");runtime.calibration.labels=false;runtime.calibration.frame=false;runtime.calibration.diagnostics=false;EditorUtility.SetDirty(runtime);EditorSceneManager.SaveScene(scene);
            return new{core=Simulation.CoreVersion,desktop=SettlementBuild.DesktopScene,pico=SettlementBuild.PicoScene,heightCm=runtime.calibration.StandingHeightMetres*100};
        }
        public static void BuildDesktop(){Build(BuildTarget.StandaloneWindows64,SettlementBuild.DesktopScene,".exe");}
        public static void BuildAndroid(){Configure();Build(BuildTarget.Android,SettlementBuild.PicoScene,".apk");}
        static void Build(BuildTarget target,string scene,string extension)
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-buildOutput");if(index<0||index+1>=args.Length)throw new BuildFailedException("Unity CLI must supply -buildOutput");
            string path=Path.GetFullPath(args[index+1]);if(!path.EndsWith(extension,StringComparison.OrdinalIgnoreCase)||!path.Contains("B11"))throw new BuildFailedException("Use a new B11 output path; accepted references are protected");
            Directory.CreateDirectory(Path.GetDirectoryName(path));var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{target=target,scenes=new[]{scene},locationPathName=path,options=BuildOptions.Development|BuildOptions.DetailedBuildReport});
            File.WriteAllText(path+".build.json",JsonUtility.ToJson(new Evidence{editor=Application.unityVersion,core=Simulation.CoreVersion,target=target.ToString(),scene=scene,path=path,result=result.summary.result.ToString(),errors=result.summary.totalErrors,warnings=result.summary.totalWarnings,bytes=result.summary.totalSize,seconds=result.summary.totalTime.TotalSeconds},true));
            if(result.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("B1.1 build failed");
        }
        [Serializable] sealed class Evidence {public string editor,core,target,scene,path,result;public int errors,warnings;public ulong bytes;public double seconds;}
    }
}
