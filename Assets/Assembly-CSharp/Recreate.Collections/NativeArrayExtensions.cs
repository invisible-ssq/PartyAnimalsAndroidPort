using System;
using Recreate.Collections.LowLevel.Unsafe;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace Recreate.Collections;

public static class NativeArrayExtensions
{
	public unsafe static bool Contains<T, U>(this NativeArray<T> array, U value) where T : struct, IEquatable<U>
	{
		return IndexOf<T, U>(array.GetUnsafeReadOnlyPtr(), array.Length, value) != -1;
	}

	public unsafe static int IndexOf<T, U>(this NativeArray<T> array, U value) where T : struct, IEquatable<U>
	{
		return IndexOf<T, U>(array.GetUnsafeReadOnlyPtr(), array.Length, value);
	}

	public unsafe static bool Contains<T, U>(this NativeList<T> list, U value) where T : struct, IEquatable<U>
	{
		return IndexOf<T, U>(list.GetUnsafeReadOnlyPtr(), list.Length, value) != -1;
	}

	public unsafe static int IndexOf<T, U>(this NativeList<T> list, U value) where T : struct, IEquatable<U>
	{
		return IndexOf<T, U>(list.GetUnsafeReadOnlyPtr(), list.Length, value);
	}

	public unsafe static bool Contains<T, U>(void* ptr, int length, U value) where T : struct, IEquatable<U>
	{
		return IndexOf<T, U>(ptr, length, value) != -1;
	}

	public static int IndexOf<T>(this NativeArray<T> array, T value) where T : struct, IComparable<T>
	{
		for (int i = 0; i != array.Length; i++)
		{
			if (array[i].CompareTo(value) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public unsafe static int IndexOf<T, U>(void* ptr, int length, U value) where T : struct, IEquatable<U>
	{
		for (int i = 0; i != length; i++)
		{
			if (UnsafeUtility.ReadArrayElement<T>(ptr, i).Equals(value))
			{
				return i;
			}
		}
		return -1;
	}

	public unsafe static NativeArray<U> Reinterpret<T, U>(this NativeArray<T> array) where T : struct where U : struct
	{
		int num = UnsafeUtility.SizeOf<T>();
		int num2 = UnsafeUtility.SizeOf<U>();
		long num3 = (long)array.Length * (long)num;
		long num4 = num3 / num2;
		void* unsafeBufferPointerWithoutChecks = NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(array);
		return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<U>(unsafeBufferPointerWithoutChecks, (int)num4, Allocator.None);
	}

	public static bool ArraysEqual<T>(this NativeArray<T> array, NativeArray<T> other) where T : struct, IEquatable<T>
	{
		if (array.Length != other.Length)
		{
			return false;
		}
		for (int i = 0; i != array.Length; i++)
		{
			if (!array[i].Equals(other[i]))
			{
				return false;
			}
		}
		return true;
	}
}
