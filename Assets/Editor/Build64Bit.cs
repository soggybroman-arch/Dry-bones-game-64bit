using UnityEditor;
using UnityEngine;

// Makes the Android build 64-bit so it installs on new phones.
// Unity Build Automation: set "Pre-Export Method Name" to Build64Bit.PreExport
public static class Build64Bit
{
    [MenuItem("Build/Set 64-bit Android settings")]
    public static void PreExport()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.drybonex.BowserxPeachSuperstarSextingv2");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel22;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.bundleVersionCode = 2;
        EditorUserBuildSettings.buildAppBundle = false;
        Debug.Log("64-bit Android settings applied");
    }

    [MenuItem("Build/Build 64-bit APK")]
    public static void BuildApk()
    {
        PreExport();
        var scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path);
        var report = BuildPipeline.BuildPlayer(scenes, "Build/game-64bit.apk", BuildTarget.Android, BuildOptions.None);
        Debug.Log("Build result: " + report.summary.result);
        if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
    }
}
