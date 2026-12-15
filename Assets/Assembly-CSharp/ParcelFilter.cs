using UnityEngine;

public class ParcelFilter : MonoBehaviour
{
	private bool Filter = false;

	public GameObject TargetPosition;

	private void Start()
	{
		Filter = false;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(other != null))
		{
			return;
		}
		if (other.name.StartsWith("Parcel"))
		{
			if (!Filter)
			{
				other.GetComponent<Rigidbody>().isKinematic = true;
				Filter = true;
			}
			else if (Filter)
			{
				Filter = false;
			}
		}
		if (other.name.StartsWith("Bottle"))
		{
			other.GetComponent<Rigidbody>().isKinematic = true;
		}
	}
}
