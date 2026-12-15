using UnityEngine;

public class ParcelAccelerator : MonoBehaviour
{
	public float forcescale;

	private void OnTriggerStay(Collider other)
	{
		if (other != null && (other.name.StartsWith("Parcel") || other.name.StartsWith("Props") || other.name.StartsWith("Taser")))
		{
			other.GetComponent<Rigidbody>().AddForce(base.transform.forward * forcescale, ForceMode.Acceleration);
		}
	}
}
