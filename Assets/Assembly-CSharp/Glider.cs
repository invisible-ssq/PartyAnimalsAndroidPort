using UnityEngine;

public class Glider : MonoBehaviour
{
	public float FloatingForceTweak = 1f;

	public float acceleration;

	public float GliderSpeed;

	public Rigidbody rb;

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenFistR"))
		{
			GliderSpeed = Mathf.Sqrt(Mathf.Pow(rb.velocity.x, 2f) + Mathf.Pow(rb.velocity.z, 2f));
			rb.AddForce(Vector3.up * GliderSpeed * FloatingForceTweak, ForceMode.Acceleration);
			rb.AddForce(base.transform.forward * acceleration, ForceMode.Acceleration);
		}
	}

	private void Update()
	{
	}
}
