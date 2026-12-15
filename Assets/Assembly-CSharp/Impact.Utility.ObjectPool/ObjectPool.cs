using System;
using UnityEngine;

namespace Impact.Utility.ObjectPool;

public class ObjectPool<T> : MonoBehaviour where T : PooledObject
{
	[SerializeField]
	protected int _poolSize;

	protected T[] pooledObjects;

	protected int lastAvailable;

	public T Template { get; set; }

	public int PoolSize
	{
		get
		{
			return _poolSize;
		}
		set
		{
			_poolSize = value;
		}
	}

	public virtual void Initialize(int poolSize)
	{
		pooledObjects = new T[poolSize];
		for (int i = 0; i < pooledObjects.Length; i++)
		{
			pooledObjects[i] = createPooledObjectInstance(i);
			pooledObjects[i].OriginalParent = base.transform;
			pooledObjects[i].transform.SetParent(base.transform);
			pooledObjects[i].gameObject.SetActive(value: false);
		}
	}

	protected virtual T createPooledObjectInstance(int index)
	{
		T val = UnityEngine.Object.Instantiate(Template, base.transform);
		val.gameObject.name = Template.name + "_" + index;
		return val;
	}

	public virtual T GetObject()
	{
		return GetObject((T o) => o.IsAvailable());
	}

	public virtual T GetObject(Func<T, bool> predicate)
	{
		int num = 0;
		int num2 = lastAvailable;
		while (num < pooledObjects.Length)
		{
			T val = pooledObjects[num2];
			if (predicate(val))
			{
				lastAvailable = num2;
				val.Retrieve();
				return val;
			}
			num2++;
			num++;
			if (num2 >= pooledObjects.Length)
			{
				num2 = 0;
			}
		}
		return null;
	}

	protected virtual void OnDestroy()
	{
		for (int i = 0; i < pooledObjects.Length; i++)
		{
			UnityEngine.Object.Destroy(pooledObjects[i]);
		}
	}
}
