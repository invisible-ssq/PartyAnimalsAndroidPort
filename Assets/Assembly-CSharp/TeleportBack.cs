using Character;
using UnityEngine;

public class TeleportBack : MonoBehaviour
{
	private Vector3 outPosition;

	public GameObject TargetPos;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			outPosition = TargetPos.transform.position;
			other.GetComponentInParent<MainController>().ResetPosition(outPosition);
		}
	}
}
