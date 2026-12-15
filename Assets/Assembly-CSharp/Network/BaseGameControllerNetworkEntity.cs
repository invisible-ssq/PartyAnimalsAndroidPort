using System;
using System.Collections;
using System.Collections.Generic;
using Character;
using Recreate.Scripts.Network.Account;
using Recreate.Scripts.Network.OrchestratorAgent;
using Replay;
using UnityEngine;

namespace Network;

public class BaseGameControllerNetworkEntity : BaseNetworkEntity<IBaseGameControllerState>, GameControllerUtility.INewRoundBeginCdCallbacks, IEventHandler<ClientEventId>, IEventHandler<ServerEventId>, GameStateManager.IGamePhaseChangeCallBacks, NetworkInfoManager.INetworkTypeChangedCallbacks, CharacterListManager.ICharacterCallbacks, MainController.IReadyToPlayChangedCallbacks, GamerInfoManager.IGamerInfoCallbacks, GamerInfo.ITeamIndexChangedCallback
{
	private float m_CharacterNotEnoughShowTipDelay = 2f;

	private float m_CharacterNotEnoughEndGameDelay = 5f;

	private float m_CharacterNotEnoughBackToRoomTime = 300f;

	private int m_MinCharacterNumToContinueGameInMatchMode = 4;

	private float m_GameTimeInLastFrame = 0f;

	private const float kRefuseConnectForMigrate = 5f;

	private MigrateServerBase m_MigrateServerBase;

	private bool m_NeedCheckCharacterNum = false;

	private float m_CharacterNumNotEnoughTimeLastFrame = 0f;

	private float m_CharacterNumNotEnoughTime = 0f;

	private float m_GameEndTimeLastFrame = 0f;

	private float m_GameEndTime = 0f;

	private bool m_IsSettingGameState;

	protected override void Awake()
	{
		if (SingletonMonoBehaviour<ConfigDataManager>.singleton == null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		base.Awake();
		StartCoroutine(Initialize());
		m_MinCharacterNumToContinueGameInMatchMode = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("MinCharacterNumToContinueGameInMatchMode", 4);
		m_CharacterNotEnoughShowTipDelay = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("CharacterNotEnoughShowTipDelay", 2f);
		m_CharacterNotEnoughEndGameDelay = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("CharacterNotEnoughEndGameDelay", 5f);
		m_CharacterNotEnoughBackToRoomTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("CharacterNotEnoughBackToRoomTime", 300f);
	}

	protected virtual void Start()
	{
		if (BoltNetwork.isServer)
		{
			BoltEntity component = GetComponent<BoltEntity>();
			ServerManager.singleton.RegisterService(component);
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
			SingletonMonoBehaviour<GamerInfoManager>.singleton.AddGamerInfoCallback(this);
		}
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private IEnumerator Initialize()
	{
		while (SingletonMonoBehaviour<BaseGameController>.singleton == null)
		{
			yield return null;
		}
		SingletonMonoBehaviour<BaseGameController>.singleton.setSameTeamForCharactersInSameClient = true;
		SingletonMonoBehaviour<BaseGameController>.singleton.isAllCharacterReadyToPlayDelegate = IsAllCharacterReadyToPlay;
		if (BoltNetwork.isClient)
		{
			SingletonMonoBehaviour<BaseGameController>.singleton.requestAwardAction = null;
			EventParamTemplate eventParamTemplate = AutoCreateSingleton<ClientEventDispatcherBase>.singleton.GetLatestEventParamTemplate(ClientEventId.GameTimeCountingDown);
			if (eventParamTemplate != null)
			{
				HandleGameTimeCountingDownEvent(eventParamTemplate);
			}
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.GameTimeCountingDown, this);
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.CountDownStartTime, this);
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.WillBackToRoomScene, this);
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.TeamSizeBalanced, this);
			SingletonMonoBehaviour<BaseGameController>.singleton.SetTeamSizeBalancedDelegate(null);
		}
		else if (BoltNetwork.isServer)
		{
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ReadyToPlay, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.EndGame, this);
			HelperUtil.BoltInstantiateScopeAll(BoltPrefabs.MigrateServerInfoNetworkEntity);
			SingletonMonoBehaviour<BaseGameController>.singleton.whetherLoadLobby = BaseGameController.WhetherLoadLobby.No;
			SingletonMonoBehaviour<BaseGameController>.singleton.showLoadingSceneAfterEnding = false;
			BaseGameController singleton = SingletonMonoBehaviour<BaseGameController>.singleton;
			singleton.isAllGamerAiDelegateInstance = (BaseGameController.IsAllGamerAiDelegate)Delegate.Combine(singleton.isAllGamerAiDelegateInstance, new BaseGameController.IsAllGamerAiDelegate(IsAllGamerAiDelegateImpl));
			SingletonMonoBehaviour<BaseGameController>.singleton.requestAwardAction = RequestAwardImpl;
			SingletonMonoBehaviour<BaseGameController>.singleton.SetTeamSizeBalancedDelegate(delegate
			{
				EventSender.SendServerToAllClientEvent(ClientEventId.TeamSizeBalanced);
			});
		}
	}

	protected virtual void Update()
	{
		if (!m_IsAttached)
		{
			return;
		}
		if (BoltNetwork.isServer)
		{
			base.state.gameModeType = (int)SingletonMonoBehaviour<BaseGameController>.singleton.gameModeType;
			base.state.mapIndex = SingletonMonoBehaviour<BaseGameController>.singleton.mapIndex;
			base.state.winnerTeamIndex = SingletonMonoBehaviour<BaseGameController>.singleton.winnerTeamIndex;
			if (!SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.isLanMode && SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.MatchMode)
			{
				if (SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown < 60f && m_GameTimeInLastFrame >= 60f)
				{
					ServerAgent.singleton.StopBackFill();
				}
				m_GameTimeInLastFrame = SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown;
			}
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown > m_CharacterNotEnoughShowTipDelay + m_CharacterNotEnoughEndGameDelay)
			{
				if (m_NeedCheckCharacterNum)
				{
					bool flag = false;
					HashSet<int> hashSet = new HashSet<int>();
					for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
					{
						GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
						if (gamerInfo.waitingCharacterType == WaitingCharacterType.Player)
						{
							if (gamerInfo.teamIndex == 0)
							{
								flag = true;
								break;
							}
							hashSet.Add(gamerInfo.teamIndex);
						}
					}
					if (!flag)
					{
						m_NeedCheckCharacterNum = false;
						if (hashSet.Count < 2)
						{
							m_CharacterNumNotEnoughTime = m_CharacterNotEnoughShowTipDelay;
							Debug.LogFormat("[BaseGameControllerNetworkEntity] CharacterNumNotEnoughTime false");
						}
						else
						{
							m_CharacterNumNotEnoughTime = 0f;
						}
					}
				}
				if (m_CharacterNumNotEnoughTime > 0f)
				{
					m_CharacterNumNotEnoughTime -= Time.unscaledDeltaTime;
					if (m_CharacterNumNotEnoughTimeLastFrame > 0f && m_CharacterNumNotEnoughTime <= 0f)
					{
						EventSender.SendServerToAllClientEvent(ClientEventId.CharacterNumNotEnough);
						m_GameEndTime = m_CharacterNotEnoughEndGameDelay;
						Debug.LogFormat("[BaseGameControllerNetworkEntity] Set GameEndTime 5");
					}
				}
				m_CharacterNumNotEnoughTimeLastFrame = m_CharacterNumNotEnoughTime;
				if (m_GameEndTime > 0f)
				{
					m_GameEndTime -= Time.unscaledDeltaTime;
					if (m_GameEndTimeLastFrame > 0f && m_GameEndTime <= 0f)
					{
						if (SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown >= m_CharacterNotEnoughBackToRoomTime)
						{
							Debug.LogFormat("[BaseGameControllerNetworkEntity] back to room");
							if (SingletonMonoBehaviour<MapsLoopController>.singleton != null)
							{
								MapsLoopControllerNetworkEntity component = SingletonMonoBehaviour<MapsLoopController>.singleton.GetComponent<MapsLoopControllerNetworkEntity>();
								if (component != null)
								{
									component.BackToRoom();
								}
							}
						}
						else
						{
							Debug.LogFormat("[BaseGameControllerNetworkEntity] end game");
							int winnerTeamIndex = 1;
							for (int j = 0; j < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; j++)
							{
								GamerInfo gamerInfo2 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[j];
								if (gamerInfo2.waitingCharacterType == WaitingCharacterType.Player && gamerInfo2.teamIndex != 0)
								{
									winnerTeamIndex = gamerInfo2.teamIndex;
									break;
								}
							}
							SingletonMonoBehaviour<BaseGameController>.singleton.EndGame(winnerTeamIndex);
						}
					}
				}
				m_GameEndTimeLastFrame = m_GameEndTime;
			}
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.CountingDown30 && SingletonMonoBehaviour<BaseGameController>.singleton.isAllGamerAiDelegateInstance() && ServerManager.singleton.gameSceneLoadDoneAccountIdSet.Count > 0 && !m_IsSettingGameState)
			{
				m_IsSettingGameState = true;
				StartCoroutine(SetGameStateDelay());
			}
		}
		else
		{
			if (!BoltNetwork.isClient || !(SingletonMonoBehaviour<BaseGameController>.singleton != null))
			{
				return;
			}
			SingletonMonoBehaviour<BaseGameController>.singleton.gameModeType = (GlobalVariables.GameModeType)base.state.gameModeType;
			SingletonMonoBehaviour<BaseGameController>.singleton.mapIndex = base.state.mapIndex;
			SingletonMonoBehaviour<BaseGameController>.singleton.winnerTeamIndex = base.state.winnerTeamIndex;
			if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && !ReplayManagerNetworkEntity.GetReplayManagerEntity().isServerReplaying && SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown > 0f)
			{
				SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown -= Time.unscaledDeltaTime;
				if (SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown <= 0f)
				{
					SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown = 0f;
				}
			}
		}
	}

	protected virtual void OnDestroy()
	{
		if (BoltNetwork.isServer)
		{
			if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
			{
				SingletonMonoBehaviour<GameControllerUtility>.singleton.RemoveNewRoundBeginCdCallback(this);
			}
			if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
			{
				BaseGameController singleton = SingletonMonoBehaviour<BaseGameController>.singleton;
				singleton.isAllGamerAiDelegateInstance = (BaseGameController.IsAllGamerAiDelegate)Delegate.Remove(singleton.isAllGamerAiDelegateInstance, new BaseGameController.IsAllGamerAiDelegate(IsAllGamerAiDelegateImpl));
			}
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterCallback(this);
			}
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
			{
				SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveGamerInfoCallback(this);
			}
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ReadyToPlay, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.EndGame, this);
		}
		else if (BoltNetwork.isClient)
		{
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.GameTimeCountingDown, this);
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.CountDownStartTime, this);
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.WillBackToRoomScene, this);
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.TeamSizeBalanced, this);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			SingletonMonoBehaviour<BaseGameController>.singleton.setSameTeamForCharactersInSameClient = false;
		}
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.RemoveNetworkTypeChangeCallback(this);
		}
	}

	public override void Attached()
	{
		base.Attached();
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.RoomMode)
		{
			GameObject gameObject = new GameObject("MigrateServerBase");
			m_MigrateServerBase = gameObject.AddComponent<MigrateServerToRoom>();
		}
		else if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.Unknown)
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.AddNetworkTypeChangeCallback(this);
		}
		if (BoltNetwork.isServer)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.AddNewRoundBeginCdCallbacks(this);
			base.entity.TakeControl();
		}
		else if (BoltNetwork.isClient)
		{
			base.state.OnRoundBeginCd = RoundBeginCdC;
		}
	}

	private static void RoundBeginCdC()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.InvokeRoundBeginCdCallbacks();
		}
	}

	private static void RecordBattleResults()
	{
		int teamIndexWithMaxScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamIndexWithMaxScore();
		GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo[0];
		SingletonMonoBehaviour<PlayStatistics>.singleton.LanGameOver(gamerInfo.teamIndex == teamIndexWithMaxScore);
	}

	private static bool IsAllGamerAiDelegateImpl()
	{
		bool flag = true;
		foreach (KeyValuePair<string, HeoGamer> item in SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.migratedGamer)
		{
			if (item.Value.accountId != "AiClientId" && item.Value.teamIndex != 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
			{
				GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
				if (gamerInfo.accountId != "AiClientId" && gamerInfo.teamIndex != 0)
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	private static void HandleGameTimeCountingDownEvent(EventParamTemplate eventParamTemplate)
	{
		float floatParam = eventParamTemplate.GetFloatParam(0);
		SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown = floatParam;
		float floatParam2 = eventParamTemplate.GetFloatParam(1);
		SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault = floatParam2;
		Debug.LogFormat("[BaseGameControllerNetworkEntity] HandleGameTimeCountingDownEvent gameTimeCountingDown:{0}, gameTimeDefault:{1}", floatParam, floatParam2);
	}

	private IEnumerator SetGameStateDelay()
	{
		yield return new WaitForSeconds(1f);
		SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.CountingDown5;
		m_IsSettingGameState = false;
	}

	private void RequestAwardImpl()
	{
		int victoryPlayerNum = GlobalVariables.GetVictoryPlayerNum(SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count);
		List<MatchEndData> list = new List<MatchEndData>();
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			if (mainController != null && mainController.gamerInfo != null && mainController.gamerInfo.localIndex == 1 && mainController.clientId != "AiClientId")
			{
				MatchEndData matchEndData = new MatchEndData(MatchEndData.GameType.OnlineMatch);
				matchEndData.playerId = mainController.clientId;
				matchEndData.battleTime = (long)(SingletonMonoBehaviour<BaseGameController>.singleton.currentGameTime / 60f);
				matchEndData.killCount = mainController.killNumber;
				matchEndData.deathCount = mainController.deathNumber;
				matchEndData.consecutiveMatch = SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex > 2;
				GlobalVariables.GameModeTeamType gameModeTeamType = HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType);
				if (gameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
				{
					int teamRank = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(mainController.teamIndex);
					matchEndData.win = teamRank <= victoryPlayerNum;
					matchEndData.firstPlace = teamRank == 1;
					matchEndData.secondPlace = teamRank == 2;
					matchEndData.thirdPlace = teamRank == 3;
				}
				else
				{
					matchEndData.win = mainController.teamIndex == SingletonMonoBehaviour<BaseGameController>.singleton.winnerTeamIndex;
				}
				Debug.LogFormat("[BaseGameControllerNetworkEntity] RequestAwardImpl matchEndData:{0}", matchEndData);
				list.Add(matchEndData);
			}
		}
		AutoCreateSingleton<PlayerBasicDataManager>.singleton.SubmitMatchEndFromServer(list, delegate(bool requestSuccess)
		{
			Debug.LogFormat("[BaseGameControllerNetworkEntity] RequestAwardImpl requestSuccess:{0}", requestSuccess);
		});
	}

	private static bool IsAllCharacterReadyToPlay()
	{
		bool flag = true;
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null && SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty != null && SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.migratedGamer != null)
		{
			flag = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.migratedGamer.Count == 0;
		}
		if (flag)
		{
			for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
			{
				GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
				if (gamerInfo != null && gamerInfo.waitingCharacterType == WaitingCharacterType.Player)
				{
					MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.GetMainController(gamerInfo);
					if (mainController == null)
					{
						flag = false;
						break;
					}
					if (!mainController.readyToPlay)
					{
						flag = false;
						break;
					}
				}
			}
		}
		return flag;
	}

	void GameControllerUtility.INewRoundBeginCdCallbacks.OnNewRoundBeginCdStart()
	{
		base.state.RoundBeginCd();
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId clientEventId, EventParamTemplate eventTemplate)
	{
		switch (clientEventId)
		{
		case ClientEventId.GameTimeCountingDown:
			HandleGameTimeCountingDownEvent(eventTemplate);
			break;
		case ClientEventId.CountDownStartTime:
		{
			int intParam = eventTemplate.GetIntParam(0);
			SingletonMonoBehaviour<BaseGameController>.singleton.startCountingDownTime = intParam;
			break;
		}
		case ClientEventId.WillBackToRoomScene:
			if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
			{
				SingletonMonoBehaviour<BaseGameController>.singleton.showLoadingSceneAfterEnding = false;
			}
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator != null)
			{
				SingletonMonoBehaviour<CoroutineManager>.singleton.StopCoroutine(SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator = null;
			}
			if (SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(string.Empty))
			{
				SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
				{
					EventSender.SendClientToServerEvent(ServerEventId.WillBackToRoomSceneReady);
				});
			}
			else
			{
				EventSender.SendClientToServerEvent(ServerEventId.WillBackToRoomSceneReady);
			}
			break;
		case ClientEventId.TeamSizeBalanced:
			BaseGameController.InvokeTeamSizeBalancedCallback();
			break;
		}
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		string empty = string.Empty;
		switch (eventId)
		{
		case ServerEventId.ReadyToPlay:
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.WinnerGenerated)
			{
				empty = eventTemplate.GetStringParam(0);
				bool boolParam = eventTemplate.GetBoolParam(0);
				int intParam = eventTemplate.GetIntParam(0);
				bool boolParam2 = eventTemplate.GetBoolParam(1);
				Debug.LogFormat("[BaseGameControllerNetworkEntity] HandleEvent ReadyToPlay clientId: {0}, readyToPlay: {1}, localIndex: {2}, isAllReady: {3}", empty, boolParam, intParam, boolParam2);
				SingletonMonoBehaviour<BaseGameController>.singleton.SetPlayerReadyToPlayState(empty, boolParam, intParam, boolParam2);
			}
			break;
		case ServerEventId.EndGame:
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.WinnerGenerated)
			{
				if (!SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.isLanMode && SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.MatchMode)
				{
					ServerAgent.singleton.StopBackFill();
				}
				SingletonMonoBehaviour<BaseGameController>.singleton.ForceEndGame();
			}
			break;
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (BoltNetwork.isServer && roundState == GameStateManager.RoundState.Fighting)
		{
			EventSender.SendServerToAllClientEvent(ClientEventId.GameTimeCountingDown, $"{SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault}|{SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault}");
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (BoltNetwork.isServer)
		{
			switch (gameState)
			{
			case GameStateManager.GameState.Ongoing:
				m_NeedCheckCharacterNum = true;
				EventSender.SendServerToAllClientEvent(ClientEventId.GameTimeCountingDown, $"{SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown}|{SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault}");
				break;
			case GameStateManager.GameState.Ending:
				SingletonMonoBehaviour<BaseGameController>.singleton.AddJob(SingletonMonoBehaviour<BaseGameController>.singleton.GetEndingReloadInterval() - 5f, delegate
				{
					if (!SingletonMonoBehaviour<NetworkInfoManager>.singleton.isLanMode && SingletonMonoBehaviour<NetworkInfoManager>.singleton.isTryMigrated && SingletonMonoBehaviour<NetworkInfoManager>.singleton.isCreateNewRoomSucceed)
					{
						ServerManager.singleton.isServerReadyToMigrate = true;
					}
				});
				break;
			}
		}
		else
		{
			if (!BoltNetwork.isClient)
			{
				return;
			}
			if (gameState == GameStateManager.GameState.Ongoing)
			{
				SingletonMonoBehaviour<PlayStatistics>.singleton.SetIsInLanGame(inGame: true);
				return;
			}
			SingletonMonoBehaviour<PlayStatistics>.singleton.SetIsInLanGame(inGame: false);
			if (gameState == GameStateManager.GameState.WinnerGenerated && !SingletonMonoBehaviour<NetworkInfoManager>.singleton.isLanMode)
			{
				RecordBattleResults();
			}
		}
	}

	void NetworkInfoManager.INetworkTypeChangedCallbacks.OnNetworkTypeChanged(NetworkInfoManager.NetworkType networkType)
	{
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.RoomMode)
		{
			GameObject gameObject = new GameObject("MigrateServerBase");
			m_MigrateServerBase = gameObject.AddComponent<MigrateServerToRoom>();
		}
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterAdded(MainController mainController)
	{
		mainController.AddReadyToPlayChangedCallback(this);
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterRemoved(MainController mainController)
	{
		mainController.RemoveReadyToPlayChangedCallback(this);
	}

	void MainController.IReadyToPlayChangedCallbacks.OnReadyToPlayChanged(MainController mainController, bool readyToPlay)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.CountingDown30 || !readyToPlay)
		{
			return;
		}
		bool flag = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.migratedGamer.Count == 0;
		if (flag)
		{
			for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
			{
				GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
				if (gamerInfo != null && gamerInfo.waitingCharacterType == WaitingCharacterType.Player)
				{
					MainController mainController2 = SingletonMonoBehaviour<CharacterListManager>.singleton.GetMainController(gamerInfo);
					if (mainController2 == null || !mainController2.readyToPlay)
					{
						flag = false;
						break;
					}
				}
			}
		}
		if (flag)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.CountingDown5;
		}
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoCreated(GamerInfo gamerInfo)
	{
		gamerInfo.AddTeamIndexChangedCallback(this);
		m_NeedCheckCharacterNum = true;
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoDeleted(GamerInfo gamerInfo)
	{
		gamerInfo.RemoveTeamIndexChangedCallback(this);
		m_NeedCheckCharacterNum = true;
	}

	void GamerInfo.ITeamIndexChangedCallback.OnTeamIndexChanged(GamerInfo gamerInfo)
	{
		m_NeedCheckCharacterNum = true;
	}
}
