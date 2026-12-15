using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using Recreate.Collections;
using Unity.Burst;
using Unity.Burst.CompilerServices;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace Unity.Collections;

public static class CollectionHelper
{
	[StructLayout(LayoutKind.Explicit)]
	internal struct LongDoubleUnion
	{
		[FieldOffset(0)]
		public long longValue;

		[FieldOffset(0)]
		public double doubleValue;
	}

	public const int CacheLineSize = 64;

	public static int Log2Floor(int value)
	{
		return 31 - math.lzcnt((uint)value);
	}

	public static int Log2Ceil(int value)
	{
		return 32 - math.lzcnt((uint)(value - 1));
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	public static void CheckIntPositivePowerOfTwo(int value)
	{
		if (value <= 0 || (value & (value - 1)) != 0)
		{
			throw new ArgumentException("Alignment requested: {value} is not a non-zero, positive power of two.");
		}
	}

	public static int Align(int size, int alignmentPowerOfTwo)
	{
		if (alignmentPowerOfTwo == 0)
		{
			return size;
		}
		return (size + alignmentPowerOfTwo - 1) & ~(alignmentPowerOfTwo - 1);
	}

	public unsafe static bool IsAligned(void* p, int alignmentPowerOfTwo)
	{
		return ((ulong)p & (ulong)((long)alignmentPowerOfTwo - 1L)) == 0;
	}

	public static bool IsAligned(ulong offset, int alignmentPowerOfTwo)
	{
		return (offset & (ulong)((long)alignmentPowerOfTwo - 1L)) == 0;
	}

	public static bool IsPowerOfTwo(int value)
	{
		return (value & (value - 1)) == 0;
	}

	public unsafe static uint Hash(void* pointer, int bytes)
	{
		ulong num = 5381uL;
		while (bytes > 0)
		{
			ulong num2 = ((byte*)pointer)[--bytes];
			num = (num << 5) + num + num2;
		}
		return (uint)num;
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[BurstDiscard]
	public static void CheckIsUnmanaged<T>()
	{
		if (!UnsafeUtility.IsValidNativeContainerElementType<T>())
		{
			throw new ArgumentException($"{typeof(T)} used in native collection is not blittable, not primitive, or contains a type tagged as NativeContainer");
		}
	}

	internal static void WriteLayout(Type type)
	{
		Console.WriteLine("   Offset | Bytes  | Name     Layout: {0}", type.Name);
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			Console.WriteLine("   {0, 6} | {1, 6} | {2}", Marshal.OffsetOf(type, fieldInfo.Name), Marshal.SizeOf(fieldInfo.FieldType), fieldInfo.Name);
		}
	}

	internal static bool ShouldDeallocate(Allocator allocator)
	{
		return allocator > Allocator.None;
	}

	internal static bool ShouldDeallocate(AllocatorManager.AllocatorHandle allocator)
	{
		return allocator.Value > 1;
	}

	[return: AssumeRange(0L, 2147483647L)]
	internal static int AssumePositive(int x)
	{
		return x;
	}
}
