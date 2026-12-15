using Unity.Burst;
using Unity.Jobs;

namespace Recreate.Collections;

[BurstCompile]
internal struct NativeListDisposeJob : IJob
{
	internal NativeListDispose Data;

	public void Execute()
	{
		Data.Dispose();
	}
}
