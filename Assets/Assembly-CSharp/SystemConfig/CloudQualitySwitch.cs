using OC;
using UnityEngine;

namespace SystemConfig;

public class CloudQualitySwitch : MonoBehaviour, VideoConfig.IVideoConfigChangedCallback
{
	private OverCloud m_OverCloud;

	private void Awake()
	{
		m_OverCloud = GetComponent<OverCloud>();
		AutoCreateSingleton<VideoConfig>.singleton.AddVideoConfigChangedCallback(this);
		if (AutoCreateSingleton<VideoConfig>.singleton.isSettingsApplied)
		{
			ApplyPreset(AutoCreateSingleton<VideoConfig>.singleton.GetCloudPreset());
		}
	}

	private void OnDestroy()
	{
		AutoCreateSingleton<VideoConfig>.singleton.RemoveVideoConfigChangedCallback(this);
	}

	void VideoConfig.IVideoConfigChangedCallback.OnVideoConfigChanged(VideoConfig.ChangeType type)
	{
		if (type == VideoConfig.ChangeType.Cloud)
		{
			ApplyPreset(AutoCreateSingleton<VideoConfig>.singleton.GetCloudPreset());
		}
	}

	private void ApplyPreset(CloudPreset cloudPreset)
	{
		if (cloudPreset != null && m_OverCloud != null)
		{
			OverCloud.volumetricClouds.cloudPlaneRadius = cloudPreset.cloudPlaneRadius;
			OverCloud.volumetricClouds.compositorResolution = cloudPreset.compositorResolution;
			OverCloud.volumetricClouds.particleCount = cloudPreset.particleCount;
			OverCloud.lighting.cloudShadows.enabled = cloudPreset.shadowEnabled;
			OverCloud.lighting.cloudShadows.resolution = cloudPreset.shadowResolution;
			OverCloud.atmosphere.precomputation.initializePrecomputation = cloudPreset.renderAtmosphere;
		}
	}
}
