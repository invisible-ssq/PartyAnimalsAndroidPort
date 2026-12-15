using System.Collections.Generic;
using UnityEngine;

namespace Recreate.ObjectPool;

public class PoolManager : MonoBehaviour
{
	private static PoolManager s_Singleton;

	private readonly Dictionary<string, Pool> m_Pools = new Dictionary<string, Pool>();

	public static PoolManager singleton
	{
		get
		{
			if (s_Singleton == null)
			{
				s_Singleton = Object.FindObjectOfType<PoolManager>();
				if (s_Singleton == null)
				{
					GameObject gameObject = new GameObject("Pool Manager");
					s_Singleton = gameObject.AddComponent<PoolManager>();
					s_Singleton.Initialize();
				}
			}
			return s_Singleton;
		}
	}

	private void Initialize()
	{
		Pool pool = GetPool("Projectile");
		if (pool == null)
		{
			pool = new Pool();
			m_Pools.Add("Projectile", pool);
		}
		pool.SetMaxCount(SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("MaxProjectileCount", 25));
	}

	public void Prepare(GameObject prefab, string assetBundleName)
	{
		if (prefab == null)
		{
			return;
		}
		PoolObject component = prefab.GetComponent<PoolObject>();
		if (component == null)
		{
			return;
		}
		Pool andCreatePool = GetAndCreatePool(component);
		if (andCreatePool == null || andCreatePool.GetFreeObjectCount(component.poolTag) > 1)
		{
			return;
		}
		int num = 0;
		if (num >= 2)
		{
			return;
		}
		GameObject gameObject = andCreatePool.Get(assetBundleName, component.poolTag);
		if (!(gameObject == null))
		{
			PoolObject component2 = gameObject.GetComponent<PoolObject>();
			if (component2 != null)
			{
				component2.OnBeforeReuse();
				Recycle(component2.category, gameObject);
			}
		}
	}

	public GameObject Get(GameObject prefab, string assetBundleName)
	{
		if (prefab == null)
		{
			return null;
		}
		PoolObject component = prefab.GetComponent<PoolObject>();
		if (component == null)
		{
			return null;
		}
		Pool andCreatePool = GetAndCreatePool(component);
		if (andCreatePool == null)
		{
			return null;
		}
		GameObject gameObject = andCreatePool.Get(assetBundleName, component.poolTag);
		if (gameObject == null)
		{
			return null;
		}
		PoolObject component2 = gameObject.GetComponent<PoolObject>();
		if (component2 != null)
		{
			component2.OnBeforeReuse();
		}
		return gameObject;
	}

	public void Recycle(string category, GameObject go)
	{
		GetPool(category)?.Recycle(go);
	}

	private Pool GetAndCreatePool(PoolObject poolObject)
	{
		if (poolObject == null)
		{
			return null;
		}
		string poolTag = poolObject.poolTag;
		if (string.IsNullOrEmpty(poolTag))
		{
			return null;
		}
		string category = poolObject.category;
		if (string.IsNullOrEmpty(category))
		{
			return null;
		}
		if (!m_Pools.ContainsKey(category))
		{
			m_Pools.Add(category, new Pool());
		}
		if (!m_Pools[category].ContainsTag(poolTag))
		{
			m_Pools[category].AddPrefab(poolTag, poolObject.gameObject);
		}
		return m_Pools[category];
	}

	private Pool GetPool(string category)
	{
		if (string.IsNullOrEmpty(category))
		{
			return null;
		}
		return (!m_Pools.ContainsKey(category)) ? null : m_Pools[category];
	}
}
