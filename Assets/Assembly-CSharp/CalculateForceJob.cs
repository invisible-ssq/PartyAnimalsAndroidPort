using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

[BurstCompile]
public struct CalculateForceJob : IJobFor
{
	[ReadOnly]
	public NativeArray<bool> hasColliders;

	[ReadOnly]
	public NativeArray<bool> IsFrozens;

	[ReadOnly]
	public NativeArray<float2> tex;

	[ReadOnly]
	public int texSize;

	[ReadOnly]
	public NativeArray<MyBounds> boundses;

	[ReadOnly]
	public NativeArray<CapsuleColliderParameters> capsuleColliderParameterses;

	[ReadOnly]
	public NativeArray<float3> rigPositions;

	[ReadOnly]
	public NativeArray<float> scales;

	[ReadOnly]
	public NativeArray<float4x4> colliderL2Ws;

	[ReadOnly]
	public NativeArray<float> buoyancyScales;

	[ReadOnly]
	public NativeArray<MyBounds> extraForceAreaBoundsArray;

	[ReadOnly]
	public NativeArray<float3> rigidbodyVelocitys;

	[ReadOnly]
	public NativeArray<float3> rigidbodyAngularVelocitys;

	[ReadOnly]
	public NativeArray<float> rigidbodyMasses;

	[ReadOnly]
	public float inputHeight;

	[ReadOnly]
	public float buoyancyMul;

	[ReadOnly]
	public float3 defaultWaterVelocity;

	[ReadOnly]
	public float k1;

	[ReadOnly]
	public float k2;

	[ReadOnly]
	public float4x4 oceanW2L;

	[ReadOnly]
	public float dirBias;

	public NativeArray<float3> forceAddAtPoses;

	public NativeArray<float3> addForcePositions;

	public NativeArray<float3> forces;

	public NativeArray<float3> torques;

	private int2 WorldSpaceToUVSpace(float3 pos, out float2 floatUV)
	{
		float4 @float = math.mul(oceanW2L, new float4(pos.x, pos.y, pos.z, 1f));
		floatUV = new float2(@float.x / 225f + 0.5f, @float.z / 225f + 0.5f);
		return new int2((int)math.floor(floatUV.x * (float)texSize), (int)math.floor(floatUV.y * (float)texSize));
	}

	private float WaterHeight(float inputHeight, float3 inputPos)
	{
		float num = math.clamp(inputHeight * 0.2f, 0f, 1f);
		float2 floatUV;
		int2 uv = WorldSpaceToUVSpace(inputPos, out floatUV);
		FlipBookBlend(floatUV, new float2(3f, 3f), math.clamp(inputHeight, 0f, 13.33f) * 0.6f, out var uv2, out var uv3, out var phase);
		float x = ReadPixel(uv2).x;
		float x2 = ReadPixel(uv3).x;
		float num2 = 1f - math.pow(math.lerp(x, x2, phase), 0.454f);
		float y = ReadPixel(uv).y;
		float num3 = 0.5f * (1f - num);
		float num4 = 4f * (1f - num);
		y = (y - num3) * num4 * num2;
		return (-2.0865f + y + inputHeight) * 0.75f - 0.3f;
	}

	private float2 ReadPixel(int2 uv)
	{
		int num = uv.y * texSize + uv.x;
		if (num < 0 || num >= tex.Length)
		{
			return float2.zero;
		}
		return tex[num];
	}

	private void FlipBookBlend(float2 uv, float2 tile, float value, out int2 uv1, out int2 uv2, out float phase)
	{
		float num = tile.x * tile.y;
		float2 @float = new float2(1f / tile.x, 1f / tile.y);
		phase = value - math.floor(value);
		int num2 = (int)(math.floor(value) % num);
		int num3 = (int)((math.floor(value) + 1f) % num);
		int num4 = (int)((float)num2 % tile.x);
		int num5 = (int)((float)(num2 - num4) / tile.x);
		int num6 = (int)((float)num3 % tile.x);
		int num7 = (int)((float)(num3 - num6) / tile.x);
		float2 float2 = new float2(0f, tile.y - 1f);
		float2 float3 = new float2(num4, -num5);
		float2 float4 = new float2(num6, -num7);
		float2 float5 = uv / tile + (float2 + float3) * @float;
		float2 float6 = uv / tile + (float2 + float4) * @float;
		uv1 = new int2((int)math.floor(float5.x * (float)texSize), (int)math.floor(float5.y * (float)texSize));
		uv2 = new int2((int)math.floor(float6.x * (float)texSize), (int)math.floor(float6.y * (float)texSize));
	}

	private float3 MatrixMul(float4x4 matrix, float3 pos)
	{
		float4 @float = math.mul(matrix, new float4(pos.x, pos.y, pos.z, 1f));
		return new float3(@float.x, @float.y, @float.z);
	}

	private bool IsInsideBounds(MyBounds bounds, float3 pos)
	{
		float3 max = bounds.max;
		float3 min = bounds.min;
		if (pos.x < max.x && pos.y < max.y && pos.z < max.z && pos.x > min.x && pos.y > min.y && pos.z > min.z)
		{
			return true;
		}
		return false;
	}

	private float3 ClampMagnitude(float3 v, float maxLength)
	{
		float num = math.lengthsq(v);
		if ((double)num <= (double)maxLength * (double)maxLength)
		{
			return v;
		}
		float num2 = (float)Math.Sqrt(num);
		float num3 = v.x / num2;
		float num4 = v.y / num2;
		float num5 = v.z / num2;
		return new float3(num3 * maxLength, num4 * maxLength, num5 * maxLength);
	}

	public void Execute(int i)
	{
		if (!hasColliders[i])
		{
			return;
		}
		CapsuleColliderParameters capsuleColliderParameters = capsuleColliderParameterses[i];
		MyBounds myBounds = boundses[i];
		float3 @float = rigPositions[i];
		float num = scales[i];
		float num2 = capsuleColliderParameters.radius * num;
		float b = num2 * 2f;
		float4x4 matrix = colliderL2Ws[i];
		float num3 = rigidbodyMasses[i];
		float volume = capsuleColliderParameters.volume;
		bool canAddAngularDrag = capsuleColliderParameters.canAddAngularDrag;
		float num4 = WaterHeight(inputHeight, @float);
		float3 inputPos = @float + new float3(0f, 0f, -1f);
		float y = WaterHeight(inputHeight, inputPos);
		float3 float2 = math.normalizesafe(new float3(inputPos.x, y, inputPos.z) - new float3(@float.x, num4, @float.z));
		float num5 = math.max(myBounds.max.y, myBounds.min.y);
		float num6 = math.min(myBounds.max.y, myBounds.min.y);
		float num7 = num4 - math.min(myBounds.max.y, myBounds.min.y);
		float num8 = math.smoothstep(0f, 1f, math.clamp(num7 / (num5 - num6), 0f, 1f));
		float num9 = volume * math.pow(num, 3f);
		float num10 = num9 * num8;
		float3 float3 = MatrixMul(matrix, capsuleColliderParameters.positionA);
		float3 float4 = MatrixMul(matrix, capsuleColliderParameters.positionB);
		float3 float5 = new float3(0f, -1f, 0f) * num2;
		float y2 = (float3 + float5).y;
		float y3 = (float4 + float5).y;
		float num11 = math.clamp(num4 - y2, 0f, b);
		float num12 = math.clamp(num4 - y3, 0f, b);
		float num13 = num11 + num12;
		float num14 = 0.5f;
		if (num13 > 0f)
		{
			num14 = num11 / num13;
		}
		float3 value = math.lerp(float3, float4, 1f - num14);
		float num15 = buoyancyScales[i];
		forceAddAtPoses[i] = new float3(0f, 1f, 0f) * (num10 * buoyancyMul * num15 * (IsFrozens[i] ? 2.8f : 1f));
		addForcePositions[i] = value;
		float num16 = math.pow(num10, 0.666f);
		float num17 = math.lerp(1f, 1.2f, math.clamp((num4 - @float.y - 2f) / 4f, 0f, 1f));
		float3 float6 = defaultWaterVelocity * num17 + new float3(1f, 0f, 0f) * (dirBias * 5f) + float2 * 4f;
		bool flag = false;
		for (int j = 0; j < extraForceAreaBoundsArray.Length; j++)
		{
			if (IsInsideBounds(extraForceAreaBoundsArray[j], @float))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			if (@float.x > 0f)
			{
				float6 += new float3(8f, 0f, 0f);
			}
			else
			{
				float6 += new float3(-8f, 0f, 0f);
			}
		}
		if (@float.z < 28f && @float.z > -31.2f)
		{
			if (@float.y < 1.83f && @float.y > -7f)
			{
				float num18 = math.abs(@float.x);
				float num19 = math.smoothstep(1.5f, 0f, math.clamp((num18 - 6.38f) / 16.62f, 0f, 1f));
				if (@float.x > 0f)
				{
					float6 += num19 * new float3(-1f, 0f, 0f);
				}
				else
				{
					float6 += num19 * new float3(1f, 0f, 0f);
				}
			}
			if (@float.y >= 1.83f)
			{
				float num20 = math.abs(@float.x);
				float num21 = ((num20 > 6.38f) ? math.smoothstep(1.5f, 0f, math.clamp((num20 - 6.38f) / 16.62f, 0f, 1f)) : math.smoothstep(0f, 1.8f, math.clamp(num20 / 6.38f, 0f, 1f)));
				num21 *= math.smoothstep(1f, 0f, math.clamp((@float.y - 1.9f) / 3f, 0f, 1f));
				if (@float.x > 0f)
				{
					float6 += num21 * new float3(-1f, 0f, 0f);
				}
				else
				{
					float6 += num21 * new float3(1f, 0f, 0f);
				}
			}
		}
		float3 x = rigidbodyVelocitys[i] - float6;
		float3 x2 = rigidbodyAngularVelocitys[i];
		forces[i] = ClampMagnitude(-math.normalizesafe(x) * (k1 * num16 * math.pow(math.length(x), 2f)), num3 * 50f);
		if (canAddAngularDrag)
		{
			torques[i] = ClampMagnitude(-math.normalizesafe(x2) * (k2 * num16 * math.pow(math.length(x2), 2f)), num3 * 10f);
		}
		else
		{
			torques[i] = float3.zero;
		}
	}
}
