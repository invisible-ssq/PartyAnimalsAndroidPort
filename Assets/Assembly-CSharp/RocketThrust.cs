using UnityEngine;

public class RocketThrust : MonoBehaviour
{
	public float thrusterStrength;

	public float powerA;

	public Transform[] thrusters;

	private void FixedUpdate()
	{
		Transform[] array = thrusters;
		foreach (Transform transform in array)
		{
			if (Input.GetKey(KeyCode.F))
			{
				Vector3 vector = base.transform.up * thrusterStrength * powerA;
				vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
				GetComponent<Rigidbody>().AddForceAtPosition(vector, transform.position, ForceMode.Force);
			}
		}
	}
}
