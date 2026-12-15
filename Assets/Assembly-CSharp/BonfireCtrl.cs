using System.Collections.Generic;
using Character;
using UnityEngine;

public class BonfireCtrl : SingletonMonoBehaviour<BonfireCtrl>, CharacterListManager.ICharacterCallbacks, GameStateManager.IGamePhaseChangeCallBacks
{
	public GameObject Bonfire1;

	public GameObject Bonfire2;

	public GameObject Bonfire3;

	private List<FreezeTrigger> m_FreezeTriggers = new List<FreezeTrigger>();

	public GameObject icePlane;

	public AnimationCurve CloudyCurve;

	public Light DL;

	public bool isBlizzardStrong;

	public List<GameObject> AllBonFires;

	[SyncField]
	public float time = 180f;

	public float scaleChange;

	[SyncField]
	public int seed1;

	[SyncField]
	public int seed2;

	private void Start()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		AllBonFires.Add(Bonfire1);
		AllBonFires.Add(Bonfire2);
		AllBonFires.Add(Bonfire3);
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState != GameStateManager.RoundState.Fighting)
		{
			return;
		}
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && time >= 0f)
		{
			time -= Time.deltaTime;
		}
		scaleChange = Time.deltaTime * 30f / 40f;
		if (time <= 160f && time > 120f)
		{
			if (AllBonFires.Count == 3)
			{
				AllBonFires[seed1].transform.localScale -= new Vector3(scaleChange, scaleChange, scaleChange);
				if (AllBonFires[seed1].transform.localScale.x <= 1f)
				{
					AllBonFires[seed1].transform.localScale = new Vector3(0f, 0f, 0f);
					AllBonFires[seed1].gameObject.GetComponentInChildren<ParticleSystem>().Stop();
					AllBonFires.RemoveAt(seed1);
				}
			}
			isBlizzardStrong = true;
		}
		else if (time <= 100f && time > 60f)
		{
			if (AllBonFires.Count == 2)
			{
				AllBonFires[seed2].transform.localScale -= new Vector3(scaleChange, scaleChange, scaleChange);
				if (AllBonFires[seed2].transform.localScale.x <= 1f)
				{
					AllBonFires[seed2].transform.localScale = new Vector3(0f, 0f, 0f);
					AllBonFires[seed2].gameObject.GetComponentInChildren<ParticleSystem>().Stop();
					AllBonFires.RemoveAt(seed2);
				}
			}
			isBlizzardStrong = true;
		}
		else if (time < 40f)
		{
			if (AllBonFires.Count == 1)
			{
				AllBonFires[0].transform.localScale -= new Vector3(scaleChange, scaleChange, scaleChange);
				if (AllBonFires[0].transform.localScale.x <= 1f)
				{
					AllBonFires[0].transform.localScale = new Vector3(0f, 0f, 0f);
					AllBonFires.Clear();
				}
			}
			isBlizzardStrong = true;
		}
		else
		{
			isBlizzardStrong = false;
		}
		DL.intensity = CloudyCurve.Evaluate(time);
		icePlane.SetActive(isBlizzardStrong);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
	}

	public void OnCharacterAdded(MainController mainController)
	{
		GameObject gameObject = new GameObject("Follower");
		gameObject.AddComponent<FreezeTrigger>().thisChara = mainController;
		gameObject.AddComponent<BoxCollider>();
		gameObject.AddComponent<Rigidbody>().isKinematic = true;
		m_FreezeTriggers.Add(gameObject.GetComponent<FreezeTrigger>());
	}

	public void OnCharacterRemoved(MainController mainController)
	{
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		switch (roundState)
		{
		case GameStateManager.RoundState.Fighting:
			seed1 = Random.Range(0, 3);
			seed2 = Random.Range(0, 2);
			break;
		case GameStateManager.RoundState.Ending:
			time = 180f;
			icePlane.SetActive(value: false);
			AllBonFires.Clear();
			AllBonFires.Add(Bonfire1);
			AllBonFires.Add(Bonfire2);
			AllBonFires.Add(Bonfire3);
			{
				foreach (GameObject allBonFire in AllBonFires)
				{
					allBonFire.transform.localScale = new Vector3(11f, 10f, 11f);
					allBonFire.GetComponentInChildren<ParticleSystem>().Play();
				}
				break;
			}
		}
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
