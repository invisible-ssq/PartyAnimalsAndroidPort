using UnityEngine;

namespace GreenEffect;

public struct MaterialPropertyTexture : IMaterialPropertyT<Texture>, IMaterialProperty
{
	public string name { get; set; }

	public Texture value { get; set; }

	public void SetToMaterial(Material material)
	{
		material.SetTexture(name, value);
	}

	public void SetToPropertyBlock(MaterialPropertyBlock propertyBlock)
	{
		propertyBlock.SetTexture(name, value);
	}
}
