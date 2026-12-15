using UnityEngine;

public class FanForce : MonoBehaviour
{
	public Rigidbody rb;

	public Vector3 windVector = new Vector3(0f, 0f, 1f);

	public float windForce = 1000f;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		if ((other != null) & (other.GetComponent<Rigidbody>() != null))
		{
			rb = other.attachedRigidbody;
			rb.AddForce(windVector * windForce, ForceMode.VelocityChange);
		}
	}
}
