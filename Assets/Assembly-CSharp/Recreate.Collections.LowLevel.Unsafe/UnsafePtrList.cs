using System;
using System.Diagnostics;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace Recreate.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}")]
[DebuggerTypeProxy(typeof(UnsafePtrListDebugView))]
public struct UnsafePtrList : INativeList<IntPtr>, IDisposable
{
	public struct ParallelReader
	{
		[NativeDisableUnsafePtrRestriction]
		public unsafe readonly void** Ptr;

		public readonly int Length;

		public unsafe ParallelReader(void** ptr, int length)
		{
			Ptr = ptr;
			Length = length;
		}

		public unsafe int IndexOf(void* value)
		{
			for (int i = 0; i < Length; i++)
			{
				if (Ptr[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		public unsafe bool Contains(void* value)
		{
			return IndexOf(value) != -1;
		}
	}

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

		public unsafe void AddNoResize(void* value)
		{
			ListData->AddNoResize((IntPtr)value);
		}

		public unsafe void AddRangeNoResize(void** ptr, int length)
		{
			ListData->AddRangeNoResize<IntPtr>(ptr, length);
		}

		public unsafe void AddRangeNoResize(UnsafePtrList list)
		{
			ListData->AddRangeNoResize<IntPtr>(list.Ptr, list.Length);
		}
	}

	[NativeDisableUnsafePtrRestriction]
	public unsafe readonly void** Ptr;

	public readonly int length;

	public readonly int capacity;

	public readonly AllocatorManager.AllocatorHandle Allocator;

	public int Length
	{
		get
		{
			return length;
		}
		set
		{
		}
	}

	public int Capacity
	{
		get
		{
			return capacity;
		}
		set
		{
		}
	}

	public unsafe IntPtr this[int index]
	{
		get
		{
			return new IntPtr(Ptr[index]);
		}
		set
		{
			Ptr[index] = (void*)value;
		}
	}

	public unsafe bool IsCreated => Ptr != null;

	public unsafe ref IntPtr ElementAt(int index)
	{
		return ref *(IntPtr*)((byte*)Ptr + (nint)index * (nint)sizeof(IntPtr));
	}

	public unsafe UnsafePtrList(void** ptr, int length)
	{
		Ptr = ptr;
		this.length = length;
		capacity = length;
		Allocator = AllocatorManager.None;
	}

	public unsafe UnsafePtrList(int initialCapacity, AllocatorManager.AllocatorHandle allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		Ptr = null;
		length = 0;
		capacity = 0;
		Allocator = AllocatorManager.None;
		int size = IntPtr.Size;
		this.ListData() = new UnsafeList(size, size, initialCapacity, allocator, options);
	}

	public unsafe UnsafePtrList(int initialCapacity, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		Ptr = null;
		length = 0;
		capacity = 0;
		Allocator = AllocatorManager.None;
		int size = IntPtr.Size;
		this.ListData() = new UnsafeList(size, size, initialCapacity, allocator, options);
	}

	public unsafe static UnsafePtrList* Create(void** ptr, int length)
	{
		UnsafePtrList* ptr2 = AllocatorManager.Allocate<UnsafePtrList>(AllocatorManager.Persistent);
		*ptr2 = new UnsafePtrList(ptr, length);
		return ptr2;
	}

	public unsafe static UnsafePtrList* Create(int initialCapacity, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		UnsafePtrList* ptr = AllocatorManager.Allocate<UnsafePtrList>(allocator);
		*ptr = new UnsafePtrList(initialCapacity, allocator, options);
		return ptr;
	}

	public unsafe static void Destroy(UnsafePtrList* listData)
	{
		AllocatorManager.AllocatorHandle handle = (((*listData).ListData().Allocator.Value == AllocatorManager.Invalid.Value) ? AllocatorManager.Persistent : (*listData).ListData().Allocator);
		listData->Dispose();
		AllocatorManager.Free(handle, listData);
	}

	public void Dispose()
	{
		this.ListData().Dispose();
	}

	public JobHandle Dispose(JobHandle inputDeps)
	{
		return this.ListData().Dispose(inputDeps);
	}

	public void Clear()
	{
		this.ListData().Clear();
	}

	public void Resize(int length, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		this.ListData().Resize<IntPtr>(length, options);
	}

	public void SetCapacity(int capacity)
	{
		this.ListData().SetCapacity<IntPtr>(capacity);
	}

	public void TrimExcess()
	{
		this.ListData().TrimExcess<IntPtr>();
	}

	public unsafe int IndexOf(void* value)
	{
		for (int i = 0; i < Length; i++)
		{
			if (Ptr[i] == value)
			{
				return i;
			}
		}
		return -1;
	}

	public unsafe bool Contains(void* value)
	{
		return IndexOf(value) != -1;
	}

	public unsafe void AddNoResize(void* value)
	{
		this.ListData().AddNoResize((IntPtr)value);
	}

	public unsafe void AddRangeNoResize(void** ptr, int length)
	{
		this.ListData().AddRangeNoResize<IntPtr>(ptr, length);
	}

	public unsafe void AddRangeNoResize(UnsafePtrList list)
	{
		this.ListData().AddRangeNoResize<IntPtr>(list.Ptr, list.Length);
	}

	public unsafe void Add(void* value)
	{
		this.ListData().Add((IntPtr)value);
	}

	public void AddRange(UnsafePtrList list)
	{
		this.ListData().AddRange<IntPtr>(list.ListData());
	}

	public void RemoveAtSwapBack(int index)
	{
		this.ListData().RemoveAtSwapBack<IntPtr>(index);
	}

	public void RemoveRangeSwapBack(int begin, int end)
	{
		this.ListData().RemoveRangeSwapBack<IntPtr>(begin, end);
	}

	public void RemoveAt(int index)
	{
		this.ListData().RemoveAt<IntPtr>(index);
	}

	public void RemoveRange(int begin, int end)
	{
		this.ListData().RemoveRange<IntPtr>(begin, end);
	}

	public unsafe ParallelReader AsParallelReader()
	{
		return new ParallelReader(Ptr, Length);
	}

	public unsafe ParallelWriter AsParallelWriter()
	{
		return new ParallelWriter(Ptr, (UnsafeList*)UnsafeUtility.AddressOf(ref this));
	}
}
