using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

[BurstCompile]
internal struct CalculateVirtualBonesJob : IJobParallelForTransform
{
	[ReadOnly]
	public NativeArray<bool> hasPartToFollows;

	[ReadOnly]
	public NativeArray<float3> virtualBoneLocalPositions;

	[ReadOnly]
	public NativeArray<quaternion> virtualBoneLocalRotations;

	public NativeArray<float4x4> virtualBoneMatrixs;

	public void Execute(int i, TransformAccess transform)
	{
		if (hasPartToFollows[i])
		{
			float4 @float = math.mul(transform.localToWorldMatrix, new float4(virtualBoneLocalPositions[i], 1f));
			quaternion rotation = transform.rotation * virtualBoneLocalRotations[i];
			virtualBoneMatrixs[i] = float4x4.TRS(new float3(@float.x, @float.y, @float.z), rotation, new float3(1f, 1f, 1f));
		}
	}
}
