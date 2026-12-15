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
public class DofPreset : BasePreset
{
	[SerializeField]
	[Range(1f, 5f)]
	private int m_Downsampling = 2;

	[SerializeField]
	[Range(2f, 16f)]
	private int m_MaxSamples = 4;

	[SerializeField]
	private bool m_Transparency;

	[SerializeField]
	[Range(1f, 4f)]
	private float m_TransparencyDownsampling = 1f;

	public int downsampling => m_Downsampling;

	public int maxSamples => m_MaxSamples;

	public bool transparency => m_Transparency;

	public float transparencyDownsampling => m_TransparencyDownsampling;
}
