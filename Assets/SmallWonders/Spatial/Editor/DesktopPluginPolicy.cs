using UnityEditor;
using UnityEngine;

namespace SmallWonders.Spatial.Editor
{
    // The vendor desktop-preview DLL references UnityEditor.CoreModule. It belongs
    // in the Editor, not in our Windows laboratory player. Android uses another DLL.
    public sealed class DesktopPluginPolicy : AssetPostprocessor
    {
        const string PreviewDll="Packages/com.bytedance.pico.spatialadapter/Scripts/Standalone/ByteDance.PICO.SpatialAdapter.Runtime.dll";
        void OnPreprocessAsset()
        {
            if(assetPath==PreviewDll && assetImporter is PluginImporter plugin)
                plugin.SetCompatibleWithPlatform(BuildTarget.StandaloneWindows64,false);
        }
        [InitializeOnLoadMethod] static void Schedule(){EditorApplication.delayCall+=Apply;}
        static void Apply(){Configure();}
        public static object Configure()
        {
            var plugin=AssetImporter.GetAtPath(PreviewDll) as PluginImporter;
            if(!plugin)return new{found=false};
            bool changed=plugin.GetCompatibleWithPlatform(BuildTarget.StandaloneWindows64);
            if(changed){plugin.SetCompatibleWithPlatform(BuildTarget.StandaloneWindows64,false);plugin.SaveAndReimport();Debug.Log("SW_B12 excluded Editor-only PICO preview DLL from Windows player; Editor/Android unchanged");}
            return new{found=true,changed,windows64=plugin.GetCompatibleWithPlatform(BuildTarget.StandaloneWindows64),editor=plugin.GetCompatibleWithEditor(),android=plugin.GetCompatibleWithPlatform(BuildTarget.Android)};
        }
    }
}
