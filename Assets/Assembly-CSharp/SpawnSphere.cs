using System;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class SpawnSphere : MonoBehaviour
{
	private Dictionary<MainController, int> m_CharaInHarvester = new Dictionary<MainController, int>();

	public GameObject blackhole;

	public float timer = 5f;

	public float second = 180f;

	public int PlayerAlive;

	public List<GameObject> BlackHoles;

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(other != null) || !other.name.StartsWith("Green"))
		{
			return;
		}
		MainController component = other.transform.root.GetComponent<MainController>();
		if (component != null)
		{
			if (!m_CharaInHarvester.ContainsKey(component))
			{
				m_CharaInHarvester.Add(component, 1);
				Debug.LogFormat("[TickHarvester] enter:{0}", component.playerName);
			}
			else
			{
				m_CharaInHarvester[component]++;
			}
		}
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.Ongoing)
		{
			return;
		}
		timer -= Time.deltaTime;
		second -= Time.deltaTime;
		if (timer <= 0f && second >= 120f)
		{
			float num = UnityEngine.Random.Range(0f, 360f);
			float num2 = UnityEngine.Random.Range(0f, 10f);
			GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("protest", "blackhole", "blackhole");
			gameObject.transform.position = new Vector3(Mathf.Sin(num / 180f * (float)Math.PI) * num2, 2f, Mathf.Cos(num / 180f * (float)Math.PI) * num2);
			timer = 10f;
			BlackHoles.Add(gameObject);
		}
		else if (timer <= 0f && second < 120f && second >= 60f)
		{
			float num3 = UnityEngine.Random.Range(0f, 360f);
			float num4 = UnityEngine.Random.Range(0f, 10f);
			GameObject gameObject2 = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("protest", "blackhole", "blackhole");
			gameObject2.transform.position = new Vector3(Mathf.Sin(num3 / 180f * (float)Math.PI) * num4, 2f, Mathf.Cos(num3 / 180f * (float)Math.PI) * num4);
			timer = 4f;
			BlackHoles.Add(gameObject2);
		}
		else if (timer <= 0f && second < 60f && second >= 0f)
		{
			float num5 = UnityEngine.Random.Range(0f, 360f);
			float num6 = UnityEngine.Random.Range(0f, 10f);
			GameObject gameObject3 = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("protest", "blackhole", "blackhole");
			gameObject3.transform.position = new Vector3(Mathf.Sin(num5 / 180f * (float)Math.PI) * num6, 2f, Mathf.Cos(num5 / 180f * (float)Math.PI) * num6);
			timer = 1.25f;
			BlackHoles.Add(gameObject3);
		}
		foreach (KeyValuePair<MainController, int> item in m_CharaInHarvester)
		{
			if (item.Key != null && !item.Key.GetIsCharacterDead())
			{
				PlayerAlive++;
			}
		}
		if (PlayerAlive < 2)
		{
			second = 180f;
			foreach (GameObject blackHole in BlackHoles)
			{
				if (blackHole != null)
				{
					blackHole.GetComponent<BHSelfDestroy>().DestroyCD = 0.1f;
				}
			}
			BlackHoles.Clear();
		}
		PlayerAlive = 0;
	}
}
