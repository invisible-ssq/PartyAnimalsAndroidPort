using UnityEngine;

public class ShoppingBagFreezer : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Parcel"))
		{
			other.GetComponent<Rigidbody>().isKinematic = true;
			other.GetComponent<MeshRenderer>().enabled = false;
		}
	}
}
