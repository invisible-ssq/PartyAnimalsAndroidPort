using UnityEngine;

public class JackPotPull : MonoBehaviour
{
	public float pullForce = 10f;

	public float directionForce = 1f;

	private Vector3 location;

	private Vector3 direction = new Vector3(0f, 1f, 0f);

	private Vector3 forceDirection;

	private void OnTriggerStay(Collider other)
	{
		location = base.transform.position - other.transform.position;
		forceDirection = Vector3.Cross(location, direction);
		if (other.name.StartsWith("Jackpot"))
		{
			other.GetComponent<Rigidbody>().AddForce(-1f * Vector3.Normalize(forceDirection) * directionForce, ForceMode.Acceleration);
			other.GetComponent<Rigidbody>().AddForce(Vector3.Normalize(location) * pullForce, ForceMode.Acceleration);
		}
	}
}
