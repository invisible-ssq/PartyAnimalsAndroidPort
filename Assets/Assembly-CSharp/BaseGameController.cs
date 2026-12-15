using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Character;
using Network.Account;
using OC;
using Recreate.Scripts.Network.Account;
using Replay;
using Ui;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseGameController : SingletonMonoBehaviour<BaseGameController>, CharacterListManager.ICharacterCallbacks, GameStateManager.IGamePhaseChangeCallBacks, MainController.ICharacterHealthCallbacks, CharacterSpawner.IPlayerCallbacks, MainController.IReadyToPlayChangedCallbacks, IEventHandler<ServerEventId>, MainController.IKillNumberChangedCallbacks, MainController.IDeathNumberChangedCallback, MainController.IAboutToDestroyCallbacks
{
	public enum MapIndexType
	{
		Unknown,
		FirstMap,
		SecondOrAfterMap
	}

	public enum WhetherLoadLobby
	{
		Unknown,
		Yes,
		No
	}

	public delegate void TeamSizeBalancedDelegate();

	public delegate bool IsAllGamerAiDelegate();

	public delegate bool IsAllCharacterReadyToPlayDelegate();

	private TeamSizeBalancedDelegate m_TeamSizeBalancedDelegate;

	private GameStateManager.RoundState m_CurrentRoundState = GameStateManager.RoundState.Ending;

	private GameStateManager.RoundState m_LastRoundState = GameStateManager.RoundState.Ending;

	private GameStateManager.GameState m_CurrentGameState = GameStateManager.GameState.Unknown;

	private GameStateManager.GameState m_LastGameState = GameStateManager.GameState.Unknown;

	protected readonly List<MainController> m_DeadPlayerListInLastFrame = new List<MainController>();

	protected float m_DeadPlayerDisappearTime = 2f;

	private float m_StartEndingAfterWinnerGenerated = 5.5f;

	private const float m_TeleportWinnerCharactersAfterEnding = 3f;

	private Dictionary<MainController, bool> m_CrownDataDic = new Dictionary<MainController, bool>();

	private HashSet<MainController> m_CrownDataTempSet = new HashSet<MainController>();

	private bool m_ShowLoadingSceneAfterEnding = true;

	private bool m_IsAdditiveSceneLoaded = false;

	public IsAllGamerAiDelegate isAllGamerAiDelegateInstance;

	public GameObject[] soloModeSpawnPoints = new GameObject[8];

	private int m_CurrentIndexForSoloMode = 0;

	public Dictionary<string, GameObject[]> teamModeSpawnPointsDic = new Dictionary<string, GameObject[]>
	{
		{
			"Team1",
			new GameObject[4]
		},
		{
			"Team2",
			new GameObject[4]
		}
	};

	private int m_CurrentIndexForTeam1 = 0;

	private int m_CurrentIndexForTeam2 = 0;

	private float m_CdForReadyToPlay;

	private int m_StartCountingDownTime;

	private int m_CdForReadyToPlayDefault;

	private int m_WinnerTeamIndex = 0;

	public IsAllCharacterReadyToPlayDelegate isAllCharacterReadyToPlayDelegate;

	public Action requestAwardAction;

	protected readonly HashSet<MainController> m_AboutToDestroyMainControllerSet = new HashSet<MainController>();

	public List<ScoreBoardRoot.ScoreBoardItemData> scoreBoardItemDataListSolo = new List<ScoreBoardRoot.ScoreBoardItemData>();

	public List<ScoreBoardRoot.ScoreBoardItemData> scoreBoardItemDataListTeam1 = new List<ScoreBoardRoot.ScoreBoardItemData>();

	public List<ScoreBoardRoot.ScoreBoardItemData> scoreBoardItemDataListTeam2 = new List<ScoreBoardRoot.ScoreBoardItemData>();

	private const float kTeamBalancingTime = 8f;

	private List<float> m_NeedExecuteTimeList = new List<float>();

	private Dictionary<float, List<Action>> m_NewJobList = new Dictionary<float, List<Action>>();

	private readonly SortedDictionary<float, List<Action>> m_AllJobList = new SortedDictionary<float, List<Action>>();

	private int m_MapIndex = 0;

	private MapIndexType m_CurrentMapIndexType = MapIndexType.Unknown;

	private WhetherLoadLobby m_WhetherLoadLobby = WhetherLoadLobby.Unknown;

	private GlobalVariables.GameModeType m_GameModeType = GlobalVariables.GameModeType.Unknown;

	protected bool m_IsDisabled;

	private OverCloud m_OverCloud;

	private List<MainController> m_NewAddedMainControllerList = new List<MainController>();

	private List<MainController> m_NewAddedMainControllerListForSkinSource = new List<MainController>();

	private float m_FirstCharacterGeneratedTime;

	private const float kMaxTimeForWaitingOtherClient = 30f;

	private float m_AlreadyHasSkinGamerCreatedCount = 0f;

	protected bool m_CountingForEnableManipulateCharacter;

	protected float m_CurrentTimeForEnableManipulateCharacter;

	protected float m_DisableManipulateCharacterDuration;

	private bool m_IsWaitForGoToManipulateCharacter = false;

	public LobbySceneReferences lobbySceneReferences { get; set; }

	public float gameTimeCountingDown { get; set; }

	public float gameTimeDefault { get; set; }

	public float gameTimePassed { get; private set; }

	public float startReloadSceneAfterEnding { get; private set; }

	public bool showLoadingSceneAfterEnding
	{
		get
		{
			return m_ShowLoadingSceneAfterEnding;
		}
		set
		{
			if (m_ShowLoadingSceneAfterEnding != value)
			{
				m_ShowLoadingSceneAfterEnding = value;
			}
		}
	}

	public bool isAdditiveSceneLoaded
	{
		get
		{
			return m_IsAdditiveSceneLoaded;
		}
		private set
		{
			if (m_IsAdditiveSceneLoaded != value)
			{
				m_IsAdditiveSceneLoaded = value;
				Debug.LogFormat("[BaseGameController] new isAdditiveSceneLoaded:{0}", m_IsAdditiveSceneLoaded);
			}
		}
	}

	public float cdForReadyToPlay
	{
		get
		{
			return m_CdForReadyToPlay;
		}
		private set
		{
			if (!Mathf.Approximately(m_CdForReadyToPlay, value))
			{
				m_CdForReadyToPlay = value;
			}
		}
	}

	public int startCountingDownTime
	{
		get
		{
			return m_StartCountingDownTime;
		}
		set
		{
			if (m_StartCountingDownTime != value)
			{
				m_StartCountingDownTime = value;
				Debug.LogFormat("[BaseGameController] new startCountingDownTime:{0}", m_StartCountingDownTime);
				if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
				{
					SingletonMonoBehaviour<GameControllerUtility>.singleton.InvokeStartCountingDownTimeChangedCallbackses(m_StartCountingDownTime);
				}
			}
		}
	}

	public virtual float powerConsumptionRatio => 0.2f;

	public int cdForCouldReadyDefault { get; private set; }

	public int cdSecondsToStartGame { get; private set; }

	protected int m_RoundBeginCdTime { get; private set; }

	public Vector3 waitingZonePosition { get; set; }

	public bool setSameTeamForCharactersInSameClient { get; set; }

	public int winnerTeamIndex
	{
		get
		{
			return m_WinnerTeamIndex;
		}
		set
		{
			if (m_WinnerTeamIndex != value)
			{
				m_WinnerTeamIndex = value;
				Debug.LogFormat("[BaseGameController] new winnerTeamIndex:{0}", m_WinnerTeamIndex);
			}
		}
	}

	public List<MainController> mainLobbyCharacters { get; set; }

	public bool isSleeping { get; private set; }

	public float currentGameTime { get; private set; }

	protected virtual string m_GameTimeConfigKey => string.Empty;

	public int mapIndex
	{
		get
		{
			return m_MapIndex;
		}
		set
		{
			if (m_MapIndex != value)
			{
				m_MapIndex = value;
				Debug.Log($"[BaseGameController] mapIndex:{m_MapIndex}");
				if (currentMapIndexType == MapIndexType.Unknown)
				{
					currentMapIndexType = ((m_MapIndex <= 2) ? MapIndexType.FirstMap : MapIndexType.SecondOrAfterMap);
				}
			}
		}
	}

	public MapIndexType currentMapIndexType
	{
		get
		{
			return m_CurrentMapIndexType;
		}
		set
		{
			if (m_CurrentMapIndexType != value)
			{
				m_CurrentMapIndexType = value;
				Debug.Log($"[BaseGameController] currentMapIndexType:{m_CurrentMapIndexType}");
			}
		}
	}

	public WhetherLoadLobby whetherLoadLobby
	{
		get
		{
			return m_WhetherLoadLobby;
		}
		set
		{
			if (m_WhetherLoadLobby != value)
			{
				m_WhetherLoadLobby = value;
				Debug.Log($"[BaseGameController] whetherLoadLobby:{m_WhetherLoadLobby}");
			}
		}
	}

	public GlobalVariables.GameModeType gameModeType
	{
		get
		{
			return m_GameModeType;
		}
		set
		{
			if (m_GameModeType != value)
			{
				m_GameModeType = value;
				Debug.LogFormat("[BaseGameController] set new gameModeType:{0}", m_GameModeType);
			}
		}
	}

	public bool isDisabled => m_IsDisabled;

	public bool isTeleportToScoreBoard { get; set; }

	public Transform recyclePointTransform { get; set; }

	public bool isWaitForGoToManipulateCharacter
	{
		get
		{
			return m_IsWaitForGoToManipulateCharacter;
		}
		protected set
		{
			if (m_IsWaitForGoToManipulateCharacter != value)
			{
				m_IsWaitForGoToManipulateCharacter = value;
				Debug.Log($"[BaseGameController] isWaitForGoToManipulateCharacter:{m_IsWaitForGoToManipulateCharacter}");
			}
		}
	}

	public bool SetPlayerReadyToPlayState(string clientId, bool isReady, int localIndex, bool isAllReady)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.CountingDown5)
		{
			Debug.LogFormat("SetPlayerReadyToPlayState is disabled, playerId:{0}, isReady:{1}", clientId, isReady);
			return false;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && !isReady)
		{
			return false;
		}
		List<MainController> list = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.FindAll((MainController x) => x.clientId == clientId);
		if (list.Count == 0)
		{
			Debug.LogErrorFormat("playerId {0} not exist in playerList.", clientId);
			return false;
		}
		MainController mainController = null;
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			mainController = list[i];
			if (mainController != null && mainController.isInMainLobby)
			{
				flag = true;
				break;
			}
		}
		if (!flag && !isReady)
		{
			return false;
		}
		if (isAllReady)
		{
			foreach (MainController item in list)
			{
				item.readyToPlay = true;
			}
		}
		else
		{
			mainController = list.Find((MainController x) => x.localIndex == localIndex);
			if (!(mainController != null))
			{
				return false;
			}
			mainController.readyToPlay = isReady;
		}
		return true;
	}

	protected override void Awake()
	{
		if (SingletonMonoBehaviour<ConfigDataManager>.singleton == null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		Debug.LogFormat("[BaseGameController] Awake");
		base.Awake();
		m_IsDisabled = SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient;
		m_RoundBeginCdTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("RoundBeginCdTime", 6);
		m_CdForReadyToPlayDefault = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("CdForReadyToPlay", 30);
		cdForCouldReadyDefault = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("CdForCouldReadyDefault", 15);
		cdSecondsToStartGame = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("CdSecondsToStartGame", 5);
		m_StartEndingAfterWinnerGenerated = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("StartEndingAfterWinnerGenerated", 5.5f);
		startReloadSceneAfterEnding = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("StartReloadSceneAfterEnding", 5);
		m_DeadPlayerDisappearTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("DeadPlayerDisappearTime", 2f);
		gameTimeDefault = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig(m_GameTimeConfigKey, 600);
		if (SingletonMonoBehaviour<MapsLoopController>.singleton != null)
		{
			gameTimeDefault *= SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.gameTimeRatio;
		}
		gameTimeCountingDown = gameTimeDefault;
		Debug.LogFormat("[BaseGameController] Awake gameTimeCountingDown:{0}", gameTimeCountingDown);
		cdForReadyToPlay = m_CdForReadyToPlayDefault;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			cdForCouldReadyDefault = m_CdForReadyToPlayDefault;
		}
		startCountingDownTime = m_CdForReadyToPlayDefault;
		isAllCharacterReadyToPlayDelegate = IsAllCharacterReadyToPlay;
		requestAwardAction = RequestAwardImpl;
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.controllerAssignType = GamepadManager.ControllerAssignType.Passive;
		}
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ReadyToPlay, this);
		SetTeamSizeBalancedDelegate(InvokeTeamSizeBalancedCallback);
	}

	protected virtual void Start()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		if (!m_IsDisabled && SingletonMonoBehaviour<CharacterSpawner>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterSpawner>.singleton.AddPlayerCallbacks(this);
		}
		new GameObject("SlowMotionLauncher", typeof(SlowMotionLauncher));
		GameObject gameObject = new GameObject("WaitingZone");
		gameObject.transform.position = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig.waitingZonePosition;
		waitingZonePosition = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig.waitingZonePosition;
		BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
		boxCollider.size = new Vector3(10f, 5f, 10f);
		boxCollider.center = new Vector3(0f, -3f, 0f);
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			mapIndex = SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex;
		}
	}

	protected virtual void Update()
	{
		if (m_CountingForEnableManipulateCharacter)
		{
			m_CurrentTimeForEnableManipulateCharacter += Time.deltaTime;
			if (m_CurrentTimeForEnableManipulateCharacter >= m_DisableManipulateCharacterDuration)
			{
				isWaitForGoToManipulateCharacter = false;
				m_CountingForEnableManipulateCharacter = false;
			}
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton == null || SingletonMonoBehaviour<CharacterListManager>.singleton == null)
		{
			return;
		}
		if (whetherLoadLobby == WhetherLoadLobby.Unknown)
		{
			if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
			{
				if (currentMapIndexType == MapIndexType.FirstMap)
				{
					whetherLoadLobby = WhetherLoadLobby.Yes;
				}
				else if (currentMapIndexType == MapIndexType.SecondOrAfterMap)
				{
					whetherLoadLobby = WhetherLoadLobby.No;
				}
			}
			else if (SingletonMonoBehaviour<CharacterListManager>.singleton.selfSkinSource == AccountInfoInGame.SkinSourceType.NewSkin)
			{
				whetherLoadLobby = WhetherLoadLobby.Yes;
			}
			else if (SingletonMonoBehaviour<CharacterListManager>.singleton.selfSkinSource == AccountInfoInGame.SkinSourceType.OldSkin)
			{
				whetherLoadLobby = WhetherLoadLobby.No;
			}
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.WinnerGenerated && winnerTeamIndex != 0)
		{
			ShowCrown(winnerTeamIndex);
		}
		if (m_IsDisabled || isSleeping)
		{
			return;
		}
		currentGameTime += Time.unscaledDeltaTime;
		foreach (KeyValuePair<float, List<Action>> newJob in m_NewJobList)
		{
			List<Action> value = null;
			if (m_AllJobList.TryGetValue(newJob.Key, out value))
			{
				for (int i = 0; i < newJob.Value.Count; i++)
				{
					value.Add(newJob.Value[i]);
				}
			}
			else
			{
				value = newJob.Value;
				m_AllJobList.Add(newJob.Key, value);
			}
		}
		m_NewJobList.Clear();
		if (m_AllJobList.Count > 0)
		{
			foreach (KeyValuePair<float, List<Action>> allJob in m_AllJobList)
			{
				if (!(allJob.Key <= currentGameTime))
				{
					break;
				}
				m_NeedExecuteTimeList.Add(allJob.Key);
				foreach (Action item in allJob.Value)
				{
					try
					{
						item?.Invoke();
					}
					catch (Exception ex)
					{
						Debug.LogErrorFormat("[BaseGameController] Update ex:{0}", ex);
					}
				}
				allJob.Value.Clear();
			}
			foreach (float needExecuteTime in m_NeedExecuteTimeList)
			{
				Debug.LogFormat("[BaseGameController] RemoveJob, secondsDelayed:{0}, count:{1}", needExecuteTime, m_AllJobList.Count);
				m_AllJobList.Remove(needExecuteTime);
			}
			m_NeedExecuteTimeList.Clear();
		}
		for (int j = 0; j < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; j++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[j];
			if (mainController != null && mainController.clientId == "AiClientId")
			{
				mainController.readyToPlay = true;
			}
		}
		for (int k = 0; k < m_NewAddedMainControllerListForSkinSource.Count; k++)
		{
			MainController mainController2 = m_NewAddedMainControllerListForSkinSource[k];
			if (!(mainController2 != null) || !(mainController2.gamerInfo != null) || !(SingletonMonoBehaviour<MapsLoopController>.singleton != null))
			{
				continue;
			}
			if (!SingletonMonoBehaviour<MapsLoopController>.singleton.isSkipLobby)
			{
				mainController2.skinSource = AccountInfoInGame.SkinSourceType.NewSkin;
			}
			else if (SingletonMonoBehaviour<MapsLoopController>.singleton.alrealdyHasSkinGamerInfoSet.Contains(mainController2.gamerInfo))
			{
				if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.TeleportCharacters)
				{
					mainController2.skinSource = AccountInfoInGame.SkinSourceType.OldSkin;
				}
			}
			else
			{
				mainController2.skinSource = AccountInfoInGame.SkinSourceType.NewSkin;
			}
			m_NewAddedMainControllerListForSkinSource.Remove(mainController2);
			k--;
		}
		if (m_CurrentRoundState != m_LastRoundState)
		{
			OnRoundStateChangedImpl(m_CurrentRoundState);
			m_LastRoundState = m_CurrentRoundState;
		}
		if (m_CurrentGameState != m_LastGameState)
		{
			OnGameStateChangedImpl(m_CurrentGameState);
			m_LastGameState = m_CurrentGameState;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Unknown)
		{
			bool flag = SingletonMonoBehaviour<CharacterListManager>.singleton.allObserverList.Count > 0;
			if (!flag)
			{
				for (int l = 0; l < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; l++)
				{
					MainController mainController3 = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[l];
					if (mainController3 != null && !string.IsNullOrEmpty(mainController3.clientId) && mainController3.clientId != "AiClientId")
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			if (SingletonMonoBehaviour<MapsLoopController>.singleton != null && SingletonMonoBehaviour<MapsLoopController>.singleton.isSkipLobby)
			{
				m_FirstCharacterGeneratedTime += Time.unscaledDeltaTime;
				if ((float)SingletonMonoBehaviour<MapsLoopController>.singleton.alrealdyHasSkinGamerInfoSet.Count == m_AlreadyHasSkinGamerCreatedCount || m_FirstCharacterGeneratedTime >= 30f)
				{
					SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.TeleportCharacters;
					for (int m = 0; m < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; m++)
					{
						MainController mainController4 = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[m];
						if (mainController4 != null && mainController4.gamerInfo != null && SingletonMonoBehaviour<MapsLoopController>.singleton.alrealdyHasSkinGamerInfoSet.Contains(mainController4.gamerInfo))
						{
							mainController4.skinSource = AccountInfoInGame.SkinSourceType.OldSkin;
						}
					}
				}
				for (int n = 0; n < m_NewAddedMainControllerList.Count; n++)
				{
					MainController mainController5 = m_NewAddedMainControllerList[n];
					if (mainController5 != null && mainController5.gamerInfo != null && !string.IsNullOrEmpty(mainController5.gamerInfo.skinName) && SingletonMonoBehaviour<MapsLoopController>.singleton.alrealdyHasSkinGamerInfoSet.Contains(mainController5.gamerInfo))
					{
						m_AlreadyHasSkinGamerCreatedCount += 1f;
						mainController5.readyToPlay = true;
						mainController5.isInMainLobby = true;
						m_NewAddedMainControllerList.RemoveAt(n);
						n--;
					}
				}
			}
			else
			{
				SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.CountingDown30;
			}
		}
		else if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.CountingDown30)
		{
			cdForReadyToPlay -= Time.unscaledDeltaTime;
			if (cdForReadyToPlay <= (float)cdForCouldReadyDefault)
			{
				SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.CountingDown15;
			}
			if (isAllCharacterReadyToPlayDelegate())
			{
				SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.CountingDown5;
			}
		}
		else if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.CountingDown15)
		{
			cdForReadyToPlay -= Time.unscaledDeltaTime;
			if (cdForReadyToPlay <= (float)cdSecondsToStartGame)
			{
				foreach (MainController mainLobbyCharacter in mainLobbyCharacters)
				{
					if (mainLobbyCharacter != null)
					{
						mainLobbyCharacter.readyToPlay = true;
					}
				}
			}
			if (IsAllMainLobbyCharacterReadyToPlay())
			{
				SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.CountingDown5;
			}
		}
		else if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting && (SingletonMonoBehaviour<StaticGameInfo>.singleton.trainAgentType == StaticGameInfo.TrainAgentType.Unknown || SingletonMonoBehaviour<StaticGameInfo>.singleton.trainAgentType == StaticGameInfo.TrainAgentType.InferenceOnly) && gameTimeCountingDown > 0f)
		{
			gameTimeCountingDown -= Time.unscaledDeltaTime;
			if (gameTimeCountingDown <= 0f)
			{
				gameTimeCountingDown = 0f;
				GameTimeCountingDownFinished();
			}
		}
	}

	private void LateUpdate()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
		{
			gameTimePassed += Time.unscaledDeltaTime;
		}
	}

	protected override void OnDestroy()
	{
		Debug.LogFormat("[BaseGameController] OnDestroy");
		base.OnDestroy();
		m_NeedExecuteTimeList.Clear();
		m_AllJobList.Clear();
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterCallback(this);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		if (SingletonMonoBehaviour<CharacterSpawner>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterSpawner>.singleton.RemovePlayerCallback(this);
		}
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ReadyToPlay, this);
	}

	public virtual void OnAllAdditiveSceneLoaded()
	{
		SingletonMonoBehaviour<GameControllerUtility>.singleton.InvokeAdditiveSceneLoadDoneCallbackses();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.WarmUpShaders();
		isAdditiveSceneLoaded = true;
	}

	public void Sleep()
	{
		isSleeping = true;
	}

	public void WakeUp()
	{
		isSleeping = false;
	}

	public void AddJob(float secondsDelayed, Action job)
	{
		List<Action> value = null;
		float num = currentGameTime + secondsDelayed;
		if (!m_NewJobList.TryGetValue(num, out value))
		{
			value = new List<Action>();
			m_NewJobList.Add(num, value);
		}
		value.Add(job);
		Debug.LogFormat("[BaseGameController] AddJob, time:{0}, jobCount:{1}", num, value.Count);
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterAdded(MainController mainController)
	{
		OnCharacterAddedImpl(mainController);
		mainController.AddAboutToDestroyCallback(this);
		m_NewAddedMainControllerList.Add(mainController);
		m_NewAddedMainControllerListForSkinSource.Add(mainController);
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterRemoved(MainController mainController)
	{
		OnCharacterRemovedImpl(mainController);
		mainController.RemoveAboutToDestroyCallback(this);
		m_NewAddedMainControllerList.Remove(mainController);
		m_NewAddedMainControllerListForSkinSource.Remove(mainController);
	}

	protected void StartGame()
	{
		AddJob(cdSecondsToStartGame, delegate
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.TeleportCharacters;
			BeginFallOff();
		});
	}

	private Vector3 GetNextAllocatePositionForMainController(MainController mainController)
	{
		Vector3 result = Vector3.zero;
		if (mainController != null)
		{
			result = ((!SingletonMonoBehaviour<StaticGameInfo>.singleton.isTeamMode) ? GetNextAllocatePositionForSoloMode() : GetNextAllocatePositionForTeamMode(mainController.teamName));
		}
		return result;
	}

	private Vector3 GetNextAllocatePositionForSoloMode()
	{
		if (m_CurrentIndexForSoloMode >= soloModeSpawnPoints.Length)
		{
			m_CurrentIndexForSoloMode = 0;
		}
		Vector3 position = soloModeSpawnPoints[m_CurrentIndexForSoloMode].transform.position;
		m_CurrentIndexForSoloMode++;
		return position;
	}

	private Vector3 GetNextAllocatePositionForTeamMode(string teamName)
	{
		Vector3 result = Vector3.zero;
		if (teamName == "Team1")
		{
			if (m_CurrentIndexForTeam1 >= teamModeSpawnPointsDic["Team1"].Length)
			{
				m_CurrentIndexForTeam1 = 0;
			}
			result = teamModeSpawnPointsDic["Team1"][m_CurrentIndexForTeam1].transform.position;
			m_CurrentIndexForTeam1++;
		}
		else if (teamName == "Team2")
		{
			if (m_CurrentIndexForTeam2 >= teamModeSpawnPointsDic["Team2"].Length)
			{
				m_CurrentIndexForTeam2 = 0;
			}
			result = teamModeSpawnPointsDic["Team2"][m_CurrentIndexForTeam2].transform.position;
			m_CurrentIndexForTeam2++;
		}
		else
		{
			Debug.LogErrorFormat("mainController teamName:{0} error", teamName);
		}
		return result;
	}

	public virtual Vector3 AllocatePlayersPosition(MainController mainController)
	{
		Vector3 vector = Vector3.zero;
		if (mainController != null)
		{
			mainController.DisableInput();
			mainController.SetNegateStun(NegateStunState.NegateStunWhenTeleport, isNegateStun: true);
			mainController.ForceCharacterGrabbingMeToUngrab();
			mainController.RemoveAllProjectileOnThisCharacter();
			vector = GetNextAllocatePositionForMainController(mainController) + new Vector3(0f, SingletonMonoBehaviour<StaticGameInfo>.singleton.characterSpawnHeight, 0f);
			mainController.ResetPosition(vector);
			Debug.LogFormat("[BaseGameController] AllocatePlayersPosition mainController:{0}, newPos:{1}", mainController, vector);
		}
		return vector;
	}

	protected void BeginFallOff()
	{
		foreach (MainController allPlayers in SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList)
		{
			if (allPlayers.readyToPlay)
			{
				allPlayers.SetInvincible(InvincibleState.InvincibleAfterResetPosition, isInvincible: true);
				allPlayers.SetNegateStun(NegateStunState.NegateStunWhenTeleport, isNegateStun: true);
			}
		}
	}

	public virtual void OnCharacterConnected(MainController mainController)
	{
		if (mainController != null)
		{
			mainController.SetInvincible(InvincibleState.InvincibleAfterResetPosition, isInvincible: true);
			mainController.SetNegateStun(NegateStunState.NegateStunWhenTeleport, isNegateStun: true);
		}
		mainController.AddPlayerCallbacks(this);
	}

	public MatchResult GetPlayerResult(MainController mainController)
	{
		if (mainController.teamIndex == winnerTeamIndex)
		{
			return MatchResult.Win;
		}
		return MatchResult.Fail;
	}

	protected virtual void OnCharacterAddedImpl(MainController mainController)
	{
		mainController.AddReadyToPlayChangedCallback(this);
		mainController.AddKillNumberChangedCallback(this);
		mainController.AddDeathNumberChangedCallback(this);
	}

	protected virtual void OnCharacterRemovedImpl(MainController mainController)
	{
		mainController.RemoveReadyToPlayChangedCallback(this);
		mainController.RemoveKillNumberChangedCallback(this);
		mainController.RemoveDeathNumberChangedCallback(this);
		if (m_DeadPlayerListInLastFrame.Contains(mainController))
		{
			m_DeadPlayerListInLastFrame.Remove(mainController);
		}
	}

	protected void RestartGame()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.WinnerGenerated)
		{
			return;
		}
		SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.WinnerGenerated;
		SingletonMonoBehaviour<PlayStatistics>.singleton.OnGameOver();
		float startEndingAfterWinnerGenerated = m_StartEndingAfterWinnerGenerated;
		AddJob(startEndingAfterWinnerGenerated, delegate
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.EndRound();
			SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.Ending;
			SingletonMonoBehaviour<CharacterListManager>.singleton.FreezeAllAi(freeze: true);
			for (int n = 0; n < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; n++)
			{
				MainController mainController5 = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[n];
				if (mainController5 != null)
				{
					mainController5.ForceUnfrozen();
				}
			}
		});
		AddJob(startEndingAfterWinnerGenerated + 3f, delegate
		{
			Debug.Log("[BaseGameController] transfer all character to score board");
			isTeleportToScoreBoard = true;
			for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
			{
				MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
				mainController.SetNegateStun(NegateStunState.NegateStunWhenTeleport, isNegateStun: true);
				mainController.ComeBackToLife();
				mainController.EnableInput();
				mainController.ForceUngrabAll();
				mainController.ForceCharacterGrabbingMeToUngrab();
				mainController.maxPowerMultiByDrinkDuration = 0f;
			}
			List<MainController> list = new List<MainController>();
			List<MainController> list2 = new List<MainController>();
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.DeathMatchSolo)
			{
				int victoryPlayerNum = GlobalVariables.GetVictoryPlayerNum(SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count);
				for (int j = 0; j < SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore.Count; j++)
				{
					CharacterScoreDataForSort characterScoreDataForSort = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore[j];
					if (characterScoreDataForSort.mainController != null)
					{
						if (j < victoryPlayerNum)
						{
							list.Add(characterScoreDataForSort.mainController);
						}
						else
						{
							list2.Add(characterScoreDataForSort.mainController);
						}
					}
				}
			}
			else
			{
				for (int k = 0; k < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; k++)
				{
					MainController mainController2 = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[k];
					if (mainController2.teamIndex != 0 && mainController2.teamIndex == winnerTeamIndex)
					{
						list.Add(mainController2);
					}
					else
					{
						list2.Add(mainController2);
					}
				}
			}
			Transform[] array = null;
			switch (list.Count)
			{
			case 1:
				array = SingletonMonoBehaviour<StaticGameInfo>.singleton.scoreBoard3DCollider.winnerTransform1;
				break;
			case 2:
				array = SingletonMonoBehaviour<StaticGameInfo>.singleton.scoreBoard3DCollider.winnerTransform2;
				break;
			case 3:
				array = SingletonMonoBehaviour<StaticGameInfo>.singleton.scoreBoard3DCollider.winnerTransform3;
				break;
			case 4:
				array = SingletonMonoBehaviour<StaticGameInfo>.singleton.scoreBoard3DCollider.winnerTransform4;
				break;
			}
			for (int l = 0; l < list.Count; l++)
			{
				MainController mainController3 = list[l];
				mainController3.ResetPosition(array[l].position);
				mainController3.ResetCharacterPose(Vector3.forward, Vector3.up);
			}
			for (int m = 0; m < list2.Count; m++)
			{
				MainController mainController4 = list2[m];
				if (list2.Count % 2 == 0)
				{
					mainController4.ResetPosition(SingletonMonoBehaviour<StaticGameInfo>.singleton.scoreBoard3DCollider.GetLoserPositionEven(m));
				}
				else
				{
					mainController4.ResetPosition(SingletonMonoBehaviour<StaticGameInfo>.singleton.scoreBoard3DCollider.GetLoserPositionOdd(m));
				}
				mainController4.ResetCharacterPose(Vector3.forward, Vector3.up);
			}
		});
		AddJob(startEndingAfterWinnerGenerated + 3f + 2f, delegate
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.FreezeAllAi(freeze: false);
		});
		startEndingAfterWinnerGenerated += GetEndingReloadInterval();
		AddJob(startEndingAfterWinnerGenerated, delegate
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.ReloadScene;
		});
	}

	public void EndGame(int _winnerTeamIndex)
	{
		winnerTeamIndex = _winnerTeamIndex;
		RestartGame();
	}

	public void ForceEndGame()
	{
		GetAWinner();
		RestartGame();
	}

	protected void GetAWinner()
	{
		int num = int.MinValue;
		MainController mainController = null;
		foreach (MainController allPlayers in SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList)
		{
			if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(allPlayers.teamIndex) > num)
			{
				num = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(allPlayers.teamIndex);
				mainController = allPlayers;
			}
		}
		if (mainController != null)
		{
			winnerTeamIndex = mainController.teamIndex;
		}
	}

	protected virtual void OnCharacterKillNumberChangedImpl(MainController mainController, int offset)
	{
	}

	protected virtual void OnCharacterDeathNumberChangedImpl(MainController mainController, int offset)
	{
	}

	public void SetTeamSizeBalancedDelegate(TeamSizeBalancedDelegate teamSizeBalancedDelegate)
	{
		m_TeamSizeBalancedDelegate = teamSizeBalancedDelegate;
	}

	protected void ReviveCharacter(MainController character)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.WinnerGenerated && !(character == null))
		{
			Vector3 vector = AllocatePlayersPosition(character);
			character.ResetCharacterPose(Vector3.forward, Vector3.up);
			character.ComeBackToLife();
		}
	}

	private void RequestAwardImpl()
	{
		MatchEndData matchEndData = new MatchEndData(MatchEndData.GameType.LocalGame);
		int num = 0;
		int killCount = 0;
		int deathCount = 0;
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count > 0)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0];
			num = mainController.teamIndex;
			killCount = mainController.killNumber;
			deathCount = mainController.deathNumber;
		}
		matchEndData.playerId = AccountManager.singleton.accountInfo.id;
		matchEndData.battleTime = (long)(currentGameTime / 60f);
		matchEndData.killCount = killCount;
		matchEndData.deathCount = deathCount;
		matchEndData.consecutiveMatch = SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex > 2;
		GlobalVariables.GameModeTeamType gameModeTeamType = HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType);
		if (gameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			int victoryPlayerNum = GlobalVariables.GetVictoryPlayerNum(SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count);
			int teamRank = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(num);
			matchEndData.win = teamRank <= victoryPlayerNum;
			matchEndData.firstPlace = teamRank == 1;
			matchEndData.secondPlace = teamRank == 2;
			matchEndData.thirdPlace = teamRank == 3;
		}
		else
		{
			matchEndData.win = num == winnerTeamIndex;
		}
		Debug.LogFormat("[BaseGameController] RequestAwardImpl matchEndData:{0}", matchEndData);
		AutoCreateSingleton<PlayerBasicDataManager>.singleton.SubmitMatchEnd(matchEndData, delegate(bool requestSuccess)
		{
			Debug.LogFormat("[BaseGameController] SubmitMatchEnd requestSuccess:{0}", requestSuccess);
		});
	}

	public static void InvokeTeamSizeBalancedCallback()
	{
		SingletonMonoBehaviour<GameControllerUtility>.singleton.InvokeTeamSizeBalancedCallback();
	}

	private static bool IsAllCharacterReadyToPlay()
	{
		return SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.All((MainController mainController) => mainController.readyToPlay);
	}

	private bool IsAllMainLobbyCharacterReadyToPlay()
	{
		return mainLobbyCharacters != null && mainLobbyCharacters.All((MainController mainController) => mainController == null || mainController.readyToPlay);
	}

	private void OnCountingDown15Impl()
	{
		mainLobbyCharacters = new List<MainController>();
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController item = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			mainLobbyCharacters.Add(item);
		}
		Debug.LogFormat("[BaseGameController] mainLobbyCharacters.Count:{0}", mainLobbyCharacters.Count);
	}

	private void OnCountingDown5Impl()
	{
		StartGame();
	}

	protected virtual void OnTelesportCharactersImpl()
	{
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			if (mainController.isInMainLobby)
			{
				AllocatePlayersPosition(mainController);
				mainController.isInGame = true;
				mainController.isPlaying = true;
			}
		}
		m_CountingForEnableManipulateCharacter = true;
		m_CurrentTimeForEnableManipulateCharacter = 0f;
		m_DisableManipulateCharacterDuration = 3f;
		isWaitForGoToManipulateCharacter = true;
	}

	private void OnWinnerGeneratedImpl()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode)
		{
			requestAwardAction?.Invoke();
		}
	}

	private void OnEndingImpl()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		string nextSceneName = SingletonMonoBehaviour<MapsLoopController>.singleton.GetNextSceneName();
		if (string.IsNullOrEmpty(nextSceneName) || !SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.teamSizeBalancing)
		{
			return;
		}
		GlobalVariables.GameModeTeamType gameModeTeamType = HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		if (gameModeTeamType != GlobalVariables.GameModeTeamType.Team && gameModeTeamType != GlobalVariables.GameModeTeamType.Random)
		{
			return;
		}
		List<GamerInfo> list = new List<GamerInfo>();
		List<GamerInfo> list2 = new List<GamerInfo>();
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo2 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			if (gamerInfo2.indexInRoom > 0 && gamerInfo2.indexInRoom <= 8)
			{
				if (gamerInfo2.teamIndex % 2 == 1)
				{
					list.Add(gamerInfo2);
				}
				else if (gamerInfo2.teamIndex % 2 == 0)
				{
					list2.Add(gamerInfo2);
				}
			}
		}
		if (Mathf.Abs(list.Count - list2.Count) < 2)
		{
			return;
		}
		GamerInfo gamerInfo = null;
		int newIndexInRoom = 0;
		if (list.Count > list2.Count)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			gamerInfo = list[index];
			newIndexInRoom = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetValidIndexInRoom(isPlayer: true, 2);
		}
		else
		{
			int index2 = UnityEngine.Random.Range(0, list2.Count);
			gamerInfo = list2[index2];
			newIndexInRoom = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetValidIndexInRoom(isPlayer: true, 1);
		}
		if (newIndexInRoom > 0)
		{
			AddJob(GetEndingReloadInterval() - 8f, delegate
			{
				m_TeamSizeBalancedDelegate?.Invoke();
				gamerInfo.indexInRoom = newIndexInRoom;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
			});
		}
	}

	private static void InitScoreBoardItemDataList(List<ScoreBoardRoot.ScoreBoardItemData> scoreBoardItemDataList, List<CharacterScoreDataForSort> sortedListByCharacterScore)
	{
		scoreBoardItemDataList.Clear();
		for (int i = 0; i < sortedListByCharacterScore.Count; i++)
		{
			CharacterScoreDataForSort characterScoreDataForSort = sortedListByCharacterScore[i];
			if (characterScoreDataForSort != null && !(characterScoreDataForSort.mainController == null))
			{
				scoreBoardItemDataList.Add(new ScoreBoardRoot.ScoreBoardItemData(characterScoreDataForSort.mainController));
			}
		}
	}

	private static void OnReloadSceneImpl()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton.reloadSceneCallbackses.Count > 0)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.InvokeReloadSceneCallbackses();
		}
		else
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default);
		}
	}

	private void ShowCrown(int teamIndex)
	{
		if (teamIndex == 0)
		{
			return;
		}
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController2 = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			if (mainController2 != null && mainController2.teamIndex == teamIndex && (mainController2.isInGame || isTeleportToScoreBoard) && !m_CrownDataDic.ContainsKey(mainController2))
			{
				m_CrownDataDic.Add(mainController2, value: false);
			}
		}
		foreach (KeyValuePair<MainController, bool> item in m_CrownDataDic)
		{
			if (item.Key != null && !item.Value)
			{
				GameObject gameObject = item.Key.transform.Find("GreenHip").gameObject;
				Vector3 position = gameObject.transform.position;
				Vector3 vector = new Vector3(0f, 1.8f, 0f);
				GameObject gameObject2 = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransform("crown", "Crown", position + vector, Quaternion.identity);
				TargetFollower targetFollower = gameObject2.AddComponent<TargetFollower>();
				targetFollower.target = gameObject;
				targetFollower.posOffset = vector;
				m_CrownDataTempSet.Add(item.Key);
			}
		}
		foreach (MainController item2 in m_CrownDataTempSet.Where((MainController mainController) => m_CrownDataDic.ContainsKey(mainController)))
		{
			m_CrownDataDic[item2] = true;
		}
		m_CrownDataTempSet.Clear();
	}

	private IEnumerator ShowLoadingSceneDelayed()
	{
		yield return new WaitForSecondsRealtime(startReloadSceneAfterEnding + SingletonMonoBehaviour<UiAnimationConfig>.singleton.showScoreboardDelay + SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundInTweenTime + SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundOutTweenTime - 1f);
		SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName);
	}

	private void OnRoundStateChangedImpl(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			gameTimeCountingDown = gameTimeDefault;
		}
	}

	private void OnGameStateChangedImpl(GameStateManager.GameState gameState)
	{
		switch (gameState)
		{
		case GameStateManager.GameState.CountingDown15:
			OnCountingDown15Impl();
			break;
		case GameStateManager.GameState.CountingDown5:
			OnCountingDown5Impl();
			break;
		case GameStateManager.GameState.WinnerGenerated:
			OnWinnerGeneratedImpl();
			break;
		case GameStateManager.GameState.Ending:
			OnEndingImpl();
			break;
		case GameStateManager.GameState.ReloadScene:
			OnReloadSceneImpl();
			break;
		case GameStateManager.GameState.TeleportCharacters:
		case GameStateManager.GameState.Ongoing:
			break;
		}
	}

	protected virtual void GameTimeCountingDownFinished()
	{
	}

	protected void MakeDeadPlayerDisappear(MainController mainController)
	{
		if (!(mainController == null) && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.WinnerGenerated)
		{
			Debug.LogFormat("[BaseGameController] MakeDeadPlayerDisappear mainController:{0}", mainController);
			mainController.ForceCharacterGrabbingMeToUngrab();
			mainController.RemoveAllProjectileOnThisCharacter();
			mainController.ResetPosition(waitingZonePosition);
		}
	}

	private IEnumerator AllocatePlayerPositionDelay(MainController mainController)
	{
		yield return new WaitUntil(() => SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ongoing);
		yield return new WaitForSeconds(cdSecondsToStartGame);
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			mainController.isInGame = true;
			OnCharacterJoined(mainController);
		}
	}

	protected virtual void OnCharacterJoined(MainController mainController)
	{
		mainController.isPlaying = true;
		AllocatePlayersPosition(mainController);
	}

	public void ProcessSceneBeforeLoadLobby()
	{
		string text = SceneManager.GetActiveScene().name;
		if (text == "BrokenArrow")
		{
			m_OverCloud = UnityEngine.Object.FindObjectOfType<OverCloud>();
			if (m_OverCloud != null)
			{
				m_OverCloud.gameObject.SetActive(value: false);
			}
		}
	}

	public void ProcessSceneWhenFullBlack()
	{
		string text = SceneManager.GetActiveScene().name;
		if (text == "BrokenArrow" && m_OverCloud != null)
		{
			m_OverCloud.gameObject.SetActive(value: true);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		m_CurrentRoundState = roundState;
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		m_CurrentGameState = gameState;
		if (m_CurrentGameState >= GameStateManager.GameState.Ongoing)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.EnableReplay();
			gameTimePassed = 0f;
		}
		else
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.DisableReplay();
		}
		if (gameState == GameStateManager.GameState.Ending)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.SetScoreBoardColliderActive(active: true);
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransform("CashSpawner", "CashSpawner", new Vector3(20f, 95f, -5f), Quaternion.identity);
			}
			if (showLoadingSceneAfterEnding)
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator = ShowLoadingSceneDelayed();
				SingletonMonoBehaviour<CoroutineManager>.singleton.StartCoroutine(SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator);
			}
			InitScoreBoardItemDataList(scoreBoardItemDataListSolo, SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore);
			InitScoreBoardItemDataList(scoreBoardItemDataListTeam1, SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam1);
			InitScoreBoardItemDataList(scoreBoardItemDataListTeam2, SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam2);
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			if (m_CurrentGameState == GameStateManager.GameState.Ongoing)
			{
				SingletonMonoBehaviour<PlayStatistics>.singleton.SetIsInLocalGame(inGame: true);
			}
			else
			{
				SingletonMonoBehaviour<PlayStatistics>.singleton.SetIsInLocalGame(inGame: false);
				if (m_CurrentGameState == GameStateManager.GameState.WinnerGenerated)
				{
					SingletonMonoBehaviour<PlayStatistics>.singleton.LocalGameOver();
				}
			}
		}
		if (!isDisabled)
		{
			if (gameState == GameStateManager.GameState.TeleportCharacters)
			{
				OnTelesportCharactersImpl();
			}
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		if (!isSleeping && !m_DeadPlayerListInLastFrame.Contains(mainController))
		{
			m_DeadPlayerListInLastFrame.Add(mainController);
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
	}

	void CharacterSpawner.IPlayerCallbacks.OnCharacterConnected(MainController mainController)
	{
		OnCharacterConnected(mainController);
	}

	void MainController.IReadyToPlayChangedCallbacks.OnReadyToPlayChanged(MainController mainController, bool readyToPlay)
	{
		if (!m_IsDisabled && readyToPlay && !mainController.isInMainLobby)
		{
			Debug.LogFormat("[BaseGameController] MoveToWaitingZoneDelay mainController:{0}", mainController);
			StartCoroutine(AllocatePlayerPositionDelay(mainController));
		}
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		if (eventId == ServerEventId.ReadyToPlay)
		{
			bool boolParam = eventTemplate.GetBoolParam(0);
			int intParam = eventTemplate.GetIntParam(0);
			bool boolParam2 = eventTemplate.GetBoolParam(1);
			Debug.LogFormat("[BaseGameController] ServerEventId.ReadyToPlay readyToPlay: {0}, localIndex: {1}, isAllReady: {2}", boolParam, intParam, boolParam2);
			SetPlayerReadyToPlayState("LocalClientId", boolParam, intParam, boolParam2);
		}
	}

	void MainController.IKillNumberChangedCallbacks.OnKillNumberChanged(MainController mainController, int oriKillNumber, int newKillNumber)
	{
		if (!m_IsDisabled)
		{
			OnCharacterKillNumberChangedImpl(mainController, newKillNumber - oriKillNumber);
		}
	}

	void MainController.IDeathNumberChangedCallback.OnDeathNumberChanged(MainController mainController, int oriDeathNumber, int newDeathNumber)
	{
		if (!m_IsDisabled)
		{
			OnCharacterDeathNumberChangedImpl(mainController, newDeathNumber - oriDeathNumber);
		}
	}

	void MainController.IAboutToDestroyCallbacks.OnAboutToDestroy(MainController mainController)
	{
		if (mainController != null)
		{
			mainController.InstantKill();
			m_AboutToDestroyMainControllerSet.Add(mainController);
		}
	}

	public float GetEndingReloadInterval()
	{
		return startReloadSceneAfterEnding + SingletonMonoBehaviour<UiAnimationConfig>.singleton.showScoreboardDelay + SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundInTweenTime + SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundOutTweenTime;
	}
}
