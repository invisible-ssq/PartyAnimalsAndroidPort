// Editor-only: forces Android + IL2CPP + ARM64. Excluded from the final APK.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class AndroidBuildSetup
{
	[InitializeOnLoadMethod]
	private static void ConfigureAndroidIL2CPP()
	{
		// Switch active target to Android
		if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
		{
			EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
		}
		// IL2CPP scripting backend
		EditorUserBuildSettings.androidBuildSubtarget = BuildSubtarget.Android.IL2CPP;
		// ARM64 only (Snapdragon 7 Gen 4 is arm64-only)
		EditorUserBuildSettings.androidTargetArch = BuildTarget.Android.ARM64;
		// Strip unused backend
		EditorUserBuildSettings.stripBackendCode = true;

		PlayerSettings.bundleVersion = "1.0";
		PlayerSettings.Android.targetSdk = AndroidSdkVersions.AndroidApiLevel33;
		PlayerSettings.Android.minSdk = AndroidSdkVersions.AndroidApiLevel24;

		Debug.Log("[AndroidBuildSetup] Android + IL2CPP + ARM64 configured");
	}
}
#endif
