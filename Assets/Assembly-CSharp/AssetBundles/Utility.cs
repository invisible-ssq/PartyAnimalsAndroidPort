using System;
using UnityEngine;

namespace AssetBundles;

public class Utility
{
	public const string kAssetBundlesOutputPath = "AssetBundles";

	public static string GetPlatformName()
	{
		return GetPlatformForAssetBundles(Application.platform);
	}

	private static string GetPlatformForAssetBundles(RuntimePlatform platform)
	{
		return platform switch
		{
			RuntimePlatform.Android => "Android", 
			RuntimePlatform.IPhonePlayer => "iOS", 
			RuntimePlatform.WebGLPlayer => "WebGL", 
			RuntimePlatform.WindowsPlayer => "Windows", 
			RuntimePlatform.OSXPlayer => "OSX", 
			RuntimePlatform.LinuxPlayer => "Linux", 
			RuntimePlatform.PS4 => "PS4", 
			RuntimePlatform.XboxOne => "XboxOne", 
			RuntimePlatform.Switch => "Switch", 
			_ => throw new Exception($"Undefined platform:{platform}"), 
		};
	}
}
