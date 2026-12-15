using System;
using Impact.TagLibrary;
using UnityEngine;

namespace Impact;

[Serializable]
public struct ImpactTag
{
	[SerializeField]
	private int _value;

	[SerializeField]
	private ImpactTagLibraryBase _tagLibrary;

	public int Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	public ImpactTag(int tagValue, ImpactTagLibraryBase tagLibrary)
	{
		_value = tagValue;
		_tagLibrary = tagLibrary;
	}

	public ImpactTagMask GetTagMask()
	{
		return new ImpactTagMask(1 << Value, _tagLibrary);
	}
}
