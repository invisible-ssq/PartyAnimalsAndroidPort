using System;
using UnityEngine;

namespace SystemConfig;

[Serializable]
[AcceptLevel(new QualityLevel[]
{
	QualityLevel.Low,
	QualityLevel.Medium,
	QualityLevel.High
})]
public class UiScenePreset : BasePreset
{
	[SerializeField]
	private bool m_HbaoEnabled = true;

	[SerializeField]
	[Header("TAA")]
	[Range(0.1f, 1f)]
	private float m_JitterSpread = 1f;

	[SerializeField]
	[Range(0f, 0.99f)]
	private float m_StationaryBlending = 0.95f;

	[SerializeField]
	[Range(0f, 0.99f)]
	private float m_MotionBlending = 0.85f;

	[SerializeField]
	[Range(0f, 3f)]
	private float m_Sharpness = 0.25f;

	public bool hbaoEnabled => m_HbaoEnabled;

	public float jitterSpread => m_JitterSpread;

	public float stationaryBlending => m_StationaryBlending;

	public float motionBlending => m_MotionBlending;

	public float sharpness => m_Sharpness;
}
