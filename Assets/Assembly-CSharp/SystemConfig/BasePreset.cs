using System;
using UnityEngine;

namespace SystemConfig;

[Serializable]
public abstract class BasePreset
{
	[SerializeField]
	private QualityLevel m_Level;

	public QualityLevel level
	{
		get
		{
			return m_Level;
		}
		set
		{
			m_Level = value;
		}
	}
}
