using System;
using Impact.TagLibrary;
using UnityEngine;

namespace Impact;

[Serializable]
public struct ImpactTagMask
{
	[SerializeField]
	private long _value;

	[SerializeField]
	private ImpactTagLibraryBase _tagLibrary;

	public long Value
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

	public ImpactTagMask(int maskValue, ImpactTagLibraryBase tagLibrary)
	{
		_value = maskValue;
		_tagLibrary = tagLibrary;
	}
}
