using System.Collections.Generic;
using UnityEngine;

namespace SystemConfig;

public class QualityPresetsConfig : ScriptableObject
{
	public List<OverallPreset> overallPresets = new List<OverallPreset>();

	public List<HbaoPreset> hbaoPresets = new List<HbaoPreset>();

	public List<ShadowPreset> shadowPresets = new List<ShadowPreset>();

	public List<TexturePreset> texturePresets = new List<TexturePreset>();

	public List<MotionBlurPreset> motionBlurPresets = new List<MotionBlurPreset>();

	public List<DofPreset> dofPresets = new List<DofPreset>();

	public List<BloomPreset> bloomPresets = new List<BloomPreset>();

	public List<SsrPreset> ssrPresets = new List<SsrPreset>();

	public List<CloudPreset> cloudPresets = new List<CloudPreset>();

	public List<UiScenePreset> uiScenePresets = new List<UiScenePreset>();

	public List<ParticlePreset> particlePresets = new List<ParticlePreset>();

	public List<XfurPreset> xfurPresets = new List<XfurPreset>();

	public OverallPreset GetOverallPreset(QualityLevel level)
	{
		for (int i = 0; i < overallPresets.Count; i++)
		{
			OverallPreset overallPreset = overallPresets[i];
			if (overallPreset.overallLevel == level)
			{
				return overallPreset;
			}
		}
		return null;
	}

	public HbaoPreset GetHbaoPreset(QualityLevel level)
	{
		for (int i = 0; i < hbaoPresets.Count; i++)
		{
			HbaoPreset hbaoPreset = hbaoPresets[i];
			if (hbaoPreset.level == level)
			{
				return hbaoPreset;
			}
		}
		return null;
	}

	public ShadowPreset GetShadowPreset(QualityLevel level)
	{
		foreach (ShadowPreset shadowPreset in shadowPresets)
		{
			if (shadowPreset.level == level)
			{
				return shadowPreset;
			}
		}
		return null;
	}

	public TexturePreset GetTexturePreset(QualityLevel level)
	{
		for (int i = 0; i < texturePresets.Count; i++)
		{
			TexturePreset texturePreset = texturePresets[i];
			if (texturePreset.level == level)
			{
				return texturePreset;
			}
		}
		return null;
	}

	public MotionBlurPreset GetMotionBlurPreset(QualityLevel level)
	{
		for (int i = 0; i < motionBlurPresets.Count; i++)
		{
			MotionBlurPreset motionBlurPreset = motionBlurPresets[i];
			if (motionBlurPreset.level == level)
			{
				return motionBlurPreset;
			}
		}
		return null;
	}

	public DofPreset GetDofPreset(QualityLevel level)
	{
		for (int i = 0; i < dofPresets.Count; i++)
		{
			DofPreset dofPreset = dofPresets[i];
			if (dofPreset.level == level)
			{
				return dofPreset;
			}
		}
		return null;
	}

	public BloomPreset GetBloomPreset(QualityLevel level)
	{
		for (int i = 0; i < bloomPresets.Count; i++)
		{
			BloomPreset bloomPreset = bloomPresets[i];
			if (bloomPreset.level == level)
			{
				return bloomPreset;
			}
		}
		return null;
	}

	public SsrPreset GetSsrPreset(QualityLevel level)
	{
		for (int i = 0; i < ssrPresets.Count; i++)
		{
			SsrPreset ssrPreset = ssrPresets[i];
			if (ssrPreset.level == level)
			{
				return ssrPreset;
			}
		}
		return null;
	}

	public CloudPreset GetCloudPreset(QualityLevel level)
	{
		for (int i = 0; i < cloudPresets.Count; i++)
		{
			CloudPreset cloudPreset = cloudPresets[i];
			if (cloudPreset.level == level)
			{
				return cloudPreset;
			}
		}
		return null;
	}

	public UiScenePreset GetUiScenePreset(QualityLevel level)
	{
		for (int i = 0; i < uiScenePresets.Count; i++)
		{
			UiScenePreset uiScenePreset = uiScenePresets[i];
			if (uiScenePreset.level == level)
			{
				return uiScenePreset;
			}
		}
		return null;
	}

	public ParticlePreset GetParticlePreset(QualityLevel level)
	{
		for (int i = 0; i < particlePresets.Count; i++)
		{
			ParticlePreset particlePreset = particlePresets[i];
			if (particlePreset.level == level)
			{
				return particlePreset;
			}
		}
		return null;
	}

	public XfurPreset GetXfurPreset(QualityLevel level)
	{
		for (int i = 0; i < xfurPresets.Count; i++)
		{
			XfurPreset xfurPreset = xfurPresets[i];
			if (xfurPreset.level == level)
			{
				return xfurPreset;
			}
		}
		return null;
	}
}
