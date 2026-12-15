using UnityEngine;

namespace GreenEffect;

public interface IMaterialProperty
{
	string name { get; }

	void SetToMaterial(Material mat);

	void SetToPropertyBlock(MaterialPropertyBlock propertyBlock);
}
