using System.Collections.Generic;

namespace Knife.DeferredDecals;

public static class ListExtensions
{
	public static void ClearFast<T>(this List<T> list)
	{
		if (list.Count * 2 < list.Capacity)
		{
			list.RemoveRange(0, list.Count);
		}
		else
		{
			list.Clear();
		}
	}
}
