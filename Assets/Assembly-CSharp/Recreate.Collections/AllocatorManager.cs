using System;
using Recreate.Collections.LowLevel.Unsafe;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace Recreate.Collections;

public static class AllocatorManager
{
	public delegate int TryFunction(IntPtr allocatorState, ref Block block);

	public struct SmallAllocatorHandle
	{
		public ushort Value;

		public static implicit operator SmallAllocatorHandle(Allocator a)
		{
			SmallAllocatorHandle result = default(SmallAllocatorHandle);
			result.Value = (ushort)a;
			return result;
		}

		public static implicit operator SmallAllocatorHandle(AllocatorHandle a)
		{
			SmallAllocatorHandle result = default(SmallAllocatorHandle);
			result.Value = (ushort)a.Value;
			return result;
		}

		public static implicit operator AllocatorHandle(SmallAllocatorHandle a)
		{
			AllocatorHandle result = default(AllocatorHandle);
			result.Value = a.Value;
			return result;
		}
	}

	public struct AllocatorHandle
	{
		public int Value;

		public static implicit operator AllocatorHandle(Allocator a)
		{
			AllocatorHandle result = default(AllocatorHandle);
			result.Value = (int)a;
			return result;
		}

		public int TryAllocate<T>(out Block block, int Items) where T : struct
		{
			block = new Block
			{
				Range = new Range
				{
					Items = Items,
					Allocator = new AllocatorHandle
					{
						Value = Value
					}
				},
				BytesPerItem = UnsafeUtility.SizeOf<T>(),
				Alignment = 1 << math.min(3, math.tzcnt(UnsafeUtility.SizeOf<T>()))
			};
			return Try(ref block);
		}

		public Block Allocate<T>(int Items) where T : struct
		{
			Block block;
			int num = TryAllocate<T>(out block, Items);
			if (num != 0)
			{
				throw new ArgumentException($"Error {num}: Failed to Allocate {block}");
			}
			return block;
		}
	}

	public struct BlockHandle
	{
		public ushort Value;
	}

	public struct Range : IDisposable
	{
		public IntPtr Pointer;

		public int Items;

		public SmallAllocatorHandle Allocator;

		public BlockHandle Block;

		public void Dispose()
		{
			Block block = default(Block);
			block.Range = this;
			Block block2 = block;
			block2.Dispose();
			this = block2.Range;
		}
	}

	public struct Block : IDisposable
	{
		public Range Range;

		public int BytesPerItem;

		public int AllocatedItems;

		public byte Log2Alignment;

		public byte Padding0;

		public ushort Padding1;

		public uint Padding2;

		public long Bytes => BytesPerItem * Range.Items;

		public int Alignment
		{
			get
			{
				return 1 << (int)Log2Alignment;
			}
			set
			{
				Log2Alignment = (byte)(32 - math.lzcnt(math.max(1, value) - 1));
			}
		}

		public void Dispose()
		{
			TryFree();
		}

		public int TryAllocate()
		{
			Range.Pointer = IntPtr.Zero;
			return Try(ref this);
		}

		public int TryFree()
		{
			Range.Items = 0;
			return Try(ref this);
		}

		public void Allocate()
		{
			int num = TryAllocate();
			if (num != 0)
			{
				throw new ArgumentException($"Error {num}: Failed to Allocate {this}");
			}
		}

		public void Free()
		{
			int num = TryFree();
			if (num != 0)
			{
				throw new ArgumentException($"Error {num}: Failed to Free {this}");
			}
		}
	}

	public interface IAllocator
	{
		TryFunction Function { get; }

		long BudgetInBytes { get; }

		long AllocatedBytes { get; }

		int Try(ref Block block);
	}

	[BurstCompile(CompileSynchronously = true)]
	internal struct StackAllocator : IAllocator, IDisposable
	{
		public Block m_storage;

		public long m_top;

		public long budgetInBytes;

		public long allocatedBytes;

		public long BudgetInBytes => budgetInBytes;

		public long AllocatedBytes => allocatedBytes;

		public TryFunction Function => Try;

		public unsafe int Try(ref Block block)
		{
			if (block.Range.Pointer == IntPtr.Zero)
			{
				if (m_top + block.Bytes > m_storage.Bytes)
				{
					return -1;
				}
				block.Range.Pointer = (IntPtr)((byte*)(void*)m_storage.Range.Pointer + m_top);
				block.AllocatedItems = block.Range.Items;
				allocatedBytes += block.Bytes;
				m_top += block.Bytes;
				return 0;
			}
			if (block.Bytes == 0)
			{
				if ((byte*)(void*)block.Range.Pointer - (byte*)(void*)m_storage.Range.Pointer == m_top - block.Bytes)
				{
					m_top -= block.Bytes;
					int num = block.AllocatedItems * block.BytesPerItem;
					allocatedBytes -= num;
					block.Range.Pointer = IntPtr.Zero;
					block.AllocatedItems = 0;
					return 0;
				}
				return -1;
			}
			return -1;
		}

		[BurstCompile(CompileSynchronously = true)]
		public unsafe static int Try(IntPtr allocatorState, ref Block block)
		{
			return ((StackAllocator*)(void*)allocatorState)->Try(ref block);
		}

		public void Dispose()
		{
		}
	}

	public struct AllocatorInstallation<T> : IDisposable where T : unmanaged, IAllocator, IDisposable
	{
		public Block MBlock;

		public AllocatorHandle m_handle;

		private unsafe T* t => (T*)(void*)MBlock.Range.Pointer;

		public unsafe ref T Allocator => ref UnsafeUtilityEx.AsRef<T>(t);

		public unsafe AllocatorInstallation(AllocatorHandle Handle)
		{
			MBlock = Persistent.Allocate<T>(1);
			m_handle = Handle;
			UnsafeUtility.MemSet(t, 0, UnsafeUtility.SizeOf<T>());
			Install(m_handle, (IntPtr)t, t->Function);
		}

		public unsafe void Dispose()
		{
			Install(m_handle, IntPtr.Zero, null);
			t->Dispose();
			MBlock.Dispose();
		}
	}

	private struct TableEntry
	{
		public IntPtr function;

		public IntPtr state;
	}

	private struct TableEntry16
	{
		public TableEntry f0;

		public TableEntry f1;

		public TableEntry f2;

		public TableEntry f3;

		public TableEntry f4;

		public TableEntry f5;

		public TableEntry f6;

		public TableEntry f7;

		public TableEntry f8;

		public TableEntry f9;

		public TableEntry f10;

		public TableEntry f11;

		public TableEntry f12;

		public TableEntry f13;

		public TableEntry f14;

		public TableEntry f15;
	}

	private struct TableEntry256
	{
		public TableEntry16 f0;

		public TableEntry16 f1;

		public TableEntry16 f2;

		public TableEntry16 f3;

		public TableEntry16 f4;

		public TableEntry16 f5;

		public TableEntry16 f6;

		public TableEntry16 f7;

		public TableEntry16 f8;

		public TableEntry16 f9;

		public TableEntry16 f10;

		public TableEntry16 f11;

		public TableEntry16 f12;

		public TableEntry16 f13;

		public TableEntry16 f14;

		public TableEntry16 f15;
	}

	private struct TableEntry4096
	{
		public TableEntry256 f0;

		public TableEntry256 f1;

		public TableEntry256 f2;

		public TableEntry256 f3;

		public TableEntry256 f4;

		public TableEntry256 f5;

		public TableEntry256 f6;

		public TableEntry256 f7;

		public TableEntry256 f8;

		public TableEntry256 f9;

		public TableEntry256 f10;

		public TableEntry256 f11;

		public TableEntry256 f12;

		public TableEntry256 f13;

		public TableEntry256 f14;

		public TableEntry256 f15;
	}

	private struct TableEntry65536
	{
		public TableEntry4096 f0;

		public TableEntry4096 f1;

		public TableEntry4096 f2;

		public TableEntry4096 f3;

		public TableEntry4096 f4;

		public TableEntry4096 f5;

		public TableEntry4096 f6;

		public TableEntry4096 f7;

		public TableEntry4096 f8;

		public TableEntry4096 f9;

		public TableEntry4096 f10;

		public TableEntry4096 f11;

		public TableEntry4096 f12;

		public TableEntry4096 f13;

		public TableEntry4096 f14;

		public TableEntry4096 f15;
	}

	private sealed class StaticFunctionTable
	{
		public static readonly SharedStatic<TableEntry65536> Ref = SharedStatic<TableEntry65536>.GetOrCreate<StaticFunctionTable>();
	}

	public static readonly AllocatorHandle Invalid = new AllocatorHandle
	{
		Value = 0
	};

	public static readonly AllocatorHandle None = new AllocatorHandle
	{
		Value = 1
	};

	public static readonly AllocatorHandle Temp = new AllocatorHandle
	{
		Value = 2
	};

	public static readonly AllocatorHandle TempJob = new AllocatorHandle
	{
		Value = 3
	};

	public static readonly AllocatorHandle Persistent = new AllocatorHandle
	{
		Value = 4
	};

	public static readonly AllocatorHandle AudioKernel = new AllocatorHandle
	{
		Value = 5
	};

	public const ushort FirstUserIndex = 32;

	public unsafe static void* Allocate(AllocatorHandle handle, int itemSizeInBytes, int alignmentInBytes, int items = 1)
	{
		Block block = default(Block);
		block.Range.Allocator = handle;
		block.Range.Items = items;
		block.Range.Pointer = IntPtr.Zero;
		block.BytesPerItem = itemSizeInBytes;
		block.Alignment = alignmentInBytes;
		if (Try(ref block) != 0)
		{
			throw new ArgumentException("failed to allocate");
		}
		return (void*)block.Range.Pointer;
	}

	public unsafe static T* Allocate<T>(AllocatorHandle handle, int items = 1) where T : unmanaged
	{
		return (T*)Allocate(handle, UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), items);
	}

	public unsafe static void Free(AllocatorHandle handle, void* pointer, int itemSizeInBytes, int alignmentInBytes, int items = 1)
	{
		if (pointer != null)
		{
			Block block = default(Block);
			block.Range.Allocator = handle;
			block.Range.Items = 0;
			block.Range.Pointer = (IntPtr)pointer;
			block.BytesPerItem = itemSizeInBytes;
			block.Alignment = alignmentInBytes;
			if (Try(ref block) != 0)
			{
				throw new ArgumentException("failed to free");
			}
		}
	}

	public unsafe static void Free(AllocatorHandle handle, void* pointer)
	{
		Free(handle, pointer, 1, 1);
	}

	public unsafe static void Free<T>(AllocatorHandle handle, T* pointer, int items = 1) where T : unmanaged
	{
		Free(handle, pointer, UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>(), items);
	}

	private unsafe static int TryLegacy(ref Block block)
	{
		if (block.Range.Pointer == IntPtr.Zero)
		{
			block.Range.Pointer = (IntPtr)UnsafeUtility.Malloc(block.Bytes, block.Alignment, (Allocator)block.Range.Allocator.Value);
			block.AllocatedItems = block.Range.Items;
			return (block.Range.Pointer == IntPtr.Zero) ? (-1) : 0;
		}
		if (block.Bytes == 0)
		{
			UnsafeUtility.Free((void*)block.Range.Pointer, (Allocator)block.Range.Allocator.Value);
			block.Range.Pointer = IntPtr.Zero;
			block.AllocatedItems = 0;
			return 0;
		}
		return -1;
	}

	public unsafe static int Try(ref Block block)
	{
		if (block.Range.Allocator.Value < 32)
		{
			return TryLegacy(ref block);
		}
		TableEntry tableEntry = default(TableEntry);
		fixed (TableEntry65536* ptr = &StaticFunctionTable.Ref.Data)
		{
			tableEntry = *(TableEntry*)((byte*)ptr + (nint)(int)block.Range.Allocator.Value * (nint)sizeof(TableEntry));
		}
		return new FunctionPointer<TryFunction>(tableEntry.function).Invoke(tableEntry.state, ref block);
	}

	public static void Initialize()
	{
	}

	public unsafe static void Install(AllocatorHandle handle, IntPtr allocatorState, TryFunction function)
	{
		FunctionPointer<TryFunction> functionPointer = ((function == null) ? new FunctionPointer<TryFunction>(IntPtr.Zero) : BurstCompiler.CompileFunctionPointer(function));
		TableEntry tableEntry = default(TableEntry);
		tableEntry.state = allocatorState;
		tableEntry.function = functionPointer.Value;
		TableEntry tableEntry2 = tableEntry;
		fixed (TableEntry65536* ptr = &StaticFunctionTable.Ref.Data)
		{
			*(TableEntry*)((byte*)ptr + (nint)handle.Value * (nint)sizeof(TableEntry)) = tableEntry2;
		}
	}

	public static void Shutdown()
	{
	}
}
