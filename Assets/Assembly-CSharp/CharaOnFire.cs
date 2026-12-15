using UnityEngine;

public class CharaOnFire : MonoBehaviour
{
	public GameObject BurningEffect;

	public float BurningDuration;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHead"))
		{
			Object.Instantiate(BurningEffect, other.transform.position + new Vector3(0f, 0.5f, 0f), Quaternion.identity, other.transform);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other == null || !other.name.StartsWith("GreenHead"))
		{
			return;
		}
		ParticleSystem[] componentsInChildren = other.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			if (particleSystem.gameObject.name.StartsWith("BurningEffect"))
			{
				Object.Destroy(particleSystem.gameObject, BurningDuration);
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
