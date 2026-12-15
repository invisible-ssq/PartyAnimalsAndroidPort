using System.Collections;
using Recreate.Scripts.Network.Entities;
using Recreate.Scripts.Network.Helpers;
using Replay;
using UnityEngine;

namespace Recreate.ObjectPool;

public class ProjectilePoolObject : PoolObject
{
	public float maxTime = 60f;

	protected Vector3 m_RecyclePosition = new Vector3(0f, -40f, 0f);

	protected Transform m_Transform;

	protected Rigidbody m_Rigidbody;

	protected float m_RecycleHeight = -45f;

	protected bool m_IsRecycled;

	protected float m_ReuseTime;

	protected BaseSceneConfig m_BaseSceneConfig;

	private BaseNetworkHelper[] m_BaseNetworkHelperArray;

	private Coroutine[] m_WaitFreezeCoroutineArray;

	protected virtual void Awake()
	{
		m_BaseSceneConfig = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton?.baseSceneConfig;
		if (m_BaseSceneConfig != null)
		{
			m_RecyclePosition = m_BaseSceneConfig.recycleWeaponPosition;
		}
		m_Transform = base.transform;
		m_Rigidbody = GetComponent<Rigidbody>();
	}

	private void Start()
	{
		m_BaseNetworkHelperArray = GetComponents<BaseNetworkHelper>();
		m_WaitFreezeCoroutineArray = new Coroutine[m_BaseNetworkHelperArray.Length];
	}

	protected virtual void Update()
	{
		if (!SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying && !m_IsRecycled)
		{
			m_ReuseTime += Time.deltaTime;
			if (m_ReuseTime > maxTime)
			{
				PoolManager.singleton.Recycle(category, base.gameObject);
			}
		}
	}

	public override void OnBeforeReuse()
	{
		if (m_Rigidbody != null)
		{
			m_Rigidbody.isKinematic = false;
		}
		if (m_BaseNetworkHelperArray != null)
		{
			for (int i = 0; i < m_BaseNetworkHelperArray.Length; i++)
			{
				BaseNetworkHelper baseNetworkHelper = m_BaseNetworkHelperArray[i];
				if (!(baseNetworkHelper != null))
				{
					continue;
				}
				DetachedBaseNetworkEntity entity = baseNetworkHelper.entity;
				if (!(entity != null))
				{
					continue;
				}
				BoltEntity component = entity.GetComponent<BoltEntity>();
				if (component != null)
				{
					if (m_WaitFreezeCoroutineArray[i] != null)
					{
						StopCoroutine(m_WaitFreezeCoroutineArray[i]);
					}
					component.Freeze(pause: false);
				}
			}
		}
		m_IsRecycled = false;
		m_ReuseTime = 0f;
	}

	public override void OnBeforeRecycle()
	{
		m_Transform.position = m_RecyclePosition;
		if (m_Rigidbody != null)
		{
			m_Rigidbody.velocity = Vector3.zero;
			m_Rigidbody.isKinematic = true;
		}
		if (m_BaseNetworkHelperArray != null)
		{
			for (int i = 0; i < m_BaseNetworkHelperArray.Length; i++)
			{
				BaseNetworkHelper baseNetworkHelper = m_BaseNetworkHelperArray[i];
				if (!(baseNetworkHelper != null))
				{
					continue;
				}
				DetachedBaseNetworkEntity entity = baseNetworkHelper.entity;
				if (entity != null)
				{
					BoltEntity component = entity.GetComponent<BoltEntity>();
					if (component != null)
					{
						m_WaitFreezeCoroutineArray[i] = StartCoroutine(WaitToFreezeBoltEntity(component));
					}
				}
			}
		}
		m_IsRecycled = true;
	}

	private IEnumerator WaitToFreezeBoltEntity(BoltEntity boltEntity)
	{
		yield return new WaitForSecondsRealtime(1.5f);
		boltEntity.Freeze(pause: true);
	}
}
