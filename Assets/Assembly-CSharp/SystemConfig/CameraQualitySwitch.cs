using BeautifyEffect;
using OC;
using Recreate.Effect;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace SystemConfig;

public class CameraQualitySwitch : MonoBehaviour, VideoConfig.IVideoConfigChangedCallback
{
	private HBAO_Core m_Hbao;

	private PostProcessLayer[] m_PostProcessLayers;

	private bool m_OriginPostProcessFogEnabled;

	private Beautify m_Beautify;

	private OverCloudCamera m_OverCloudCamera;

	private Camera m_Camera;

	private void Awake()
	{
		m_Hbao = GetEnabledComponent<HBAO_Core>();
		m_PostProcessLayers = GetComponents<PostProcessLayer>();
		if (m_PostProcessLayers != null && m_PostProcessLayers.Length != 0)
		{
			m_OriginPostProcessFogEnabled = m_PostProcessLayers[0].fog.enabled;
		}
		m_Beautify = GetEnabledComponent<Beautify>();
		m_OverCloudCamera = GetEnabledComponent<OverCloudCamera>();
		m_Camera = GetComponent<Camera>();
		AutoCreateSingleton<VideoConfig>.singleton.AddVideoConfigChangedCallback(this);
		if (AutoCreateSingleton<VideoConfig>.singleton.isSettingsApplied)
		{
			ChangeConfig(VideoConfig.ChangeType.AmbientOcclusion);
			ChangeConfig(VideoConfig.ChangeType.AntiAliasing);
			ChangeConfig(VideoConfig.ChangeType.Bloom);
			ChangeConfig(VideoConfig.ChangeType.DepthOfField);
			ChangeConfig(VideoConfig.ChangeType.Cloud);
			ChangeConfig(VideoConfig.ChangeType.UiBlur);
			ChangeConfig(VideoConfig.ChangeType.UiScene);
			ChangeConfig(VideoConfig.ChangeType.Particle);
		}
	}

	private void OnDestroy()
	{
		AutoCreateSingleton<VideoConfig>.singleton.RemoveVideoConfigChangedCallback(this);
	}

	void VideoConfig.IVideoConfigChangedCallback.OnVideoConfigChanged(VideoConfig.ChangeType type)
	{
		ChangeConfig(type);
	}

	private void ChangeConfig(VideoConfig.ChangeType type)
	{
		if (type == VideoConfig.ChangeType.AntiAliasing && m_PostProcessLayers != null)
		{
			PostProcessLayer.Antialiasing antialiasingMode = (AutoCreateSingleton<VideoConfig>.singleton.aaEnabled ? PostProcessLayer.Antialiasing.TemporalAntialiasing : PostProcessLayer.Antialiasing.None);
			if (GetComponent<CameraJitterForTaa>() != null)
			{
				antialiasingMode = PostProcessLayer.Antialiasing.None;
			}
			PostProcessLayer[] postProcessLayers = m_PostProcessLayers;
			foreach (PostProcessLayer postProcessLayer in postProcessLayers)
			{
				postProcessLayer.antialiasingMode = antialiasingMode;
			}
		}
		if (type == VideoConfig.ChangeType.AmbientOcclusion)
		{
			ApplyHbao();
		}
		if (type == VideoConfig.ChangeType.DepthOfField)
		{
			ApplyDof();
		}
		if (type == VideoConfig.ChangeType.Bloom)
		{
			ApplyBloom();
		}
		if (type == VideoConfig.ChangeType.Cloud)
		{
			ApplyCloud();
		}
		if (type == VideoConfig.ChangeType.UiScene)
		{
			ApplyUiScene();
		}
		if (type == VideoConfig.ChangeType.Particle)
		{
			ApplyParticle();
		}
	}

	private void ApplyHbao()
	{
		if (m_Hbao == null)
		{
			return;
		}
		HbaoPreset hbaoPreset = AutoCreateSingleton<VideoConfig>.singleton.GetHbaoPreset();
		if (hbaoPreset != null)
		{
			m_Hbao.enabled = hbaoPreset.level != QualityLevel.Off;
			if (hbaoPreset.level != 0)
			{
				HBAO_Core.GeneralSettings generalSettings = m_Hbao.generalSettings;
				generalSettings.quality = hbaoPreset.quality;
				generalSettings.deinterleaving = hbaoPreset.deinterleaving;
				generalSettings.resolution = hbaoPreset.resolution;
				generalSettings.noiseType = hbaoPreset.noiseType;
				m_Hbao.generalSettings = generalSettings;
				HBAO_Core.BlurSettings blurSettings = m_Hbao.blurSettings;
				blurSettings.amount = hbaoPreset.amount;
				blurSettings.sharpness = hbaoPreset.sharpness;
				blurSettings.downsample = hbaoPreset.downsample;
				m_Hbao.blurSettings = blurSettings;
			}
		}
	}

	private void ApplyDof()
	{
		if (m_Beautify == null || m_Camera.gameObject.scene.name == "DontDestroyOnLoad")
		{
			return;
		}
		DofPreset dofPreset = AutoCreateSingleton<VideoConfig>.singleton.GetDofPreset();
		if (dofPreset != null)
		{
			m_Beautify.depthOfField = dofPreset.level != QualityLevel.Off;
			if (dofPreset.level != 0)
			{
				m_Beautify.depthOfFieldDownsampling = dofPreset.downsampling;
				m_Beautify.depthOfFieldMaxSamples = dofPreset.maxSamples;
				m_Beautify.depthOfFieldTransparencySupport = dofPreset.transparency;
				m_Beautify.depthOfFieldTransparencySupportDownsampling = dofPreset.transparencyDownsampling;
			}
		}
	}

	private void ApplyBloom()
	{
		if (m_Beautify == null)
		{
			return;
		}
		BloomPreset bloomPreset = AutoCreateSingleton<VideoConfig>.singleton.GetBloomPreset();
		if (bloomPreset != null)
		{
			m_Beautify.bloom = bloomPreset.level != QualityLevel.Off;
			if (bloomPreset.level != 0)
			{
				m_Beautify.bloomAntiflicker = bloomPreset.antiFlicker;
				m_Beautify.bloomUltra = bloomPreset.ultra;
				m_Beautify.bloomQuickerBlur = bloomPreset.quickerBlur;
			}
		}
	}

	private void ApplyCloud()
	{
		if (!(m_OverCloudCamera == null))
		{
			CloudPreset cloudPreset = AutoCreateSingleton<VideoConfig>.singleton.GetCloudPreset();
			if (cloudPreset != null)
			{
				m_OverCloudCamera.downsampleFactor = cloudPreset.downsampleFactor;
				m_OverCloudCamera.downsample2DClouds = cloudPreset.downsample2DClouds;
				m_OverCloudCamera.renderVolumetricClouds = cloudPreset.renderVolumetricClouds;
				m_OverCloudCamera.highQualityClouds = cloudPreset.highQualityClouds;
				m_OverCloudCamera.renderAtmosphere = cloudPreset.renderAtmosphere;
				m_OverCloudCamera.renderScatteringMask = cloudPreset.renderScatteringMask;
				m_OverCloudCamera.includeCascadedShadows = cloudPreset.includeCascadedShadows;
				m_OverCloudCamera.scatteringMaskSamples = cloudPreset.scatteringMaskSamples;
			}
		}
	}

	private void ApplyUiScene()
	{
		if (m_Camera == null || m_Camera.gameObject.scene.name != "DontDestroyOnLoad")
		{
			return;
		}
		UiScenePreset uiScenePreset = AutoCreateSingleton<VideoConfig>.singleton.GetUiScenePreset();
		if (uiScenePreset == null)
		{
			return;
		}
		if (m_Hbao != null)
		{
			m_Hbao.enabled = uiScenePreset.hbaoEnabled;
		}
		if (m_Camera.cullingMask != 1 << LayerMask.NameToLayer("UI") || m_PostProcessLayers == null)
		{
			return;
		}
		PostProcessLayer[] postProcessLayers = m_PostProcessLayers;
		foreach (PostProcessLayer postProcessLayer in postProcessLayers)
		{
			if (postProcessLayer.temporalAntialiasing != null)
			{
				postProcessLayer.temporalAntialiasing.jitterSpread = uiScenePreset.jitterSpread;
				postProcessLayer.temporalAntialiasing.stationaryBlending = uiScenePreset.stationaryBlending;
				postProcessLayer.temporalAntialiasing.motionBlending = uiScenePreset.motionBlending;
				postProcessLayer.temporalAntialiasing.sharpness = uiScenePreset.sharpness;
			}
		}
	}

	private void ApplyParticle()
	{
		ParticlePreset particlePreset = AutoCreateSingleton<VideoConfig>.singleton.GetParticlePreset();
		if (particlePreset != null && m_PostProcessLayers != null && m_PostProcessLayers.Length != 0 && m_OriginPostProcessFogEnabled)
		{
			m_PostProcessLayers[0].fog.enabled = particlePreset.fogEnabled;
		}
	}

	private T GetEnabledComponent<T>() where T : Behaviour
	{
		T val = GetComponent<T>();
		if (val != null && !val.enabled)
		{
			val = null;
		}
		return val;
	}
}
