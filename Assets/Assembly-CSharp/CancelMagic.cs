using Character;
using UnityEngine;

public class CancelMagic : MonoBehaviour
{
	private MainController MC;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			MC = other.GetComponentInParent<MainController>();
			MC.SetNegateStun(NegateStunState.NegateStunWhenTeleport, isNegateStun: false);
		}
	}
}
