using UnityEngine;

public class OntriggerFreeze : MonoBehaviour
{
	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.name.StartsWith("Obreak"))
		{
			other.GetComponent<Rigidbody>().isKinematic = true;
		}
		if (other != null && other.name.StartsWith("Bbreak"))
		{
			other.GetComponent<Rigidbody>().isKinematic = true;
		}
	}
}
