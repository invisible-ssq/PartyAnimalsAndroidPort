using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirecrackerUnitExplode : MonoBehaviour
{
	private static Dictionary<Collider, FirecrackerUnitExplode> ColliderToUnitDic = new Dictionary<Collider, FirecrackerUnitExplode>();

	private Collider[] affectedColliders = new Collider[30];

	public ParticleSystem Explosion;

	private Light light;

	public void Explode()
	{
		Explosion.transform.parent = null;
		Explosion.Play();
		AddExplosionForce();
		StartCoroutine(Lit());
	}

	private void AddExplosionForce()
	{
		Vector3 position = base.transform.position;
		int num = Physics.OverlapSphereNonAlloc(position, 1f, affectedColliders);
		for (int i = 0; i < num; i++)
		{
			Collider collider = affectedColliders[i];
			if (!ColliderToUnitDic.ContainsKey(collider))
			{
				Rigidbody attachedRigidbody = collider.attachedRigidbody;
				if (attachedRigidbody != null)
				{
					attachedRigidbody.AddExplosionForce(1100f, position, 1f);
				}
			}
		}
	}

	private IEnumerator Lit()
	{
		light.enabled = true;
		float t = 0.05f;
		while (t > 0f)
		{
			t -= Time.deltaTime;
			yield return null;
		}
		light.enabled = false;
		Object.Destroy(base.gameObject);
	}

	private void Start()
	{
		light = Explosion.GetComponentInChildren<Light>();
		ColliderToUnitDic.Add(GetComponent<Collider>(), this);
	}

	private void OnDestroy()
	{
		ColliderToUnitDic.Remove(GetComponent<Collider>());
	}
}
