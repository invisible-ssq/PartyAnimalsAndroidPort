using System.Collections.Generic;
using UnityEngine;

public class LuggageHolder : MonoBehaviour
{
	private bool m_Occupied;

	private List<ShoppingBag> m_Waitlist = new List<ShoppingBag>();

	private ShoppingBag m_CurrentBag;

	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		ShoppingBag component = other.gameObject.GetComponent<ShoppingBag>();
		if (component == null || other.attachedRigidbody.isKinematic)
		{
			return;
		}
		component.transform.eulerAngles = new Vector3(90f, 0f, 0f);
		if (!m_Occupied)
		{
			m_Occupied = true;
			m_CurrentBag = component;
			return;
		}
		if (m_Waitlist.Contains(component))
		{
			m_Waitlist.Remove(component);
			return;
		}
		other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
		other.transform.position = new Vector3(0f, -100f, 0f);
		if (!m_Waitlist.Contains(component))
		{
			m_Waitlist.Add(component);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		ShoppingBag component = other.gameObject.GetComponent<ShoppingBag>();
		if (!(component == null) && !other.attachedRigidbody.isKinematic)
		{
			if (m_Waitlist.Count > 0)
			{
				ShoppingBag shoppingBag = (m_CurrentBag = m_Waitlist[0]);
				shoppingBag.transform.position = base.transform.position;
				shoppingBag.GetComponent<Rigidbody>().isKinematic = false;
			}
			else
			{
				m_Occupied = false;
			}
		}
	}
}
