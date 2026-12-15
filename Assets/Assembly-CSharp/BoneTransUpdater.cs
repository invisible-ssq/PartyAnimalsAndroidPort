using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

public class BoneTransUpdater : MonoBehaviour
{
	private Stack<int> availableIndexs;

	private NativeArray<bool> hasPartToFollows;

	private Transform[] partToFollows = new Transform[144];

	private TransformAccessArray partToFollowsTransformAccessArray;

	private NativeArray<float3> virtualBoneLocalPositions;

	private NativeArray<quaternion> virtualBoneLocalRotations;

	private NativeArray<float4x4> virtualBoneMatrixs;

	private NativeArray<float4x4> staticBoneMatrixs;

	private Transform[] bones = new Transform[144];

	private NativeArray<int> parentVirtualBoneIndexs;

	private TransformAccessArray bonesTransformAccessArray;

	private Stack<int> availableMiddleBoneIndexs;

	private NativeArray<bool> hasMiddleBones;

	private Transform[] middleBoneTransforms = new Transform[80];

	private TransformAccessArray middleBonesTransformAccessArray;

	private NativeArray<float3> anchorLocalPositions;

	private NativeArray<int> middleBoneTypes;

	private NativeArray<float3> middleBoneLocalPositionsRelativeToVirtualRigidbody;

	private NativeArray<quaternion> middleBoneLocalRotationsRelativeToVirtualRigidbody;

	private NativeArray<int> middleBoneParentVirtualBoneIndexs;

	private NativeArray<int> anchorParentVirtualBoneIndex;

	private List<WeaponTopBoneTrans> weaponTopBoneTranses = new List<WeaponTopBoneTrans>();

	private void Awake()
	{
		BoneTransUpdaterContainer.updater = this;
		availableIndexs = new Stack<int>();
		for (int i = 0; i < 144; i++)
		{
			availableIndexs.Push(i);
		}
		hasPartToFollows = new NativeArray<bool>(144, Allocator.Persistent);
		partToFollowsTransformAccessArray = new TransformAccessArray(partToFollows);
		virtualBoneLocalPositions = new NativeArray<float3>(144, Allocator.Persistent);
		virtualBoneLocalRotations = new NativeArray<quaternion>(144, Allocator.Persistent);
		virtualBoneMatrixs = new NativeArray<float4x4>(144, Allocator.Persistent);
		staticBoneMatrixs = new NativeArray<float4x4>(144, Allocator.Persistent);
		for (int j = 0; j < staticBoneMatrixs.Length; j++)
		{
			staticBoneMatrixs[j] = float4x4.identity;
		}
		parentVirtualBoneIndexs = new NativeArray<int>(144, Allocator.Persistent);
		bonesTransformAccessArray = new TransformAccessArray(bones);
		availableMiddleBoneIndexs = new Stack<int>();
		for (int k = 0; k < 80; k++)
		{
			availableMiddleBoneIndexs.Push(k);
		}
		hasMiddleBones = new NativeArray<bool>(80, Allocator.Persistent);
		middleBonesTransformAccessArray = new TransformAccessArray(middleBoneTransforms);
		anchorLocalPositions = new NativeArray<float3>(160, Allocator.Persistent);
		middleBoneTypes = new NativeArray<int>(80, Allocator.Persistent);
		middleBoneLocalPositionsRelativeToVirtualRigidbody = new NativeArray<float3>(80, Allocator.Persistent);
		middleBoneLocalRotationsRelativeToVirtualRigidbody = new NativeArray<quaternion>(80, Allocator.Persistent);
		middleBoneParentVirtualBoneIndexs = new NativeArray<int>(80, Allocator.Persistent);
		anchorParentVirtualBoneIndex = new NativeArray<int>(160, Allocator.Persistent);
	}

	private void OnDestroy()
	{
		hasPartToFollows.Dispose();
		partToFollowsTransformAccessArray.Dispose();
		virtualBoneLocalPositions.Dispose();
		virtualBoneLocalRotations.Dispose();
		virtualBoneMatrixs.Dispose();
		staticBoneMatrixs.Dispose();
		parentVirtualBoneIndexs.Dispose();
		bonesTransformAccessArray.Dispose();
		hasMiddleBones.Dispose();
		middleBonesTransformAccessArray.Dispose();
		anchorLocalPositions.Dispose();
		middleBoneTypes.Dispose();
		middleBoneLocalPositionsRelativeToVirtualRigidbody.Dispose();
		middleBoneLocalRotationsRelativeToVirtualRigidbody.Dispose();
		middleBoneParentVirtualBoneIndexs.Dispose();
		anchorParentVirtualBoneIndex.Dispose();
	}

	public void CalculateBoneTransformsOnServer()
	{
		CalculateVirtualBonesJob calculateVirtualBonesJob = default(CalculateVirtualBonesJob);
		calculateVirtualBonesJob.hasPartToFollows = hasPartToFollows;
		calculateVirtualBonesJob.virtualBoneLocalPositions = virtualBoneLocalPositions;
		calculateVirtualBonesJob.virtualBoneLocalRotations = virtualBoneLocalRotations;
		calculateVirtualBonesJob.virtualBoneMatrixs = virtualBoneMatrixs;
		CalculateVirtualBonesJob jobData = calculateVirtualBonesJob;
		JobHandle dependsOn = jobData.Schedule(partToFollowsTransformAccessArray);
		CalculateBonesJob calculateBonesJob = default(CalculateBonesJob);
		calculateBonesJob.hasPartToFollows = hasPartToFollows;
		calculateBonesJob.parentVirtualBoneIndexs = parentVirtualBoneIndexs;
		calculateBonesJob.virtualBoneMatrixs = virtualBoneMatrixs;
		calculateBonesJob.staticBoneMatrixs = staticBoneMatrixs;
		CalculateBonesJob jobData2 = calculateBonesJob;
		JobHandle jobHandle = jobData2.Schedule(bonesTransformAccessArray, dependsOn);
		CalculateWeaponBonesOnServer();
		dependsOn.Complete();
		jobHandle.Complete();
	}

	public void CalculateMiddleBoneTransformsOnClient()
	{
		CacheVirtualBoneMatrixsJob cacheVirtualBoneMatrixsJob = default(CacheVirtualBoneMatrixsJob);
		cacheVirtualBoneMatrixsJob.hasPartToFollows = hasPartToFollows;
		cacheVirtualBoneMatrixsJob.virtualBoneMatrixs = virtualBoneMatrixs;
		CacheVirtualBoneMatrixsJob jobData = cacheVirtualBoneMatrixsJob;
		JobHandle dependsOn = jobData.Schedule(bonesTransformAccessArray);
		CalculateMiddleBonesJob calculateMiddleBonesJob = default(CalculateMiddleBonesJob);
		calculateMiddleBonesJob.hasMiddleBones = hasMiddleBones;
		calculateMiddleBonesJob.anchorLocalPositions = anchorLocalPositions;
		calculateMiddleBonesJob.middleBoneTypes = middleBoneTypes;
		calculateMiddleBonesJob.virtualBoneMatrixs = virtualBoneMatrixs;
		calculateMiddleBonesJob.anchorParentVirtualBoneIndex = anchorParentVirtualBoneIndex;
		calculateMiddleBonesJob.middleBoneLocalPositionsRelativeToVirtualRigidbody = middleBoneLocalPositionsRelativeToVirtualRigidbody;
		calculateMiddleBonesJob.middleBoneLocalRotationsRelativeToVirtualRigidbody = middleBoneLocalRotationsRelativeToVirtualRigidbody;
		calculateMiddleBonesJob.middleBoneParentVirtualBoneIndexs = middleBoneParentVirtualBoneIndexs;
		CalculateMiddleBonesJob jobData2 = calculateMiddleBonesJob;
		JobHandle jobHandle = jobData2.Schedule(middleBonesTransformAccessArray, dependsOn);
		CalculateWeaponMiddleBonesOnClient();
		dependsOn.Complete();
		jobHandle.Complete();
	}

	public void CalculateBoneAndMiddleBoneTransformsInLocalGame()
	{
		CalculateVirtualBonesJob calculateVirtualBonesJob = default(CalculateVirtualBonesJob);
		calculateVirtualBonesJob.hasPartToFollows = hasPartToFollows;
		calculateVirtualBonesJob.virtualBoneLocalPositions = virtualBoneLocalPositions;
		calculateVirtualBonesJob.virtualBoneLocalRotations = virtualBoneLocalRotations;
		calculateVirtualBonesJob.virtualBoneMatrixs = virtualBoneMatrixs;
		CalculateVirtualBonesJob jobData = calculateVirtualBonesJob;
		JobHandle dependsOn = jobData.Schedule(partToFollowsTransformAccessArray);
		CalculateBonesJob calculateBonesJob = default(CalculateBonesJob);
		calculateBonesJob.hasPartToFollows = hasPartToFollows;
		calculateBonesJob.parentVirtualBoneIndexs = parentVirtualBoneIndexs;
		calculateBonesJob.virtualBoneMatrixs = virtualBoneMatrixs;
		calculateBonesJob.staticBoneMatrixs = staticBoneMatrixs;
		CalculateBonesJob jobData2 = calculateBonesJob;
		JobHandle jobHandle = jobData2.Schedule(bonesTransformAccessArray, dependsOn);
		CalculateMiddleBonesJob calculateMiddleBonesJob = default(CalculateMiddleBonesJob);
		calculateMiddleBonesJob.hasMiddleBones = hasMiddleBones;
		calculateMiddleBonesJob.anchorLocalPositions = anchorLocalPositions;
		calculateMiddleBonesJob.middleBoneTypes = middleBoneTypes;
		calculateMiddleBonesJob.virtualBoneMatrixs = virtualBoneMatrixs;
		calculateMiddleBonesJob.anchorParentVirtualBoneIndex = anchorParentVirtualBoneIndex;
		calculateMiddleBonesJob.middleBoneLocalPositionsRelativeToVirtualRigidbody = middleBoneLocalPositionsRelativeToVirtualRigidbody;
		calculateMiddleBonesJob.middleBoneLocalRotationsRelativeToVirtualRigidbody = middleBoneLocalRotationsRelativeToVirtualRigidbody;
		calculateMiddleBonesJob.middleBoneParentVirtualBoneIndexs = middleBoneParentVirtualBoneIndexs;
		CalculateMiddleBonesJob jobData3 = calculateMiddleBonesJob;
		JobHandle jobHandle2 = jobData3.Schedule(middleBonesTransformAccessArray, dependsOn);
		CalculateWeaponBonesAndMiddleBonesInLocalGame();
		dependsOn.Complete();
		jobHandle.Complete();
		jobHandle2.Complete();
	}

	internal void AddPartToFollowsAndBones(Transform p2f, Transform b, out int boneIndex)
	{
		if (availableIndexs.Count > 0)
		{
			boneIndex = availableIndexs.Pop();
			hasPartToFollows[boneIndex] = true;
			partToFollows[boneIndex] = p2f;
			partToFollowsTransformAccessArray.SetTransforms(partToFollows);
			virtualBoneLocalPositions[boneIndex] = p2f.InverseTransformPoint(b.position);
			virtualBoneLocalRotations[boneIndex] = Quaternion.Inverse(p2f.rotation) * b.rotation;
			bones[boneIndex] = b;
			bonesTransformAccessArray.SetTransforms(bones);
		}
		else
		{
			boneIndex = -1;
		}
	}

	internal void RemovePartToFollowANdBone(int i)
	{
		if (i >= 0)
		{
			hasPartToFollows[i] = false;
			availableIndexs.Push(i);
		}
	}

	internal void SetParentVirtualBoneIndex(int boneIndex, Transform parent)
	{
		if (boneIndex >= 0)
		{
			if (parent != null)
			{
				int num = Array.IndexOf(bones, parent);
				parentVirtualBoneIndexs[boneIndex] = num;
				if (num == -1)
				{
					staticBoneMatrixs[boneIndex] = parent.localToWorldMatrix;
				}
			}
			else
			{
				parentVirtualBoneIndexs[boneIndex] = -1;
				staticBoneMatrixs[boneIndex] = float4x4.identity;
			}
		}
		else
		{
			parentVirtualBoneIndexs[boneIndex] = -1;
		}
	}

	internal void AddMiddleBone(Transform middleBone, Transform anchorParentA, Transform anchorParentB, Transform parent, int type, float3 anchorALocalPos, float3 anchorBLocalPos, float3 localPosRelative2VirtualRig, quaternion localRotRelative2VirtualRig, out int i)
	{
		if (availableMiddleBoneIndexs.Count > 0)
		{
			i = availableMiddleBoneIndexs.Pop();
			hasMiddleBones[i] = true;
			middleBoneTransforms[i] = middleBone;
			middleBonesTransformAccessArray.SetTransforms(middleBoneTransforms);
			anchorLocalPositions[i * 2] = anchorALocalPos;
			anchorLocalPositions[i * 2 + 1] = anchorBLocalPos;
			middleBoneTypes[i] = type;
			middleBoneLocalPositionsRelativeToVirtualRigidbody[i] = localPosRelative2VirtualRig;
			middleBoneLocalRotationsRelativeToVirtualRigidbody[i] = localRotRelative2VirtualRig;
			middleBoneParentVirtualBoneIndexs[i] = Array.IndexOf(bones, parent);
			anchorParentVirtualBoneIndex[i * 2] = Array.IndexOf(bones, anchorParentA);
			anchorParentVirtualBoneIndex[i * 2 + 1] = Array.IndexOf(bones, anchorParentB);
		}
		else
		{
			i = -1;
		}
	}

	internal void RemoveMiddleBone(int i)
	{
		if (i >= 0)
		{
			hasMiddleBones[i] = false;
			availableMiddleBoneIndexs.Push(i);
		}
	}

	public void AddWeaponTopBoneTrans(WeaponTopBoneTrans w)
	{
		weaponTopBoneTranses.Add(w);
	}

	public void RemoveWeaponTopBoneTrans(WeaponTopBoneTrans w)
	{
		if (weaponTopBoneTranses.Contains(w))
		{
			weaponTopBoneTranses.Remove(w);
		}
	}

	private void CalculateWeaponBonesOnServer()
	{
		for (int i = 0; i < weaponTopBoneTranses.Count; i++)
		{
			weaponTopBoneTranses[i].WeaponTopBoneFixedUpdate(calculateBones: true, calculateMiddleBones: false);
		}
	}

	private void CalculateWeaponMiddleBonesOnClient()
	{
		for (int i = 0; i < weaponTopBoneTranses.Count; i++)
		{
			weaponTopBoneTranses[i].WeaponTopBoneFixedUpdate(calculateBones: false, calculateMiddleBones: true);
		}
	}

	private void CalculateWeaponBonesAndMiddleBonesInLocalGame()
	{
		for (int i = 0; i < weaponTopBoneTranses.Count; i++)
		{
			weaponTopBoneTranses[i].WeaponTopBoneFixedUpdate(calculateBones: true, calculateMiddleBones: true);
		}
	}
}
