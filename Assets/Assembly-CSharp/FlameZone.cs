using System.Collections.Generic;
using UnityEngine;

public class FlameZone : MonoBehaviour
{
	public float GrowingRate;

	public float BaseScale = 1f;

	public Vector3 OrgScale = new Vector3(1f, 0.5f, 1f);

	public int PickPoint;

	public List<GameObject> FirePoint = new List<GameObject>();

	public float BurningCountDown = 30f;

	public float BCD;

	private void Start()
	{
		PickPoint = Random.Range(0, 4);
		BCD = BurningCountDown;
	}

	private void OnTriggerStay(Collider other)
	{
		if (!(LsRoundBasedController.singleton != null) || !(other != null) || !other.name.StartsWith("GreenHead"))
		{
			return;
		}
		BaseScale = 1f;
		foreach (GameObject item in FirePoint)
		{
			item.transform.localScale = OrgScale * BaseScale;
		}
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			BCD = BurningCountDown;
			PickPoint = Random.Range(0, 4);
		}
	}

	private void FixedUpdate()
	{
		if (!(LsRoundBasedController.singleton != null))
		{
			return;
		}
		if (BCD > 0f)
		{
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				BCD -= Time.fixedDeltaTime;
			}
			return;
		}
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			BaseScale += 0.01f * GrowingRate;
		}
		FirePoint[PickPoint].transform.localScale = OrgScale * BaseScale;
	}
}
