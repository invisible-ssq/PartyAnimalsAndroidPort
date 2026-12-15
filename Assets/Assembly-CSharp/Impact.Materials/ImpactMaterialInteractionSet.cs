using System;
using System.Collections.Generic;
using Impact.Interactions;
using UnityEngine;

namespace Impact.Materials;

[Serializable]
public class ImpactMaterialInteractionSet
{
	[Serializable]
	public struct TagMaskFilter
	{
		public ImpactTagMask TagMask;

		public bool ExactMatch;

		public bool CompareTagMask(ImpactTagMask tagMask)
		{
			if (ExactMatch)
			{
				return tagMask.Value == TagMask.Value;
			}
			return (tagMask.Value & TagMask.Value) != 0;
		}
	}

	[SerializeField]
	private string _name;

	[SerializeField]
	private TagMaskFilter _includeTagsFilter;

	[SerializeField]
	private TagMaskFilter _excludeTagsFilter;

	[SerializeField]
	private List<ImpactInteractionBase> _interactions = new List<ImpactInteractionBase>();

	public List<ImpactInteractionBase> Interactions => _interactions;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public TagMaskFilter IncludeTagsFilter
	{
		get
		{
			return _includeTagsFilter;
		}
		set
		{
			_includeTagsFilter = value;
		}
	}

	public TagMaskFilter ExcludeTagsFilter
	{
		get
		{
			return _excludeTagsFilter;
		}
		set
		{
			_excludeTagsFilter = value;
		}
	}

	public int InteractionCount => _interactions.Count;

	public ImpactInteractionBase this[int index]
	{
		get
		{
			return _interactions[index];
		}
		set
		{
			_interactions[index] = value;
		}
	}

	public bool CompareTagMaskFilters(ImpactTagMask tagMask)
	{
		return _includeTagsFilter.CompareTagMask(tagMask) && !_excludeTagsFilter.CompareTagMask(tagMask);
	}

	public void Preload()
	{
		foreach (ImpactInteractionBase interaction in _interactions)
		{
			interaction.Preload();
		}
	}

	public void AddInteraction(ImpactInteractionBase impactInteraction)
	{
		_interactions.Add(impactInteraction);
	}

	public void RemoveInteraction(int index)
	{
		_interactions.RemoveAt(index);
	}
}
