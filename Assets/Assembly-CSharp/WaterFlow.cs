using UnityEngine;

public class WaterFlow : MonoBehaviour
{
	public float speed = 5f;

	private void OnTriggerStay(Collider other)
	{
		Rigidbody attachedRigidbody = other.attachedRigidbody;
		if (attachedRigidbody != null && attachedRigidbody.name.Contains("Green"))
		{
			attachedRigidbody.velocity += base.transform.forward * speed;
		}
	}
}
