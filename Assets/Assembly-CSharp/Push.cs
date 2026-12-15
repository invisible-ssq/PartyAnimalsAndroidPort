using Character;
using UnityEngine;

public class Push : MonoBehaviour
{
	public Vector3 direction;

	public int force = 20000;

	private void OnTriggerEnter(Collider other)
	{
		direction = new Vector3(0f, 1f, 0f);
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			other.GetComponent<Rigidbody>().AddForce(Vector3.Normalize(direction) * force, ForceMode.Acceleration);
			other.GetComponentInParent<MainController>().SetNegateStun(NegateStunState.NegateStunWhenTeleport, isNegateStun: true);
		}
	}
}
