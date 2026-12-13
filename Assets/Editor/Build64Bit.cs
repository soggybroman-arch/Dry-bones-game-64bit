using UnityEditor;
using UnityEngine;
#if UNITY_2021_2_OR_NEWER
using UnityEditor.Build;
#endif

// Makes the Android build 64-bit so it installs on new phones.
// Unity Build Automation: set "Pre-Export Method Name" to Build64Bit.PreExport
public static class Build64Bit
{
    // Raise this for each new build handed to the player, so the phone accepts it as an update.
    // The APK is written to Build/game-64bit-b<number>.apk, so earlier builds stay as a fallback.
    public const int BuildNumber = 8;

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
        PlayerSettings.productName = "PeachVSBowser";
        PlayerSettings.Android.bundleVersionCode = BuildNumber;
        // Tall phones (Fold cover screen is about 2.45:1) and foldables that change shape while running.
        PlayerSettings.Android.maxAspectRatio = 2.6f;
        var all = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        if (all != null && all.Length > 0)
        {
            var so = new SerializedObject(all[0]);
            var prop = so.FindProperty("androidResizableWindow");
            if (prop != null)
            {
                prop.boolValue = true;
                so.ApplyModifiedProperties();
            }
        }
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
        MakeTexturesUncompressed();
        var scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, x => x.path);
        var report = BuildPipeline.BuildPlayer(scenes, "Build/game-64bit-b" + BuildNumber + ".apk", BuildTarget.Android, BuildOptions.CompressWithLz4HC);
        Debug.Log("Build result: " + report.summary.result);
        if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
    }

    // The original game stored its textures uncompressed. The vector-art gradient atlases hold exact
    // data in their pixels, so compressing them gives wrong or missing colours.
    [MenuItem("Build/Make textures uncompressed")]
    public static void MakeTexturesUncompressed()
    {
        int changed = 0;
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti == null) continue;
                bool dirty = false;
                if (ti.textureCompression != TextureImporterCompression.Uncompressed)
                {
                    ti.textureCompression = TextureImporterCompression.Uncompressed;
                    dirty = true;
                }
                // Gradient atlases (linear textures) keep settings in fully transparent pixels.
                // "Alpha is transparency" overwrites those pixels, which turns gradient fills black.
                if (!ti.sRGBTexture && ti.alphaIsTransparency)
                {
                    ti.alphaIsTransparency = false;
                    dirty = true;
                }
                if (!dirty) continue;
                ti.SaveAndReimport();
                changed++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        Debug.Log("Textures set to uncompressed: " + changed);
    }
}
