using System.Collections.Generic;
using UnityEngine;

public class CoalDestroyer : MonoBehaviour
{
	private const float kMaxStayTimeForDestroy = 3f;

	private HashSet<CoalDestroyerData> m_CoalInTrigger = new HashSet<CoalDestroyerData>();

	private HashSet<CoalDestroyerData> m_WillDestroySet = new HashSet<CoalDestroyerData>();

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		Coal component = other.GetComponent<Coal>();
		if (component != null)
		{
			CoalDestroyerData coalInSet = GetCoalInSet(component);
			if (coalInSet == null)
			{
				coalInSet = new CoalDestroyerData
				{
					coal = component,
					stayTime = 0f,
					inTriggerCount = 1
				};
				m_CoalInTrigger.Add(coalInSet);
				Debug.Log($"[CoalDestroyer] OnTriggerEnter coalDestroyerData:{coalInSet}");
			}
			else
			{
				coalInSet.inTriggerCount++;
				Debug.Log($"[CoalDestroyer] enter again coalDestroyerData:{coalInSet}");
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		Coal component = other.GetComponent<Coal>();
		if (!(component != null))
		{
			return;
		}
		CoalDestroyerData coalInSet = GetCoalInSet(component);
		if (coalInSet != null)
		{
			coalInSet.inTriggerCount--;
			if (coalInSet.inTriggerCount <= 0)
			{
				m_CoalInTrigger.Remove(coalInSet);
				Debug.Log($"[CoalDestroyer] Exit coalDestroyerData:{coalInSet}");
			}
		}
	}

	private void FixedUpdate()
	{
		foreach (CoalDestroyerData item in m_CoalInTrigger)
		{
			item.stayTime += Time.fixedUnscaledDeltaTime;
			if (item.stayTime >= 3f)
			{
				m_WillDestroySet.Add(item);
				Debug.Log($"[CoalDestroyer] stay time exceed coalDestroyerData:{item}");
			}
		}
		foreach (CoalDestroyerData item2 in m_WillDestroySet)
		{
			m_CoalInTrigger.Remove(item2);
			Rigidbody component = item2.coal.GetComponent<Rigidbody>();
			component.isKinematic = true;
			item2.coal.transform.position = SingletonMonoBehaviour<BaseGameController>.singleton.recyclePointTransform.position;
			Debug.Log($"[CoalDestroyer] Destroy coalDestroyerData:{item2}");
		}
		m_WillDestroySet.Clear();
	}

	private CoalDestroyerData GetCoalInSet(Coal coal)
	{
		CoalDestroyerData result = null;
		foreach (CoalDestroyerData item in m_CoalInTrigger)
		{
			if (item.coal == coal)
			{
				result = item;
				break;
			}
		}
		return result;
	}
}
