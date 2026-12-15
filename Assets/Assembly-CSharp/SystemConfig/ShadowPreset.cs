using System;
using UnityEngine;

namespace SystemConfig;

[Serializable]
[AcceptLevel(new QualityLevel[]
{
	QualityLevel.Off,
	QualityLevel.Low,
	QualityLevel.Medium,
	QualityLevel.High,
	QualityLevel.Ultra
})]
public class ShadowPreset : BasePreset
{
	[SerializeField]
	private ShadowmaskMode m_ShadowmaskMode;

	[SerializeField]
	private ShadowQuality m_ShadowQuality;

	[SerializeField]
	private ShadowResolution m_ShadowResolution;

	[SerializeField]
	private int m_ShadowCascades;

	[SerializeField]
	private float m_ShadowCascade2Split;

	[SerializeField]
	private Vector3 m_ShadowCascade4Split;

	[SerializeField]
	private NGSS_Directional.ShadowMapResolution m_NgssResolutionDirectional;

	[SerializeField]
	private bool m_NgssUseInternalPcf;

	[SerializeField]
	private NGSS_Directional.PcfSampleSize m_NgssInternalPcfSampleSize;

	[Header("BASE SAMPLING")]
	[SerializeField]
	[Range(4f, 32f)]
	private int m_NgssDirectionalSamplingTest = 16;

	[SerializeField]
	[Range(8f, 128f)]
	private int m_NgssDirectionalSamplingFilter = 48;

	[Header("SHADOW SOFTNESS")]
	[SerializeField]
	[Range(0f, 3f)]
	private float m_NgssDirectionalShadowSoftness = 1f;

	[Header("PCSS")]
	[SerializeField]
	private bool m_PcssDirectionalEnabled;

	[SerializeField]
	private bool m_PcssDirectionalPenumbraMaskEnabled;

	[SerializeField]
	[Range(0f, 2f)]
	private float m_NgssDirectionalPcssSoftnessNear = 0.125f;

	[SerializeField]
	[Range(0f, 2f)]
	private float m_NgssDirectionalPcssSoftnessFar = 1f;

	[Header("DENOISER")]
	[SerializeField]
	[Range(0f, 4f)]
	private int m_NgssDirectionalDenoiserIterations = 2;

	[SerializeField]
	[Range(0f, 1f)]
	private float m_NgssDirectionalDenoiserBlur = 0.25f;

	[SerializeField]
	[Range(0.05f, 1f)]
	private float m_NgssDirectionalDenoiserEdgeTolerance = 0.5f;

	[Header("GLOBAL SETTINGS")]
	[SerializeField]
	private bool m_NgssUseInternalLocal = false;

	[SerializeField]
	[Range(4f, 32f)]
	private int m_NgssLocalSamplingTest = 16;

	[SerializeField]
	[Range(4f, 64f)]
	private int m_NgssLocalSamplingFilter = 48;

	[Header("LOCAL SETTINGS")]
	[SerializeField]
	private bool m_PcssLocalEnabled;

	[SerializeField]
	private bool m_NgssLocalKeepSoftness;

	[SerializeField]
	private float m_NgssLocalSoftness;

	public ShadowmaskMode shadowmaskMode => m_ShadowmaskMode;

	public ShadowQuality shadowQuality => m_ShadowQuality;

	public ShadowResolution shadowResolution => m_ShadowResolution;

	public int shadowCascades => m_ShadowCascades;

	public float shadowCascade2Split => m_ShadowCascade2Split;

	public Vector3 shadowCascade4Split => m_ShadowCascade4Split;

	public NGSS_Directional.ShadowMapResolution ngssResolutionDirectional => m_NgssResolutionDirectional;

	public bool ngssUseInternalPcf => m_NgssUseInternalPcf;

	public NGSS_Directional.PcfSampleSize ngssInternalPcfSampleSize => m_NgssInternalPcfSampleSize;

	public int ngssDirectionalSamplingTest => m_NgssDirectionalSamplingTest;

	public int ngssDirectionalSamplingFilter => m_NgssDirectionalSamplingFilter;

	public float ngssDirectionalShadowSoftness => m_NgssDirectionalShadowSoftness;

	public bool pcssDirectionalEnabled => m_PcssDirectionalEnabled;

	public bool pcssDirectionalPenumbraMaskEnabled => m_PcssDirectionalPenumbraMaskEnabled;

	public float ngssDirectionalPcssSoftnessNear => m_NgssDirectionalPcssSoftnessNear;

	public float ngssDirectionalPcssSoftnessFar => m_NgssDirectionalPcssSoftnessFar;

	public int ngssDirectionalDenoiserIterations => m_NgssDirectionalDenoiserIterations;

	public float ngssDirectionalDenoiserBlur => m_NgssDirectionalDenoiserBlur;

	public float ngssDirectionalDenoiserEdgeTolerance => m_NgssDirectionalDenoiserEdgeTolerance;

	public bool ngssUseInternalLocal => m_NgssUseInternalLocal;

	public int ngssLocalSamplingTest => m_NgssLocalSamplingTest;

	public int ngssLocalSamplingFilter => m_NgssLocalSamplingFilter;

	public bool pcssLocalEnabled => m_PcssLocalEnabled;

	public bool pcssLocalKeepSoftness => m_NgssLocalKeepSoftness;

	public float NgssLocalSoftness => m_NgssLocalSoftness;
}
