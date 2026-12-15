using UnityEngine;

public class NoGravity : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other != null)
		{
			other.GetComponent<Rigidbody>().useGravity = false;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			other.GetComponent<Rigidbody>().useGravity = true;
		}
	}
}
