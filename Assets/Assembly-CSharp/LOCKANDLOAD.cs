using Character;
using UnityEngine;

public class LOCKANDLOAD : MonoBehaviour
{
	private MainController MC;

	public GameObject magicbump;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("DirtyBallO"))
		{
			magicbump.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
		}
		if (other != null && other.name.StartsWith("DirtyBallB"))
		{
			magicbump.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.name.StartsWith("DirtyBallO"))
		{
			magicbump.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
		}
		if (other != null && other.name.StartsWith("DirtyBallB"))
		{
			magicbump.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
		}
	}
}
