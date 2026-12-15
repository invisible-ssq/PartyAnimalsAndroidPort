using System.Collections.Generic;
using UnityEngine;

namespace GreenEffect;

[CreateAssetMenu(fileName = "MaterailPropertyData", menuName = "LUO_LI/MaterailPropertyData")]
public class MaterialPropertyData : ScriptableObject
{
	public List<MaterialPropertyFloat> floatProperties;

	public void ApplyData(IConfigurableRenderer renderTarget)
	{
		foreach (MaterialPropertyFloat floatProperty in floatProperties)
		{
			renderTarget.SetMaterialProperty(floatProperty);
		}
	}
}
