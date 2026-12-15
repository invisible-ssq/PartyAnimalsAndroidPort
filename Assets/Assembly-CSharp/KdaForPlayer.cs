using System.Collections.Generic;
using Character;
using UnityEngine;

public class KdaForPlayer : MonoBehaviour, MainController.ICharacterHealthCallbacks, GameStateManager.IGamePhaseChangeCallBacks, PhysicCharacterController.IKillSomeoneCallback
{
	public class KillerProperty
	{
		public MainController mainController;

		public float time;

		public override string ToString()
		{
			return $"[mainController:{mainController}, time:{time}]";
		}
	}

	private const float kAddKillNumberTimeDelay = 1f;

	public List<KillerProperty> lastCollidersGoList = new List<KillerProperty>();

	public KillerProperty lastKillerProperty = new KillerProperty();

	public List<float> addKillNumberDelayList = new List<float>();

	private bool m_EnableRecordKillNumber = true;

	private MainController m_MainController;

	public bool enableRecordKillNumber
	{
		get
		{
			return m_EnableRecordKillNumber;
		}
		set
		{
			if (m_EnableRecordKillNumber != value)
			{
				m_EnableRecordKillNumber = value;
				Debug.LogFormat("New enableRecordKillNumber:{0}, playerName:{1}", m_EnableRecordKillNumber, mainController.playerName);
			}
		}
	}

	public bool isAddScoreForIndirectKiller
	{
		get
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.CaptureTheFlagTeamMode)
			{
				return false;
			}
			return true;
		}
	}

	public MainController mainController
	{
		get
		{
			if (m_MainController == null)
			{
				m_MainController = GetComponent<MainController>();
			}
			return m_MainController;
		}
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
		mainController.AddPlayerCallbacks(this);
		mainController.AddKillSomeoneCallback(this);
	}

	public void UpdateLogic()
	{
		for (int i = 0; i < addKillNumberDelayList.Count; i++)
		{
			addKillNumberDelayList[i] -= Time.unscaledDeltaTime;
			if (addKillNumberDelayList[i] <= 0f)
			{
				if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.Ongoing || !mainController.isInGame)
				{
					break;
				}
				mainController.killNumber++;
				addKillNumberDelayList.RemoveAt(i);
				i--;
			}
		}
	}

	private void OnDestroy()
	{
		if (mainController != null)
		{
			mainController.RemovePlayerCallback(this);
			mainController.RemoveKillSomeoneCallback(this);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	public void AddNewCollider(MainController otherMainController)
	{
		if (otherMainController.teamIndex != mainController.teamIndex)
		{
			lastCollidersGoList.RemoveAll((KillerProperty x) => x.mainController == otherMainController);
			KillerProperty killerProperty = new KillerProperty();
			killerProperty.mainController = otherMainController;
			killerProperty.time = Time.realtimeSinceStartup;
			lastCollidersGoList.Add(killerProperty);
		}
	}

	public void AddKillNumberDelay()
	{
		Debug.LogFormat("[KdaForPlayer] AddKillNumberDelay, this:{0}, time:{1}", mainController, Time.realtimeSinceStartup);
		addKillNumberDelayList.Add(1f);
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.Ongoing || !mainController.isInGame)
		{
			return;
		}
		mainController.deathNumber++;
		if (lastCollidersGoList.Count <= 0 || SingletonMonoBehaviour<KdaManager>.singleton == null)
		{
			return;
		}
		KillerProperty killerProperty = lastCollidersGoList[lastCollidersGoList.Count - 1];
		MainController mainController2 = killerProperty.mainController;
		float time = Time.realtimeSinceStartup - killerProperty.time;
		if (!SingletonMonoBehaviour<KdaManager>.singleton.IsTimeExceed(time) && mainController2 != null)
		{
			lastKillerProperty = killerProperty;
			Debug.LogFormat("[KdaForPlayer] victim:{0}, killer:{1}, last hit time:{2}", mainController, mainController2, killerProperty.time);
			KdaForPlayer component = mainController2.GetComponent<KdaForPlayer>();
			if ((bool)component)
			{
				MainController.KilledBy killedBy = mainController.killedBy;
				if (killedBy == MainController.KilledBy.Harvester)
				{
					if (mainController2.GetIsCharacterDead())
					{
						MainController.KilledBy killedBy2 = mainController2.killedBy;
						if (killedBy2 != MainController.KilledBy.Harvester)
						{
							component.AddKillNumberDelay();
							Debug.LogFormat("[KdaForPlayer] add kill number for {0}, victim:{1}, reason:1", mainController2, mainController);
						}
					}
					else
					{
						KillInfo killInfo = new KillInfo();
						killInfo.killer = mainController2;
						killInfo.victime = mainController;
						killInfo.time = Time.realtimeSinceStartup;
						SingletonMonoBehaviour<KdaManager>.singleton.AddKillInfo(killInfo);
					}
				}
				else
				{
					component.AddKillNumberDelay();
					Debug.LogFormat("[KdaForPlayer] add kill number for {0}, victim:{1}, reason:2", mainController2, mainController);
				}
			}
		}
		lastCollidersGoList.Clear();
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			lastCollidersGoList.Clear();
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}

	void PhysicCharacterController.IKillSomeoneCallback.OnKillSomeone(PhysicCharacterController physicCharacterController)
	{
	}
}
