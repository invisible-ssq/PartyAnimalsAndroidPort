using Impact.Interactions;
using Impact.TagLibrary;
using UnityEngine;

namespace Impact.Materials;

public abstract class ImpactMaterialBase : ScriptableObject, IImpactMaterial
{
	[SerializeField]
	private ImpactTagLibraryBase _tagLibrary;

	[SerializeField]
	private ImpactTagMask _materialTagsMask;

	public ImpactTagLibraryBase TagLibrary
	{
		get
		{
			return _tagLibrary;
		}
		set
		{
			_tagLibrary = value;
		}
	}

	public ImpactTagMask MaterialTagsMask
	{
		get
		{
			return _materialTagsMask;
		}
		set
		{
			_materialTagsMask = value;
		}
	}

	public ImpactMaterialComposition[] GetSingleMaterialComposition()
	{
		return new ImpactMaterialComposition[1]
		{
			new ImpactMaterialComposition(this, 1f)
		};
	}

	public abstract int GetInteractionResultsNonAlloc<T>(T interactionData, IInteractionResult[] results) where T : IInteractionData;

	public abstract bool HasInteractionWithTagMask(ImpactTagMask impactTagMask);

	public abstract void Preload();
}
