using System.Collections.Generic;

namespace NeoAi;

public static class QuickSort<T>
{
	private static void swap(T[] list, int a, int b)
	{
		T val = list[a];
		list[a] = list[b];
		list[b] = val;
	}

	private static int partition(T[] list, int left, int right, int pivotidx)
	{
		T y = list[pivotidx];
		swap(list, right, pivotidx);
		for (int i = left; i < right; i++)
		{
			if (Comparer<T>.Default.Compare(list[i], y) < 0)
			{
				swap(list, i, left);
				left++;
			}
		}
		swap(list, left, right);
		return left;
	}

	private static void _quickSort(T[] list, int left, int right)
	{
		if (right > left)
		{
			int pivotidx = left;
			pivotidx = partition(list, left, right, pivotidx);
			_quickSort(list, left, pivotidx);
			_quickSort(list, pivotidx + 1, right);
		}
	}

	public static T[] sort(T[] list)
	{
		_quickSort(list, 0, list.Length - 1);
		return list;
	}
}
