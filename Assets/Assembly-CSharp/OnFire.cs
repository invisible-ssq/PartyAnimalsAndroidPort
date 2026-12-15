using Character;
using UnityEngine;

public class OnFire : MonoBehaviour
{
	public GameObject BurningEffect;

	public float BurningDuration;

	public bool isOnfire;

	private MainController mc;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			isOnfire = true;
			Object.Instantiate(BurningEffect, other.transform.position + new Vector3(0f, -0.1f, 0f), Quaternion.identity, other.transform);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other == null || !other.name.StartsWith("Green"))
		{
			return;
		}
		ParticleSystem[] componentsInChildren = other.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			if (particleSystem.gameObject.name.StartsWith("CandleFire"))
			{
				Object.Destroy(particleSystem.gameObject, BurningDuration);
				isOnfire = false;
			}
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
