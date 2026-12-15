using System.Collections.Generic;
using UnityEngine;

namespace Recreate.ObjectPool;

public class Pool
{
	private int m_MaxCount = -1;

	private Dictionary<string, GameObject> m_Prefabs = new Dictionary<string, GameObject>();

	private LinkedList<PoolObject> m_ActiveObjects = new LinkedList<PoolObject>();

	private Dictionary<string, LinkedList<PoolObject>> m_FreeObjects = new Dictionary<string, LinkedList<PoolObject>>();

	public bool ContainsTag(string tag)
	{
		return !string.IsNullOrEmpty(tag) && m_Prefabs.ContainsKey(tag);
	}

	public void AddPrefab(string tag, GameObject prefab)
	{
		if (!ContainsTag(tag))
		{
			m_FreeObjects.Add(tag, new LinkedList<PoolObject>());
			m_Prefabs.Add(tag, prefab);
		}
	}

	public GameObject Get(string assetBundleName, string tag)
	{
		if (string.IsNullOrEmpty(tag) || !m_Prefabs.ContainsKey(tag))
		{
			return null;
		}
		GameObject gameObject = m_Prefabs[tag];
		if (gameObject == null)
		{
			return null;
		}
		if (m_MaxCount >= 0 && m_ActiveObjects.Count >= m_MaxCount)
		{
			RecycleActive();
		}
		PoolObject poolObject = GetFreeObject(tag);
		if (poolObject == null)
		{
			GameObject gameObject2 = (string.IsNullOrEmpty(assetBundleName) ? Object.Instantiate(gameObject) : SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject(assetBundleName, gameObject.name, string.Empty));
			poolObject = gameObject2.GetComponent<PoolObject>();
			if (poolObject == null)
			{
				Debug.LogError("No `PoolObject` found, it cant be a legal object in pool.");
				Object.Destroy(gameObject2);
				return null;
			}
		}
		else
		{
			m_FreeObjects[tag].Remove(poolObject);
		}
		m_ActiveObjects.AddLast(poolObject);
		return poolObject.gameObject;
	}

	public void Recycle(GameObject go)
	{
		LinkedListNode<PoolObject> linkedListNode = m_ActiveObjects.First;
		while (linkedListNode != null && !(linkedListNode.Value.gameObject == go))
		{
			linkedListNode = linkedListNode.Next;
		}
		if (linkedListNode != null)
		{
			linkedListNode.Value.OnBeforeRecycle();
			m_ActiveObjects.Remove(linkedListNode);
			m_FreeObjects[linkedListNode.Value.poolTag].AddFirst(linkedListNode);
		}
		else
		{
			Debug.LogError("No active object found. Please check object in pool.");
		}
	}

	private PoolObject GetFreeObject(string tag)
	{
		LinkedListNode<PoolObject> first = m_FreeObjects[tag].First;
		if (first == null)
		{
			return null;
		}
		if (first.Next != null)
		{
			return first.Next.Value;
		}
		return null;
	}

	private void RecycleActive()
	{
		LinkedListNode<PoolObject> linkedListNode = m_ActiveObjects.First;
		while (linkedListNode != null && !linkedListNode.Value.IsRecyclable())
		{
			linkedListNode = linkedListNode.Next;
		}
		if (linkedListNode != null)
		{
			linkedListNode.Value.OnBeforeRecycleActive();
			linkedListNode.Value.OnBeforeRecycle();
			m_ActiveObjects.Remove(linkedListNode);
			m_FreeObjects[linkedListNode.Value.poolTag].AddFirst(linkedListNode);
		}
	}

	public void SetMaxCount(int maxCount)
	{
		m_MaxCount = maxCount;
	}

	public int GetFreeObjectCount(string tag)
	{
		return m_FreeObjects.ContainsKey(tag) ? m_FreeObjects[tag].Count : 0;
	}
}
