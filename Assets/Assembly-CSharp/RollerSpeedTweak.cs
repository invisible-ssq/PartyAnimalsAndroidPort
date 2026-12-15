using UnityEngine;

public class RollerSpeedTweak : MonoBehaviour
{
	public float targetSpeed;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Roller"))
		{
			other.GetComponent<ConstantForce>().relativeForce = new Vector3(0f, 0f, targetSpeed);
		}
	}
}
