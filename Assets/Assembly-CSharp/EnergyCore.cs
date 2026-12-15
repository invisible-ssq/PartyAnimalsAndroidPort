using UnityEngine;

public class EnergyCore : MonoBehaviour
{
	public bool IsPowered;

	private void Start()
	{
		IsPowered = true;
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.gameObject.name.StartsWith("EnergyBattery"))
		{
			IsPowered = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.gameObject.name.StartsWith("EnergyBattery"))
		{
			IsPowered = false;
		}
	}
}
