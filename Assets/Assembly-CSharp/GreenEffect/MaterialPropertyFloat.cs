using System;
using UnityEngine;

namespace GreenEffect;

[Serializable]
public struct MaterialPropertyFloat : IMaterialPropertyT<float>, IMaterialProperty
{
	[SerializeField]
	private string m_Name;

	[SerializeField]
	private float m_Value;

	public string name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	public float value
	{
		get
		{
			return m_Value;
		}
		set
		{
			m_Value = value;
		}
	}

	public void SetToMaterial(Material material)
	{
		material.SetFloat(name, value);
	}

	public void SetToPropertyBlock(MaterialPropertyBlock propertyBlock)
	{
		propertyBlock.SetFloat(name, value);
	}
}
