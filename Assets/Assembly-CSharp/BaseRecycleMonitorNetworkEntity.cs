using Recreate.Scripts.Core.Managers;
using Recreate.Scripts.Network.Entities;
using Recreate.Scripts.Network.Helpers;
using Replay;
using UnityEngine;

public class BaseRecycleMonitorNetworkEntity : MonoBehaviour, BaseNetworkHelper.IHelperEntityFoundCallbacks, TransNetworkHelper.ILocationCallback
{
	private enum State
	{
		Normal,
		Dissolving,
		Dissolved
	}

	private DetachedTransNetworkEntity m_SceneObjectEntity;

	private TransNetworkHelper[] m_TransHelpers;

	protected GameObject m_FollowTarget;

	private BaseRecycleMonitor m_Monitor;

	private BaseSceneConfig m_Config;

	private HeoSlowMotionManager m_SmManager;

	private float m_AppearEffectIdx = -1f;

	private float m_DissolveEffectIdx = -1f;

	private State m_State = State.Normal;

	private bool m_ShouldPlayEffect;

	public bool skipFormUp;

	public bool skipDissolve;

	private void Awake()
	{
		m_TransHelpers = GetComponentsInChildren<TransNetworkHelper>();
		m_TransHelpers[0].AddHelperEntityFoundCallbacks(this);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			for (int i = 1; i < m_TransHelpers.Length; i++)
			{
				TransNetworkHelper transNetworkHelper = m_TransHelpers[i];
				if (transNetworkHelper != null)
				{
					if (transNetworkHelper.entity != null)
					{
						transNetworkHelper.entity.alwaysSync = true;
					}
					else
					{
						transNetworkHelper.AddHelperEntityFoundCallbacks(this);
					}
				}
			}
		}
		AutoCreateSingleton<BaseRecycleMonitorNetworkEntityManager>.singleton.AddBaseRecycleMonitorNetworkEntity(this);
	}

	protected virtual void Start()
	{
		m_Monitor = GetComponent<BaseRecycleMonitor>();
		if (BoltNetwork.isClient)
		{
			m_Monitor.isDisabled = true;
			m_SmManager = SingletonMonoBehaviour<HeoSlowMotionManager>.singleton;
			TransNetworkHelper[] transHelpers = m_TransHelpers;
			foreach (TransNetworkHelper transNetworkHelper in transHelpers)
			{
				transNetworkHelper.RegisterCallback(this);
			}
		}
	}

	public void UpdateClientLogic()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying || m_FollowTarget == null)
		{
			return;
		}
		if (m_SmManager == null)
		{
			m_SmManager = SingletonMonoBehaviour<HeoSlowMotionManager>.singleton;
		}
		else
		{
			if (!m_Monitor.isDisabled || !m_ShouldPlayEffect)
			{
				return;
			}
			m_ShouldPlayEffect = false;
			if (m_State == State.Normal)
			{
				if (!skipDissolve)
				{
					m_State = State.Dissolving;
					Debug.LogFormat("[WeaponRecycleMonitorNetworkEntity] Weapon {0} is recycled", base.gameObject.name);
					OnStartDissolveEffect();
					m_Monitor.PlayDissolveEffect();
					m_Monitor.onDissolveEffectFinished = delegate
					{
						m_State = State.Dissolved;
						OnFinishDissolveEffect();
						EnableSync();
					};
				}
				else
				{
					OnStartDissolveEffect();
					m_State = State.Dissolved;
					OnFinishDissolveEffect();
					EnableSync();
				}
			}
			else if (m_State == State.Dissolved)
			{
				if (!skipFormUp)
				{
					Debug.LogFormat("[WeaponRecycleMonitorNetworkEntity] Weapon {0} is Appeared", base.gameObject.name);
					m_Monitor.PlayAppearEffect();
				}
				OnStartFormUpEffect();
				m_State = State.Normal;
			}
		}
	}

	private void OnDestroy()
	{
		AutoCreateSingleton<BaseRecycleMonitorNetworkEntityManager>.singleton.RemoveBaseRecycleMonitorNetworkEntity(this);
	}

	protected virtual void OnStartDissolveEffect()
	{
	}

	protected virtual void OnFinishDissolveEffect()
	{
	}

	protected virtual void OnStartFormUpEffect()
	{
	}

	void BaseNetworkHelper.IHelperEntityFoundCallbacks.OnHelperEntityFound(DetachedBaseNetworkEntity entity)
	{
		m_SceneObjectEntity = (DetachedTransNetworkEntity)entity;
		m_FollowTarget = m_SceneObjectEntity.gameObject;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && entity != null)
		{
			entity.alwaysSync = true;
		}
	}

	void TransNetworkHelper.ILocationCallback.OnNewLocation(Vector3 position, Quaternion rotation)
	{
		if (m_State == State.Normal && SqrtDistance(position, m_Monitor.recyclePos) < 2f)
		{
			DisableSync();
			m_ShouldPlayEffect = true;
		}
		else if (m_State == State.Dissolved && SqrtDistance(position, m_Monitor.recyclePos) > 2f)
		{
			m_ShouldPlayEffect = true;
		}
	}

	private static float SqrtDistance(Vector3 a, Vector3 b)
	{
		Vector3 vector = new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
		return Vector3.SqrMagnitude(vector);
	}

	private void DisableSync()
	{
		TransNetworkHelper[] transHelpers = m_TransHelpers;
		foreach (TransNetworkHelper transNetworkHelper in transHelpers)
		{
			transNetworkHelper.isStopSync = true;
		}
	}

	private void EnableSync()
	{
		TransNetworkHelper[] transHelpers = m_TransHelpers;
		foreach (TransNetworkHelper transNetworkHelper in transHelpers)
		{
			transNetworkHelper.isStopSync = false;
		}
	}
}
