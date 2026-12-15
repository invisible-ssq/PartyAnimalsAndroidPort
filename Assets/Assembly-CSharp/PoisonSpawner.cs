using System.Collections.Generic;
using Character;
using Recreate.Scripts.Core.Managers;
using Replay;
using UnityEngine;

public class PoisonSpawner : NetworkBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	[SyncField]
	public Vector3 center = Vector3.zero;

	private float m_Radius;

	[SyncField]
	public float syncRadius = 0f;

	private Vector3[] m_OptionalCenterArray = new Vector3[7]
	{
		Vector3.zero,
		new Vector3(21f, 0f, 14f),
		new Vector3(-21f, 0f, 14f),
		new Vector3(12f, 0f, 7f),
		new Vector3(-12f, 0f, 7f),
		new Vector3(5.5f, 0f, 8f),
		new Vector3(-5.5f, 0f, 8f)
	};

	private float m_PoisonElapsedTime = 0f;

	private float m_PoisonShrinkDuration;

	public const float kPoisonDefaultRadius = 60f;

	private const float kPoisonDurationOffset = 10f;

	private const float kPoisonDamageSpeed = 0.3f;

	private bool m_IsLogicDisabled = false;

	private PoisonPlane m_PoisonPlane;

	private HashSet<MainController> m_InPosisonMainControllerSet = new HashSet<MainController>();

	public float radius => m_Radius;

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			m_IsLogicDisabled = true;
		}
	}

	private void Start()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransform("PoisonPlane", "PoisonPlane", Vector3.zero, Quaternion.identity);
			m_PoisonPlane = gameObject.GetComponent<PoisonPlane>();
			m_PoisonPlane.poisonSpawner = this;
		}
		if (!m_IsLogicDisabled)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
	}

	private void Update()
	{
		if (LsRoundBasedController.singleton != null)
		{
			LsRoundBasedController.singleton.poisonSpawner = this;
		}
		if (syncRadius < 1f)
		{
			m_Radius = 60f;
		}
		else
		{
			m_Radius = syncRadius - 1f;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient || SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			return;
		}
		m_PoisonElapsedTime = SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault - SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown;
		m_PoisonShrinkDuration = SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault - 10f;
		if (m_PoisonElapsedTime <= m_PoisonShrinkDuration)
		{
			float time = m_PoisonElapsedTime / m_PoisonShrinkDuration;
			float t = SingletonMonoBehaviour<CurveManager>.singleton.poisonShrinkCurve.Evaluate(time);
			syncRadius = Mathf.Lerp(60f, 0f, t) + 1f;
		}
		else
		{
			syncRadius = 1f;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState != GameStateManager.RoundState.Fighting || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.WinnerGenerated)
		{
			return;
		}
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			if (mainController != null && mainController.rigidbodyHipTransform != null)
			{
				Vector3 position = mainController.rigidbodyHipTransform.position;
				position.y = center.y;
				float num = Vector3.Distance(position, center);
				if (num > radius && !mainController.GetIsCharacterDead())
				{
					m_InPosisonMainControllerSet.Add(mainController);
				}
				else
				{
					m_InPosisonMainControllerSet.Remove(mainController);
				}
			}
		}
		foreach (MainController item in m_InPosisonMainControllerSet)
		{
			if (item.characterStates != null && !item.characterStates.IsFrozen)
			{
				float num2 = Time.deltaTime * 0.3f;
				if ((float)item.healthForDisplay <= num2)
				{
					item.SetDizzyForKillByScene();
				}
				item.ChangeHealthBy(-1f * num2);
			}
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			syncRadius = 61f;
			center = m_OptionalCenterArray[Random.Range(0, m_OptionalCenterArray.Length)];
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
