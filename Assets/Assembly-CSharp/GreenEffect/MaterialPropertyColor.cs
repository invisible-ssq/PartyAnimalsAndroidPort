using System;
using UnityEngine;

namespace GreenEffect;

[Serializable]
public struct MaterialPropertyColor : IMaterialPropertyT<Color>, IMaterialProperty
{
	[SerializeField]
	private string m_Name;

	[SerializeField]
	private Color m_Value;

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

	public Color value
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
		material.SetColor(name, value);
	}

	public void SetToPropertyBlock(MaterialPropertyBlock propertyBlock)
	{
		propertyBlock.SetColor(name, value);
	}
}
