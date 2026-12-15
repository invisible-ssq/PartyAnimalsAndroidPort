using Character;
using UnityEngine;

public class SetDizzy : MonoBehaviour
{
	private MainController MC;

	public float RecoverSpeed;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			MC = other.GetComponentInParent<MainController>();
			MC.SetDizzyRecoverSpeed(RecoverSpeed);
		}
	}
}
