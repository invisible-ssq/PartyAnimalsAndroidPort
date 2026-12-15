using System.Collections.Generic;

namespace NeoAi;

public static class ListExtra
{
	public static void Resize<T>(this List<T> list, int sz, T c) where T : new()
	{
		int count = list.Count;
		if (sz < count)
		{
			list.RemoveRange(sz, count - sz);
		}
		else if (sz > count)
		{
			if (sz > list.Capacity)
			{
				list.Capacity = sz;
			}
			for (int i = 0; i < sz - count; i++)
			{
				list.Add(new T());
			}
		}
	}

	public static void Resize<T>(this List<T> list, int sz) where T : new()
	{
		list.Resize(sz, new T());
	}
}
