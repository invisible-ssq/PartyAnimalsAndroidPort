using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

[BurstCompile]
internal struct CalculateBonesJob : IJobParallelForTransform
{
	[ReadOnly]
	public NativeArray<bool> hasPartToFollows;

	[ReadOnly]
	public NativeArray<float4x4> virtualBoneMatrixs;

	[ReadOnly]
	public NativeArray<int> parentVirtualBoneIndexs;

	[ReadOnly]
	public NativeArray<float4x4> staticBoneMatrixs;

	private float4x4 GetParentMatrix(int i, int j)
	{
		if (i >= 0)
		{
			return virtualBoneMatrixs[i];
		}
		return staticBoneMatrixs[j];
	}

	public void Execute(int i, TransformAccess transform)
	{
		if (hasPartToFollows[i])
		{
			float4x4 float4x = virtualBoneMatrixs[i];
			float4x4 parentMatrix = GetParentMatrix(parentVirtualBoneIndexs[i], i);
			float4 c = float4x.c3;
			float4 @float = math.mul(math.fastinverse(parentMatrix), c);
			transform.localPosition = new float3(@float.x, @float.y, @float.z);
			float4 c2 = float4x.c2;
			float4 c3 = float4x.c1;
			quaternion b = quaternion.LookRotationSafe(new float3(c2.x, c2.y, c2.z), new float3(c3.x, c3.y, c3.z));
			float4 c4 = parentMatrix.c2;
			float4 c5 = parentMatrix.c1;
			quaternion q = quaternion.LookRotationSafe(new float3(c4.x, c4.y, c4.z), new float3(c5.x, c5.y, c5.z));
			transform.localRotation = math.mul(math.inverse(q), b);
		}
	}
}
