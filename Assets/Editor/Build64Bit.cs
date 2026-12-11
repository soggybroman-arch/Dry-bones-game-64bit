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
}
