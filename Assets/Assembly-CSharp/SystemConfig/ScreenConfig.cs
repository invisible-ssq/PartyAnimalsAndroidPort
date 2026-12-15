using System.Collections.Generic;
using UnityEngine;

namespace SystemConfig;

public class ScreenConfig : AutoCreateSingleton<ScreenConfig>
{
	public interface IScreenConfigChangedCallback
	{
		void OnFullScreenModeChanged(bool fullScreen);

		void OnResolutionChanged(int width, int height);
	}

	private HashSet<IScreenConfigChangedCallback> m_ScreenConfigChangedCallbacks = new HashSet<IScreenConfigChangedCallback>();

	private static readonly float[] kSupportedRatio = new float[8] { 1.25f, 1.3333334f, 1.6f, 1.7777778f, 1.7708334f, 1.7786459f, 2.3703704f, 2.3888888f };

	public static readonly Resolution[] kSupportedResolutions = new Resolution[15]
	{
		new Resolution
		{
			width = 1024,
			height = 768
		},
		new Resolution
		{
			width = 1280,
			height = 720
		},
		new Resolution
		{
			width = 1280,
			height = 800
		},
		new Resolution
		{
			width = 1280,
			height = 1024
		},
		new Resolution
		{
			width = 1360,
			height = 768
		},
		new Resolution
		{
			width = 1366,
			height = 768
		},
		new Resolution
		{
			width = 1440,
			height = 900
		},
		new Resolution
		{
			width = 1600,
			height = 900
		},
		new Resolution
		{
			width = 1680,
			height = 1050
		},
		new Resolution
		{
			width = 1920,
			height = 1080
		},
		new Resolution
		{
			width = 1920,
			height = 1200
		},
		new Resolution
		{
			width = 2560,
			height = 1080
		},
		new Resolution
		{
			width = 2560,
			height = 1440
		},
		new Resolution
		{
			width = 3440,
			height = 1440
		},
		new Resolution
		{
			width = 3840,
			height = 2160
		}
	};

	private static Resolution s_MonitorResolution;

	public static bool fullScreen
	{
		get
		{
			return Screen.fullScreen;
		}
		set
		{
			if (value != Screen.fullScreen)
			{
				Screen.fullScreen = value;
			}
		}
	}

	public Resolution resolution
	{
		get
		{
			Resolution result = default(Resolution);
			result.width = Screen.width;
			result.height = Screen.height;
			return result;
		}
		set
		{
			int width = Screen.width;
			int height = Screen.height;
			Screen.SetResolution(value.width, value.height, Screen.fullScreenMode);
			if (width == value.width && height == value.height)
			{
				return;
			}
			foreach (IScreenConfigChangedCallback screenConfigChangedCallback in m_ScreenConfigChangedCallbacks)
			{
				screenConfigChangedCallback.OnResolutionChanged(value.width, value.height);
			}
		}
	}

	public void AddScreenConfigChangedCallback(IScreenConfigChangedCallback callback)
	{
		m_ScreenConfigChangedCallbacks.Add(callback);
	}

	public void RemoveScreenConfigChangedCallback(IScreenConfigChangedCallback callback)
	{
		m_ScreenConfigChangedCallbacks.Remove(callback);
	}

	public void EnterFullScreen()
	{
		if (fullScreen)
		{
			return;
		}
		fullScreen = true;
		foreach (IScreenConfigChangedCallback screenConfigChangedCallback in m_ScreenConfigChangedCallbacks)
		{
			screenConfigChangedCallback.OnFullScreenModeChanged(fullScreen: true);
		}
	}

	public void ExitFullScreen(int width, int height)
	{
		if (!fullScreen)
		{
			return;
		}
		fullScreen = false;
		if (resolution.width != width || resolution.height != height)
		{
			foreach (IScreenConfigChangedCallback screenConfigChangedCallback in m_ScreenConfigChangedCallbacks)
			{
				screenConfigChangedCallback.OnResolutionChanged(width, height);
			}
		}
		Screen.SetResolution(width, height, fullscreen: false);
		foreach (IScreenConfigChangedCallback screenConfigChangedCallback2 in m_ScreenConfigChangedCallbacks)
		{
			screenConfigChangedCallback2.OnFullScreenModeChanged(fullScreen: false);
		}
	}

	public override string ToString()
	{
		return $"fullScreen:{fullScreen}, width:{resolution.width}, height:{resolution.height}";
	}

	public static Resolution GetRecommendResolution()
	{
		Resolution monitorResolution = GetMonitorResolution();
		return GetRecommendResolution(monitorResolution.width, monitorResolution.height);
	}

	public static Resolution GetRecommendResolution(int width, int height)
	{
		Resolution result = default(Resolution);
		float num = (float)width / (float)height;
		float num2 = num;
		if (num <= kSupportedRatio[0])
		{
			num2 = kSupportedRatio[0];
		}
		else if (num >= kSupportedRatio[kSupportedRatio.Length - 1])
		{
			num2 = kSupportedRatio[kSupportedRatio.Length - 1];
		}
		else
		{
			for (int i = 0; i < kSupportedRatio.Length - 1; i++)
			{
				float num3 = kSupportedRatio[i];
				float num4 = kSupportedRatio[i + 1];
				if (num >= num3 && num <= num4)
				{
					float num5 = (num3 + num4) * 0.5f;
					num2 = ((num <= num5) ? num3 : num4);
					break;
				}
			}
		}
		int width2 = Mathf.Min(width, 3840);
		int num6 = Mathf.RoundToInt((float)width / num2);
		if (num6 > height)
		{
			num6 = Mathf.Min(height, 2160);
			width2 = Mathf.RoundToInt((float)num6 * num2);
		}
		result.width = width2;
		result.height = num6;
		return result;
	}

	public static Resolution GetMonitorResolution()
	{
		int width = Screen.currentResolution.width;
		int height = Screen.currentResolution.height;
		if (Screen.resolutions != null && Screen.resolutions.Length != 0)
		{
			for (int i = 0; i < Screen.resolutions.Length; i++)
			{
				if (Screen.resolutions[i].width >= width && Screen.resolutions[i].height >= height)
				{
					width = Screen.resolutions[i].width;
					height = Screen.resolutions[i].height;
				}
			}
		}
		s_MonitorResolution.width = width;
		s_MonitorResolution.height = height;
		return s_MonitorResolution;
	}
}
