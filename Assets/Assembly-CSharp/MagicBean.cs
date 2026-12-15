using Character;
using UnityEngine;

public class MagicBean : MonoBehaviour
{
	private MainController MC;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			MC = other.GetComponentInParent<MainController>();
			MC.SetNegateStun(NegateStunState.NegateStunWhenTeleport, isNegateStun: true);
		}
		if (other != null && other.name.StartsWith("CannonBall"))
		{
			other.GetComponent<Rigidbody>().mass = 33f;
		}
	}
}
