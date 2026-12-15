using System.Collections.Generic;
using UnityEngine;

namespace Impact.Utility.ObjectPool;

public class ObjectPoolGroup<TPool, TTemplate> where TPool : ObjectPool<TTemplate> where TTemplate : PooledObject
{
	private List<TPool> pools = new List<TPool>();

	public TPool GetOrCreatePool(TTemplate template, int poolSize)
	{
		if (template == null)
		{
			return null;
		}
		TPool pool = GetPool(template);
		if (pool != null)
		{
			return pool;
		}
		return CreatePool(template, poolSize);
	}

	public TPool GetPool(TTemplate template)
	{
		for (int i = 0; i < pools.Count; i++)
		{
			if (pools[i].Template == template)
			{
				return pools[i];
			}
		}
		return null;
	}

	public TPool CreatePool(TTemplate template, int poolSize)
	{
		GameObject gameObject = new GameObject("Object Pool (" + template.name + ")");
		Object.DontDestroyOnLoad(gameObject);
		TPool val = gameObject.AddComponent<TPool>();
		val.Template = template;
		val.Initialize(poolSize);
		Add(val);
		return val;
	}

	public void Add(TPool pool)
	{
		pools.Add(pool);
	}

	public void Remove(TPool pool)
	{
		pools.Remove(pool);
	}
}
