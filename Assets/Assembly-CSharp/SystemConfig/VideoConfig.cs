#define NOT_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using AssetBundles;
using OC;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

namespace SystemConfig;

public class VideoConfig : AutoCreateSingleton<VideoConfig>
{
	public enum ChangeType
	{
		Overall,
		AmbientOcclusion,
		Shadow,
		AntiAliasing,
		Bloom,
		MotionBlur,
		DepthOfField,
		UiBlur,
		Cloud,
		Texture,
		FrameRate,
		UiScene,
		Particle,
		Xfur,
		VSync
	}

	public interface IVideoConfigChangedCallback
	{
		void OnVideoConfigChanged(ChangeType type);
	}

	private QualityPresetsConfig m_QualityPresets;

	private GraphicsCardMarks m_GraphicsCardMarks;

	public const string kOverallKey = "Overall Quality";

	public const string kAoKey = "Ambient Occlusion";

	public const string kShadowKey = "Shadow Quality";

	public const string kTextureKey = "Texture Quality";

	public const string kAntiAliasingKey = "Anti Aliasing";

	public const string kBloomKey = "Bloom";

	public const string kMotionBlur = "Motion Blur";

	public const string kVsyncKey = "Vsync";

	public const string kDepthOfFieldKey = "Depth Of Field";

	public const string kUiBlurKey = "Ui Blur";

	public const string kCloudKey = "Cloud Quality";

	public const string kFrameRate = "Frame Rate";

	public const string kUiSceneKey = "UI Scene";

	public const string kParticleKey = "Particle Quality";

	public const string kXfur = "Xfur";

	public const string kGraphicSection = "Graphic";

	public const QualityLevel kDefaultLevel = QualityLevel.Medium;

	private HashSet<IVideoConfigChangedCallback> m_VideoConfigChangedCallbacks = new HashSet<IVideoConfigChangedCallback>();

	public bool isSettingsApplied;

	private bool m_IsShadowmaskModeOverrided;

	private int m_ShadowmaskModeOverrideRequestTimes;

	private QualityLevel m_OverallLevel;

	private QualityLevel m_AoLevel;

	private QualityLevel m_ShadowLevel;

	private QualityLevel m_TextureLevel;

	private bool m_AaEnabled = true;

	private QualityLevel m_BloomLevel;

	private QualityLevel m_MotionBlurLevel;

	private bool m_Vsync = true;

	private QualityLevel m_DofLevel;

	private bool m_UiBlurEnabled = true;

	private QualityLevel m_CloudLevel;

	private int m_FrameRate = int.MaxValue;

	private QualityLevel m_UiSceneLevel;

	private QualityLevel m_ParticleLevel;

	private QualityLevel m_XfurLevel;

	public QualityLevel overallLevel
	{
		get
		{
			return m_OverallLevel;
		}
		set
		{
			isSettingsApplied = true;
			if (m_OverallLevel != value)
			{
				m_OverallLevel = value;
				if (m_OverallLevel != QualityLevel.Custom)
				{
					ApplyOverallPreset(m_OverallLevel);
				}
				OnConfigChanged(ChangeType.Overall);
			}
		}
	}

	public QualityLevel aoLevel
	{
		get
		{
			return m_AoLevel;
		}
		set
		{
			if (m_AoLevel != value)
			{
				m_AoLevel = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.aoLevel != m_AoLevel)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnConfigChanged(ChangeType.AmbientOcclusion);
			}
		}
	}

	public QualityLevel shadowLevel
	{
		get
		{
			return m_ShadowLevel;
		}
		set
		{
			if (m_ShadowLevel != value)
			{
				m_ShadowLevel = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.shadowLevel != m_ShadowLevel)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnShadowQualityChanged();
				OnConfigChanged(ChangeType.Shadow);
			}
		}
	}

	public QualityLevel textureLevel
	{
		get
		{
			return m_TextureLevel;
		}
		set
		{
			if (m_TextureLevel != value)
			{
				m_TextureLevel = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.textureLevel != m_TextureLevel)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnTextureQualityChanged();
			}
		}
	}

	public bool aaEnabled
	{
		get
		{
			return m_AaEnabled;
		}
		set
		{
			if (m_AaEnabled != value)
			{
				m_AaEnabled = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.antiAliasingEnabled != m_AaEnabled)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnConfigChanged(ChangeType.AntiAliasing);
			}
		}
	}

	public QualityLevel bloomLevel
	{
		get
		{
			return m_BloomLevel;
		}
		set
		{
			if (m_BloomLevel != value)
			{
				m_BloomLevel = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.bloomLevel != m_BloomLevel)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnConfigChanged(ChangeType.Bloom);
			}
		}
	}

	public QualityLevel motionBlurLevel
	{
		get
		{
			return m_MotionBlurLevel;
		}
		set
		{
			if (m_MotionBlurLevel != value)
			{
				m_MotionBlurLevel = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.motionBlurLevel != m_MotionBlurLevel)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnConfigChanged(ChangeType.MotionBlur);
			}
		}
	}

	public bool vsync
	{
		get
		{
			return m_Vsync;
		}
		set
		{
			if (m_Vsync != value)
			{
				m_Vsync = value;
				if (m_Vsync)
				{
					int value2 = Mathf.RoundToInt((float)Screen.currentResolution.refreshRate / (float)frameRate);
					value2 = Mathf.Clamp(value2, 1, 4);
					QualitySettings.vSyncCount = value2;
				}
				else
				{
					QualitySettings.vSyncCount = 0;
				}
				OnConfigChanged(ChangeType.VSync);
			}
		}
	}

	public QualityLevel dofLevel
	{
		get
		{
			return m_DofLevel;
		}
		set
		{
			if (m_DofLevel != value)
			{
				m_DofLevel = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.dofLevel != m_DofLevel)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnConfigChanged(ChangeType.DepthOfField);
			}
		}
	}

	public bool uiBlurEnabled
	{
		get
		{
			return m_UiBlurEnabled;
		}
		set
		{
			if (m_UiBlurEnabled != value)
			{
				SystemConfig.SetBoolean("Graphic", "Ui Blur", value);
				m_UiBlurEnabled = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.uiBlurEnabled != m_UiBlurEnabled)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnConfigChanged(ChangeType.UiBlur);
			}
		}
	}

	public QualityLevel cloudLevel
	{
		get
		{
			return m_CloudLevel;
		}
		set
		{
			if (m_CloudLevel != value)
			{
				SystemConfig.SetEnum("Graphic", "Cloud Quality", value);
				m_CloudLevel = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.cloudLevel != m_CloudLevel)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnConfigChanged(ChangeType.Cloud);
			}
		}
	}

	public int frameRate
	{
		get
		{
			return m_FrameRate;
		}
		set
		{
			if (m_FrameRate != value)
			{
				m_FrameRate = value;
				if (vsync)
				{
					int value2 = Mathf.RoundToInt((float)Screen.currentResolution.refreshRate / (float)m_FrameRate);
					value2 = Mathf.Clamp(value2, 1, 4);
					QualitySettings.vSyncCount = value2;
				}
				OnConfigChanged(ChangeType.FrameRate);
			}
		}
	}

	public QualityLevel uiSceneLevel
	{
		get
		{
			return m_UiSceneLevel;
		}
		set
		{
			if (m_UiSceneLevel != value)
			{
				SystemConfig.SetEnum("Graphic", "UI Scene", value);
				m_UiSceneLevel = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.uiSceneLevel != m_UiSceneLevel)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnConfigChanged(ChangeType.UiScene);
			}
		}
	}

	public QualityLevel particleLevel
	{
		get
		{
			return m_ParticleLevel;
		}
		set
		{
			if (m_ParticleLevel != value)
			{
				m_ParticleLevel = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.particleLevel != m_ParticleLevel)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnConfigChanged(ChangeType.Particle);
			}
		}
	}

	public QualityLevel xfurLevel
	{
		get
		{
			return m_XfurLevel;
		}
		set
		{
			if (m_XfurLevel != value)
			{
				m_XfurLevel = value;
				OverallPreset overallPreset = GetOverallPreset(m_OverallLevel);
				if (overallPreset != null && overallPreset.xfurLevel != m_XfurLevel)
				{
					overallLevel = QualityLevel.Custom;
				}
				OnConfigChanged(ChangeType.Xfur);
			}
		}
	}

	public IEnumerator Init()
	{
		yield return new WaitUntil(() => AssetBundleManager.isInitialized);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync("config data", "GraphicsCardMarks", delegate(GraphicsCardMarks gcm)
		{
			m_GraphicsCardMarks = gcm;
		});
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync("config data", "QualityPresets", delegate(QualityPresetsConfig presets)
		{
			m_QualityPresets = presets;
			ApplySavedSettings();
		});
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		Camera[] array = Object.FindObjectsOfType<Camera>();
		Camera[] array2 = array;
		foreach (Camera camera in array2)
		{
			if (camera.GetComponent<CameraQualitySwitch>() == null)
			{
				camera.gameObject.AddComponent<CameraQualitySwitch>();
			}
		}
		PostProcessVolume postProcessVolume = Object.FindObjectOfType<PostProcessVolume>();
		if (postProcessVolume != null && postProcessVolume.GetComponent<PostProcessQualitySwitch>() == null)
		{
			postProcessVolume.gameObject.AddComponent<PostProcessQualitySwitch>();
		}
		Light[] array3 = Object.FindObjectsOfType<Light>();
		foreach (Light light in array3)
		{
			if (light.GetComponent<NGSS_Directional>() != null && light.GetComponent<NgssSwitch>() == null)
			{
				light.gameObject.AddComponent<NgssSwitch>();
			}
			else if (light.GetComponent<NGSS_Local>() != null && light.GetComponent<NgssSwitch>() == null)
			{
				light.gameObject.AddComponent<NgssSwitch>();
			}
		}
		OverCloud overCloud = Object.FindObjectOfType<OverCloud>();
		if (overCloud != null && overCloud.GetComponent<CloudQualitySwitch>() == null)
		{
			overCloud.gameObject.AddComponent<CloudQualitySwitch>();
		}
	}

	[Conditional("NOT_EDITOR")]
	private void ApplySavedSettings()
	{
		QualityLevel qualityLevel = SystemConfig.GetEnum("Graphic", "Overall Quality", QualityLevel.Off);
		if (qualityLevel == QualityLevel.Off)
		{
			qualityLevel = GetDefaultOverallLevel();
		}
		overallLevel = qualityLevel;
		if (overallLevel == QualityLevel.Custom)
		{
			m_AoLevel = SystemConfig.GetEnum("Graphic", "Ambient Occlusion", QualityLevel.High);
			m_ShadowLevel = SystemConfig.GetEnum("Graphic", "Shadow Quality", QualityLevel.High);
			m_TextureLevel = SystemConfig.GetEnum("Graphic", "Texture Quality", QualityLevel.High);
			m_AaEnabled = SystemConfig.GetBoolean("Graphic", "Anti Aliasing", defaultValue: true);
			m_BloomLevel = SystemConfig.GetEnum("Graphic", "Bloom", QualityLevel.High);
			m_MotionBlurLevel = SystemConfig.GetEnum("Graphic", "Motion Blur", QualityLevel.High);
			m_DofLevel = SystemConfig.GetEnum("Graphic", "Depth Of Field", QualityLevel.High);
			m_UiBlurEnabled = SystemConfig.GetBoolean("Graphic", "Ui Blur", defaultValue: true);
			m_CloudLevel = SystemConfig.GetEnum("Graphic", "Cloud Quality", QualityLevel.High);
			m_UiSceneLevel = SystemConfig.GetEnum("Graphic", "UI Scene", QualityLevel.High);
			m_ParticleLevel = SystemConfig.GetEnum("Graphic", "Particle Quality", QualityLevel.High);
			m_XfurLevel = SystemConfig.GetEnum("Graphic", "Xfur", QualityLevel.High);
		}
		vsync = SystemConfig.GetBoolean("Graphic", "Vsync", defaultValue: true);
		int @int = SystemConfig.GetInt("Graphic", "Frame Rate", int.MaxValue);
		if (@int == int.MaxValue)
		{
			frameRate = Screen.currentResolution.refreshRate;
		}
		else
		{
			frameRate = @int;
		}
		OnShadowQualityChanged();
		OnTextureQualityChanged();
	}

	private OverallPreset GetOverallPreset(QualityLevel level)
	{
		if (m_QualityPresets == null || level == QualityLevel.Custom)
		{
			return null;
		}
		return m_QualityPresets.GetOverallPreset(level);
	}

	private void ApplyOverallPreset(QualityLevel level)
	{
		OverallPreset overallPreset = GetOverallPreset(level);
		if (overallPreset != null)
		{
			aoLevel = overallPreset.aoLevel;
			shadowLevel = overallPreset.shadowLevel;
			textureLevel = overallPreset.textureLevel;
			aaEnabled = overallPreset.antiAliasingEnabled;
			bloomLevel = overallPreset.bloomLevel;
			motionBlurLevel = overallPreset.motionBlurLevel;
			dofLevel = overallPreset.dofLevel;
			uiBlurEnabled = overallPreset.uiBlurEnabled;
			cloudLevel = overallPreset.cloudLevel;
			uiSceneLevel = overallPreset.uiSceneLevel;
			particleLevel = overallPreset.particleLevel;
			xfurLevel = overallPreset.xfurLevel;
		}
	}

	private void OnShadowQualityChanged()
	{
		if (m_QualityPresets == null)
		{
			return;
		}
		ShadowPreset shadowPreset = m_QualityPresets.GetShadowPreset(m_ShadowLevel);
		if (shadowPreset != null)
		{
			if (!m_IsShadowmaskModeOverrided)
			{
				QualitySettings.shadowmaskMode = shadowPreset.shadowmaskMode;
			}
			QualitySettings.shadows = shadowPreset.shadowQuality;
			QualitySettings.shadowResolution = shadowPreset.shadowResolution;
			QualitySettings.shadowCascades = shadowPreset.shadowCascades;
			if (shadowPreset.shadowCascades == 2)
			{
				QualitySettings.shadowCascade2Split = shadowPreset.shadowCascade2Split;
			}
			if (shadowPreset.shadowCascades == 4)
			{
				QualitySettings.shadowCascade4Split = shadowPreset.shadowCascade4Split;
			}
		}
	}

	public void OverrideShadowmaskMode(ShadowmaskMode shadowmaskMode)
	{
		QualitySettings.shadowmaskMode = shadowmaskMode;
		m_IsShadowmaskModeOverrided = true;
		m_ShadowmaskModeOverrideRequestTimes++;
	}

	public void RevertShadowmaskMode()
	{
		ShadowPreset shadowPreset = m_QualityPresets.GetShadowPreset(m_ShadowLevel);
		if (shadowPreset != null)
		{
			m_ShadowmaskModeOverrideRequestTimes--;
			if (m_ShadowmaskModeOverrideRequestTimes == 0)
			{
				QualitySettings.shadowmaskMode = shadowPreset.shadowmaskMode;
				m_IsShadowmaskModeOverrided = false;
			}
		}
	}

	private void OnTextureQualityChanged()
	{
		if (!(m_QualityPresets == null))
		{
			TexturePreset texturePreset = m_QualityPresets.GetTexturePreset(m_TextureLevel);
			if (texturePreset != null)
			{
				QualitySettings.masterTextureLimit = texturePreset.masterTextureLimit;
				OnConfigChanged(ChangeType.Texture);
			}
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("frameRate:{0}", frameRate);
		stringBuilder.AppendFormat("vsync:{0}", vsync);
		stringBuilder.AppendFormat("overallLevel:{0}", overallLevel);
		stringBuilder.AppendFormat("aaEnabled:{0}", aaEnabled);
		stringBuilder.AppendFormat("aoLevel:{0}", aoLevel);
		stringBuilder.AppendFormat("textureLevel:{0}", textureLevel);
		stringBuilder.AppendFormat("shadowLevel:{0}", shadowLevel);
		stringBuilder.AppendFormat("particleLevel:{0}", particleLevel);
		stringBuilder.AppendFormat("motionBlurLevel:{0}", motionBlurLevel);
		stringBuilder.AppendFormat("dofLevel:{0}", dofLevel);
		stringBuilder.AppendFormat("bloomLevel:{0}", bloomLevel);
		return stringBuilder.ToString();
	}

	public QualityLevel GetDefaultOverallLevel()
	{
		if (m_GraphicsCardMarks == null)
		{
			return QualityLevel.Medium;
		}
		return m_GraphicsCardMarks.GetLevelOfDevice(SystemInfo.graphicsDeviceName);
	}

	public void AddVideoConfigChangedCallback(IVideoConfigChangedCallback callback)
	{
		m_VideoConfigChangedCallbacks.Add(callback);
	}

	public void RemoveVideoConfigChangedCallback(IVideoConfigChangedCallback callback)
	{
		m_VideoConfigChangedCallbacks.Remove(callback);
	}

	private void OnConfigChanged(ChangeType type)
	{
		foreach (IVideoConfigChangedCallback videoConfigChangedCallback in m_VideoConfigChangedCallbacks)
		{
			videoConfigChangedCallback.OnVideoConfigChanged(type);
		}
	}

	public HbaoPreset GetHbaoPreset()
	{
		if (m_QualityPresets == null)
		{
			return null;
		}
		return m_QualityPresets.GetHbaoPreset(m_AoLevel);
	}

	public MotionBlurPreset GetMotionBlurPreset()
	{
		if (m_QualityPresets == null)
		{
			return null;
		}
		return m_QualityPresets.GetMotionBlurPreset(m_MotionBlurLevel);
	}

	public ShadowPreset GetShadowPreset()
	{
		if (m_QualityPresets == null)
		{
			return null;
		}
		return m_QualityPresets.GetShadowPreset(m_ShadowLevel);
	}

	public DofPreset GetDofPreset()
	{
		if (m_QualityPresets == null)
		{
			return null;
		}
		return m_QualityPresets.GetDofPreset(m_DofLevel);
	}

	public BloomPreset GetBloomPreset()
	{
		if (m_QualityPresets == null)
		{
			return null;
		}
		return m_QualityPresets.GetBloomPreset(m_BloomLevel);
	}

	public CloudPreset GetCloudPreset()
	{
		if (m_QualityPresets == null)
		{
			return null;
		}
		return m_QualityPresets.GetCloudPreset(m_CloudLevel);
	}

	public UiScenePreset GetUiScenePreset()
	{
		if (m_QualityPresets == null)
		{
			return null;
		}
		return m_QualityPresets.GetUiScenePreset(m_UiSceneLevel);
	}

	public ParticlePreset GetParticlePreset()
	{
		if (m_QualityPresets == null)
		{
			return null;
		}
		return m_QualityPresets.GetParticlePreset(m_ParticleLevel);
	}

	public XfurPreset GetXfurPreset()
	{
		if (m_QualityPresets == null)
		{
			return null;
		}
		return m_QualityPresets.GetXfurPreset(m_XfurLevel);
	}
}
