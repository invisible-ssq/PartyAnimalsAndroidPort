using Character;
using UnityEngine;

public class RedBuff : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("GreenHip") && other.GetComponentInParent<MainController>().teamIndex == 1)
		{
			other.GetComponentInParent<MainController>().maxPowerMultiByMechanics = 2f;
		}
	}
}
