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
public class MotionBlurPreset : BasePreset
{
	[SerializeField]
	[Range(4f, 32f)]
	private int m_SampleCount;

	[SerializeField]
	private float m_ShutterAngle = 360f;

	public int sampleCount => m_SampleCount;

	public float shutterAngle => m_ShutterAngle;
}
