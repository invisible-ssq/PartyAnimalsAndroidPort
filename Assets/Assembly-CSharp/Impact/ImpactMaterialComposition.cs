using Impact.Materials;

namespace Impact;

public struct ImpactMaterialComposition
{
	public IImpactMaterial Material;

	public float CompositionValue;

	public ImpactMaterialComposition(IImpactMaterial material, float compositionValue)
	{
		Material = material;
		CompositionValue = compositionValue;
	}
}
