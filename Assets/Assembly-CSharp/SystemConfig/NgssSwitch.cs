using UnityEngine;

namespace SystemConfig;

public class NgssSwitch : MonoBehaviour, VideoConfig.IVideoConfigChangedCallback
{
	private NGSS_Directional m_NgssDirectional;

	private NGSS_Local m_NgssLocal;

	private NgssOverride m_NgssOverride;

	private float m_NgssLocalSoftnessOrigin;

	private void Awake()
	{
		m_NgssDirectional = GetComponent<NGSS_Directional>();
		m_NgssLocal = GetComponent<NGSS_Local>();
		m_NgssOverride = GetComponent<NgssOverride>();
		if (m_NgssLocal != null)
		{
			m_NgssLocalSoftnessOrigin = m_NgssLocal.NGSS_SHADOWS_SOFTNESS;
		}
		AutoCreateSingleton<VideoConfig>.singleton.AddVideoConfigChangedCallback(this);
		if (AutoCreateSingleton<VideoConfig>.singleton.isSettingsApplied)
		{
			ApplyShadowPreset(AutoCreateSingleton<VideoConfig>.singleton.GetShadowPreset());
		}
	}

	private void OnDestroy()
	{
		AutoCreateSingleton<VideoConfig>.singleton.RemoveVideoConfigChangedCallback(this);
	}

	void VideoConfig.IVideoConfigChangedCallback.OnVideoConfigChanged(VideoConfig.ChangeType type)
	{
		if (type == VideoConfig.ChangeType.Shadow)
		{
			ApplyShadowPreset(AutoCreateSingleton<VideoConfig>.singleton.GetShadowPreset());
		}
	}

	private void ApplyShadowPreset(ShadowPreset shadowPreset)
	{
		if (shadowPreset == null)
		{
			return;
		}
		if (m_NgssDirectional != null)
		{
			m_NgssDirectional.NGSS_SHADOWS_RESOLUTION = shadowPreset.ngssResolutionDirectional;
			m_NgssDirectional.USE_INTERNAL_PCF = shadowPreset.ngssUseInternalPcf;
			m_NgssDirectional.INTERNAL_PCF_SAMPLE_SIZE = shadowPreset.ngssInternalPcfSampleSize;
			m_NgssDirectional.NGSS_SAMPLING_TEST = shadowPreset.ngssDirectionalSamplingTest;
			m_NgssDirectional.NGSS_SAMPLING_FILTER = shadowPreset.ngssDirectionalSamplingFilter;
			m_NgssDirectional.NGSS_SHADOWS_SOFTNESS = shadowPreset.ngssDirectionalShadowSoftness;
			m_NgssDirectional.NGSS_PCSS_ENABLED = shadowPreset.pcssDirectionalEnabled;
			m_NgssDirectional.NGSS_PENUMBRA_MASK = shadowPreset.pcssDirectionalPenumbraMaskEnabled;
			m_NgssDirectional.NGSS_PCSS_SOFTNESS_NEAR = shadowPreset.ngssDirectionalPcssSoftnessNear;
			m_NgssDirectional.NGSS_PCSS_SOFTNESS_FAR = shadowPreset.ngssDirectionalPcssSoftnessFar;
			m_NgssDirectional.NGSS_DENOISER_ITERATIONS = shadowPreset.ngssDirectionalDenoiserIterations;
			m_NgssDirectional.NGSS_DENOISER_BLUR = shadowPreset.ngssDirectionalDenoiserBlur;
			m_NgssDirectional.NGSS_DENOISER_EDGE_TOLERANCE = shadowPreset.ngssDirectionalDenoiserEdgeTolerance;
			m_NgssDirectional.isSetup = false;
		}
		if (!(m_NgssLocal != null))
		{
			return;
		}
		if (m_NgssOverride != null)
		{
			if (!m_NgssOverride.overrideFallback)
			{
				m_NgssLocal.NGSS_FALLBACK_TO_INTERNAL = shadowPreset.ngssUseInternalLocal;
			}
			if (!m_NgssOverride.overrideSampling)
			{
				m_NgssLocal.NGSS_SAMPLING_TEST = shadowPreset.ngssLocalSamplingTest;
				m_NgssLocal.NGSS_SAMPLING_FILTER = shadowPreset.ngssLocalSamplingFilter;
			}
			if (!m_NgssOverride.overridePcss)
			{
				m_NgssLocal.NGSS_PCSS_ENABLED = shadowPreset.pcssLocalEnabled;
			}
		}
		else
		{
			m_NgssLocal.NGSS_FALLBACK_TO_INTERNAL = shadowPreset.ngssUseInternalLocal;
			m_NgssLocal.NGSS_SAMPLING_TEST = shadowPreset.ngssLocalSamplingTest;
			m_NgssLocal.NGSS_SAMPLING_FILTER = shadowPreset.ngssLocalSamplingFilter;
			m_NgssLocal.NGSS_PCSS_ENABLED = shadowPreset.pcssLocalEnabled;
		}
		if (!shadowPreset.pcssLocalKeepSoftness)
		{
			m_NgssLocal.NGSS_SHADOWS_SOFTNESS = shadowPreset.NgssLocalSoftness;
		}
		else
		{
			m_NgssLocal.NGSS_SHADOWS_SOFTNESS = m_NgssLocalSoftnessOrigin;
		}
		m_NgssLocal.isSetup = false;
	}
}
