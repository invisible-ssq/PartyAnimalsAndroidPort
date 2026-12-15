using System.Collections.Generic;

namespace GreenEffect;

public static class ArrayExternal
{
	public static bool HaveIdConflict<T0, T1>(this IList<T0> list, T1 key) where T0 : IUniqueElement<T1> where T1 : struct
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].uniqueID.Equals(key))
			{
				return true;
			}
		}
		return false;
	}

	public static bool TryGetExist<T0, T1>(this IList<T0> list, T1 key, out T0 exists) where T0 : IUniqueElement<T1> where T1 : struct
	{
		exists = default(T0);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].uniqueID.Equals(key))
			{
				exists = list[i];
				return true;
			}
		}
		return false;
	}

	public static bool TryGetExistIndex<T0, T1>(this IList<T0> list, T1 key, out int exists) where T0 : IUniqueElement<T1> where T1 : struct
	{
		exists = -1;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].uniqueID.Equals(key))
			{
				exists = i;
				return true;
			}
		}
		return false;
	}
}
