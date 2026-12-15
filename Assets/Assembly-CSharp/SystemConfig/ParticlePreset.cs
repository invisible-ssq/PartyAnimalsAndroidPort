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
public class ParticlePreset : BasePreset
{
	[SerializeField]
	private bool m_ShadowEnabled = true;

	[SerializeField]
	private bool m_FogEnabled = true;

	public bool shadowEnabled => m_ShadowEnabled;

	public bool fogEnabled => m_FogEnabled;
}
