using System;
using UnityEngine;

public class SpawnPortal : MonoBehaviour
{
	public GameObject portal;

	public float timer = 1f;

	private void Update()
	{
		timer -= Time.deltaTime;
		if (timer <= 0f)
		{
			for (int i = 0; i < 2; i++)
			{
				float num = UnityEngine.Random.Range(0f, 360f);
				GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("protest", "Portal", "Portal");
				gameObject.transform.position = new Vector3(Mathf.Sin(num / 180f * (float)Math.PI) * 10f, 1f, Mathf.Cos(num / 180f * (float)Math.PI) * 10f);
				gameObject.transform.rotation = Quaternion.Euler(0f, num, 0f);
			}
			timer = 8f;
		}
	}
}
