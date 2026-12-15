#define ENABLE_PROFILER
using Network;
using Recreate.Scripts.Network.DeJitter;
using Recreate.Scripts.Network.Helpers;
using Replay;
using UnityEngine;
using UnityEngine.Profiling;

namespace Recreate.Scripts.Network.Entities;

public class DetachedTransNetworkEntity : DetachedBaseNetworkEntity
{
	public bool syncLocalTransform;

	public bool isHighPrecision;

	private readonly EntityPriorityCalculator m_EntityPriorityCalculator = new EntityPriorityCalculator();

	private BoundPoints m_LocalBounds;

	private Bounds m_EntityBounds;

	private int m_FixedFrameCount = -1;

	private int m_LastRecalculateFrameCount;

	private bool m_Inited;

	private Transform self;

	private TransformDeJitterBuffer m_Buffer;

	private TransNetworkHelper m_NetworkHelper;

	protected override void Awake()
	{
		base.Awake();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			base.gameObject.AddComponent<DetachedBaseReplayHelper>();
		}
		self = base.transform;
		AutoCreateSingleton<DetachedTransNetworkEntityManager>.singleton.AddTransNetworkEntityEntity(this);
	}

	public void FixedUpdateServerLogic()
	{
		m_FixedFrameCount++;
		if (!m_Inited)
		{
			if (!m_IsAttached || (m_NetworkHelper == null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient))
			{
				return;
			}
			m_Inited = true;
			Collider[] componentsInChildren = base.mate.GetComponentsInChildren<Collider>();
			Transform transform = base.transform;
			Bounds boundsOfColliders = HelperUtil.GetBoundsOfColliders(componentsInChildren);
			m_LocalBounds = new BoundPoints(boundsOfColliders, transform);
		}
		if (!m_StopSync)
		{
			MoveToTarget();
		}
	}

	public void FixedUpdateClientLogic()
	{
		if (!m_StopSync && !(m_NetworkHelper == null))
		{
			MoveTargetToMe();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		AutoCreateSingleton<DetachedTransNetworkEntityManager>.singleton.RemoveTransNetworkEntity(this);
	}

	public override void Attached()
	{
		base.Attached();
		if (syncLocalTransform)
		{
			if (isHighPrecision)
			{
				IHpLocalTransformState hpLocalTransformState = (IHpLocalTransformState)base.state;
				hpLocalTransformState.SetTransforms(hpLocalTransformState.LocalTransform, base.transform);
			}
			else
			{
				ILocalTransformState localTransformState = (ILocalTransformState)base.state;
				localTransformState.SetTransforms(localTransformState.localTransform, base.transform);
			}
		}
		else if (isHighPrecision)
		{
			IHpTransformState hpTransformState = (IHpTransformState)base.state;
			hpTransformState.SetTransforms(hpTransformState.Transform, base.transform);
		}
		else
		{
			ITransformState transformState = (ITransformState)base.state;
			transformState.SetTransforms(transformState.transform, base.transform);
		}
	}

	private void RecalculateBounds()
	{
		Profiler.BeginSample("RecalculateBounds");
		m_EntityBounds = GeometryUtility.CalculateBounds(m_LocalBounds.points, base.transform.localToWorldMatrix);
		Profiler.EndSample();
	}

	protected override void OnMateFoundOnClient()
	{
		m_NetworkHelper = base.mate.GetComponent<TransNetworkHelper>();
		base.helper = m_NetworkHelper;
	}

	private void MoveToTarget()
	{
		if (m_MateTransform != null)
		{
			if (syncLocalTransform)
			{
				self.localPosition = m_MateTransform.localPosition;
				self.localRotation = m_MateTransform.localRotation;
			}
			else
			{
				self.position = m_MateTransform.position;
				self.rotation = m_MateTransform.rotation;
			}
		}
	}

	private void MoveTargetToMe()
	{
		if (m_Buffer == null)
		{
			if (syncLocalTransform)
			{
				m_Buffer = new TransformDeJitterBuffer(self.localPosition, self.localRotation, base.name);
			}
			else
			{
				m_Buffer = new TransformDeJitterBuffer(self.position, self.rotation, base.name);
			}
		}
		if (syncLocalTransform)
		{
			m_Buffer.CalcValueInFixedUpdate(self.localPosition, self.localRotation);
		}
		else
		{
			m_Buffer.CalcValueInFixedUpdate(self.position, self.rotation);
		}
		m_NetworkHelper.SetTransform(m_Buffer.position, m_Buffer.rotation);
	}
}
