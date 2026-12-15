using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreate.Serializable;

[Serializable]
public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver where TKey : IEquatable<TKey>
{
	[SerializeField]
	private List<TKey> m_Keys = new List<TKey>();

	[SerializeField]
	private List<TValue> m_Values = new List<TValue>();

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		m_Keys.Clear();
		m_Values.Clear();
		m_Keys.AddRange(base.Keys);
		m_Values.AddRange(base.Values);
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		Clear();
		for (int i = 0; i < m_Keys.Count; i++)
		{
			if (m_Keys[i] != null && i < m_Values.Count)
			{
				Add(m_Keys[i], m_Values[i]);
			}
		}
	}
}
