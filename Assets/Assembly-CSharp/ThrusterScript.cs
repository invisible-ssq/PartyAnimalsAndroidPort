using UnityEngine;

public class ThrusterScript : MonoBehaviour
{
	public float thrusterStrength;

	public float thrusterDistance;

	public Transform[] thrusters;

	private void FixedUpdate()
	{
		Transform[] array = thrusters;
		foreach (Transform transform in array)
		{
			if (Physics.Raycast(transform.position, transform.up * -1f, out var hitInfo, thrusterDistance))
			{
				float num = 1f - hitInfo.distance / thrusterDistance;
				Vector3 vector = base.transform.up * thrusterStrength * num;
				vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
				GetComponent<Rigidbody>().AddForceAtPosition(vector, transform.position);
			}
		}
	}
}
