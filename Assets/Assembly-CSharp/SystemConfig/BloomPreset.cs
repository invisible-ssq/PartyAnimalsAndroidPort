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
public class BloomPreset : BasePreset
{
	[SerializeField]
	private bool m_AntiFlicker;

	[SerializeField]
	private bool m_Ultra;

	[SerializeField]
	private bool m_QuickerBlur;

	public bool antiFlicker => m_AntiFlicker;

	public bool ultra => m_Ultra;

	public bool quickerBlur => m_QuickerBlur;
}
