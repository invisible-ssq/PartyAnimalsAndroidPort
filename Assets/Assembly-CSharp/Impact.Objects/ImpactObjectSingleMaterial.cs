using Impact.Materials;
using UnityEngine;

namespace Impact.Objects;

[AddComponentMenu("Impact/Impact Object Single Material", 0)]
public class ImpactObjectSingleMaterial : ImpactObjectBase
{
	[SerializeField]
	private ImpactMaterialBase _material;

	private ImpactMaterialComposition[] cachedMaterialTypeComposition;

	public ImpactMaterialBase Material
	{
		get
		{
			return _material;
		}
		set
		{
			_material = value;
			cachedMaterialTypeComposition = _material.GetSingleMaterialComposition();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		cachedMaterialTypeComposition = Material.GetSingleMaterialComposition();
	}

	public override int GetMaterialCompositionNonAlloc(Vector3 point, ImpactMaterialComposition[] results)
	{
		int num = Mathf.Min(results.Length, cachedMaterialTypeComposition.Length);
		for (int i = 0; i < num; i++)
		{
			results[i] = cachedMaterialTypeComposition[i];
		}
		return cachedMaterialTypeComposition.Length;
	}

	public override IImpactMaterial GetPrimaryMaterial(Vector3 point)
	{
		return GetPrimaryMaterial();
	}

	public override IImpactMaterial GetPrimaryMaterial()
	{
		return _material;
	}
}
