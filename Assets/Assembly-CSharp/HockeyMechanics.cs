using UnityEngine;

public class HockeyMechanics : MonoBehaviour
{
	public float CriticalSpeed;

	public float ImpulseTweak;

	public float Velocity;

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.transform.name.StartsWith("GreenChest") && collision.impulse.magnitude > CriticalSpeed)
		{
			collision.gameObject.GetComponent<Rigidbody>().AddForce(collision.impulse.normalized * GetComponent<Rigidbody>().velocity.magnitude * ImpulseTweak, ForceMode.Impulse);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		Velocity = GetComponent<Rigidbody>().velocity.magnitude;
	}
}
