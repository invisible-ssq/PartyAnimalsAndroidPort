using System;
using System.Collections.Generic;
using Unity.Collections;

namespace Recreate.Collections;

public static class ListExtensions
{
	public static bool RemoveSwapBack<T>(this List<T> list, T item)
	{
		int num = list.IndexOf(item);
		if (num < 0)
		{
			return false;
		}
		list.RemoveAtSwapBack(num);
		return true;
	}

	public static bool RemoveSwapBack<T>(this List<T> list, Predicate<T> matcher)
	{
		int num = list.FindIndex(matcher);
		if (num < 0)
		{
			return false;
		}
		list.RemoveAtSwapBack(num);
		return true;
	}

	public static void RemoveAtSwapBack<T>(this List<T> list, int index)
	{
		int index2 = list.Count - 1;
		list[index] = list[index2];
		list.RemoveAt(index2);
	}

	public static NativeList<T> ToNativeList<T>(this List<T> list, Allocator allocator) where T : unmanaged
	{
		NativeList<T> result = new NativeList<T>(list.Count, allocator);
		for (int i = 0; i < list.Count; i++)
		{
			result.AddNoResize(list[i]);
		}
		return result;
	}

	public static NativeArray<T> ToNativeArray<T>(this List<T> list, Allocator allocator) where T : unmanaged
	{
		NativeArray<T> result = new NativeArray<T>(list.Count, allocator);
		for (int i = 0; i < list.Count; i++)
		{
			result[i] = list[i];
		}
		return result;
	}
}
