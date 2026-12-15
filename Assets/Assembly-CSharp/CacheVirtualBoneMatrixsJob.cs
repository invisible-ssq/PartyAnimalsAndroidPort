using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

[BurstCompile]
internal struct CacheVirtualBoneMatrixsJob : IJobParallelForTransform
{
	[ReadOnly]
	public NativeArray<bool> hasPartToFollows;

	public NativeArray<float4x4> virtualBoneMatrixs;

	public void Execute(int i, TransformAccess transform)
	{
		if (hasPartToFollows[i])
		{
			virtualBoneMatrixs[i] = transform.localToWorldMatrix;
		}
	}
}
