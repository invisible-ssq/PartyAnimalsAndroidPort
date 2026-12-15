using Replay;
using UnityEngine;

namespace Recreate.ObjectPool;

public class PinPoolObject : ProjectilePoolObject
{
	public float recycleTime = 10f;

	private Pin m_Pin;

	private Vector3 m_LastPosition;

	private Quaternion m_LastRotation;

	private float m_StillTime;

	private PropGrabMonitor m_PropGrabMonitor;

	private ProjectileSimulation m_ProjectileSimulation;

	protected override void Awake()
	{
		base.Awake();
		m_Pin = GetComponent<Pin>();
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
		if (m_Pin.isAttachedToSomething)
		{
			m_StillTime = 0f;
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
		if (m_Pin == null)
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
		m_StillTime = 0f;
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
		if (!(m_Pin == null) && m_Pin.isAttachedToSomething)
		{
			m_Pin.DestroyJoint();
		}
	}
}
