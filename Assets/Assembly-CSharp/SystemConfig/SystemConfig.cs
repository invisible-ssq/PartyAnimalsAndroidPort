using System;
using UnityEngine;

namespace SystemConfig;

public class SystemConfig : SingletonMonoBehaviour<SystemConfig>
{
	private const bool kIsUseIniFile = true;

	private static IniFilePrefs s_IniFilePrefs;

	private bool m_IsSavedInQuitting = false;

	protected override void Awake()
	{
		base.Awake();
		bool flag = true;
		s_IniFilePrefs = new IniFilePrefs(Application.persistentDataPath + "/config.ini");
		StartCoroutine(AutoCreateSingleton<VideoConfig>.singleton.Init());
		AutoCreateSingleton<DisplayConfig>.singleton.Init();
		AutoCreateSingleton<PlayerConfig>.singleton.Init();
		bool flag2 = false;
		if (GetBoolean("Resolution", "Resolution", defaultValue: false))
		{
			if (!Debug.isDebugBuild && (Screen.width < 1024 || Screen.height < 768))
			{
				flag2 = true;
			}
		}
		else
		{
			flag2 = true;
		}
		if (!flag2 && !Debug.isDebugBuild)
		{
			bool flag3 = false;
			for (int i = 0; i < ScreenConfig.kSupportedResolutions.Length; i++)
			{
				if (ScreenConfig.kSupportedResolutions[i].width == Screen.width && ScreenConfig.kSupportedResolutions[i].height == Screen.height)
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				flag2 = true;
			}
		}
		if (flag2)
		{
			Debug.Log("[SystemConfig] autoSetResolution");
			Resolution monitorResolution = ScreenConfig.GetMonitorResolution();
			AutoCreateSingleton<ScreenConfig>.singleton.resolution = ScreenConfig.GetRecommendResolution(monitorResolution.width, monitorResolution.height);
			AutoCreateSingleton<ScreenConfig>.singleton.EnterFullScreen();
			SetBoolean("Resolution", "Resolution", value: true);
		}
	}

	private void OnApplicationQuit()
	{
		if (!m_IsSavedInQuitting)
		{
			AutoCreateSingleton<PlayerConfig>.singleton.UpdateValue();
			SaveIniFile();
			m_IsSavedInQuitting = true;
		}
	}

	public static float GetFloat(string section, string key, float defaultValue)
	{
		if (s_IniFilePrefs != null)
		{
			return s_IniFilePrefs.GetFloat(section, key, defaultValue);
		}
		return PlayerPrefs.GetFloat(key, defaultValue);
	}

	public static void SetFloat(string section, string key, float value)
	{
		if (s_IniFilePrefs != null)
		{
			s_IniFilePrefs.SetFloat(section, key, value);
		}
		else
		{
			PlayerPrefs.SetFloat(key, value);
		}
	}

	public static int GetInt(string section, string key, int defaultValue)
	{
		if (s_IniFilePrefs != null)
		{
			return s_IniFilePrefs.GetInt(section, key, defaultValue);
		}
		return PlayerPrefs.GetInt(key, defaultValue);
	}

	public static void SetInt(string section, string key, int value)
	{
		if (s_IniFilePrefs != null)
		{
			s_IniFilePrefs.SetInt(section, key, value);
		}
		else
		{
			PlayerPrefs.SetInt(key, value);
		}
	}

	public static bool GetBoolean(string section, string key, bool defaultValue)
	{
		if (s_IniFilePrefs != null)
		{
			return s_IniFilePrefs.GetBoolean(section, key, defaultValue);
		}
		return PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) != 0;
	}

	public static void SetBoolean(string section, string key, bool value)
	{
		if (s_IniFilePrefs != null)
		{
			s_IniFilePrefs.SetBoolean(section, key, value);
		}
		else
		{
			PlayerPrefs.SetInt(key, value ? 1 : 0);
		}
	}

	public static T GetEnum<T>(string section, string key, T defaultValue) where T : struct, IConvertible
	{
		if (!typeof(T).IsEnum)
		{
			throw new ArgumentException("T must be an enumerated type");
		}
		int @int = GetInt(section, key, Convert.ToInt32(defaultValue));
		if (!Enum.IsDefined(typeof(T), @int))
		{
			return defaultValue;
		}
		return (T)(object)@int;
	}

	public static void SetEnum<T>(string section, string key, T value) where T : struct, IConvertible
	{
		if (!typeof(T).IsEnum)
		{
			throw new ArgumentException("T must be an enumerated type");
		}
		SetInt(section, key, Convert.ToInt32(value));
	}

	public static void SaveIniFile()
	{
		if (s_IniFilePrefs != null)
		{
			s_IniFilePrefs.Save();
		}
	}
}
