using System.Collections.Generic;
using Impact.Interactions;
using UnityEngine;

namespace Impact.Materials;

[CreateAssetMenu(fileName = "New Impact Material", menuName = "Impact/Impact Material", order = 1)]
public class ImpactMaterial : ImpactMaterialBase
{
	[SerializeField]
	private List<ImpactMaterialInteractionSet> _interactionSets = new List<ImpactMaterialInteractionSet>();

	[SerializeField]
	private ImpactTagMask _fallbackTagMask;

	public List<ImpactMaterialInteractionSet> InteractionSets => _interactionSets;

	public ImpactTagMask FallbackTagMask
	{
		get
		{
			return _fallbackTagMask;
		}
		set
		{
			_fallbackTagMask = value;
		}
	}

	public int InteractionSetCount => _interactionSets.Count;

	public ImpactMaterialInteractionSet this[int index]
	{
		get
		{
			return _interactionSets[index];
		}
		set
		{
			_interactionSets[index] = value;
		}
	}

	public override int GetInteractionResultsNonAlloc<T>(T interactionData, IInteractionResult[] results)
	{
		int count = 0;
		ImpactTagMask tagMask = interactionData.TagMask ?? FallbackTagMask;
		for (int i = 0; i < InteractionSetCount || count >= results.Length; i++)
		{
			ImpactMaterialInteractionSet interactionSet = _interactionSets[i];
			populateCollisionResultsForInteractionSet(interactionData, interactionSet, tagMask, results, ref count);
		}
		return count;
	}

	public override bool HasInteractionWithTagMask(ImpactTagMask impactTagMask)
	{
		for (int i = 0; i < InteractionSetCount; i++)
		{
			ImpactMaterialInteractionSet impactMaterialInteractionSet = _interactionSets[i];
			if (impactMaterialInteractionSet.CompareTagMaskFilters(impactTagMask))
			{
				return true;
			}
		}
		return false;
	}

	private void populateCollisionResultsForInteractionSet<T>(T interactionData, ImpactMaterialInteractionSet interactionSet, ImpactTagMask tagMask, IInteractionResult[] results, ref int count) where T : IInteractionData
	{
		if (!interactionSet.CompareTagMaskFilters(tagMask))
		{
			return;
		}
		for (int i = 0; i < interactionSet.InteractionCount || count >= results.Length; i++)
		{
			IInteractionResult interactionResult = interactionSet[i].GetInteractionResult(interactionData);
			if (interactionResult == null)
			{
				break;
			}
			if (interactionResult.IsValid)
			{
				results[count] = interactionResult;
				count++;
			}
			else
			{
				interactionResult.Dispose();
			}
		}
	}

	public override void Preload()
	{
		foreach (ImpactMaterialInteractionSet interactionSet in _interactionSets)
		{
			interactionSet.Preload();
		}
	}

	public void AddInteractionSet(ImpactMaterialInteractionSet item)
	{
		_interactionSets.Add(item);
	}

	public void RemoveInteractionSet(int index)
	{
		_interactionSets.RemoveAt(index);
	}

	public void ClearInteractionSets()
	{
		_interactionSets.Clear();
	}
}
