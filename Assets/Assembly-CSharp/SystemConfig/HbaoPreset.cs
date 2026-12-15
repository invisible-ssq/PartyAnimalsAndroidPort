using System;
using UnityEngine;

namespace SystemConfig;

[Serializable]
[AcceptLevel(new QualityLevel[]
{
	QualityLevel.Off,
	QualityLevel.Low,
	QualityLevel.Medium,
	QualityLevel.High
})]
public class HbaoPreset : BasePreset
{
	[SerializeField]
	private HBAO_Core.Quality m_Quality;

	[SerializeField]
	private HBAO_Core.Deinterleaving m_Deinterleaving;

	[SerializeField]
	private HBAO_Core.Resolution m_Resolution;

	[SerializeField]
	private HBAO_Core.NoiseType m_NoiseType;

	[SerializeField]
	private HBAO_Core.Blur m_Amount;

	[SerializeField]
	[Range(0f, 16f)]
	private float m_Sharpness;

	[SerializeField]
	private bool m_Downsample;

	public HBAO_Core.Quality quality => m_Quality;

	public HBAO_Core.Deinterleaving deinterleaving => m_Deinterleaving;

	public HBAO_Core.Resolution resolution => m_Resolution;

	public HBAO_Core.NoiseType noiseType => m_NoiseType;

	public HBAO_Core.Blur amount => m_Amount;

	public float sharpness => m_Sharpness;

	public bool downsample => m_Downsample;
}
