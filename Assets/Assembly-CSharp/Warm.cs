using UnityEngine;

public class Warm : MonoBehaviour
{
	private void OnTriggerStay(Collider other)
	{
		if ((other != null) & other.name.StartsWith("Follower"))
		{
			other.GetComponent<FreezeTrigger>().isWarm = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if ((other != null) & other.name.StartsWith("Follower"))
		{
			other.GetComponent<FreezeTrigger>().isWarm = false;
		}
	}
}
