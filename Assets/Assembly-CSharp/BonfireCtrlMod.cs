using System.Collections.Generic;
using Character;
using UnityEngine;

public class BonfireCtrlMod : SingletonMonoBehaviour<BonfireCtrlMod>, CharacterListManager.ICharacterCallbacks, GameStateManager.IGamePhaseChangeCallBacks
{
	public enum temp
	{
		veryHot,
		hot,
		normal,
		cold,
		veryCold
	}

	public Transform baseTrans;

	public Transform barTrans;

	public Transform warmSphere;

	private List<ThermoTrigger> m_FreezeTriggers = new List<ThermoTrigger>();

	public GameObject icePlane;

	public GameObject BurningEffect;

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

	private float gap;

	[HideInInspector]
	public temp thermoState;

	private void Start()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private void Update()
	{
		gap = baseTrans.localPosition.x - barTrans.localPosition.x + 9f;
		warmSphere.localScale = new Vector3(11f + gap, 10f, 11f + gap);
		if (gap > 6f)
		{
			thermoState = temp.veryHot;
		}
		else if (gap < -6f)
		{
			thermoState = temp.veryCold;
		}
		else if (gap < -2.3f)
		{
			thermoState = temp.cold;
		}
		else if (gap > 2.3f)
		{
			thermoState = temp.hot;
		}
		else
		{
			thermoState = temp.normal;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState != GameStateManager.RoundState.Fighting)
		{
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
	}

	public void OnCharacterAdded(MainController mainController)
	{
		GameObject gameObject = new GameObject("Follower");
		gameObject.AddComponent<ThermoTrigger>().thisChara = mainController;
		gameObject.AddComponent<BoxCollider>();
		gameObject.AddComponent<Rigidbody>().isKinematic = true;
		m_FreezeTriggers.Add(gameObject.GetComponent<ThermoTrigger>());
	}

	public void OnCharacterRemoved(MainController mainController)
	{
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			seed1 = Random.Range(0, 3);
			seed2 = Random.Range(0, 2);
		}
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
