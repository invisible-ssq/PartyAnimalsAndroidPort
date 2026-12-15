using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace Recreate.Collections.LowLevel.Unsafe;

[BurstCompile]
internal struct UnsafeDisposeJob : IJob
{
	[NativeDisableUnsafePtrRestriction]
	public unsafe void* Ptr;

	public Allocator Allocator;

	public unsafe void Execute()
	{
		AllocatorManager.AllocatorHandle allocatorHandle = default(AllocatorManager.AllocatorHandle);
		allocatorHandle.Value = (int)Allocator;
		AllocatorManager.AllocatorHandle handle = allocatorHandle;
		AllocatorManager.Free(handle, Ptr);
	}
}
