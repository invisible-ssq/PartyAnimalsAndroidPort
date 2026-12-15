using System;
using System.Collections.Generic;
using System.Linq;
using SystemConfig;
using I2.Loc;
using UnityEngine;

namespace Ui;

public class OptionsGraphicRoot : OptionsBaseRoot, OptionsItemSwitchListBox.IValueChangedCallbacks, OptionsItemSwitchOnOff.IStateChangedCallbacks, OptionsItemSwitchMultiItem.IValueChangedCallbacks, VideoConfig.IVideoConfigChangedCallback, ScreenConfig.IScreenConfigChangedCallback, DisplayConfig.ILanguageChangeCallback
{
	private const string kDisplayFullScreenTermName = "OptionsDropDown/Full Screen";

	private const string kDisplayWindowedTermName = "OptionsDropDown/Windowed";

	private const string kOff = "Off";

	private const string kLow = "Low";

	private const string kMedium = "Medium";

	private const string kHigh = "High";

	private const string kUltra = "Ultra";

	private const string kCustom = "Custom";

	private const string kResolutionFormat = "{0} x {1}";

	private readonly List<string> kLowHigh = new List<string> { "Low", "High" };

	private readonly List<string> kLowMiddleHigh = new List<string> { "Low", "Medium", "High" };

	private readonly List<string> kOffLowMiddleHigh = new List<string> { "Off", "Low", "Medium", "High" };

	private readonly List<string> kOffLowMiddleHighUltra = new List<string> { "Off", "Low", "Medium", "High", "Ultra" };

	private readonly List<string> kLowMiddleHighUltraCustom = new List<string> { "Custom", "Low", "Medium", "High", "Ultra" };

	private const string kEngligh = "English";

	private const string kChineseSimplified = "简体中文";

	private const string kChineseTraditional = "繁體中文";

	public OptionsItemSwitchListBox displayLanguage;

	public OptionsItemSwitchListBox displayMode;

	public OptionsItemSwitchListBox resolution;

	public OptionsItemSwitchListBox fpsLimit;

	public OptionsItemSwitchOnOff vSync;

	public OptionsItemSwitchMultiItem presets;

	public OptionsItemSwitchOnOff antiAliasing;

	public OptionsItemSwitchMultiItem hBAO;

	public OptionsItemSwitchMultiItem textureQuality;

	public OptionsItemSwitchMultiItem shadowQuality;

	public OptionsItemSwitchMultiItem effectDetail;

	public OptionsItemSwitchMultiItem motionBlur;

	public OptionsItemSwitchMultiItem depthOfField;

	public OptionsItemSwitchMultiItem bloom;

	public OptionsItemSwitchMultiItem xfur;

	private bool m_InitDisplayModeFullScreen;

	private Resolution m_InitResolution;

	private int m_InitFrameRate;

	private bool m_InitVSync;

	private SystemConfig.QualityLevel m_InitPresetQuality;

	private bool m_InitAntiAliasing;

	private SystemConfig.QualityLevel m_InitHBAOQuality;

	private SystemConfig.QualityLevel m_InitTextureQuality;

	private SystemConfig.QualityLevel m_InitShadowQuality;

	private SystemConfig.QualityLevel m_InitEffectQuality;

	private SystemConfig.QualityLevel m_InitMotionBlurQuality;

	private SystemConfig.QualityLevel m_InitDepthOfField;

	private SystemConfig.QualityLevel m_InitBloom;

	private SystemConfig.QualityLevel m_InitXfur;

	private List<Resolution> m_ValidResolutions;

	private string m_FullScreenStr = string.Empty;

	private string m_WindowedStr = string.Empty;

	private void Awake()
	{
		m_FullScreenStr = LocalizationManager.GetTranslation("OptionsDropDown/Full Screen");
		m_WindowedStr = LocalizationManager.GetTranslation("OptionsDropDown/Windowed");
	}

	public override void Start()
	{
		FillOptions();
		base.Start();
		displayLanguage.AddValueChangedCallback(this);
		displayMode.AddValueChangedCallback(this);
		resolution.AddValueChangedCallback(this);
		fpsLimit.AddValueChangedCallback(this);
		vSync.AddStateChangedCallback(this);
		presets.AddValueChangedCallback(this);
		antiAliasing.AddStateChangedCallback(this);
		hBAO.AddValueChangedCallback(this);
		textureQuality.AddValueChangedCallback(this);
		shadowQuality.AddValueChangedCallback(this);
		effectDetail.AddValueChangedCallback(this);
		motionBlur.AddValueChangedCallback(this);
		depthOfField.AddValueChangedCallback(this);
		bloom.AddValueChangedCallback(this);
		xfur.AddValueChangedCallback(this);
		AutoCreateSingleton<DisplayConfig>.singleton.AddLanguageChangeCallback(this);
		AutoCreateSingleton<VideoConfig>.singleton.AddVideoConfigChangedCallback(this);
		AutoCreateSingleton<ScreenConfig>.singleton.AddScreenConfigChangedCallback(this);
	}

	private void OnDestroy()
	{
		if (displayLanguage != null)
		{
			displayLanguage.RemoveValueChangedCallback(this);
		}
		if (displayMode != null)
		{
			displayMode.RemoveValueChangedCallback(this);
		}
		if (resolution != null)
		{
			resolution.RemoveValueChangedCallback(this);
		}
		if (fpsLimit != null)
		{
			fpsLimit.RemoveValueChangedCallback(this);
		}
		if (vSync != null)
		{
			vSync.RemoveStateChangedCallback(this);
		}
		if (presets != null)
		{
			presets.RemoveValueChangedCallback(this);
		}
		if (antiAliasing != null)
		{
			antiAliasing.RemoveStateChangedCallback(this);
		}
		if (hBAO != null)
		{
			hBAO.RemoveValueChangedCallback(this);
		}
		if (textureQuality != null)
		{
			textureQuality.RemoveValueChangedCallback(this);
		}
		if (shadowQuality != null)
		{
			shadowQuality.RemoveValueChangedCallback(this);
		}
		if (effectDetail != null)
		{
			effectDetail.RemoveValueChangedCallback(this);
		}
		if (motionBlur != null)
		{
			motionBlur.RemoveValueChangedCallback(this);
		}
		if (depthOfField != null)
		{
			depthOfField.RemoveValueChangedCallback(this);
		}
		if (bloom != null)
		{
			bloom.RemoveValueChangedCallback(this);
		}
		if (xfur != null)
		{
			xfur.RemoveValueChangedCallback(this);
		}
		if (AutoCreateSingleton<DisplayConfig>.singleton != null)
		{
			AutoCreateSingleton<DisplayConfig>.singleton.RemoveLanguageChangeCallback(this);
		}
		if (AutoCreateSingleton<VideoConfig>.singleton != null)
		{
			AutoCreateSingleton<VideoConfig>.singleton.RemoveVideoConfigChangedCallback(this);
		}
		if (AutoCreateSingleton<ScreenConfig>.singleton != null)
		{
			AutoCreateSingleton<ScreenConfig>.singleton.RemoveScreenConfigChangedCallback(this);
		}
	}

	public override void InitState()
	{
		base.InitState();
		SetUiStateByData();
	}

	public override void BackUpInitValue()
	{
		base.BackUpInitValue();
		m_InitDisplayModeFullScreen = ScreenConfig.fullScreen;
		m_InitResolution = AutoCreateSingleton<ScreenConfig>.singleton.resolution;
		m_InitFrameRate = AutoCreateSingleton<VideoConfig>.singleton.frameRate;
		m_InitVSync = AutoCreateSingleton<VideoConfig>.singleton.vsync;
		m_InitPresetQuality = AutoCreateSingleton<VideoConfig>.singleton.overallLevel;
		m_InitAntiAliasing = AutoCreateSingleton<VideoConfig>.singleton.aaEnabled;
		m_InitHBAOQuality = AutoCreateSingleton<VideoConfig>.singleton.aoLevel;
		m_InitTextureQuality = AutoCreateSingleton<VideoConfig>.singleton.textureLevel;
		m_InitShadowQuality = AutoCreateSingleton<VideoConfig>.singleton.shadowLevel;
		m_InitEffectQuality = AutoCreateSingleton<VideoConfig>.singleton.particleLevel;
		m_InitMotionBlurQuality = AutoCreateSingleton<VideoConfig>.singleton.motionBlurLevel;
		m_InitDepthOfField = AutoCreateSingleton<VideoConfig>.singleton.dofLevel;
		m_InitBloom = AutoCreateSingleton<VideoConfig>.singleton.bloomLevel;
		m_InitXfur = AutoCreateSingleton<VideoConfig>.singleton.xfurLevel;
	}

	public override void RevertToInitValue()
	{
		base.RevertToInitValue();
		if (m_InitDisplayModeFullScreen)
		{
			AutoCreateSingleton<ScreenConfig>.singleton.resolution = m_InitResolution;
			AutoCreateSingleton<ScreenConfig>.singleton.EnterFullScreen();
		}
		else if (ScreenConfig.fullScreen)
		{
			AutoCreateSingleton<ScreenConfig>.singleton.ExitFullScreen(m_InitResolution.width, m_InitResolution.height);
		}
		else
		{
			AutoCreateSingleton<ScreenConfig>.singleton.resolution = m_InitResolution;
		}
		AutoCreateSingleton<VideoConfig>.singleton.frameRate = m_InitFrameRate;
		AutoCreateSingleton<VideoConfig>.singleton.vsync = m_InitVSync;
		AutoCreateSingleton<VideoConfig>.singleton.overallLevel = m_InitPresetQuality;
		AutoCreateSingleton<VideoConfig>.singleton.aaEnabled = m_InitAntiAliasing;
		AutoCreateSingleton<VideoConfig>.singleton.aoLevel = m_InitHBAOQuality;
		AutoCreateSingleton<VideoConfig>.singleton.textureLevel = m_InitTextureQuality;
		AutoCreateSingleton<VideoConfig>.singleton.shadowLevel = m_InitShadowQuality;
		AutoCreateSingleton<VideoConfig>.singleton.particleLevel = m_InitEffectQuality;
		AutoCreateSingleton<VideoConfig>.singleton.cloudLevel = m_InitEffectQuality;
		AutoCreateSingleton<VideoConfig>.singleton.motionBlurLevel = m_InitMotionBlurQuality;
		AutoCreateSingleton<VideoConfig>.singleton.dofLevel = m_InitDepthOfField;
		AutoCreateSingleton<VideoConfig>.singleton.bloomLevel = m_InitBloom;
		AutoCreateSingleton<VideoConfig>.singleton.xfurLevel = m_InitXfur;
	}

	public override void SaveValue()
	{
		base.SaveValue();
		global::SystemConfig.SystemConfig.SetInt("Graphic", "Frame Rate", AutoCreateSingleton<VideoConfig>.singleton.frameRate);
		global::SystemConfig.SystemConfig.SetBoolean("Graphic", "Vsync", AutoCreateSingleton<VideoConfig>.singleton.vsync);
		global::SystemConfig.SystemConfig.SetEnum("Graphic", "Overall Quality", AutoCreateSingleton<VideoConfig>.singleton.overallLevel);
		global::SystemConfig.SystemConfig.SetBoolean("Graphic", "Anti Aliasing", AutoCreateSingleton<VideoConfig>.singleton.aaEnabled);
		global::SystemConfig.SystemConfig.SetEnum("Graphic", "Ambient Occlusion", AutoCreateSingleton<VideoConfig>.singleton.aoLevel);
		global::SystemConfig.SystemConfig.SetEnum("Graphic", "Texture Quality", AutoCreateSingleton<VideoConfig>.singleton.textureLevel);
		global::SystemConfig.SystemConfig.SetEnum("Graphic", "Shadow Quality", AutoCreateSingleton<VideoConfig>.singleton.shadowLevel);
		global::SystemConfig.SystemConfig.SetEnum("Graphic", "Particle Quality", AutoCreateSingleton<VideoConfig>.singleton.particleLevel);
		global::SystemConfig.SystemConfig.SetEnum("Graphic", "Cloud Quality", AutoCreateSingleton<VideoConfig>.singleton.cloudLevel);
		global::SystemConfig.SystemConfig.SetEnum("Graphic", "Motion Blur", AutoCreateSingleton<VideoConfig>.singleton.motionBlurLevel);
		global::SystemConfig.SystemConfig.SetEnum("Graphic", "Depth Of Field", AutoCreateSingleton<VideoConfig>.singleton.dofLevel);
		global::SystemConfig.SystemConfig.SetEnum("Graphic", "Bloom", AutoCreateSingleton<VideoConfig>.singleton.bloomLevel);
		global::SystemConfig.SystemConfig.SetEnum("Graphic", "Xfur", AutoCreateSingleton<VideoConfig>.singleton.xfurLevel);
	}

	public override void ResetValue()
	{
		base.ResetValue();
		AutoCreateSingleton<ScreenConfig>.singleton.resolution = ScreenConfig.GetRecommendResolution();
		if (!ScreenConfig.fullScreen)
		{
			AutoCreateSingleton<ScreenConfig>.singleton.EnterFullScreen();
		}
		AutoCreateSingleton<VideoConfig>.singleton.frameRate = Screen.currentResolution.refreshRate;
		AutoCreateSingleton<VideoConfig>.singleton.vsync = true;
		AutoCreateSingleton<VideoConfig>.singleton.overallLevel = AutoCreateSingleton<VideoConfig>.singleton.GetDefaultOverallLevel();
	}

	public override bool IsOptionValueChanged()
	{
		return m_InitDisplayModeFullScreen != ScreenConfig.fullScreen || m_InitResolution.width != AutoCreateSingleton<ScreenConfig>.singleton.resolution.width || m_InitResolution.height != AutoCreateSingleton<ScreenConfig>.singleton.resolution.height || m_InitFrameRate != AutoCreateSingleton<VideoConfig>.singleton.frameRate || m_InitVSync != AutoCreateSingleton<VideoConfig>.singleton.vsync || m_InitPresetQuality != AutoCreateSingleton<VideoConfig>.singleton.overallLevel || m_InitAntiAliasing != AutoCreateSingleton<VideoConfig>.singleton.aaEnabled || m_InitHBAOQuality != AutoCreateSingleton<VideoConfig>.singleton.aoLevel || m_InitTextureQuality != AutoCreateSingleton<VideoConfig>.singleton.textureLevel || m_InitShadowQuality != AutoCreateSingleton<VideoConfig>.singleton.shadowLevel || m_InitEffectQuality != AutoCreateSingleton<VideoConfig>.singleton.particleLevel || m_InitMotionBlurQuality != AutoCreateSingleton<VideoConfig>.singleton.motionBlurLevel || m_InitDepthOfField != AutoCreateSingleton<VideoConfig>.singleton.dofLevel || m_InitBloom != AutoCreateSingleton<VideoConfig>.singleton.bloomLevel || m_InitXfur != AutoCreateSingleton<VideoConfig>.singleton.xfurLevel;
	}

	private static List<string> GetFpsLimitOptions()
	{
		List<string> list = new List<string>();
		int num = Screen.currentResolution.refreshRate;
		if (num >= 50 && num <= 70)
		{
			num = 60;
		}
		list.Add(Mathf.FloorToInt(num).ToString());
		list.Add(Mathf.FloorToInt(num / 2).ToString());
		list.Add(Mathf.FloorToInt(num / 3).ToString());
		list.Add(Mathf.FloorToInt(num / 4).ToString());
		return list;
	}

	private void FillOptions()
	{
		Resolution monitorResolution = ScreenConfig.GetMonitorResolution();
		Resolution recommendResolution = ScreenConfig.GetRecommendResolution();
		m_ValidResolutions = ScreenConfig.kSupportedResolutions.Where((Resolution r) => r.width <= monitorResolution.width && r.height <= monitorResolution.height).ToList();
		bool flag = false;
		if (m_ValidResolutions != null && m_ValidResolutions.Count > 0)
		{
			flag = m_ValidResolutions.Count((Resolution r) => r.width == recommendResolution.width && r.height == recommendResolution.height) > 0;
		}
		else
		{
			m_ValidResolutions = new List<Resolution>();
		}
		if (!flag)
		{
			m_ValidResolutions.Add(recommendResolution);
		}
		List<string> options = m_ValidResolutions.Select((Resolution r) => $"{r.width} x {r.height}").ToList();
		displayLanguage.SetOptions(new List<string> { "English", "简体中文", "繁體中文" });
		displayMode.SetOptions(new List<string> { m_FullScreenStr, m_WindowedStr });
		resolution.SetOptions(options);
		fpsLimit.SetOptions(GetFpsLimitOptions());
		presets.SetOptions(kLowMiddleHighUltraCustom);
		hBAO.SetOptions(kOffLowMiddleHigh);
		textureQuality.SetOptions(kLowMiddleHigh);
		shadowQuality.SetOptions(kOffLowMiddleHighUltra);
		effectDetail.SetOptions(kLowMiddleHigh);
		motionBlur.SetOptions(kOffLowMiddleHigh);
		depthOfField.SetOptions(kOffLowMiddleHigh);
		bloom.SetOptions(kOffLowMiddleHigh);
		xfur.SetOptions(kLowHigh);
	}

	private void SetUiStateByData()
	{
		switch (AutoCreateSingleton<DisplayConfig>.singleton.language)
		{
		case Language.ChineseSimplified:
			displayLanguage.SetValue("简体中文");
			break;
		case Language.ChineseTraditional:
			displayLanguage.SetValue("繁體中文");
			break;
		default:
			displayLanguage.SetValue("English");
			break;
		}
		displayMode.SetValue(ScreenConfig.fullScreen ? m_FullScreenStr : m_WindowedStr);
		resolution.SetValue($"{AutoCreateSingleton<ScreenConfig>.singleton.resolution.width} x {AutoCreateSingleton<ScreenConfig>.singleton.resolution.height}");
		fpsLimit.SetValue(AutoCreateSingleton<VideoConfig>.singleton.frameRate.ToString());
		vSync.SetState(AutoCreateSingleton<VideoConfig>.singleton.vsync);
		presets.SetValue(AutoCreateSingleton<VideoConfig>.singleton.overallLevel.ToString());
		antiAliasing.SetState(AutoCreateSingleton<VideoConfig>.singleton.aaEnabled);
		hBAO.SetValue(AutoCreateSingleton<VideoConfig>.singleton.aoLevel.ToString());
		textureQuality.SetValue(AutoCreateSingleton<VideoConfig>.singleton.textureLevel.ToString());
		shadowQuality.SetValue(AutoCreateSingleton<VideoConfig>.singleton.shadowLevel.ToString());
		effectDetail.SetValue(AutoCreateSingleton<VideoConfig>.singleton.particleLevel.ToString());
		motionBlur.SetValue(AutoCreateSingleton<VideoConfig>.singleton.motionBlurLevel.ToString());
		depthOfField.SetValue(AutoCreateSingleton<VideoConfig>.singleton.dofLevel.ToString());
		bloom.SetValue(AutoCreateSingleton<VideoConfig>.singleton.bloomLevel.ToString());
		xfur.SetValue(AutoCreateSingleton<VideoConfig>.singleton.xfurLevel.ToString());
		fpsLimit.SetDisabledImmediately(!AutoCreateSingleton<VideoConfig>.singleton.vsync);
	}

	void OptionsItemSwitchListBox.IValueChangedCallbacks.OnValueChanged(OptionsItemSwitchListBox optionsItemSwitchListBox, string newValue, int index)
	{
		Debug.LogFormat("[OptionsGraphicRoot] OnValueChanged optionsItemSwitchListBox: {0}, newValue: {1}, index: {2}", optionsItemSwitchListBox.name, newValue, index);
		if (optionsItemSwitchListBox == displayLanguage)
		{
			if (!(newValue == "简体中文"))
			{
				if (newValue == "繁體中文")
				{
					AutoCreateSingleton<DisplayConfig>.singleton.language = Language.ChineseTraditional;
				}
				else
				{
					AutoCreateSingleton<DisplayConfig>.singleton.language = Language.English;
				}
			}
			else
			{
				AutoCreateSingleton<DisplayConfig>.singleton.language = Language.ChineseSimplified;
			}
		}
		else if (optionsItemSwitchListBox == displayMode)
		{
			ScreenConfig.fullScreen = newValue == m_FullScreenStr;
		}
		else if (optionsItemSwitchListBox == resolution)
		{
			AutoCreateSingleton<ScreenConfig>.singleton.resolution = m_ValidResolutions[index];
		}
		else if (optionsItemSwitchListBox == fpsLimit)
		{
			AutoCreateSingleton<VideoConfig>.singleton.frameRate = int.Parse(newValue);
		}
	}

	void OptionsItemSwitchOnOff.IStateChangedCallbacks.OnStateChanged(OptionsItemSwitchOnOff optionsItemSwitchOnOff, bool newState)
	{
		if (optionsItemSwitchOnOff == vSync)
		{
			AutoCreateSingleton<VideoConfig>.singleton.vsync = newState;
		}
		else if (optionsItemSwitchOnOff == antiAliasing)
		{
			AutoCreateSingleton<VideoConfig>.singleton.aaEnabled = newState;
		}
	}

	void OptionsItemSwitchMultiItem.IValueChangedCallbacks.OnValueChanged(OptionsItemSwitchMultiItem optionsItemSwitchMultiItem, string newValue, int index)
	{
		if (optionsItemSwitchMultiItem == presets)
		{
			AutoCreateSingleton<VideoConfig>.singleton.overallLevel = (SystemConfig.QualityLevel)Enum.Parse(typeof(SystemConfig.QualityLevel), newValue);
		}
		else if (optionsItemSwitchMultiItem == hBAO)
		{
			AutoCreateSingleton<VideoConfig>.singleton.aoLevel = (SystemConfig.QualityLevel)Enum.Parse(typeof(SystemConfig.QualityLevel), newValue);
		}
		else if (optionsItemSwitchMultiItem == textureQuality)
		{
			AutoCreateSingleton<VideoConfig>.singleton.textureLevel = (SystemConfig.QualityLevel)Enum.Parse(typeof(SystemConfig.QualityLevel), newValue);
		}
		else if (optionsItemSwitchMultiItem == shadowQuality)
		{
			AutoCreateSingleton<VideoConfig>.singleton.shadowLevel = (SystemConfig.QualityLevel)Enum.Parse(typeof(SystemConfig.QualityLevel), newValue);
		}
		else if (optionsItemSwitchMultiItem == effectDetail)
		{
			AutoCreateSingleton<VideoConfig>.singleton.particleLevel = (SystemConfig.QualityLevel)Enum.Parse(typeof(SystemConfig.QualityLevel), newValue);
			AutoCreateSingleton<VideoConfig>.singleton.cloudLevel = (SystemConfig.QualityLevel)Enum.Parse(typeof(SystemConfig.QualityLevel), newValue);
		}
		else if (optionsItemSwitchMultiItem == motionBlur)
		{
			AutoCreateSingleton<VideoConfig>.singleton.motionBlurLevel = (SystemConfig.QualityLevel)Enum.Parse(typeof(SystemConfig.QualityLevel), newValue);
		}
		else if (optionsItemSwitchMultiItem == depthOfField)
		{
			AutoCreateSingleton<VideoConfig>.singleton.dofLevel = (SystemConfig.QualityLevel)Enum.Parse(typeof(SystemConfig.QualityLevel), newValue);
		}
		else if (optionsItemSwitchMultiItem == bloom)
		{
			AutoCreateSingleton<VideoConfig>.singleton.bloomLevel = (SystemConfig.QualityLevel)Enum.Parse(typeof(SystemConfig.QualityLevel), newValue);
		}
		else if (optionsItemSwitchMultiItem == xfur)
		{
			AutoCreateSingleton<VideoConfig>.singleton.xfurLevel = (SystemConfig.QualityLevel)Enum.Parse(typeof(SystemConfig.QualityLevel), newValue);
		}
	}

	void VideoConfig.IVideoConfigChangedCallback.OnVideoConfigChanged(VideoConfig.ChangeType type)
	{
		switch (type)
		{
		case VideoConfig.ChangeType.FrameRate:
			fpsLimit.SetValue(AutoCreateSingleton<VideoConfig>.singleton.frameRate.ToString());
			break;
		case VideoConfig.ChangeType.VSync:
			vSync.TweenToState(AutoCreateSingleton<VideoConfig>.singleton.vsync);
			fpsLimit.SetDisabledImmediately(!AutoCreateSingleton<VideoConfig>.singleton.vsync);
			break;
		case VideoConfig.ChangeType.Overall:
			presets.TweenToValue(AutoCreateSingleton<VideoConfig>.singleton.overallLevel.ToString());
			break;
		case VideoConfig.ChangeType.AntiAliasing:
			antiAliasing.TweenToState(AutoCreateSingleton<VideoConfig>.singleton.aaEnabled);
			break;
		case VideoConfig.ChangeType.AmbientOcclusion:
			hBAO.TweenToValue(AutoCreateSingleton<VideoConfig>.singleton.aoLevel.ToString());
			break;
		case VideoConfig.ChangeType.Texture:
			textureQuality.TweenToValue(AutoCreateSingleton<VideoConfig>.singleton.textureLevel.ToString());
			break;
		case VideoConfig.ChangeType.Shadow:
			shadowQuality.TweenToValue(AutoCreateSingleton<VideoConfig>.singleton.shadowLevel.ToString());
			break;
		case VideoConfig.ChangeType.Particle:
			effectDetail.TweenToValue(AutoCreateSingleton<VideoConfig>.singleton.particleLevel.ToString());
			break;
		case VideoConfig.ChangeType.MotionBlur:
			motionBlur.TweenToValue(AutoCreateSingleton<VideoConfig>.singleton.motionBlurLevel.ToString());
			break;
		case VideoConfig.ChangeType.DepthOfField:
			depthOfField.TweenToValue(AutoCreateSingleton<VideoConfig>.singleton.dofLevel.ToString());
			break;
		case VideoConfig.ChangeType.Bloom:
			bloom.TweenToValue(AutoCreateSingleton<VideoConfig>.singleton.bloomLevel.ToString());
			break;
		case VideoConfig.ChangeType.Xfur:
			xfur.TweenToValue(AutoCreateSingleton<VideoConfig>.singleton.xfurLevel.ToString());
			break;
		case VideoConfig.ChangeType.UiBlur:
		case VideoConfig.ChangeType.Cloud:
		case VideoConfig.ChangeType.UiScene:
			break;
		}
	}

	void ScreenConfig.IScreenConfigChangedCallback.OnFullScreenModeChanged(bool fullScreen)
	{
		displayMode.SetValue(fullScreen ? m_FullScreenStr : m_WindowedStr);
	}

	void ScreenConfig.IScreenConfigChangedCallback.OnResolutionChanged(int width, int height)
	{
		resolution.SetValue($"{width} x {height}");
	}

	void DisplayConfig.ILanguageChangeCallback.OnLanguageChanged(Language language)
	{
		m_FullScreenStr = LocalizationManager.GetTranslation("OptionsDropDown/Full Screen");
		m_WindowedStr = LocalizationManager.GetTranslation("OptionsDropDown/Windowed");
		FillOptions();
		SetUiStateByData();
	}
}
