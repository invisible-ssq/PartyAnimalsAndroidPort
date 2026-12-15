using System.Collections.Generic;
using UnityEngine;

namespace Recreate.Scripts.Network.DeJitter;

public class DeJitterBuffer<T>
{
	private KeyValuePair<int, float> m_PacketStep;

	private int m_PacketCount;

	private Queue<T> m_Queue;

	private T m_Newest;

	private T m_Oldest;

	private readonly string m_GameObjectName;

	public DeJitterBuffer(T initValue, string gameObjectName)
	{
		m_Oldest = initValue;
		m_Newest = initValue;
		m_GameObjectName = gameObjectName;
		m_Queue = new Queue<T>();
	}

	public T CalcValueInFixedUpdate(T value)
	{
		if (DejitterManager.Singleton.interpolationCount > 0)
		{
			m_Queue.Enqueue(m_Newest);
			for (int i = 1; i < DejitterManager.Singleton.interpolationCount; i++)
			{
				m_Queue.Enqueue(m_Newest);
			}
			m_Newest = value;
		}
		float num = (float)m_Queue.Count - DejitterManager.Singleton.bufTargetSize;
		num = ((num < 0f) ? 0f : num);
		while (num >= 1f && m_Queue.Count >= 1)
		{
			m_Oldest = m_Queue.Dequeue();
			num -= 1f;
		}
		if (num > 0f && m_Queue.Count <= 0)
		{
			Debug.LogErrorFormat("[DeJitterBuffer<{0}>] no data is available in buffer on {1}", typeof(T).Name, m_GameObjectName);
		}
		if (m_Queue.Count > 0)
		{
			return m_Queue.Peek();
		}
		return m_Oldest;
	}
}
