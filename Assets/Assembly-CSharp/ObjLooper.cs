using UnityEngine;

public class ObjLooper : MonoBehaviour
{
	public GameObject TeleportPos;

	public float a;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("abc"))
		{
			other.transform.position = TeleportPos.transform.position;
			other.GetComponent<Rigidbody>().velocity = new Vector3(0f, 0f, 0f);
		}
		if (other != null && other.name.StartsWith("Barrel"))
		{
			other.transform.position = TeleportPos.transform.position + new Vector3(Random.Range(-10, 10), 0f, Random.Range(-10, 10));
			other.GetComponent<Rigidbody>().velocity = new Vector3(0f, 0f, 0f);
		}
	}
}
