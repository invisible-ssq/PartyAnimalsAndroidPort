using UnityEngine;
using UnityEngine.Rendering;

namespace SystemConfig;

public class ParticleQualitySwitch : MonoBehaviour, VideoConfig.IVideoConfigChangedCallback
{
	private ParticleSystemRenderer[] m_ParticleRenderers;

	private ShadowCastingMode[] m_OriShadowCastingModes;

	private void Start()
	{
		m_ParticleRenderers = GetComponentsInChildren<ParticleSystemRenderer>();
		m_OriShadowCastingModes = new ShadowCastingMode[m_ParticleRenderers.Length];
		for (int i = 0; i < m_ParticleRenderers.Length; i++)
		{
			m_OriShadowCastingModes[i] = m_ParticleRenderers[i].shadowCastingMode;
		}
		AutoCreateSingleton<VideoConfig>.singleton.AddVideoConfigChangedCallback(this);
		if (AutoCreateSingleton<VideoConfig>.singleton.isSettingsApplied)
		{
			ApplyParticlePreset(AutoCreateSingleton<VideoConfig>.singleton.GetParticlePreset());
		}
	}

	private void OnDestroy()
	{
		AutoCreateSingleton<VideoConfig>.singleton.RemoveVideoConfigChangedCallback(this);
	}

	void VideoConfig.IVideoConfigChangedCallback.OnVideoConfigChanged(VideoConfig.ChangeType type)
	{
		if (type == VideoConfig.ChangeType.Particle)
		{
			ApplyParticlePreset(AutoCreateSingleton<VideoConfig>.singleton.GetParticlePreset());
		}
	}

	private void ApplyParticlePreset(ParticlePreset particlePreset)
	{
		if (particlePreset == null || m_ParticleRenderers == null)
		{
			return;
		}
		for (int i = 0; i < m_ParticleRenderers.Length; i++)
		{
			if (m_ParticleRenderers[i] != null)
			{
				if (particlePreset.shadowEnabled)
				{
					m_ParticleRenderers[i].shadowCastingMode = m_OriShadowCastingModes[i];
				}
				else
				{
					m_ParticleRenderers[i].shadowCastingMode = ShadowCastingMode.Off;
				}
			}
		}
	}
}
