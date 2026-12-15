using System;
using UnityEngine;

namespace Impact.Utility;

public static class Extensions
{
	public static int SetBit(this int bitmask, int pos)
	{
		return bitmask | (1 << pos);
	}

	public static int UnsetBit(this int bitmask, int pos)
	{
		return bitmask & ~(1 << pos);
	}

	public static bool IsBitSet(this int bitmask, int pos)
	{
		return (bitmask & (1 << pos)) != 0;
	}

	public static long SetBit(this long bitmask, int pos)
	{
		return bitmask | (1L << pos);
	}

	public static long UnsetBit(this long bitmask, int pos)
	{
		return bitmask & ~(1L << pos);
	}

	public static bool IsBitSet(this long bitmask, int pos)
	{
		return (bitmask & (1L << pos)) != 0;
	}

	public static float Round(this float num, int places)
	{
		return (float)Math.Round(num, places);
	}

	public static Vector3 Round(this Vector3 a, int places)
	{
		if (places < 0)
		{
			return a;
		}
		a.x = a.x.Round(places);
		a.y = a.y.Round(places);
		a.z = a.z.Round(places);
		return a;
	}

	public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
	{
		T component = gameObject.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		return gameObject.AddComponent<T>();
	}

	public static int IndexOf<T>(this T[] array, Predicate<T> predicate)
	{
		for (int i = 0; i < array.Length; i++)
		{
			if (predicate(array[i]))
			{
				return i;
			}
		}
		return -1;
	}
}
