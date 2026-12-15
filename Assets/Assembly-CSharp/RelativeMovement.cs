using System.Collections.Generic;
using UnityEngine;

public class RelativeMovement : MonoBehaviour
{
	private List<Rigidbody> m_RbList = new List<Rigidbody>();

	public Vector3 flowSpeed;

	private void Update()
	{
		foreach (Rigidbody rb in m_RbList)
		{
			if (rb != null && (rb.name.Contains("Chest") || rb.name.Contains("Waist") || rb.name.Contains("Hip") || rb.name.Contains("Head")))
			{
				rb.AddForce(flowSpeed);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		Rigidbody component = other.GetComponent<Rigidbody>();
		if (component != null)
		{
			m_RbList.Add(component);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		Rigidbody component = other.GetComponent<Rigidbody>();
		if (component != null && m_RbList.Contains(component))
		{
			m_RbList.Remove(component);
		}
	}
}
