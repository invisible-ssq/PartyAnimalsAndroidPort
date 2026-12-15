#define ENABLE_PROFILER
using System;
using System.Collections.Generic;
using Bolt;
using UnityEngine;
using UnityEngine.Profiling;

namespace Network;

[Obsolete("Use Detached Network Entities instead")]
public class SceneObjectNetworkEntity : BaseNetworkEntity
{
	protected SceneObjectNetworkHelper SceneObjectNetworkHelper;

	protected CommonSceneObjectState state;

	public bool canBeDestroy = true;

	private List<NetworkTransform> m_NetworkTransforms = new List<NetworkTransform>();

	private Vector3 lastLocalPosition;

	private EntityPriorityCalculator m_EntityPriorityCalculator;

	private BoundPoints m_LocalBounds;

	private Bounds m_EntityBounds;

	private int m_FixedFrameCount = -1;

	private int m_LastRecalculateFrameCount;

	private List<Transform> transformNeedSync => SceneObjectNetworkHelper.movableParts;

	protected override void Awake()
	{
		base.Awake();
		SceneObjectNetworkHelper = GetComponent<SceneObjectNetworkHelper>();
		if (BoltNetwork.isClient)
		{
			BoltEntity component = GetComponent<BoltEntity>();
			UnityEngine.Object.Destroy(component);
		}
		m_EntityPriorityCalculator = new EntityPriorityCalculator();
	}

	protected virtual void Update()
	{
		if (m_IsAttached && BoltNetwork.isServer)
		{
			try
			{
				state.IsShown = SceneObjectNetworkHelper.isShown;
			}
			catch (Exception)
			{
				Debug.LogErrorFormat("Null Exception, name = {0}, m_TransformNetworkHelper = {1}", base.name, SceneObjectNetworkHelper);
			}
		}
	}

	private void FixedUpdate()
	{
		m_FixedFrameCount++;
	}

	public override void Attached()
	{
		base.Attached();
		state = new CommonSceneObjectState(base.entity.GetState<IState>());
		if (state == null)
		{
			Debug.LogError(base.name + " has no state, have you attached a BoltEntity and assigned a state ?");
			return;
		}
		m_NetworkTransforms.Add(state.SceneObjectTransform0);
		m_NetworkTransforms.Add(state.SceneObjectTransform1);
		m_NetworkTransforms.Add(state.SceneObjectTransform2);
		m_NetworkTransforms.Add(state.SceneObjectTransform3);
		m_NetworkTransforms.Add(state.SceneObjectTransform4);
		StartSyncTransform(isInAttaching: true);
		if (BoltNetwork.isClient)
		{
			Rigidbody rigidbody = null;
			if (transformNeedSync == null || transformNeedSync.Count == 0)
			{
				Debug.LogErrorFormat("[SceneObjectNetworkEntity] transformNeedSync is null or count equals zero.");
			}
			foreach (Transform item in transformNeedSync)
			{
				rigidbody = item.gameObject.GetComponent<Rigidbody>();
				if (rigidbody != null)
				{
					rigidbody.isKinematic = true;
				}
			}
			state.AddCallback("IsShown", OnShowOrHideForClient);
		}
		if (BoltNetwork.isServer)
		{
			Collider[] componentsInChildren = GetComponentsInChildren<Collider>();
			Transform transform = base.transform;
			Bounds boundsOfColliders = HelperUtil.GetBoundsOfColliders(componentsInChildren);
			m_LocalBounds = new BoundPoints(boundsOfColliders, transform);
		}
	}

	private void RecalculateBounds()
	{
		Profiler.BeginSample("RecalculateBounds");
		m_EntityBounds = GeometryUtility.CalculateBounds(m_LocalBounds.points, base.transform.localToWorldMatrix);
		Profiler.EndSample();
	}

	public virtual void OnShowOrHideForClient()
	{
		SceneObjectNetworkHelper.isShown = state.IsShown;
	}

	public bool IsDestroyable()
	{
		return canBeDestroy;
	}

	public void StopSyncTransform()
	{
		if (transformNeedSync.Count > m_NetworkTransforms.Count)
		{
			Debug.LogErrorFormat("Too many movable parts in {0}, {1}, {2}", base.name, transformNeedSync.Count, m_NetworkTransforms.Count);
		}
		else
		{
			for (int i = 0; i < transformNeedSync.Count; i++)
			{
				state.SetTransforms(m_NetworkTransforms[i], null);
			}
		}
	}

	public void StartSyncTransform(bool isInAttaching = false)
	{
		if (transformNeedSync.Count > m_NetworkTransforms.Count)
		{
			Debug.LogErrorFormat("Too many movable parts in {0}", base.name);
			return;
		}
		for (int i = 0; i < transformNeedSync.Count; i++)
		{
			if (base.entity.isControllerOrOwner || !isInAttaching)
			{
				state.SetTransforms(m_NetworkTransforms[i], transformNeedSync[i]);
			}
			else
			{
				state.SetTransformsInternal(m_NetworkTransforms[i], transformNeedSync[i]);
			}
		}
	}
}
