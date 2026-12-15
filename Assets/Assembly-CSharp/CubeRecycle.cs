using UnityEngine;

public class CubeRecycle : MonoBehaviour
{
	private GameObject teleportPos;

	private void Start()
	{
		teleportPos = GameObject.Find("TeleportPos");
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.GetComponent<GiantRock>() != null)
		{
			other.transform.position = teleportPos.transform.position;
			other.GetComponent<Rigidbody>().velocity = Vector3.zero;
		}
	}
}
