using UnityEngine;

public class SpinningPropeller : MonoBehaviour
{
	public Rigidbody rb;

	public Vector3 AngularVel;

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		rb.angularVelocity.Set(AngularVel.x, AngularVel.y, AngularVel.z);
	}
}
