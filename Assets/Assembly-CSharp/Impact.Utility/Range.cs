using System;
using UnityEngine;

namespace Impact.Utility;

[Serializable]
public struct Range
{
	public float Min;

	public float Max;

	public Range(float min, float max)
	{
		Min = min;
		Max = max;
	}

	public bool IsInRange(float f)
	{
		return f >= Min && f <= Max;
	}

	public float Clamp(float f)
	{
		return Mathf.Clamp(f, Min, Max);
	}

	public float RandomInRange()
	{
		return UnityEngine.Random.Range(Min, Max);
	}

	public int RandomInRangeInteger()
	{
		return (int)UnityEngine.Random.Range(Min, Max + 1f);
	}

	public float Lerp(float t)
	{
		return Min + (Max - Min) * t;
	}

	public float Normalize(float val)
	{
		if (val == Min && val == Max)
		{
			return 1f;
		}
		if (val <= Min)
		{
			return 0f;
		}
		if (val >= Max)
		{
			return 1f;
		}
		return (val - Min) / (Max - Min);
	}

	public float NormalizeUnclamped(float val)
	{
		return (val - Min) / (Max - Min);
	}

	public float Distance()
	{
		return Max - Min;
	}
}
