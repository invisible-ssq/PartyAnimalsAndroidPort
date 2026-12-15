using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace SystemConfig;

public class PostProcessQualitySwitch : MonoBehaviour, VideoConfig.IVideoConfigChangedCallback
{
	private PostProcessVolume m_PostProcessVolume;

	private MotionBlur m_MotionBlur;

	private void Awake()
	{
		m_PostProcessVolume = GetComponent<PostProcessVolume>();
		AutoCreateSingleton<VideoConfig>.singleton.AddVideoConfigChangedCallback(this);
		if (m_PostProcessVolume != null)
		{
			m_MotionBlur = m_PostProcessVolume.profile.GetSetting<MotionBlur>();
			if (AutoCreateSingleton<VideoConfig>.singleton.isSettingsApplied)
			{
				ChangeConfig(VideoConfig.ChangeType.MotionBlur);
			}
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
		if (type == VideoConfig.ChangeType.MotionBlur && m_MotionBlur != null)
		{
			MotionBlurPreset motionBlurPreset = AutoCreateSingleton<VideoConfig>.singleton.GetMotionBlurPreset();
			if (motionBlurPreset != null)
			{
				m_MotionBlur.enabled.value = motionBlurPreset.level != QualityLevel.Off;
				m_MotionBlur.sampleCount.value = motionBlurPreset.sampleCount;
				m_MotionBlur.shutterAngle.value = motionBlurPreset.shutterAngle;
			}
		}
	}
}
