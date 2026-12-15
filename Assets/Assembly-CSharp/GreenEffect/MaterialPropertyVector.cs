using System;
using UnityEngine;

namespace GreenEffect;

[Serializable]
public struct MaterialPropertyVector : IMaterialPropertyT<Vector4>, IMaterialProperty
{
	[SerializeField]
	private string m_Name;

	[SerializeField]
	private Vector4 m_Value;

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

	public Vector4 value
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
		material.SetVector(name, value);
	}

	public void SetToPropertyBlock(MaterialPropertyBlock propertyBlock)
	{
		propertyBlock.SetVector(name, value);
	}
}
