using Character;
using UnityEngine;

public class HealingSpring : MonoBehaviour
{
	private MainController MC;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			MC = other.GetComponentInParent<MainController>();
			MC.ComeBackToLife();
		}
	}
}
