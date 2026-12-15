using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

[DisallowMultipleComponent]
public class MotionSmootherManager : SingletonMonoBehaviour<MotionSmootherManager>
{
	[BurstCompile]
	private struct CacheCurrentPositionAndRotationJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<bool> hasTransforms;

		public NativeArray<float3> lastPositions;

		public NativeArray<quaternion> lastRotations;

		public NativeArray<float3> currentPositions;

		public NativeArray<quaternion> currentRotations;

		public void Execute(int i, TransformAccess t)
		{
			if (hasTransforms[i])
			{
				lastPositions[i] = currentPositions[i];
				lastRotations[i] = currentRotations[i];
				currentPositions[i] = t.position;
				currentRotations[i] = t.rotation;
			}
		}
	}

	[BurstCompile]
	private struct CacheMoveBackPositionAndRotationJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<bool> hasTransforms;

		public NativeArray<float3> moveBackLocalPositions;

		public NativeArray<quaternion> moveBackLocalRotations;

		public void Execute(int i, TransformAccess t)
		{
			if (hasTransforms[i])
			{
				moveBackLocalPositions[i] = t.localPosition;
				moveBackLocalRotations[i] = t.localRotation;
			}
		}
	}

	[BurstCompile]
	private struct CalculateSmoothPositionAndRotationJob : IJobParallelForTransform
	{
		[ReadOnly]
		public bool isFocus;

		[ReadOnly]
		public NativeArray<bool> hasTransforms;

		[ReadOnly]
		public float percentage;

		[ReadOnly]
		public NativeArray<float3> lastPositions;

		[ReadOnly]
		public NativeArray<quaternion> lastRotations;

		[ReadOnly]
		public NativeArray<float3> currentPositions;

		[ReadOnly]
		public NativeArray<quaternion> currentRotations;

		public NativeArray<bool> isFirstFrames;

		public void Execute(int i, TransformAccess t)
		{
			if (hasTransforms[i] && isFocus)
			{
				if (isFirstFrames[i])
				{
					isFirstFrames[i] = false;
				}
				else if (math.distance(currentPositions[i], lastPositions[i]) > 2f)
				{
					t.position = lastPositions[i];
					t.rotation = lastRotations[i];
				}
				else
				{
					t.position = percentage * (currentPositions[i] - lastPositions[i]) + lastPositions[i];
					t.rotation = math.slerp(lastRotations[i], currentRotations[i], percentage);
				}
			}
		}
	}

	[BurstCompile]
	private struct MoveBackAfterRenderJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<bool> hasTransforms;

		[ReadOnly]
		public NativeArray<float3> moveBackLocalPositions;

		[ReadOnly]
		public NativeArray<quaternion> moveBackLocalRotations;

		public void Execute(int i, TransformAccess t)
		{
			if (hasTransforms[i])
			{
				t.localPosition = moveBackLocalPositions[i];
				t.localRotation = moveBackLocalRotations[i];
			}
		}
	}

	private WaitForEndOfFrame m_WaitForEndOfFrame = new WaitForEndOfFrame();

	private float m_UpdateDelayedTime;

	private int m_FixedUpdateCount;

	private Stack<int> availableIndexes;

	private Transform[] transforms;

	private HashSet<Transform> transformsHash = new HashSet<Transform>();

	private Dictionary<Transform, int> trans2IndexDic = new Dictionary<Transform, int>();

	private TransformAccessArray taa;

	private NativeArray<bool> hasTransforms;

	private NativeArray<float3> currentPositions;

	private NativeArray<quaternion> currentRotations;

	private NativeArray<float3> lastPositions;

	private NativeArray<quaternion> lastRotations;

	private NativeArray<float3> moveBackLocalPositions;

	private NativeArray<quaternion> moveBackLocalRotations;

	private NativeArray<bool> isFirstFrames;

	protected override void Awake()
	{
		base.Awake();
		availableIndexes = new Stack<int>();
		for (int num = 1023; num > -1; num--)
		{
			availableIndexes.Push(num);
		}
		transforms = new Transform[1024];
		taa = new TransformAccessArray(transforms);
		hasTransforms = new NativeArray<bool>(1024, Allocator.Persistent);
		for (int i = 0; i < hasTransforms.Length; i++)
		{
			hasTransforms[i] = false;
		}
		currentPositions = new NativeArray<float3>(1024, Allocator.Persistent);
		currentRotations = new NativeArray<quaternion>(1024, Allocator.Persistent);
		lastPositions = new NativeArray<float3>(1024, Allocator.Persistent);
		lastRotations = new NativeArray<quaternion>(1024, Allocator.Persistent);
		moveBackLocalPositions = new NativeArray<float3>(1024, Allocator.Persistent);
		moveBackLocalRotations = new NativeArray<quaternion>(1024, Allocator.Persistent);
		isFirstFrames = new NativeArray<bool>(1024, Allocator.Persistent);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		taa.Dispose();
		hasTransforms.Dispose();
		currentPositions.Dispose();
		currentRotations.Dispose();
		lastPositions.Dispose();
		lastRotations.Dispose();
		moveBackLocalPositions.Dispose();
		moveBackLocalRotations.Dispose();
		isFirstFrames.Dispose();
	}

	private void Start()
	{
		StartCoroutine(MoveBackAfterRender());
	}

	public void FixedUpdateLogic()
	{
		CacheCurrentPositionAndRotationJob cacheCurrentPositionAndRotationJob = default(CacheCurrentPositionAndRotationJob);
		cacheCurrentPositionAndRotationJob.hasTransforms = hasTransforms;
		cacheCurrentPositionAndRotationJob.lastPositions = lastPositions;
		cacheCurrentPositionAndRotationJob.lastRotations = lastRotations;
		cacheCurrentPositionAndRotationJob.currentPositions = currentPositions;
		cacheCurrentPositionAndRotationJob.currentRotations = currentRotations;
		CacheCurrentPositionAndRotationJob jobData = cacheCurrentPositionAndRotationJob;
		jobData.Schedule(taa).Complete();
		m_FixedUpdateCount++;
	}

	private void LateUpdate()
	{
		m_UpdateDelayedTime = (float)m_FixedUpdateCount * Time.fixedDeltaTime + m_UpdateDelayedTime - Time.deltaTime;
		if (m_UpdateDelayedTime > Time.fixedDeltaTime)
		{
			m_UpdateDelayedTime = Time.fixedDeltaTime;
		}
		else if (m_UpdateDelayedTime < 0f)
		{
			m_UpdateDelayedTime = 0f;
		}
		m_FixedUpdateCount = 0;
		float percentage = (Time.fixedDeltaTime - m_UpdateDelayedTime) / Time.fixedDeltaTime;
		CacheMoveBackPositionAndRotationJob cacheMoveBackPositionAndRotationJob = default(CacheMoveBackPositionAndRotationJob);
		cacheMoveBackPositionAndRotationJob.hasTransforms = hasTransforms;
		cacheMoveBackPositionAndRotationJob.moveBackLocalPositions = moveBackLocalPositions;
		cacheMoveBackPositionAndRotationJob.moveBackLocalRotations = moveBackLocalRotations;
		CacheMoveBackPositionAndRotationJob jobData = cacheMoveBackPositionAndRotationJob;
		JobHandle dependsOn = jobData.Schedule(taa);
		CalculateSmoothPositionAndRotationJob calculateSmoothPositionAndRotationJob = default(CalculateSmoothPositionAndRotationJob);
		calculateSmoothPositionAndRotationJob.isFocus = Application.isFocused;
		calculateSmoothPositionAndRotationJob.hasTransforms = hasTransforms;
		calculateSmoothPositionAndRotationJob.percentage = percentage;
		calculateSmoothPositionAndRotationJob.lastPositions = lastPositions;
		calculateSmoothPositionAndRotationJob.lastRotations = lastRotations;
		calculateSmoothPositionAndRotationJob.currentPositions = currentPositions;
		calculateSmoothPositionAndRotationJob.currentRotations = currentRotations;
		calculateSmoothPositionAndRotationJob.isFirstFrames = isFirstFrames;
		CalculateSmoothPositionAndRotationJob jobData2 = calculateSmoothPositionAndRotationJob;
		JobHandle jobHandle = jobData2.Schedule(taa, dependsOn);
		dependsOn.Complete();
		jobHandle.Complete();
	}

	private IEnumerator MoveBackAfterRender()
	{
		while (true)
		{
			yield return m_WaitForEndOfFrame;
			if (base.enabled)
			{
				MoveBackAfterRenderJob i = new MoveBackAfterRenderJob
				{
					hasTransforms = hasTransforms,
					moveBackLocalPositions = moveBackLocalPositions,
					moveBackLocalRotations = moveBackLocalRotations
				};
				i.Schedule(taa).Complete();
			}
		}
	}

	public void RegisterTransform(Transform trans)
	{
		if (!transformsHash.Contains(trans))
		{
			if (availableIndexes.Count == 0)
			{
				Exception exception = new Exception("MotionSmoother gameobjects are more than 1024");
				Debug.LogException(exception);
				return;
			}
			transformsHash.Add(trans);
			int num = availableIndexes.Pop();
			trans2IndexDic.Add(trans, num);
			hasTransforms[num] = true;
			transforms[num] = trans;
			currentPositions[num] = trans.position;
			currentRotations[num] = trans.rotation;
			lastPositions[num] = currentPositions[num];
			lastRotations[num] = currentRotations[num];
			moveBackLocalPositions[num] = trans.localPosition;
			moveBackLocalRotations[num] = trans.localRotation;
			isFirstFrames[num] = false;
			taa.SetTransforms(transforms);
		}
	}

	public void RemoveTransform(Transform trans)
	{
		if (transformsHash.Contains(trans))
		{
			transformsHash.Remove(trans);
			int num = trans2IndexDic[trans];
			trans2IndexDic.Remove(trans);
			availableIndexes.Push(num);
			hasTransforms[num] = false;
			transforms[num] = null;
			taa.SetTransforms(transforms);
		}
	}
}
