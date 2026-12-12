using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Management;
using Unity.XR.CoreUtils;
using ByteDance.PICO.XR;

namespace SmallWonders.Spatial.Editor
{
    public static class SettlementBuild
    {
        public const string PicoScene="Assets/SmallWonders/Scenes/PicoSettlement.unity";
        public const string DesktopScene="Assets/SmallWonders/Scenes/Laboratory.unity";
        const string XrAssets="Assets/SmallWonders/Spatial/Platform/XR/";
        public static object ConfigureAndroid()
        {
            var settings=AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(XrAssets+"XRGeneralSettingsPerBuildTarget.asset");
            if(!settings)throw new BuildFailedException("Import the verified reference XR settings first");
            EditorBuildSettings.AddConfigObject("com.unity.xr.management.loader_settings",settings,true);
            var pico=AssetDatabase.LoadAssetAtPath<PXR_Settings>(XrAssets+"Settings/PXR_Settings.asset");
            EditorBuildSettings.AddConfigObject("ByteDance.PICO.XR.Settings",pico,true);
            var desktop=settings.SettingsForBuildTarget(BuildTargetGroup.Standalone);if(desktop){desktop.InitManagerOnStart=false;EditorUtility.SetDirty(desktop);}
            var android=settings.SettingsForBuildTarget(BuildTargetGroup.Android);android.InitManagerOnStart=true;EditorUtility.SetDirty(android);EditorUtility.SetDirty(settings);
            // SDK launch support declaration: avoid OS controller-pairing gate. No hand input components.
            var config=PXR_ProjectSetting.GetProjectConfig();config.videoSeeThrough=true;config.isSpatialAdapter=false;config.handTracking=true;config.handTrackingSupportType=HandTrackingSupport.HandsOnly;EditorUtility.SetDirty(config);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.spaceprogram.smallwonders");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel29;PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevel36;PlayerSettings.Android.bundleVersionCode=12;
            PlayerSettings.Android.applicationEntry=AndroidApplicationEntry.Activity;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.OpenGLES3});
            PlayerSettings.bundleVersion="0.1.2";PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;PlayerSettings.runInBackground=true;
            EditorUserBuildSettings.buildAppBundle=false;EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
            AssetDatabase.SaveAssets();return ReadConfiguration();
        }
        public static object ReadConfiguration()
        {
            var a=XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
            var d=XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Standalone);
            var config=PXR_ProjectSetting.GetProjectConfig();
            return new{editor=Application.unityVersion,activeTarget=EditorUserBuildSettings.activeBuildTarget.ToString(),androidId=PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android),androidBackend=PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android).ToString(),architecture=PlayerSettings.Android.targetArchitectures.ToString(),desktopBackend=PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone).ToString(),desktopXr=d?.InitManagerOnStart??false,androidXr=a?.InitManagerOnStart??false,loaders=a?.Manager?.activeLoaders.Select(l=>l.GetType().FullName).ToArray(),passthrough=config.videoSeeThrough,spatial=config.isSpatialAdapter,hands=config.handTracking,picoScene=PicoScene,desktopScene=DesktopScene};
        }
        [MenuItem("Small Wonders/B1.2/Create PICO settlement")]
        public static object CreateScene()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before authoring");
            if(EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Save current scene first");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var originObject=new GameObject("Settlement XR Origin");Undo.RegisterCreatedObjectUndo(originObject,"B1.2 XR scene");var origin=originObject.AddComponent<XROrigin>();
            var offset=new GameObject("Camera Offset");offset.transform.SetParent(originObject.transform,false);origin.CameraFloorOffsetObject=offset;origin.RequestedTrackingOriginMode=XROrigin.TrackingOriginMode.Floor;origin.CameraYOffset=0;
            var cameraObject=new GameObject("PICO Main Camera");cameraObject.transform.SetParent(offset.transform,false);cameraObject.tag="MainCamera";var camera=cameraObject.AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.clear;camera.nearClipPlane=.02f;camera.farClipPlane=50;camera.allowHDR=false;camera.stereoTargetEye=StereoTargetEyeMask.Both;cameraObject.AddComponent<AudioListener>();
            var cameraData=cameraObject.AddComponent<UniversalAdditionalCameraData>();cameraData.renderPostProcessing=false;cameraData.requiresColorTexture=false;
            var driver=cameraObject.AddComponent<TrackedPoseDriver>();driver.positionInput=new InputActionProperty(new InputAction("Head position",InputActionType.Value,"<XRHMD>/centerEyePosition",expectedControlType:"Vector3"));driver.rotationInput=new InputActionProperty(new InputAction("Head rotation",InputActionType.Value,"<XRHMD>/centerEyeRotation",expectedControlType:"Quaternion"));driver.trackingStateInput=new InputActionProperty(new InputAction("Head tracking state",InputActionType.Value,"<XRHMD>/trackingState",expectedControlType:"Integer"));origin.Camera=camera;
            var manager=originObject.AddComponent<PXR_Manager>();manager.openMRC=false;
            var game=new GameObject("Authoritative Small Wonders B1");var runtime=game.AddComponent<SettlementRuntime>();var presenter=game.AddComponent<SettlementPresenter>();runtime.presenter=presenter;runtime.eye=camera;
            runtime.habitat=new GameObject("Manually calibrated bedroom habitat").transform;runtime.habitat.SetParent(game.transform,false);
            Directory.CreateDirectory("Assets/SmallWonders/Spatial/Materials");const string materialPath="Assets/SmallWonders/Spatial/Materials/SettlementTemplate.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Lit"));material.SetFloat("_Smoothness",.2f);AssetDatabase.CreateAsset(material,materialPath);}presenter.materialTemplate=material;presenter.labelFont=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var light=new GameObject("Settlement soft daylight").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.1f;light.shadows=LightShadows.None;light.transform.rotation=Quaternion.Euler(50,-25,0);RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.65f,.7f,.75f);RenderSettings.skybox=null;
            EditorUtility.SetDirty(runtime);EditorUtility.SetDirty(presenter);EditorSceneManager.SaveScene(scene,PicoScene);AssetDatabase.SaveAssets();
            return new{scene=PicoScene,activeCameras=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Camera>()).Count(c=>c.enabled),standingHeightCm=runtime.calibration.StandingHeightMetres*100,calibration=JsonUtility.ToJson(runtime.calibration)};
        }
        public static void BuildAndroid()
        {
            ConfigureAndroid();Build(BuildTarget.Android,PicoScene,Output(".apk"));
        }
        public static void BuildDesktop()
        {
            var d=XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Standalone);if(d){d.InitManagerOnStart=false;EditorUtility.SetDirty(d);AssetDatabase.SaveAssets();}
            if(PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone)!=ScriptingImplementation.Mono2x)throw new BuildFailedException("Preserve desktop Mono backend");
            Build(BuildTarget.StandaloneWindows64,DesktopScene,Output(".exe"));
        }
        static string Output(string extension)
        {
            var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-buildOutput");if(i<0||i+1>=args.Length)throw new BuildFailedException("Unity CLI must supply -buildOutput");string path=Path.GetFullPath(args[i+1]);if(!path.EndsWith(extension,StringComparison.OrdinalIgnoreCase))throw new BuildFailedException("Unexpected output extension");return path;
        }
        static void Build(BuildTarget target,string scene,string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{target=target,scenes=new[]{scene},locationPathName=path,options=BuildOptions.Development|BuildOptions.DetailedBuildReport});
            File.WriteAllText(path+".build.json",JsonUtility.ToJson(new BuildEvidence{editor=Application.unityVersion,target=target.ToString(),scene=scene,path=path,result=result.summary.result.ToString(),errors=result.summary.totalErrors,warnings=result.summary.totalWarnings,bytes=result.summary.totalSize,seconds=result.summary.totalTime.TotalSeconds},true));
            if(result.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("B1.2 build failed: "+result.summary.result);
        }
        [Serializable] sealed class BuildEvidence { public string editor,target,scene,path,result;public int errors,warnings;public ulong bytes;public double seconds; }
    }
}
