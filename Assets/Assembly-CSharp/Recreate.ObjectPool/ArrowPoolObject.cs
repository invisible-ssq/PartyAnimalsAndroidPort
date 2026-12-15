using Replay;
using UnityEngine;

namespace Recreate.ObjectPool;

public class ArrowPoolObject : ProjectilePoolObject
{
	public float staticDropTimeMin = 10f;

	public float staticDropTimeMax = 20f;

	public float dynamicDropTimeMin = 50f;

	public float dynamicDropTimeMax = 70f;

	public float recycleTime = 10f;

	private ArrowBase m_Arrow;

	private float m_StaticAttachedDropTime;

	private float m_DynamicAttachedDropTime;

	private float m_AttachedTime;

	private Vector3 m_LastPosition;

	private Quaternion m_LastRotation;

	private float m_StillTime;

	private PropGrabMonitor m_PropGrabMonitor;

	private ProjectileSimulation m_ProjectileSimulation;

	protected override void Awake()
	{
		base.Awake();
		m_Arrow = GetComponent<ArrowBase>();
		m_PropGrabMonitor = GetComponent<PropGrabMonitor>();
		m_ProjectileSimulation = GetComponent<ProjectileSimulation>();
	}

	protected override void Update()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying || m_IsRecycled)
		{
			return;
		}
		m_ReuseTime += Time.deltaTime;
		if (m_Arrow.IsAttachedToSomething)
		{
			m_AttachedTime += Time.deltaTime;
			if (m_Arrow.IsAttachedToStaticObj)
			{
				if (m_AttachedTime > m_StaticAttachedDropTime)
				{
					m_Arrow.DestroyJoint();
				}
			}
			else if (m_AttachedTime > m_DynamicAttachedDropTime)
			{
				m_Arrow.DestroyJoint();
			}
		}
		else
		{
			if (m_BaseSceneConfig != null)
			{
				Vector3 position = m_Transform.position;
				if (position.y <= m_BaseSceneConfig.projectileRecycleYMin || position.x >= m_BaseSceneConfig.projectileRecyleXMax || position.x <= m_BaseSceneConfig.projectileRecyleXMin || position.z >= m_BaseSceneConfig.projectileRecyleZMax || position.z <= m_BaseSceneConfig.projectileRecyleZMin)
				{
					PoolManager.singleton.Recycle(category, base.gameObject);
					return;
				}
			}
			bool flag = m_PropGrabMonitor != null && m_PropGrabMonitor.IsGrabbedBySomeone();
			if (!flag && m_ReuseTime > maxTime)
			{
				PoolManager.singleton.Recycle(category, base.gameObject);
				return;
			}
			if (PositionApproximately(m_LastPosition, m_Transform.position) && RotationApproximately(m_LastRotation, m_Transform.rotation))
			{
				if (!flag)
				{
					m_StillTime += Time.deltaTime;
					if (m_StillTime > recycleTime)
					{
						PoolManager.singleton.Recycle(category, base.gameObject);
					}
				}
			}
			else
			{
				m_StillTime = 0f;
			}
		}
		m_LastPosition = m_Transform.position;
		m_LastRotation = m_Transform.rotation;
	}

	public override bool IsRecyclable()
	{
		if (m_Arrow == null)
		{
			return true;
		}
		if (m_PropGrabMonitor == null || !m_PropGrabMonitor.IsGrabbedBySomeone())
		{
			return true;
		}
		return false;
	}

	public override void OnBeforeReuse()
	{
		base.OnBeforeReuse();
		m_AttachedTime = 0f;
		m_StillTime = 0f;
		m_StaticAttachedDropTime = Random.Range(staticDropTimeMin, staticDropTimeMax);
		m_DynamicAttachedDropTime = Random.Range(dynamicDropTimeMin, dynamicDropTimeMax);
	}

	public override void OnBeforeRecycle()
	{
		if (m_ProjectileSimulation != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			m_ProjectileSimulation.Create();
		}
		base.OnBeforeRecycle();
	}

	public override void OnBeforeRecycleActive()
	{
		if (!(m_Arrow == null) && m_Arrow.IsAttachedToSomething)
		{
			m_Arrow.DestroyJoint();
		}
	}
}
