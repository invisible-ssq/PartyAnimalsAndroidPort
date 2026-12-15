using Character;
using UnityEngine;

public class LowTempHockey : MonoBehaviour
{
	private MainController MC;

	private void OnCollisionEnter(Collision collision)
	{
		if ((collision?.transform.name.StartsWith("Green") ?? false) && collision.impulse.magnitude > 10f)
		{
			MC = collision.gameObject.GetComponentInParent<MainController>();
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
