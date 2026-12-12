using UnityEditor;
using UnityEngine;
#if UNITY_2021_2_OR_NEWER
using UnityEditor.Build;
#endif

// Makes the Android build 64-bit so it installs on new phones.
// Unity Build Automation: set "Pre-Export Method Name" to Build64Bit.PreExport
public static class Build64Bit
{
    [MenuItem("Build/Set 64-bit Android settings")]
    public static void PreExport()
    {
#if UNITY_2021_2_OR_NEWER
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.drybonex.BowserxPeachSuperstarSextingv2");
#else
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.drybonex.BowserxPeachSuperstarSextingv2");
#endif
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.Android.bundleVersionCode = 2;
        EditorUserBuildSettings.buildAppBundle = false;
        Debug.Log("64-bit Android settings applied");
    }

    [MenuItem("Build/Build 64-bit APK")]
    public static void BuildApk()
    {
        PreExport();
        // AssetRipper exports LightingData as text, which Unity cannot load; remove it so builds are clean.
        AssetDatabase.DeleteAsset("Assets/Scenes/Title Screen 2/LightingData.asset");
        AssetDatabase.DeleteAsset("Assets/Scenes/game and phone moddable/LightingData.asset");
        AssetDatabase.Refresh();
        var scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, x => x.path);
        var report = BuildPipeline.BuildPlayer(scenes, "Build/game-64bit.apk", BuildTarget.Android, BuildOptions.None);
        Debug.Log("Build result: " + report.summary.result);
        if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
    }
}
