using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

[BurstCompile]
internal struct CalculateMiddleBonesJob : IJobParallelForTransform
{
	[ReadOnly]
	public NativeArray<bool> hasMiddleBones;

	[ReadOnly]
	public NativeArray<float3> anchorLocalPositions;

	[ReadOnly]
	public NativeArray<int> middleBoneTypes;

	[ReadOnly]
	public NativeArray<float4x4> virtualBoneMatrixs;

	[ReadOnly]
	public NativeArray<int> anchorParentVirtualBoneIndex;

	[ReadOnly]
	public NativeArray<float3> middleBoneLocalPositionsRelativeToVirtualRigidbody;

	[ReadOnly]
	public NativeArray<quaternion> middleBoneLocalRotationsRelativeToVirtualRigidbody;

	[ReadOnly]
	public NativeArray<int> middleBoneParentVirtualBoneIndexs;

	private float3 ProjectOnPlane(float3 v, float3 n)
	{
		float num = math.dot(v, n);
		if (math.abs(num) == 0f)
		{
			return v;
		}
		float num2 = math.dot(v, n);
		return new float3(v.x - n.x * num2 / num, v.y - n.y * num2 / num, v.z - n.z * num2 / num);
	}

	public void Execute(int i, TransformAccess transform)
	{
		if (hasMiddleBones[i])
		{
			float4x4 a = virtualBoneMatrixs[anchorParentVirtualBoneIndex[i * 2]];
			float4x4 a2 = virtualBoneMatrixs[anchorParentVirtualBoneIndex[i * 2 + 1]];
			float4 c = math.mul(a, new float4(anchorLocalPositions[i * 2], 1f));
			float4 @float = math.mul(a2, new float4(anchorLocalPositions[i * 2 + 1], 1f));
			switch (middleBoneTypes[i])
			{
			case 0:
			{
				float3 float12 = math.normalizesafe(new float3(@float.x, @float.y, @float.z) - new float3(c.x, c.y, c.z));
				float4 c8 = a2.c1;
				float3 float13 = math.normalizesafe(ProjectOnPlane(math.normalizesafe(new float3(c8.x, c8.y, c8.z)), float12));
				float3 xyz2 = math.normalizesafe(math.cross(float13, float12));
				float4x4 a5 = new float4x4(new float4(xyz2, 0f), new float4(float13, 0f), new float4(float12, 0f), c);
				float4 b5 = math.mul(a5, new float4(middleBoneLocalPositionsRelativeToVirtualRigidbody[i], 1f));
				quaternion b6 = math.mul(quaternion.LookRotationSafe(float12, float13), middleBoneLocalRotationsRelativeToVirtualRigidbody[i]);
				float4x4 m3 = virtualBoneMatrixs[middleBoneParentVirtualBoneIndexs[i]];
				float4 float14 = math.mul(math.fastinverse(m3), b5);
				float4 c9 = m3.c2;
				float3 forward3 = math.normalizesafe(new float3(c9.x, c9.y, c9.z));
				float4 c10 = m3.c1;
				float3 up3 = math.normalizesafe(new float3(c10.x, c10.y, c10.z));
				quaternion q3 = quaternion.LookRotation(forward3, up3);
				quaternion quaternion3 = math.mul(math.inverse(q3), b6);
				transform.localPosition = new float3(float14.x, float14.y, float14.z);
				transform.localRotation = quaternion3;
				break;
			}
			case 1:
			{
				float3 float7 = math.normalizesafe(new float3(c.x, c.y, c.z) - new float3(@float.x, @float.y, @float.z));
				float4 c4 = a.c2;
				float4 c5 = a2.c2;
				float3 float8 = math.normalizesafe(new float3(c4.x, c4.y, c4.z));
				float3 float9 = math.normalizesafe(new float3(c5.x, c5.y, c5.z));
				float3 float10 = math.normalizesafe(ProjectOnPlane(float8 + float9, float7));
				float3 xyz = math.normalizesafe(math.cross(float10, float7));
				float4x4 a4 = new float4x4(new float4(xyz, 0f), new float4(float10, 0f), new float4(float7, 0f), c);
				float4 b3 = math.mul(a4, new float4(middleBoneLocalPositionsRelativeToVirtualRigidbody[i], 1f));
				quaternion b4 = math.mul(quaternion.LookRotationSafe(float7, float10), middleBoneLocalRotationsRelativeToVirtualRigidbody[i]);
				float4x4 m2 = virtualBoneMatrixs[middleBoneParentVirtualBoneIndexs[i]];
				float4 float11 = math.mul(math.fastinverse(m2), b3);
				float4 c6 = m2.c2;
				float3 forward2 = math.normalizesafe(new float3(c6.x, c6.y, c6.z));
				float4 c7 = m2.c1;
				float3 up2 = math.normalizesafe(new float3(c7.x, c7.y, c7.z));
				quaternion q2 = quaternion.LookRotation(forward2, up2);
				quaternion quaternion2 = math.mul(math.inverse(q2), b4);
				transform.localPosition = new float3(float11.x, float11.y, float11.z);
				transform.localRotation = quaternion2;
				break;
			}
			case 2:
			{
				float3 float2 = math.normalizesafe(new float3(@float.x, @float.y, @float.z) - new float3(c.x, c.y, c.z));
				float4 float3 = -a2.c1;
				float3 float4 = math.normalizesafe(ProjectOnPlane(math.normalizesafe(new float3(float3.x, float3.y, float3.z)), float2));
				float3 float5 = math.normalizesafe(math.cross(float2, float4));
				float4x4 a3 = new float4x4(new float4(float4, 0f), new float4(float5, 0f), new float4(float2, 0f), c);
				float4 b = math.mul(a3, new float4(middleBoneLocalPositionsRelativeToVirtualRigidbody[i], 1f));
				quaternion b2 = math.mul(quaternion.LookRotationSafe(float2, float5), middleBoneLocalRotationsRelativeToVirtualRigidbody[i]);
				float4x4 m = virtualBoneMatrixs[middleBoneParentVirtualBoneIndexs[i]];
				float4 float6 = math.mul(math.fastinverse(m), b);
				float4 c2 = m.c2;
				float3 forward = math.normalizesafe(new float3(c2.x, c2.y, c2.z));
				float4 c3 = m.c1;
				float3 up = math.normalizesafe(new float3(c3.x, c3.y, c3.z));
				quaternion q = quaternion.LookRotation(forward, up);
				quaternion q2 = math.mul(math.inverse(q), b2);
				transform.localPosition = new float3(float6.x, float6.y, float6.z);
				transform.localRotation = q2;
				break;
			}
			}
		}
	}
}
