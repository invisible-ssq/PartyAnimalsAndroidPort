using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{
	private List<Rigidbody> rbList = new List<Rigidbody>();

	public GameObject explosionFX;

	public float explosionCd = 5f;

	public float explosionPower = 50f;

	private void OnTriggerEnter(Collider other)
	{
		if (!rbList.Contains(other.attachedRigidbody))
		{
			rbList.Add(other.attachedRigidbody);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (rbList.Contains(other.attachedRigidbody))
		{
			rbList.Remove(other.attachedRigidbody);
		}
	}

	private void Update()
	{
		if (explosionCd > 0f)
		{
			explosionCd -= Time.deltaTime;
		}
		else
		{
			Explode();
		}
	}

	private void Explode()
	{
		if (rbList.Count == 0)
		{
			return;
		}
		foreach (Rigidbody rb in rbList)
		{
			if (!(rb == null))
			{
				Vector3 vector = rb.transform.position - base.transform.position;
				float a = explosionPower / Mathf.Pow(vector.magnitude, 2f);
				a = Mathf.Min(a, 100f);
				if (Physics.Raycast(base.transform.position, vector.normalized, out var hitInfo, 4.5f) && hitInfo.rigidbody == rb)
				{
					rb.AddForce(vector.normalized * a, ForceMode.Impulse);
				}
			}
		}
		Object.Instantiate(explosionFX, base.transform.position, Quaternion.identity);
		Object.Destroy(base.gameObject);
	}
}
