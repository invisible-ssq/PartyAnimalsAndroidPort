using System;

namespace Recreate.Collections.LowLevel.Unsafe;

internal static class UnsafeListExtensions
{
	public static ref UnsafeList ListData<T>(this ref UnsafeList<T> from) where T : unmanaged
	{
		return ref UnsafeUtilityEx.As<UnsafeList<T>, UnsafeList>(ref from);
	}

	public unsafe static int IndexOf<T, U>(this UnsafeList<T> list, U value) where T : unmanaged, IEquatable<U>
	{
		return NativeArrayExtensions.IndexOf<T, U>(list.Ptr, list.Length, value);
	}

	public static bool Contains<T, U>(this UnsafeList<T> list, U value) where T : unmanaged, IEquatable<U>
	{
		return list.IndexOf(value) != -1;
	}

	public unsafe static int IndexOf<T, U>(this UnsafeList<T>.ParallelReader list, U value) where T : unmanaged, IEquatable<U>
	{
		return NativeArrayExtensions.IndexOf<T, U>(list.Ptr, list.Length, value);
	}

	public static bool Contains<T, U>(this UnsafeList<T>.ParallelReader list, U value) where T : unmanaged, IEquatable<U>
	{
		return list.IndexOf(value) != -1;
	}
}
