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
public class TexturePreset : BasePreset
{
	[SerializeField]
	private int m_MasterTextureLimit;

	public int masterTextureLimit
	{
		get
		{
			return m_MasterTextureLimit;
		}
		set
		{
			m_MasterTextureLimit = value;
		}
	}
}
