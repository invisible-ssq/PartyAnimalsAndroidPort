using Character;
using UnityEngine;

public class BlueBuff : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("GreenHip") && other.GetComponentInParent<MainController>().teamIndex == 2)
		{
			other.GetComponentInParent<MainController>().maxPowerMultiByMechanics = 2f;
		}
	}
}
