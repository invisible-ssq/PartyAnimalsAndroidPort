using System;
using OC;
using UnityEngine;

namespace SystemConfig;

[Serializable]
[AcceptLevel(new QualityLevel[]
{
	QualityLevel.Low,
	QualityLevel.Medium,
	QualityLevel.High
})]
public class CloudPreset : BasePreset
{
	[Header("General")]
	[SerializeField]
	private DownSampleFactor m_DownsampleFactor = DownSampleFactor.Half;

	[SerializeField]
	private bool m_Downsample2DClouds = false;

	[Header("Volumetric Clouds")]
	[SerializeField]
	private bool m_RenderVolumetricClouds = true;

	[SerializeField]
	private bool m_HighQualityClouds = false;

	[SerializeField]
	[Range(50f, 64000f)]
	private float m_CloudPlaneRadius = 16000f;

	[SerializeField]
	private CompositorResolution m_CompositorResolution = CompositorResolution._1024x1024;

	[SerializeField]
	[Range(1000f, 16000f)]
	private int m_ParticleCount = 16000;

	[Header("Atmosphere")]
	[SerializeField]
	private bool m_RenderAtmosphere = true;

	[SerializeField]
	private bool m_RenderScatteringMask = true;

	[SerializeField]
	private bool m_IncludeCascadedShadows = true;

	[SerializeField]
	private SampleCount m_ScatteringMaskSamples = SampleCount.Normal;

	[Header("Cloud Shadow")]
	[SerializeField]
	private bool m_ShadowEnabled = true;

	[SerializeField]
	private ShadowsResolution m_ShadowResolution = ShadowsResolution._512x512;

	public DownSampleFactor downsampleFactor => m_DownsampleFactor;

	public bool downsample2DClouds => m_Downsample2DClouds;

	public bool renderVolumetricClouds => m_RenderVolumetricClouds;

	public bool highQualityClouds => m_HighQualityClouds;

	public float cloudPlaneRadius => m_CloudPlaneRadius;

	public CompositorResolution compositorResolution => m_CompositorResolution;

	public int particleCount => m_ParticleCount;

	public bool renderAtmosphere => m_RenderAtmosphere;

	public bool renderScatteringMask => m_RenderScatteringMask;

	public bool includeCascadedShadows => m_IncludeCascadedShadows;

	public SampleCount scatteringMaskSamples => m_ScatteringMaskSamples;

	public bool shadowEnabled => m_ShadowEnabled;

	public ShadowsResolution shadowResolution => m_ShadowResolution;
}
