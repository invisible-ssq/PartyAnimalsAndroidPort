using System;
using System.Diagnostics;
using System.Threading;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace Recreate.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}")]
public struct UnsafeList : IDisposable
{
	public struct ParallelReader
	{
		[NativeDisableUnsafePtrRestriction]
		public unsafe readonly void* Ptr;

		public readonly int Length;

		public unsafe ParallelReader(void* ptr, int length)
		{
			Ptr = ptr;
			Length = length;
		}

		public unsafe int IndexOf<T>(T value) where T : struct, IEquatable<T>
		{
			return NativeArrayExtensions.IndexOf<T, T>(Ptr, Length, value);
		}

		public bool Contains<T>(T value) where T : struct, IEquatable<T>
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

		public unsafe void AddNoResize<T>(T value) where T : struct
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

		public unsafe void AddRangeNoResize<T>(void* ptr, int length) where T : struct
		{
			AddRangeNoResize(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), ptr, length);
		}

		public unsafe void AddRangeNoResize<T>(UnsafeList list) where T : struct
		{
			AddRangeNoResize(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), list.Ptr, list.Length);
		}
	}

	[NativeDisableUnsafePtrRestriction]
	public unsafe void* Ptr;

	public int Length;

	public int Capacity;

	public AllocatorManager.AllocatorHandle Allocator;

	public unsafe bool IsCreated => Ptr != null;

	public unsafe UnsafeList(Allocator allocator)
	{
		Ptr = null;
		Length = 0;
		Capacity = 0;
		Allocator = allocator;
	}

	public unsafe UnsafeList(void* ptr, int length)
	{
		Ptr = ptr;
		Length = length;
		Capacity = length;
		Allocator = Unity.Collections.Allocator.None;
	}

	public unsafe UnsafeList(int sizeOf, int alignOf, int initialCapacity, AllocatorManager.AllocatorHandle allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		Allocator = allocator;
		Ptr = null;
		Length = 0;
		Capacity = 0;
		if (initialCapacity != 0)
		{
			SetCapacity(sizeOf, alignOf, initialCapacity);
		}
		if (options == NativeArrayOptions.ClearMemory && Ptr != null)
		{
			UnsafeUtility.MemClear(Ptr, Capacity * sizeOf);
		}
	}

	public unsafe UnsafeList(int sizeOf, int alignOf, int initialCapacity, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		Allocator = allocator;
		Ptr = null;
		Length = 0;
		Capacity = 0;
		if (initialCapacity != 0)
		{
			SetCapacity(sizeOf, alignOf, initialCapacity);
		}
		if (options == NativeArrayOptions.ClearMemory && Ptr != null)
		{
			UnsafeUtility.MemClear(Ptr, Capacity * sizeOf);
		}
	}

	public unsafe static UnsafeList* Create(int sizeOf, int alignOf, int initialCapacity, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		AllocatorManager.AllocatorHandle allocatorHandle = default(AllocatorManager.AllocatorHandle);
		allocatorHandle.Value = (int)allocator;
		AllocatorManager.AllocatorHandle handle = allocatorHandle;
		UnsafeList* ptr = AllocatorManager.Allocate<UnsafeList>(handle);
		UnsafeUtility.MemClear(ptr, UnsafeUtility.SizeOf<UnsafeList>());
		ptr->Allocator = allocator;
		if (initialCapacity != 0)
		{
			ptr->SetCapacity(sizeOf, alignOf, initialCapacity);
		}
		if (options == NativeArrayOptions.ClearMemory && ptr->Ptr != null)
		{
			UnsafeUtility.MemClear(ptr->Ptr, ptr->Capacity * sizeOf);
		}
		return ptr;
	}

	public unsafe static void Destroy(UnsafeList* listData)
	{
		AllocatorManager.AllocatorHandle allocator = listData->Allocator;
		listData->Dispose();
		AllocatorManager.Free(allocator, listData);
	}

	public unsafe void Dispose()
	{
		if (CollectionHelper.ShouldDeallocate(Allocator))
		{
			AllocatorManager.Free(Allocator, Ptr);
			Allocator = AllocatorManager.Invalid;
		}
		Ptr = null;
		Length = 0;
		Capacity = 0;
	}

	public unsafe JobHandle Dispose(JobHandle inputDeps)
	{
		if (CollectionHelper.ShouldDeallocate(Allocator))
		{
			UnsafeDisposeJob jobData = default(UnsafeDisposeJob);
			jobData.Ptr = Ptr;
			jobData.Allocator = (Allocator)Allocator.Value;
			JobHandle result = jobData.Schedule(inputDeps);
			Ptr = null;
			Allocator = AllocatorManager.Invalid;
			return result;
		}
		Ptr = null;
		return inputDeps;
	}

	public void Clear()
	{
		Length = 0;
	}

	public unsafe void Resize(int sizeOf, int alignOf, int length, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		int length2 = Length;
		if (length > Capacity)
		{
			SetCapacity(sizeOf, alignOf, length);
		}
		Length = length;
		if (options == NativeArrayOptions.ClearMemory && length2 < length)
		{
			int num = length - length2;
			byte* ptr = (byte*)Ptr;
			UnsafeUtility.MemClear(ptr + length2 * sizeOf, num * sizeOf);
		}
	}

	public void Resize<T>(int length, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory) where T : struct
	{
		Resize(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), length, options);
	}

	private unsafe void Realloc(int sizeOf, int alignOf, int capacity)
	{
		void* ptr = null;
		if (capacity > 0)
		{
			ptr = AllocatorManager.Allocate(Allocator, sizeOf, alignOf, capacity);
			if (Capacity > 0)
			{
				int num = math.min(capacity, Capacity);
				int num2 = num * sizeOf;
				UnsafeUtility.MemCpy(ptr, Ptr, num2);
			}
		}
		AllocatorManager.Free(Allocator, Ptr);
		Ptr = ptr;
		Capacity = capacity;
		Length = math.min(Length, capacity);
	}

	private void SetCapacity(int sizeOf, int alignOf, int capacity)
	{
		int x = math.max(capacity, 64 / sizeOf);
		x = math.ceilpow2(x);
		if (x != Capacity)
		{
			Realloc(sizeOf, alignOf, x);
		}
	}

	public void SetCapacity<T>(int capacity) where T : struct
	{
		SetCapacity(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), capacity);
	}

	public void TrimExcess<T>() where T : struct
	{
		if (Capacity != Length)
		{
			Realloc(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), Length);
		}
	}

	public unsafe int IndexOf<T>(T value) where T : struct, IEquatable<T>
	{
		return NativeArrayExtensions.IndexOf<T, T>(Ptr, Length, value);
	}

	public bool Contains<T>(T value) where T : struct, IEquatable<T>
	{
		return IndexOf(value) != -1;
	}

	public unsafe void AddNoResize<T>(T value) where T : struct
	{
		UnsafeUtility.WriteArrayElement(Ptr, Length, value);
		Length++;
	}

	private unsafe void AddRangeNoResize(int sizeOf, void* ptr, int length)
	{
		void* destination = (byte*)Ptr + Length * sizeOf;
		UnsafeUtility.MemCpy(destination, ptr, length * sizeOf);
		Length += length;
	}

	public unsafe void AddRangeNoResize<T>(void* ptr, int length) where T : struct
	{
		AddRangeNoResize(UnsafeUtility.SizeOf<T>(), ptr, length);
	}

	public unsafe void AddRangeNoResize<T>(UnsafeList list) where T : struct
	{
		AddRangeNoResize(UnsafeUtility.SizeOf<T>(), list.Ptr, CollectionHelper.AssumePositive(list.Length));
	}

	public unsafe void Add<T>(T value) where T : struct
	{
		int length = Length;
		if (Length + 1 > Capacity)
		{
			Resize<T>(length + 1);
		}
		else
		{
			Length++;
		}
		UnsafeUtility.WriteArrayElement(Ptr, length, value);
	}

	private unsafe void AddRange(int sizeOf, int alignOf, void* ptr, int length)
	{
		int length2 = Length;
		if (Length + length > Capacity)
		{
			Resize(sizeOf, alignOf, Length + length);
		}
		else
		{
			Length += length;
		}
		void* destination = (byte*)Ptr + length2 * sizeOf;
		UnsafeUtility.MemCpy(destination, ptr, length * sizeOf);
	}

	public unsafe void AddRange<T>(void* ptr, int length) where T : struct
	{
		AddRange(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), ptr, length);
	}

	public unsafe void AddRange<T>(UnsafeList list) where T : struct
	{
		AddRange(UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), list.Ptr, list.Length);
	}

	private unsafe void RemoveRangeSwapBack(int sizeOf, int begin, int end)
	{
		int num = end - begin;
		if (num > 0)
		{
			int num2 = math.max(Length - num, end);
			void* destination = (byte*)Ptr + begin * sizeOf;
			void* source = (byte*)Ptr + num2 * sizeOf;
			UnsafeUtility.MemCpy(destination, source, math.min(num, Length - num2) * sizeOf);
			Length -= num;
		}
	}

	public void RemoveAtSwapBack<T>(int index) where T : struct
	{
		RemoveRangeSwapBack<T>(index, index + 1);
	}

	public void RemoveRangeSwapBack<T>(int begin, int end) where T : struct
	{
		RemoveRangeSwapBack(UnsafeUtility.SizeOf<T>(), begin, end);
	}

	private unsafe void RemoveRange(int sizeOf, int begin, int end)
	{
		int num = end - begin;
		if (num > 0)
		{
			int num2 = math.min(begin + num, Length);
			void* destination = (byte*)Ptr + begin * sizeOf;
			void* source = (byte*)Ptr + num2 * sizeOf;
			UnsafeUtility.MemCpy(destination, source, (Length - num2) * sizeOf);
			Length -= num;
		}
	}

	public void RemoveAt<T>(int index) where T : struct
	{
		RemoveRange<T>(index, index + 1);
	}

	public void RemoveRange<T>(int begin, int end) where T : struct
	{
		RemoveRange(UnsafeUtility.SizeOf<T>(), begin, end);
	}

	public unsafe ParallelReader AsParallelReader()
	{
		return new ParallelReader(Ptr, Length);
	}

	public unsafe ParallelWriter AsParallelWriter()
	{
		return new ParallelWriter(Ptr, (UnsafeList*)UnsafeUtility.AddressOf(ref this));
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	internal unsafe static void CheckNull(void* listData)
	{
		if (listData == null)
		{
			throw new Exception("UnsafeList has yet to be created or has been destroyed!");
		}
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckAllocator(Allocator a)
	{
		if (!CollectionHelper.ShouldDeallocate(a))
		{
			throw new Exception("UnsafeList is not initialized, it must be initialized with allocator before use.");
		}
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckAllocator(AllocatorManager.AllocatorHandle a)
	{
		if (!CollectionHelper.ShouldDeallocate(a))
		{
			throw new Exception("UnsafeList is not initialized, it must be initialized with allocator before use.");
		}
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckBeginEnd(int begin, int end)
	{
		if (begin > end)
		{
			throw new ArgumentException($"Value for begin {begin} index must less or equal to end {end}.");
		}
		if (begin > Length)
		{
			throw new ArgumentException($"Value for begin {begin} is out of bounds.");
		}
		if (end > Length)
		{
			throw new ArgumentException($"Value for end {end} is out of bounds.");
		}
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckNoResizeHasEnoughCapacity(int length)
	{
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckNoResizeHasEnoughCapacity(int length, int index)
	{
		if (Capacity < index + length)
		{
			throw new Exception($"AddNoResize assumes that list capacity is sufficient (Capacity {Capacity}, Length {Length}), requested length {length}!");
		}
	}
}
[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}")]
[DebuggerTypeProxy(typeof(UnsafeListTDebugView<>))]
public struct UnsafeList<T> : INativeList<T>, IDisposable where T : unmanaged
{
	public struct ParallelReader
	{
		[NativeDisableUnsafePtrRestriction]
		public unsafe readonly T* Ptr;

		public readonly int Length;

		internal unsafe ParallelReader(T* ptr, int length)
		{
			Ptr = ptr;
			Length = length;
		}
	}

	public struct ParallelWriter
	{
		public UnsafeList.ParallelWriter Writer;

		internal unsafe ParallelWriter(UnsafeList* listData)
		{
			Writer = listData->AsParallelWriter();
		}

		public void AddNoResize(T value)
		{
			Writer.AddNoResize(value);
		}

		public unsafe void AddRangeNoResize(void* ptr, int length)
		{
			Writer.AddRangeNoResize<T>(ptr, length);
		}

		public void AddRangeNoResize(UnsafeList<T> list)
		{
			Writer.AddRangeNoResize<T>(UnsafeListExtensions.ListData(ref list));
		}
	}

	[NativeDisableUnsafePtrRestriction]
	public unsafe T* Ptr;

	public int length;

	public int capacity;

	public AllocatorManager.AllocatorHandle Allocator;

	public int Length
	{
		get
		{
			return length;
		}
		set
		{
			length = value;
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
			capacity = value;
		}
	}

	public unsafe T this[int index]
	{
		get
		{
			return Ptr[index];
		}
		set
		{
			Ptr[index] = value;
		}
	}

	public unsafe bool IsCreated => Ptr != null;

	public unsafe ref T ElementAt(int index)
	{
		return ref Ptr[index];
	}

	public unsafe UnsafeList(T* ptr, int length)
	{
		Ptr = ptr;
		this.length = length;
		capacity = 0;
		Allocator = AllocatorManager.None;
	}

	public unsafe UnsafeList(int initialCapacity, AllocatorManager.AllocatorHandle allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		Ptr = null;
		length = 0;
		capacity = 0;
		Allocator = AllocatorManager.None;
		int sizeOf = UnsafeUtility.SizeOf<T>();
		int alignOf = UnsafeUtility.AlignOf<T>();
		UnsafeListExtensions.ListData(ref this) = new UnsafeList(sizeOf, alignOf, initialCapacity, allocator, options);
	}

	public unsafe UnsafeList(int initialCapacity, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		Ptr = null;
		length = 0;
		capacity = 0;
		Allocator = AllocatorManager.None;
		int sizeOf = UnsafeUtility.SizeOf<T>();
		int alignOf = UnsafeUtility.AlignOf<T>();
		UnsafeListExtensions.ListData(ref this) = new UnsafeList(sizeOf, alignOf, initialCapacity, allocator, options);
	}

	public void Dispose()
	{
		UnsafeListExtensions.ListData(ref this).Dispose();
	}

	public JobHandle Dispose(JobHandle inputDeps)
	{
		return UnsafeListExtensions.ListData(ref this).Dispose(inputDeps);
	}

	public void Clear()
	{
		UnsafeListExtensions.ListData(ref this).Clear();
	}

	public void Resize(int length, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
	{
		UnsafeListExtensions.ListData(ref this).Resize<T>(length, options);
	}

	public void SetCapacity(int capacity)
	{
		UnsafeListExtensions.ListData(ref this).SetCapacity<T>(capacity);
	}

	public void TrimExcess()
	{
		UnsafeListExtensions.ListData(ref this).TrimExcess<T>();
	}

	public void AddNoResize(T value)
	{
		UnsafeListExtensions.ListData(ref this).AddNoResize(value);
	}

	public unsafe void AddRangeNoResize(void* ptr, int length)
	{
		UnsafeListExtensions.ListData(ref this).AddRangeNoResize<T>(ptr, length);
	}

	public void AddRangeNoResize(UnsafeList<T> list)
	{
		UnsafeListExtensions.ListData(ref this).AddRangeNoResize<T>(UnsafeListExtensions.ListData(ref list));
	}

	public void Add(T value)
	{
		UnsafeListExtensions.ListData(ref this).Add(value);
	}

	public void AddRange(UnsafeList<T> src)
	{
		UnsafeListExtensions.ListData(ref this).AddRange<T>(UnsafeListExtensions.ListData(ref src));
	}

	public void RemoveAtSwapBack(int index)
	{
		UnsafeListExtensions.ListData(ref this).RemoveAtSwapBack<T>(index);
	}

	public void RemoveRangeSwapBack(int begin, int end)
	{
		UnsafeListExtensions.ListData(ref this).RemoveRangeSwapBack<T>(begin, end);
	}

	public void RemoveAt(int index)
	{
		UnsafeListExtensions.ListData(ref this).RemoveAt<T>(index);
	}

	public void RemoveRange(int begin, int end)
	{
		UnsafeListExtensions.ListData(ref this).RemoveRange<T>(begin, end);
	}

	public unsafe ParallelReader AsParallelReader()
	{
		return new ParallelReader(Ptr, Length);
	}

	public unsafe ParallelWriter AsParallelWriter()
	{
		return new ParallelWriter((UnsafeList*)UnsafeUtility.AddressOf(ref this));
	}
}
