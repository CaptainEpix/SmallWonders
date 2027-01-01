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
    public static class B21Build
    {
        public static object Configure()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode first");
            SettlementBuild.ConfigureAndroid();PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.spaceprogram.smallwonders.b21");PlayerSettings.Android.bundleVersionCode=210;PlayerSettings.bundleVersion="0.3.1";
            var desktop=XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Standalone);desktop.InitManagerOnStart=false;EditorUtility.SetDirty(desktop);
            Directory.CreateDirectory("Assets/SmallWonders/Content/Resources");const string template="Assets/SmallWonders/Content/Resources/HouseholdTemplate.mat";
            if(!AssetDatabase.LoadAssetAtPath<Material>(template)){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(m,template);}
            AssetDatabase.SaveAssets();return SettlementBuild.ReadConfiguration();
        }
        public static void BuildPointing()=>BuildNative("com.spaceprogram.smallwonders.c02a");
        public static void BuildVelunu()=>BuildNative("com.spaceprogram.smallwonders.v01");
        public static void BuildLocomotion()=>BuildNative("com.spaceprogram.smallwonders.v03");
        public static void BuildExpression()=>BuildNative("com.spaceprogram.smallwonders.v04");
        public static void BuildPopulation()=>BuildNative("com.spaceprogram.smallwonders.v02");
        static void BuildNative(string packageName)
        {
            Configure();
            var config=ByteDance.PICO.XR.PXR_ProjectSetting.GetProjectConfig();
            config.handTrackingSupportType=ByteDance.PICO.XR.HandTrackingSupport.ControllersAndHands;
            EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,packageName);
            PlayerSettings.Android.bundleVersionCode=220;PlayerSettings.bundleVersion="0.4.0";
            Build(BuildTarget.Android,SettlementBuild.PicoScene,".apk");
        }
        public static void BuildDesktop(){Build(BuildTarget.StandaloneWindows64,SettlementBuild.DesktopScene,".exe");}
        public static void BuildAndroid(){Configure();Build(BuildTarget.Android,SettlementBuild.PicoScene,".apk");}
        static void Build(BuildTarget target,string scene,string extension)
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-buildOutput");if(index<0||index+1>=args.Length)throw new BuildFailedException("Unity CLI must supply -buildOutput");
            string path=Path.GetFullPath(args[index+1]);if(!path.EndsWith(extension,StringComparison.OrdinalIgnoreCase)||!path.Contains("B21"))throw new BuildFailedException("Use a new B21 output path; accepted references are protected");
            Directory.CreateDirectory(Path.GetDirectoryName(path));var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{target=target,scenes=new[]{scene},locationPathName=path,options=BuildOptions.Development|BuildOptions.DetailedBuildReport});
            File.WriteAllText(path+".build.json",JsonUtility.ToJson(new Evidence{editor=Application.unityVersion,core=Simulation.CoreVersion,target=target.ToString(),scene=scene,path=path,result=result.summary.result.ToString(),errors=result.summary.totalErrors,warnings=result.summary.totalWarnings,bytes=result.summary.totalSize,seconds=result.summary.totalTime.TotalSeconds},true));
            if(result.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("B21 build failed");
        }
        [Serializable] sealed class Evidence {public string editor,core,target,scene,path,result;public int errors,warnings;public ulong bytes;public double seconds;}
    }
}
