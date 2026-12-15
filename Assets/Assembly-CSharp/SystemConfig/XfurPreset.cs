using System;
using UnityEngine;

namespace SystemConfig;

[Serializable]
[AcceptLevel(new QualityLevel[]
{
	QualityLevel.Low,
	QualityLevel.High
})]
public class XfurPreset : BasePreset
{
	[SerializeField]
	private int m_FurmatSamples;

	public int furmatSamples
	{
		get
		{
			return m_FurmatSamples;
		}
		set
		{
			m_FurmatSamples = value;
		}
	}
}
