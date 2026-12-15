using System.Collections;
using UnityEngine;

public class FirecrackerConnectorExplode : MonoBehaviour
{
	public FirecrackerUnitExplode[] units;

	private void Start()
	{
		if (Random.Range(0f, 1f) > 0.5f)
		{
			FirecrackerUnitExplode firecrackerUnitExplode = units[0];
			FirecrackerUnitExplode firecrackerUnitExplode2 = units[1];
			units[0] = firecrackerUnitExplode2;
			units[1] = firecrackerUnitExplode;
		}
	}

	public void Explode()
	{
		StartCoroutine(ExplodeCoroutine());
	}

	private IEnumerator ExplodeCoroutine()
	{
		units[0].Explode();
		float t = Random.Range(0.03f, 0.06f);
		while (t > 0f)
		{
			t -= Time.deltaTime;
			yield return null;
		}
		units[1].Explode();
		while (units[1] == null)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
