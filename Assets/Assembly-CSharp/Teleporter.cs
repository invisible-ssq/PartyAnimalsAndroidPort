using Character;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
	private Vector3 outPosition;

	private Vector3 targetPosition;

	private float targetRadius;

	private void OnTriggerEnter(Collider other)
	{
		targetPosition = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
		targetRadius = 6f;
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			outPosition = Vector3.Normalize(targetPosition) * targetRadius;
			outPosition += new Vector3(50f, 0f, 0f);
			other.GetComponentInParent<MainController>().ResetPosition(outPosition);
		}
	}
}
