using UnityEngine;

public class LobbySandbagPhysics : MonoBehaviour
{
	public Rigidbody SandbagRigidbody;

	private void Start()
	{
		Vector3 velocity = Vector3.ProjectOnPlane(Random.onUnitSphere, Vector3.up);
		SandbagRigidbody.velocity = velocity;
	}
}
