#define ENABLE_PROFILER
using Bolt;
using UnityEngine;
using UnityEngine.Profiling;

namespace Network;

public class YB35NetworkEntity : BaseNetworkEntity<IYB35State>
{
	private EntityPriorityCalculator m_EntityPriorityCalculator;

	private BoundPoints m_LocalBounds;

	private Bounds m_EntityBounds;

	private int m_FixedFrameCount = -1;

	private int m_LastRecalculateFrameCount;

	protected override void Awake()
	{
		base.Awake();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			base.gameObject.AddComponent<TransformReplayHelper>();
		}
		m_EntityPriorityCalculator = new EntityPriorityCalculator();
	}

	public override void Attached()
	{
		base.Attached();
		if (base.state == null)
		{
			Debug.LogError(base.name + " has no state, have you attached a BoltEntity and assigned a state ?");
			return;
		}
		StartSyncTransform();
		if (BoltNetwork.isClient)
		{
			Rigidbody component = GetComponent<Rigidbody>();
			if (component != null)
			{
				component.isKinematic = true;
			}
		}
		else
		{
			Collider[] componentsInChildren = GetComponentsInChildren<Collider>();
			Transform transform = base.transform;
			Bounds boundsOfColliders = HelperUtil.GetBoundsOfColliders(componentsInChildren);
			m_LocalBounds = new BoundPoints(boundsOfColliders, transform);
		}
	}

	public override float CalculateEventPriority(BoltConnection connection, Bolt.Event evnt)
	{
		return 1f;
	}

	private void RecalculateBounds()
	{
		Profiler.BeginSample("RecalculateBounds");
		m_EntityBounds = GeometryUtility.CalculateBounds(m_LocalBounds.points, base.transform.localToWorldMatrix);
		Profiler.EndSample();
	}

	private void FixedUpdate()
	{
		m_FixedFrameCount++;
	}

	public void StopSyncTransform()
	{
		base.state.SetTransforms(base.state.YB35Transform, null);
	}

	public void StartSyncTransform()
	{
		base.state.SetTransforms(base.state.YB35Transform, base.transform);
	}
}
