using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Recreate.Collections.LowLevel.Unsafe;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace Recreate.Collections;

[NativeContainer]
[DebuggerDisplay("Length = {Length}")]
[DebuggerTypeProxy(typeof(NativeListDebugView<>))]
public struct NativeList<T> : INativeList<T>, IEnumerable<T>, IEnumerable, IDisposable where T : struct
{
	[NativeContainer]
	[NativeContainerIsAtomicWriteOnly]
	public struct ParallelWriter
	{
		[NativeDisableUnsafePtrRestriction]
		public unsafe readonly void* Ptr;

		[NativeDisableUnsafePtrRestriction]
		public unsafe UnsafeList* ListData;

		public unsafe ParallelWriter(void* ptr, UnsafeList* listData)
		{
			Ptr = ptr;
			ListData = listData;
		}

		public unsafe void AddNoResize(T value)
		{
			int index = Interlocked.Increment(ref ListData->Length) - 1;
			UnsafeUtility.WriteArrayElement(Ptr, index, value);
		}

		private unsafe void AddRangeNoResize(int sizeOf, int alignOf, void* ptr, int length)
		{
			int num = Interlocked.Add(ref ListData->Length, length) - length;
			void* destination = (byte*)Ptr + num * sizeOf;
			UnsafeUtility.MemCpy(destination, ptr, length * sizeOf);
		}

		public unsafe void AddRangeNoResize(void* ptr, int length)
		{
			AddRangeNoResize(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), ptr, CollectionHelper.AssumePositive(length));
		}

		public unsafe void AddRangeNoResize(UnsafeList list)
		{
			AddRangeNoResize(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), list.Ptr, list.Length);
		}

		public unsafe void AddRangeNoResize(NativeList<T> list)
		{
			AddRangeNoResize(*list.m_ListData);
		}
	}

	[NativeDisableUnsafePtrRestriction]
	internal unsafe UnsafeList* m_ListData;

	internal Allocator m_DeprecatedAllocator;

	public unsafe T this[int index]
	{
		get
		{
			return UnsafeUtility.ReadArrayElement<T>(m_ListData->Ptr, CollectionHelper.AssumePositive(index));
		}
		set
		{
			UnsafeUtility.WriteArrayElement(m_ListData->Ptr, CollectionHelper.AssumePositive(index), value);
		}
	}

	public unsafe int Length
	{
		get
		{
			return CollectionHelper.AssumePositive(m_ListData->Length);
		}
		set
		{
			m_ListData->Resize<T>(value, NativeArrayOptions.ClearMemory);
		}
	}

	public unsafe int Capacity
	{
		get
		{
			return CollectionHelper.AssumePositive(m_ListData->Capacity);
		}
		set
		{
			m_ListData->SetCapacity<T>(value);
		}
	}

	public unsafe bool IsCreated => m_ListData != null;

	public NativeList(Allocator allocator)
		: this(1, allocator, 2)
	{
	}

	public NativeList(int initialCapacity, Allocator allocator)
		: this(initialCapacity, allocator, 2)
	{
	}

	private unsafe NativeList(int initialCapacity, Allocator allocator, int disposeSentinelStackDepth)
	{
		long num = (long)UnsafeUtility.SizeOf<T>() * (long)initialCapacity;
		m_ListData = UnsafeList.Create(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), initialCapacity, allocator);
		m_DeprecatedAllocator = allocator;
	}

	public unsafe ref T ElementAt(int index)
	{
		return ref UnsafeUtilityEx.ArrayElementAsRef<T>(m_ListData->Ptr, index);
	}

	public unsafe UnsafeList* GetUnsafeList()
	{
		return m_ListData;
	}

	public unsafe void AddNoResize(T value)
	{
		m_ListData->AddNoResize(value);
	}

	public unsafe void AddRangeNoResize(void* ptr, int length)
	{
		m_ListData->AddRangeNoResize<T>(ptr, length);
	}

	public unsafe void AddRangeNoResize(NativeList<T> list)
	{
		m_ListData->AddRangeNoResize<T>(*list.m_ListData);
	}

	public unsafe void Add(T value)
	{
		m_ListData->Add(value);
	}

	public unsafe void AddRange(NativeArray<T> elements)
	{
		AddRange(elements.GetUnsafeReadOnlyPtr(), elements.Length);
	}

	public unsafe void AddRange(void* elements, int count)
	{
		m_ListData->AddRange<T>(elements, CollectionHelper.AssumePositive(count));
	}

	public unsafe void RemoveAtSwapBack(int index)
	{
		m_ListData->RemoveAtSwapBack<T>(CollectionHelper.AssumePositive(index));
	}

	public unsafe void RemoveRangeSwapBack(int begin, int end)
	{
		m_ListData->RemoveRangeSwapBack<T>(CollectionHelper.AssumePositive(begin), CollectionHelper.AssumePositive(end));
	}

	public unsafe void RemoveAt(int index)
	{
		m_ListData->RemoveAt<T>(CollectionHelper.AssumePositive(index));
	}

	public unsafe void RemoveRange(int begin, int end)
	{
		m_ListData->RemoveRange<T>(begin, end);
	}

	public unsafe void Dispose()
	{
		UnsafeList.Destroy(m_ListData);
		m_ListData = null;
	}

	public unsafe JobHandle Dispose(JobHandle inputDeps)
	{
		NativeListDisposeJob jobData = default(NativeListDisposeJob);
		jobData.Data = new NativeListDispose
		{
			m_ListData = m_ListData
		};
		JobHandle result = jobData.Schedule(inputDeps);
		m_ListData = null;
		return result;
	}

	public unsafe void Clear()
	{
		m_ListData->Clear();
	}

	public static implicit operator NativeArray<T>(NativeList<T> nativeList)
	{
		return nativeList.AsArray();
	}

	public unsafe NativeArray<T> AsArray()
	{
		return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<T>(m_ListData->Ptr, m_ListData->Length, Allocator.None);
	}

	public unsafe NativeArray<T> AsDeferredJobArray()
	{
		byte* listData = (byte*)m_ListData;
		listData++;
		return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<T>(listData, 0, Allocator.None);
	}

	public T[] ToArray()
	{
		return AsArray().ToArray();
	}

	public NativeArray<T> ToArray(Allocator allocator)
	{
		NativeArray<T> result = new NativeArray<T>(Length, allocator, NativeArrayOptions.UninitializedMemory);
		result.CopyFrom(this);
		return result;
	}

	public NativeArray<T>.Enumerator GetEnumerator()
	{
		NativeArray<T> array = AsArray();
		return new NativeArray<T>.Enumerator(ref array);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		throw new NotImplementedException();
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		throw new NotImplementedException();
	}

	public void CopyFrom(T[] array)
	{
		Resize(array.Length, NativeArrayOptions.UninitializedMemory);
		AsArray().CopyFrom(array);
	}

	public unsafe void Resize(int length, NativeArrayOptions options)
	{
		m_ListData->Resize(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), length, options);
	}

	public void ResizeUninitialized(int length)
	{
		Resize(length, NativeArrayOptions.UninitializedMemory);
	}

	public unsafe ParallelWriter AsParallelWriter()
	{
		return new ParallelWriter(m_ListData->Ptr, m_ListData);
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckSufficientCapacity(int capacity, int length)
	{
		if (capacity < length)
		{
			throw new Exception($"Length {length} exceeds capacity Capacity {capacity}");
		}
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckIndexInRange(int value, int length)
	{
		if (value < 0)
		{
			throw new IndexOutOfRangeException($"Value {value} must be positive.");
		}
		if ((uint)value >= (uint)length)
		{
			throw new IndexOutOfRangeException($"Value {value} is out of range in NativeList of '{length}' Length.");
		}
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckCapacityInRange(int value, int length)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException($"Value {value} must be positive.");
		}
		if ((uint)value < (uint)length)
		{
			throw new ArgumentOutOfRangeException($"Value {value} is out of range in NativeList of '{length}' Length.");
		}
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckArgInRange(int value, int length)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException($"Value {value} must be positive.");
		}
		if ((uint)value >= (uint)length)
		{
			throw new ArgumentOutOfRangeException($"Value {value} is out of range in NativeList of '{length}' Length.");
		}
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckArgPositive(int value)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException($"Value {value} must be positive.");
		}
	}
}
