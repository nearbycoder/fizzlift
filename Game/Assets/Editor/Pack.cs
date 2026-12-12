using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Pack
{
    const string Scene = "Assets/Fizzlift.unity";
    [MenuItem("Fizzlift/Prepare")]
    public static void Prepare()
    {
        PlayerSettings.companyName = "Nearby";
        PlayerSettings.productName = "Fizzlift";
        PlayerSettings.bundleVersion = "1.4.0";
        PlayerSettings.Android.bundleVersionCode = 5;
        PlayerSettings.iOS.buildNumber = "5";
        PlayerSettings.defaultScreenWidth = 1440;
        PlayerSettings.defaultScreenHeight = 900;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.colorSpace = ColorSpace.Gamma;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.WebGL.template = "PROJECT:Fizzlift";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        foreach (var platform in new[] { NamedBuildTarget.Standalone, NamedBuildTarget.Android,
                                         NamedBuildTarget.iOS })
            PlayerSettings.SetApplicationIdentifier(platform, "com.nearbycoder.fizzlift");
        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Icon.png");
        if (icon)
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        if (!File.Exists(Scene))
            EditorSceneManager.SaveScene(
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single), Scene);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
        AssetDatabase.SaveAssets();
    }
    public static void Proof() => Build(BuildTarget.StandaloneOSX, "Proof/Fizzlift.app");
    public static void Mac() => Build(BuildTarget.StandaloneOSX, "Mac/Fizzlift.app");
    public static void Linux() => Build(BuildTarget.StandaloneLinux64, "Linux/Fizzlift.x86_64");
    public static void Windows() => Build(BuildTarget.StandaloneWindows64, "Windows/Fizzlift.exe");
    public static void Web() => Build(BuildTarget.WebGL, "Web");
    public static void Android() => Build(BuildTarget.Android, "Android/Fizzlift.apk");
    public static void IOS() => Build(BuildTarget.iOS, "iOS");
    static void Build(BuildTarget target, string path)
    {
        Prepare();
        string dir = Path.GetFullPath("../Builds/" + path);
        Directory.CreateDirectory(Path.GetDirectoryName(dir));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { Scene }, locationPathName = dir, target = target,
            // Keep WebGL's serialized data and stripped WebAssembly in sync across target switches.
            options = target == BuildTarget.WebGL ? BuildOptions.CleanBuildCache : BuildOptions.None,
            extraScriptingDefines = path.StartsWith("Proof") ? new[] { "FIZZ_PROOF" } : new string[0]
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Failed to build " + target);
        if (target == BuildTarget.WebGL)
        {
            File.Copy("Assets/Resources/Icon.png", Path.Combine(dir, "icon.png"), true);
            File.Copy("Assets/Resources/Stops.png", Path.Combine(dir, "stops.png"), true);
            foreach (string file in new[] { "Display.ttf", "Heavy.ttf", "OFL.txt" })
                File.Copy("Assets/Resources/Type/" + file, Path.Combine(dir, file), true);
        }
        Debug.Log("Packed " + target + " " + report.summary.totalSize);
    }
}
