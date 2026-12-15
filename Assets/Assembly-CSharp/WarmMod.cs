using UnityEngine;

public class WarmMod : MonoBehaviour
{
	private void OnTriggerStay(Collider other)
	{
		if ((other != null) & other.name.StartsWith("Follower"))
		{
			other.GetComponent<ThermoTrigger>().isWarm = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if ((other != null) & other.name.StartsWith("Follower"))
		{
			other.GetComponent<ThermoTrigger>().isWarm = false;
		}
	}
}
