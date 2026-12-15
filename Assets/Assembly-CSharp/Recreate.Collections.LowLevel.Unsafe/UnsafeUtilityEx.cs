using System.Runtime.CompilerServices;
using Unity.Collections.LowLevel.Unsafe;

namespace Recreate.Collections.LowLevel.Unsafe;

public static class UnsafeUtilityEx
{
	public static ref T As<U, T>(ref U from)
	{
		return ref System.Runtime.CompilerServices.Unsafe.As<U, T>(ref from);
	}

	public unsafe static ref T AsRef<T>(void* ptr) where T : struct
	{
		return ref System.Runtime.CompilerServices.Unsafe.AsRef<T>(ptr);
	}

	public unsafe static ref T ArrayElementAsRef<T>(void* ptr, int index) where T : struct
	{
		return ref System.Runtime.CompilerServices.Unsafe.AsRef<T>((byte*)ptr + index * UnsafeUtility.SizeOf<T>());
	}
}
