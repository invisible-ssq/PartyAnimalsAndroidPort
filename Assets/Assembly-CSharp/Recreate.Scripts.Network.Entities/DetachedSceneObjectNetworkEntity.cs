#define ENABLE_PROFILER
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Bolt;
using Network;
using Recreate.Scripts.Network.DeJitter;
using Replay;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Serialization;

namespace Recreate.Scripts.Network.Entities;

public class DetachedSceneObjectNetworkEntity : DetachedBaseNetworkEntity
{
	private static int s_MaxTargetNumber = 5;

	[FormerlySerializedAs("transformNetworkHelper")]
	[FormerlySerializedAs("sceneObject")]
	public SceneObjectNetworkHelper sceneObjectNetworkHelper;

	public List<Transform> selves;

	private CommonSceneObjectState m_State;

	private List<NetworkTransform> m_NetworkTransforms = new List<NetworkTransform>(s_MaxTargetNumber);

	private EntityPriorityCalculator m_EntityPriorityCalculator = new EntityPriorityCalculator();

	private List<Collider[]> m_collidersOfTargets = new List<Collider[]>();

	private List<BoundPoints> m_LocalBoundsList = new List<BoundPoints>();

	private Bounds m_EntityBounds;

	private int m_FixedFrameCount = -1;

	private int m_LastRecalculateFrameCount;

	private bool m_Inited;

	private List<TransformDeJitterBuffer> m_Buffers = new List<TransformDeJitterBuffer>();

	public ReadOnlyCollection<Transform> targets => m_Targets.AsReadOnly();

	private List<Transform> m_Targets => (sceneObjectNetworkHelper == null) ? null : sceneObjectNetworkHelper.movableParts;

	private void RecalculateBounds()
	{
		Profiler.BeginSample("RecalculateBounds");
		m_EntityBounds = GeometryUtility.CalculateBounds(m_LocalBoundsList[0].points, selves[0].localToWorldMatrix * m_Targets[0].worldToLocalMatrix);
		for (int i = 1; i < m_Targets.Count; i++)
		{
			m_EntityBounds.Encapsulate(GeometryUtility.CalculateBounds(m_LocalBoundsList[i].points, selves[i].localToWorldMatrix * m_Targets[i].worldToLocalMatrix));
		}
		Profiler.EndSample();
	}

	public override void Attached()
	{
		base.Attached();
		m_State = new CommonSceneObjectState(base.state);
		if (m_State == null)
		{
			Debug.LogError("[DetachedSceneObjectNetworkEntity] " + base.name + " has no state, have you attached a BoltEntity and assigned a state ?");
			return;
		}
		m_NetworkTransforms.Add(m_State.SceneObjectTransform0);
		m_NetworkTransforms.Add(m_State.SceneObjectTransform1);
		m_NetworkTransforms.Add(m_State.SceneObjectTransform2);
		m_NetworkTransforms.Add(m_State.SceneObjectTransform3);
		m_NetworkTransforms.Add(m_State.SceneObjectTransform4);
	}

	protected override void Awake()
	{
		base.Awake();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			base.gameObject.AddComponent<DetachedBaseReplayHelper>();
		}
	}

	protected void FixedUpdate()
	{
		if (!m_Inited)
		{
			if (!m_IsAttached || sceneObjectNetworkHelper == null)
			{
				return;
			}
			m_Inited = true;
			for (int i = 0; i < m_Targets.Count; i++)
			{
				m_collidersOfTargets.Add(m_Targets[i].GetComponentsInChildren<Collider>());
				Transform simulate = selves[i];
				m_State.SetTransforms(m_NetworkTransforms[i], simulate);
				if (BoltNetwork.isClient)
				{
					m_Buffers.Add(null);
				}
				else if (BoltNetwork.isServer)
				{
					Bounds boundsOfColliders = HelperUtil.GetBoundsOfColliders(m_collidersOfTargets[i]);
					m_LocalBoundsList.Add(new BoundPoints(boundsOfColliders, m_Targets[i]));
				}
			}
		}
		if (BoltNetwork.isServer)
		{
			MoveToTarget();
		}
		else if (BoltNetwork.isClient && !m_StopSync)
		{
			MoveTargetToMe();
		}
		m_FixedFrameCount++;
	}

	protected override void OnMateFoundOnClient()
	{
		sceneObjectNetworkHelper = base.mate.GetComponent<SceneObjectNetworkHelper>();
		sceneObjectNetworkHelper.SetKinematic(isKinematic: true);
		base.helper = sceneObjectNetworkHelper;
	}

	private bool ShouldTeleport(Vector3 a, Vector3 b)
	{
		Vector3 vector = new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
		return Vector3.SqrMagnitude(vector) > 4f;
	}

	private void MoveTargetToMe()
	{
		if (m_Targets == null || selves == null)
		{
			return;
		}
		for (int i = 0; i < m_Targets.Count; i++)
		{
			Transform transform = selves[i];
			if (transform != null)
			{
				if (m_Buffers[i] == null)
				{
					m_Buffers[i] = new TransformDeJitterBuffer(transform.position, transform.rotation, base.name);
				}
				m_Buffers[i].CalcValueInFixedUpdate(transform.position, transform.rotation);
			}
			if (sceneObjectNetworkHelper != null)
			{
				sceneObjectNetworkHelper.SetTransform(i, m_Buffers[i].position, m_Buffers[i].rotation);
			}
		}
	}

	private void MoveToTarget()
	{
		for (int i = 0; i < m_Targets.Count; i++)
		{
			Transform transform = m_Targets[i];
			Transform transform2 = selves[i];
			transform2.position = transform.position;
			transform2.rotation = transform.rotation;
		}
	}
}
