using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ConfigData;
using DG.Tweening;
using I2.Loc;
using Network;
using Network.Account;
using Network.OrchestratorAgent;
using TranslucentUI;
using Ui;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class StaticGameInfo : SingletonMonoBehaviour<StaticGameInfo>
{
	public enum ApplicationType
	{
		Unknown,
		Server,
		Client
	}

	public enum Region
	{
		Unknown,
		Cn,
		CnWest,
		Na,
		Sa,
		As,
		Eu
	}

	public enum Stage
	{
		Dev,
		Test,
		Product
	}

	public enum MoveRangeType
	{
		None,
		Team1,
		Team2,
		AllCharacter,
		Spectator
	}

	public enum EnterRoomType
	{
		CREATING,
		JOINING,
		MATCHING
	}

	public interface IAccountSetGameModeTypeChangedCallbacks
	{
		void OnAccountSetGameModeTypeChanged(GlobalVariables.GameModeType oriModeType, GlobalVariables.GameModeType gameModeType);
	}

	public interface ICurrentMapIndexChangedCallbacks
	{
		void OnCurrentMapIndexChanged(int index);
	}

	public interface ICurrentMapGameModeTypeChangedCallbacks
	{
		void OnCurrentMapGameModeTypeChanged(GlobalVariables.GameModeType oriModeType, GlobalVariables.GameModeType gameModeType);
	}

	public interface ICurrentMapGameModeTeamTypeChangedCallbacks
	{
		void OnCurrentMapGameModeTeamTypeChanged(GlobalVariables.GameModeTeamType gameModeTeamType);
	}

	public interface IRoomSeatsStateChangedCallbacks
	{
		void OnRoomSeatsStateChanged(RoomSeatsState roomSeatsState);
	}

	public interface IEnterRoomTipChangedCallbacks
	{
		void OnEnterRoomTipChanged(bool show);
	}

	public interface IApplicationTypeChangedCallback
	{
		void OnApplicationTypeChanged(ApplicationType applicationType);
	}

	public enum ShowHallSceneMode
	{
		Default,
		RoomList
	}

	public enum TrainAgentType
	{
		Unknown,
		Training,
		InferenceOnly,
		Heuristic,
		Demonstration
	}

	private Region m_Region;

	private bool m_WillLoadUiSceneAtAnimEnd;

	private HashSet<IAccountSetGameModeTypeChangedCallbacks> m_AccountSetGameModeTypeChangedCallbackses = new HashSet<IAccountSetGameModeTypeChangedCallbacks>();

	private HashSet<ICurrentMapIndexChangedCallbacks> m_CurrentMapIndexChangedCallbackses = new HashSet<ICurrentMapIndexChangedCallbacks>();

	private HashSet<ICurrentMapGameModeTypeChangedCallbacks> m_CurrentMapGameModeTypeChangedCallbackses = new HashSet<ICurrentMapGameModeTypeChangedCallbacks>();

	private HashSet<ICurrentMapGameModeTeamTypeChangedCallbacks> m_CurrentMapGameModeTeamTypeChangedCallbackses = new HashSet<ICurrentMapGameModeTeamTypeChangedCallbacks>();

	private HashSet<IRoomSeatsStateChangedCallbacks> m_RoomSeatsStateChangedCallbackses = new HashSet<IRoomSeatsStateChangedCallbacks>();

	private HashSet<IEnterRoomTipChangedCallbacks> m_EnterRoomTipChangedCallbackses = new HashSet<IEnterRoomTipChangedCallbacks>();

	private HashSet<IApplicationTypeChangedCallback> m_ApplicationTypeChangedCallbacks = new HashSet<IApplicationTypeChangedCallback>();

	private string m_SelfClientId = "LocalClientId";

	private ApplicationType m_ApplicationType = ApplicationType.Unknown;

	public bool isWanValid = true;

	private bool m_IsLocalGameMode;

	public IEnumerator waitAndShowLoadingUiIEnumerator;

	public bool isWanDebugMode = false;

	public bool isLanMode = false;

	private string[] m_SessionId = new string[4];

	private int[] m_AfkTimeInt = new int[4];

	private Camera m_CurrentBlurCamera;

	[HideInInspector]
	public Dictionary<GameObject, BlurInfoData> allBlurInfoData = new Dictionary<GameObject, BlurInfoData>();

	private TranslucentUICamera m_TranslucentUICamera;

	private int m_CurrentMapIndex = 0;

	private SelectableScene m_CurrentSelectableScene;

	private GlobalVariables.GameModeType m_CurrentMapGameModeType = GlobalVariables.GameModeType.Unknown;

	private GlobalVariables.GameModeTeamType m_CurrentGameModeTeamType = GlobalVariables.GameModeTeamType.Unknown;

	private GlobalVariables.GameModeType m_AccountSetGameModeType = GlobalVariables.GameModeType.Unknown;

	public int modeForCtf = 0;

	public float characterSpawnHeight;

	public RoomInfo currentRoomInfo = new RoomInfo();

	private BoneTransformUpdaterSyncModeSetter m_BoneTransformUpdaterSyncModeSetter;

	public StatusCode clientDisconnectStatusCode = StatusCode.Unknown;

	public int lastServerPort;

	public bool isLanConnection = false;

	private string m_PasswordHash;

	private RoomSeatsState m_RoomSeatsState;

	public List<WaitingCharacter> allWaitingCharacterReserved = new List<WaitingCharacter>();

	private bool m_SystemTimeChecked = false;

	private EnterRoomTip m_EnterRoomTip;

	public Dictionary<int, GameObject> boltEntityRendererParentDic = new Dictionary<int, GameObject>();

	public ShaderVariantCollection shaderVariantCollection;

	private const float kLogMemoryInfoPerSecond = 10f;

	private float m_LogMemoryInfoTime = 0f;

	public bool showIsOfflineMessageBox = false;

	public bool showLoadingTooLongMessageBox = false;

	private string m_AnotherRoomId = string.Empty;

	private string m_PreviousSessionId = string.Empty;

	private bool m_IsCheckingInRoom = false;

	private float m_MarkCoverBlankSlotNeedUpdateTime = 0f;

	private bool m_IsCoverBlankSlotNeedUpdate = false;

	private GreenPhysicsAndBehaviourManager m_GreenPhysicsAndBehaviourManager;

	public EnterRoomType enterRoomType { get; set; }

	public Region region
	{
		get
		{
			return m_Region;
		}
		set
		{
			m_Region = value;
		}
	}

	public Stage stage { get; set; }

	public bool willLoadUiSceneAtAnimEnd
	{
		get
		{
			return m_WillLoadUiSceneAtAnimEnd;
		}
		set
		{
			m_WillLoadUiSceneAtAnimEnd = value;
			Debug.LogFormat("[StaticGameInfo] m_WillLoadUiSceneAtAnimEnd: {0}", m_WillLoadUiSceneAtAnimEnd);
		}
	}

	public string selfClientId
	{
		get
		{
			return m_SelfClientId;
		}
		set
		{
			if (m_SelfClientId != value)
			{
				m_SelfClientId = value;
			}
		}
	}

	public ApplicationType applicationType
	{
		get
		{
			return m_ApplicationType;
		}
		set
		{
			if (m_ApplicationType != 0)
			{
				Debug.LogFormat("[StaticGameInfo] applicationType has already set to:{0}", m_ApplicationType);
			}
			else
			{
				if (m_ApplicationType == value)
				{
					return;
				}
				m_ApplicationType = value;
				Debug.Log($"[StaticGameInfo] applicationType:{m_ApplicationType}");
				if (m_ApplicationType == ApplicationType.Server)
				{
					ServerManager.Init();
				}
				else
				{
					ClientManager.Init();
				}
				foreach (IApplicationTypeChangedCallback applicationTypeChangedCallback in m_ApplicationTypeChangedCallbacks)
				{
					applicationTypeChangedCallback.OnApplicationTypeChanged(m_ApplicationType);
				}
			}
		}
	}

	public ShowHallSceneMode showHallSceneMode { get; set; }

	public bool isOfflineMode { get; set; }

	public bool isLocalTestMode { get; set; }

	public bool isTutorialMode { get; set; }

	public bool isSupportReplay { get; set; }

	public bool isLocalGameMode
	{
		get
		{
			return m_IsLocalGameMode;
		}
		set
		{
			if (m_IsLocalGameMode != value)
			{
				m_IsLocalGameMode = value;
				Debug.LogFormat("[StaticGameInfo] new isLocalGameMode:{0}", m_IsLocalGameMode);
			}
		}
	}

	public bool printWeaponImpact { get; set; }

	public bool printWeaponProcess { get; set; }

	public ScoreBoard3DCollider scoreBoard3DCollider { get; set; }

	public string accountId { get; set; }

	public string[] sessionId => m_SessionId;

	public int[] afkTimeInt => m_AfkTimeInt;

	public bool isTeamMode => currentMapGameModeType == GlobalVariables.GameModeType.CaptureTheFlagTeamMode || currentMapGameModeType == GlobalVariables.GameModeType.DeathMatchTeamMode;

	public Camera currentBlurCamera
	{
		get
		{
			return m_CurrentBlurCamera;
		}
		set
		{
			if (!(m_CurrentBlurCamera != value))
			{
				return;
			}
			if (m_CurrentBlurCamera != null)
			{
				TranslucentUICamera component = m_CurrentBlurCamera.GetComponent<TranslucentUICamera>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
			m_CurrentBlurCamera = value;
			if (m_CurrentBlurCamera == null)
			{
				this.translucentUICamera = null;
				return;
			}
			TranslucentUICamera translucentUICamera = m_CurrentBlurCamera.GetComponent<TranslucentUICamera>();
			if (translucentUICamera == null)
			{
				translucentUICamera = m_CurrentBlurCamera.gameObject.AddComponent<TranslucentUICamera>();
			}
			this.translucentUICamera = translucentUICamera;
		}
	}

	private TranslucentUICamera translucentUICamera
	{
		get
		{
			return m_TranslucentUICamera;
		}
		set
		{
			if (m_TranslucentUICamera != value)
			{
				m_TranslucentUICamera = value;
				UpdateCameraBlurValue();
			}
		}
	}

	private bool translucentEnabled
	{
		get
		{
			return m_TranslucentUICamera != null && m_TranslucentUICamera.enabled;
		}
		set
		{
			if (m_TranslucentUICamera != null && m_TranslucentUICamera.enabled != value)
			{
				m_TranslucentUICamera.enabled = value;
				if (SingletonMonoBehaviour<SoundManager>.singleton != null)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.ShowMenuSnapshot(value);
				}
			}
		}
	}

	public int currentMapIndex
	{
		get
		{
			return m_CurrentMapIndex;
		}
		set
		{
			if (m_CurrentMapIndex == value)
			{
				return;
			}
			m_CurrentMapIndex = value;
			Debug.LogFormat("[StaticGameInfo] new currentMapIndex:{0}", m_CurrentMapIndex);
			foreach (ICurrentMapIndexChangedCallbacks currentMapIndexChangedCallbackse in m_CurrentMapIndexChangedCallbackses)
			{
				currentMapIndexChangedCallbackse.OnCurrentMapIndexChanged(m_CurrentMapIndex);
			}
			currentSelectableScene = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetSelectableSceneBy(m_CurrentMapIndex);
		}
	}

	public SelectableScene currentSelectableScene
	{
		get
		{
			return m_CurrentSelectableScene;
		}
		set
		{
			if (m_CurrentSelectableScene != value)
			{
				m_CurrentSelectableScene = value;
				if (m_CurrentSelectableScene == null)
				{
					currentMapGameModeType = GlobalVariables.GameModeType.Unknown;
				}
				else
				{
					currentMapGameModeType = (GlobalVariables.GameModeType)Enum.Parse(typeof(GlobalVariables.GameModeType), m_CurrentSelectableScene.gameModeType);
				}
			}
		}
	}

	public GlobalVariables.GameModeType currentMapGameModeType
	{
		get
		{
			return m_CurrentMapGameModeType;
		}
		private set
		{
			if (m_CurrentMapGameModeType == value)
			{
				return;
			}
			GlobalVariables.GameModeType oriModeType = m_CurrentMapGameModeType;
			m_CurrentMapGameModeType = value;
			Debug.LogFormat("[StaticGameInfo] new currentMapGameModeType:{0}", m_CurrentMapGameModeType);
			foreach (ICurrentMapGameModeTypeChangedCallbacks currentMapGameModeTypeChangedCallbackse in m_CurrentMapGameModeTypeChangedCallbackses)
			{
				currentMapGameModeTypeChangedCallbackse.OnCurrentMapGameModeTypeChanged(oriModeType, m_CurrentMapGameModeType);
			}
			currentGameModeTeamType = HelperUtil.GetGameModeTeamType(m_CurrentMapGameModeType);
		}
	}

	public GlobalVariables.GameModeTeamType currentGameModeTeamType
	{
		get
		{
			return m_CurrentGameModeTeamType;
		}
		private set
		{
			if (m_CurrentGameModeTeamType == value)
			{
				return;
			}
			m_CurrentGameModeTeamType = value;
			Debug.LogFormat("[StaticGameInfo] new currentGameModeTeamType:{0}", m_CurrentGameModeTeamType);
			foreach (ICurrentMapGameModeTeamTypeChangedCallbacks currentMapGameModeTeamTypeChangedCallbackse in m_CurrentMapGameModeTeamTypeChangedCallbackses)
			{
				currentMapGameModeTeamTypeChangedCallbackse.OnCurrentMapGameModeTeamTypeChanged(m_CurrentGameModeTeamType);
			}
		}
	}

	public GlobalVariables.GameModeType accountSetGameModeType
	{
		get
		{
			return m_AccountSetGameModeType;
		}
		set
		{
			if (m_AccountSetGameModeType == value)
			{
				return;
			}
			GlobalVariables.GameModeType oriModeType = m_AccountSetGameModeType;
			m_AccountSetGameModeType = value;
			if (m_AccountSetGameModeType != 0 && m_AccountSetGameModeType != GlobalVariables.GameModeType.RandomSolo && m_AccountSetGameModeType != GlobalVariables.GameModeType.RandomTeam)
			{
				currentMapGameModeType = m_AccountSetGameModeType;
			}
			else
			{
				currentMapGameModeType = GlobalVariables.GameModeType.Unknown;
			}
			Debug.LogFormat("[StaticGameInfo] new accountSetGameModeType:{0}", m_AccountSetGameModeType);
			foreach (IAccountSetGameModeTypeChangedCallbacks accountSetGameModeTypeChangedCallbackse in m_AccountSetGameModeTypeChangedCallbackses)
			{
				accountSetGameModeTypeChangedCallbackse.OnAccountSetGameModeTypeChanged(oriModeType, m_AccountSetGameModeType);
			}
		}
	}

	public int maxGamerNum => roomSeatsState.GetMaxGamerNum();

	public int maxCharacterNum => roomSeatsState.GetMaxCharacterNum();

	public bool isServer => BoltNetwork.isServer;

	public bool isClient => BoltNetwork.isClient;

	public int maxGamerNumInTeam1 => roomSeatsState.GetMaxCharacterNumInColumn(1);

	public int maxGamerNumInTeam2 => roomSeatsState.GetMaxCharacterNumInColumn(2);

	public int maxGamerNumInSpectator => roomSeatsState.GetMaxObserverNum();

	public string lastServerIp { get; set; }

	public bool isConnected { get; set; }

	public string passwordHash
	{
		get
		{
			return m_PasswordHash;
		}
		set
		{
			if (m_PasswordHash != value)
			{
				m_PasswordHash = value;
				Debug.LogFormat("[StaticGameInfo] new passwordHash:{0}", m_PasswordHash);
			}
		}
	}

	public RoomSeatsState roomSeatsState
	{
		get
		{
			return m_RoomSeatsState;
		}
		set
		{
			if (!(value != m_RoomSeatsState))
			{
				return;
			}
			m_RoomSeatsState = value;
			Debug.LogFormat("[StaticGameInfo] new closedSeats:{0}", m_RoomSeatsState);
			foreach (IRoomSeatsStateChangedCallbacks roomSeatsStateChangedCallbackse in m_RoomSeatsStateChangedCallbackses)
			{
				roomSeatsStateChangedCallbackse.OnRoomSeatsStateChanged(m_RoomSeatsState);
			}
		}
	}

	public bool isShowEnterRoomTip => m_EnterRoomTip != null;

	public MigrateServerInfo migrateServerInfo { get; set; }

	public UiBackground uiBackground { get; set; }

	public ScoreBoard3DBackground scoreBoard3DBackground { get; set; }

	public BaseMainMapReferences baseMainMapReferences { get; set; }

	public BaseArtSceneReferences baseArtSceneReferences { get; set; }

	public string anotherRoomId
	{
		get
		{
			return m_AnotherRoomId;
		}
		set
		{
			if (m_AnotherRoomId != value)
			{
				m_AnotherRoomId = value;
				Debug.LogFormat("[StaticGameInfo] new anotherRoomId:{0}", m_AnotherRoomId);
			}
		}
	}

	public string previousSessionId
	{
		get
		{
			return m_PreviousSessionId;
		}
		set
		{
			if (m_PreviousSessionId != value)
			{
				m_PreviousSessionId = value;
				Debug.LogFormat("[StaticGameInfo] new previousSessionId:{0}", m_PreviousSessionId);
			}
		}
	}

	public bool isGameLaunchCheckInRoomDone { get; set; }

	public bool isCheckingInRoom
	{
		get
		{
			return m_IsCheckingInRoom;
		}
		set
		{
			if (m_IsCheckingInRoom != value)
			{
				m_IsCheckingInRoom = value;
				Debug.LogFormat("[StaticGameInfo] new isCheckingInRoom:{0}", m_IsCheckingInRoom);
			}
		}
	}

	public float markCoverBlankSlotNeedUpdateTime
	{
		get
		{
			return m_MarkCoverBlankSlotNeedUpdateTime;
		}
		private set
		{
			if (m_MarkCoverBlankSlotNeedUpdateTime != value)
			{
				m_MarkCoverBlankSlotNeedUpdateTime = value;
				Debug.LogFormat("[StaticGameInfo] new markCoverBlankSlotNeedUpdateTime:{0}", m_MarkCoverBlankSlotNeedUpdateTime);
			}
		}
	}

	public bool isCoverBlankSlotNeedUpdate
	{
		get
		{
			return m_IsCoverBlankSlotNeedUpdate;
		}
		set
		{
			if (m_IsCoverBlankSlotNeedUpdate != value)
			{
				m_IsCoverBlankSlotNeedUpdate = value;
				Debug.LogFormat("[StaticGameInfo] new isCoverBlankSlotNeedUpdate:{0}", m_IsCoverBlankSlotNeedUpdate);
			}
		}
	}

	public RenderTexture uiRT { get; set; }

	public RenderTexture backgroundRT { get; set; }

	public string lastActiveScene { get; set; }

	public string currentActiveScene { get; set; }

	public GreenPhysicsAndBehaviourManager greenPhysicsAndBehaviourManager
	{
		get
		{
			if (m_GreenPhysicsAndBehaviourManager == null)
			{
				m_GreenPhysicsAndBehaviourManager = GetComponent<GreenPhysicsAndBehaviourManager>();
			}
			return m_GreenPhysicsAndBehaviourManager;
		}
	}

	public TrainAgentType trainAgentType { get; private set; }

	public void AddAccountSetGameModeTypeChangeCallback(IAccountSetGameModeTypeChangedCallbacks callbacks)
	{
		m_AccountSetGameModeTypeChangedCallbackses.Add(callbacks);
	}

	public void RemoveAccountSetGameModeTypeChangeCallback(IAccountSetGameModeTypeChangedCallbacks callbacks)
	{
		m_AccountSetGameModeTypeChangedCallbackses.Remove(callbacks);
	}

	public void AddCurrentMapIndexChangeCallback(ICurrentMapIndexChangedCallbacks callbacks)
	{
		m_CurrentMapIndexChangedCallbackses.Add(callbacks);
	}

	public void RemoveCurrentMapIndexChangeCallback(ICurrentMapIndexChangedCallbacks callbacks)
	{
		m_CurrentMapIndexChangedCallbackses.Remove(callbacks);
	}

	public void AddCurrentMapGameModeTypeChangeCallback(ICurrentMapGameModeTypeChangedCallbacks callbacks)
	{
		m_CurrentMapGameModeTypeChangedCallbackses.Add(callbacks);
	}

	public void RemoveCurrentMapGameModeTypeChangeCallback(ICurrentMapGameModeTypeChangedCallbacks callbacks)
	{
		m_CurrentMapGameModeTypeChangedCallbackses.Remove(callbacks);
	}

	public void AddCurrentMapGameModeTeamTypeChangeCallback(ICurrentMapGameModeTeamTypeChangedCallbacks callbacks)
	{
		m_CurrentMapGameModeTeamTypeChangedCallbackses.Add(callbacks);
	}

	public void RemoveCurrentMapGameModeTeamTypeChangeCallback(ICurrentMapGameModeTeamTypeChangedCallbacks callbacks)
	{
		m_CurrentMapGameModeTeamTypeChangedCallbackses.Remove(callbacks);
	}

	public void AddRoomSeatsStateChangeCallback(IRoomSeatsStateChangedCallbacks callbacks)
	{
		m_RoomSeatsStateChangedCallbackses.Add(callbacks);
	}

	public void RemoveRoomSeatsStateChangeCallback(IRoomSeatsStateChangedCallbacks callbacks)
	{
		m_RoomSeatsStateChangedCallbackses.Remove(callbacks);
	}

	public void AddEnterRoomTipChangedCallback(IEnterRoomTipChangedCallbacks callbacks)
	{
		m_EnterRoomTipChangedCallbackses.Add(callbacks);
	}

	public void RemoveEnterRoomTipChangedCallback(IEnterRoomTipChangedCallbacks callbacks)
	{
		m_EnterRoomTipChangedCallbackses.Remove(callbacks);
	}

	public void AddApplicationTypeChangedCallback(IApplicationTypeChangedCallback callback)
	{
		m_ApplicationTypeChangedCallbacks.Add(callback);
	}

	public void RemoveApplicationTypeChangedCallback(IApplicationTypeChangedCallback callback)
	{
		m_ApplicationTypeChangedCallbacks.Remove(callback);
	}

	protected override void Awake()
	{
		base.Awake();
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		SceneManager.sceneUnloaded += SceneUnloaded;
		SceneManager.sceneLoaded += SceneLoaded;
		SceneManager.activeSceneChanged += ActiveSceneChanged;
		DOTween.Init();
		DOTween.defaultTimeScaleIndependent = true;
		isSupportReplay = HelperUtil.IsRedPillExist();
		m_BoneTransformUpdaterSyncModeSetter = new BoneTransformUpdaterSyncModeSetter();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_CurrentMapGameModeTypeChangedCallbackses.Clear();
		m_CurrentMapGameModeTeamTypeChangedCallbackses.Clear();
		m_AccountSetGameModeTypeChangedCallbackses.Clear();
		m_CurrentMapIndexChangedCallbackses.Clear();
		m_ApplicationTypeChangedCallbacks.Clear();
	}

	public void SetUiBackgroundActive(bool active)
	{
		if (!(uiBackground == null) && active != uiBackground.gameObject.activeSelf)
		{
			uiBackground.gameObject.SetActive(active);
			Debug.Log($"[StaticGameInfo] SetUiBackgroundActive:{active}");
		}
	}

	public void SetScoreBoard3DBackgroundActive(bool active)
	{
		if (!(scoreBoard3DBackground == null) && active != scoreBoard3DBackground.gameObject.activeSelf)
		{
			scoreBoard3DBackground.gameObject.SetActive(active);
			Debug.Log($"[StaticGameInfo] SetScoreBoard3DBackgroundActive:{active}");
		}
	}

	public void SetScoreBoardColliderActive(bool active)
	{
		if (!(scoreBoard3DCollider == null) && active != scoreBoard3DCollider.gameObject.activeSelf)
		{
			scoreBoard3DCollider.gameObject.SetActive(active);
			Debug.Log($"[StaticGameInfo] scoreBoard3DCollider:{active}");
		}
	}

	public void SaveLastServerInfo(string ip, int port)
	{
		lastServerIp = ip;
		lastServerPort = port;
	}

	private void SceneUnloaded(Scene scene)
	{
		Debug.LogFormat("[StaticGameInfo] SceneUnloaded, scene:{0}", scene.name);
		if (HelperUtil.IsGameScene(scene.name))
		{
			if (SingletonMonoBehaviour<SoundManager>.singleton != null && scene.name == SingletonMonoBehaviour<SoundManager>.singleton.loadedGameSceneName)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.UnloadGameBank();
			}
			boltEntityRendererParentDic.Clear();
		}
	}

	private static void SceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
	{
		Debug.LogFormat("[StaticGameInfo] SceneLoaded, scene:{0}, loadSceneMode:{1}", scene.name, loadSceneMode);
	}

	private void ActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		lastActiveScene = currentActiveScene;
		currentActiveScene = newScene.name;
		Debug.LogFormat("ActiveSceneChanged, oriScene:{0}, newScene:{1}", oriScene.name, newScene.name);
		Debug.LogFormat("ActiveSceneChanged, lastActiveScene:{0}, currentActiveScene:{1}", lastActiveScene, currentActiveScene);
		if (newScene.name == "HallScene")
		{
			accountSetGameModeType = GlobalVariables.GameModeType.Unknown;
			currentMapIndex = 0;
			currentRoomInfo.ResetToDefault();
		}
		SetScoreBoardColliderActive(active: false);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RemoveLatestEvent(ClientEventId.GameTimeCountingDown);
	}

	public void ShowHallScene(ShowHallSceneMode showHallSceneMode, bool async = false)
	{
		Debug.LogFormat("[StaticGameInfo] ShowHallScene showHallSceneMode: {0}, async: {1}", showHallSceneMode, async);
		SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = "HallScene";
		this.showHallSceneMode = showHallSceneMode;
		if (async)
		{
			if (SceneManager.GetActiveScene().name != "HallScene")
			{
				willLoadUiSceneAtAnimEnd = true;
				StartCoroutine(LoadHallSceneAsync(showHallSceneMode));
			}
		}
		else if (SceneManager.GetActiveScene().name != "HallScene")
		{
			willLoadUiSceneAtAnimEnd = true;
			SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevel("hallscene--scene", "HallScene", isAdditive: false);
		}
	}

	private IEnumerator LoadHallSceneAsync(ShowHallSceneMode showHallSceneMode)
	{
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevelAsync("hallscene--scene", "HallScene", isAdditive: false);
	}

	private void PasswordGenerated(string hashStr)
	{
		Debug.LogFormat("[StaticGameInfo] PasswordGenerated hashStr:{0}", hashStr);
		passwordHash = hashStr;
	}

	public void CreateNewRoomAsync(HeoGameProperty roomProperty, Action<CreateRoomStatus> callback)
	{
		Debug.LogFormat("[StaticGameInfo] CreateNewRoomAsync roomProperty:{0}", roomProperty);
		ShowEnterRoomTip();
		StartCoroutine(CreateRoomAsync(roomProperty, callback));
	}

	private IEnumerator CreateRoomAsync(HeoGameProperty roomProperty, Action<CreateRoomStatus> callback)
	{
		if (isCheckingInRoom)
		{
			yield return new WaitWhile(() => isCheckingInRoom);
		}
		if (string.IsNullOrEmpty(anotherRoomId))
		{
			ClientAgent.singleton.CreateRoom(roomProperty, delegate(CreateRoomStatus status)
			{
				Debug.LogFormat("[StaticGameInfo] CreateNewRoomAsync CreateRoom: {0}", status);
				if (callback != null)
				{
					callback(status);
				}
				if (status == null)
				{
					DestroyEnterRoomTip();
					string failed_to_create = ScriptLocalization.MessageBox.Failed_to_create;
					SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(failed_to_create);
				}
				else if (status.status == CreateRoomStatus.Status.Error)
				{
					DestroyEnterRoomTip();
					if (status.errorReason == CreateRoomStatus.ErrorReason.InvalidVersion)
					{
						string version_too_old = ScriptLocalization.MessageBox.Version_too_old;
						SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(version_too_old, delegate
						{
							Application.Quit();
						});
					}
					else if (status.errorReason == CreateRoomStatus.ErrorReason.TooFrequently)
					{
						string opeerations_too_frequent = ScriptLocalization.MessageBox.Opeerations_too_frequent;
						SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(opeerations_too_frequent);
					}
					else if (status.errorReason == CreateRoomStatus.ErrorReason.GamerAlreadyInGame)
					{
						anotherRoomId = status.roomProperty.id;
						previousSessionId = status.playerSessionId;
						SingletonMonoBehaviour<RootCanvas>.singleton.InvokeJoinPreviousGame();
					}
					else if (status.errorReason == CreateRoomStatus.ErrorReason.Overtime)
					{
						string failed_to_create2 = ScriptLocalization.MessageBox.Failed_to_create;
						SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(failed_to_create2);
					}
					else
					{
						string failed_to_create3 = ScriptLocalization.MessageBox.Failed_to_create;
						SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(failed_to_create3);
					}
				}
				else if (status.status == CreateRoomStatus.Status.Success)
				{
					LoginToken loginToken = LoginToken.DefaultLoginTokenForClient();
					AutoCreateSingleton<ConnectRoomHelper>.singleton.ConnectRoom(status.roomProperty, loginToken, ConnectRoomHelper.ConnectType.Create);
				}
			});
		}
		else
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.InvokeJoinPreviousGame();
		}
	}

	public void SetGamerSessionId(int index, string gamerSessionId)
	{
		if (index < 0 || index >= 4)
		{
			Debug.LogErrorFormat("[StaticGameInfo] SetGamerSessionId index {0} out of range.", index);
			return;
		}
		Debug.LogFormat("[StaticGameInfo] SetGamerSessionId index:{0}, gamerSessionId:{1}", index, gamerSessionId);
		sessionId[index] = gamerSessionId;
	}

	public void SetAfkTimeInt(int index, int afkTime)
	{
		if (index < 0 || index >= 4)
		{
			Debug.LogErrorFormat("[StaticGameInfo] SetAfkTimeInt index {0} out of range.", index);
			return;
		}
		Debug.LogFormat("[StaticGameInfo] SetAfkTimeInt index:{0}, afkTime:{1}", index, afkTime);
		afkTimeInt[index] = afkTime;
	}

	public void ShowEnterRoomTip(bool isReconnect = false, bool allowClose = false)
	{
		roomSeatsState = new RoomSeatsState(0);
		string currentMenuName = SingletonMonoBehaviour<MenuUiRoot>.singleton.GetCurrentMenuName();
		Debug.LogFormat("[StaticGameInfo] ShowEnterRoomTip currentMenuName: {0}, enterRoomType:{1}, isReconnect: {2}", currentMenuName, enterRoomType.ToString(), isReconnect);
		if (currentMenuName == "OnlineMenu3D")
		{
			ShowEnterRoomTipInOnlineMenu(allowClose);
		}
		else if (isReconnect)
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowReconnectMessageBox();
		}
		else
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowJoiningMessageBox();
		}
		foreach (IEnterRoomTipChangedCallbacks enterRoomTipChangedCallbackse in m_EnterRoomTipChangedCallbackses)
		{
			enterRoomTipChangedCallbackse.OnEnterRoomTipChanged(show: true);
		}
	}

	private void ShowEnterRoomTipInOnlineMenu(bool allowClose = false)
	{
		Debug.LogFormat("[StaticGameInfo] ShowEnterRoomTipInOnlineMenu allowClose: {0}", allowClose);
		if (m_EnterRoomTip == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "EnterRoomTip";
			createUiItemTask.dontDestroyOnLoad = true;
			OnlineMenu onlineMenu = null;
			createUiItemTask.uiType = UiType._3D;
			if (MenuUiRoot.s_Menu3DUiDic.TryGetValue("OnlineMenu3D", out var value))
			{
				createUiItemTask.parentTransform = value.transform;
				onlineMenu = value.GetComponent<OnlineMenu>();
			}
			else
			{
				Debug.LogError("[StaticGameInfo] ShowEnterRoomTip fatal error: onlinemenu3D is null");
			}
			value = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_EnterRoomTip = value.GetComponent<EnterRoomTip>();
			if (onlineMenu != null)
			{
				onlineMenu.SetColorMaskAlphaAsLastSibling();
				m_EnterRoomTip.onlineMenu = onlineMenu;
			}
		}
		m_EnterRoomTip.allowClose = allowClose;
		m_EnterRoomTip.SetText(enterRoomType);
	}

	public void DestroyEnterRoomTip()
	{
		Debug.LogFormat("[StaticGameInfo] DestroyEnterRoomTip currentMenuName: {0}, enterRoomType:{1}", SingletonMonoBehaviour<MenuUiRoot>.singleton.GetCurrentMenuName(), enterRoomType.ToString());
		if (isShowEnterRoomTip)
		{
			Debug.LogFormat("[StaticGameInfo] DestroyEnterRoomTip GetTextStr: {0}", m_EnterRoomTip.GetCurrentEnterRoomType());
			if (m_EnterRoomTip.GetCurrentEnterRoomType() == enterRoomType)
			{
				Debug.Log("[StaticGameInfo] DestroyEnterRoomTip DestroyUiItem");
				AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_EnterRoomTip.gameObject);
				m_EnterRoomTip = null;
			}
		}
		SingletonMonoBehaviour<RootCanvas>.singleton.DestroyReconnectMessageBox();
		SingletonMonoBehaviour<RootCanvas>.singleton.DestroyJoiningMessageBox();
		foreach (IEnterRoomTipChangedCallbacks enterRoomTipChangedCallbackse in m_EnterRoomTipChangedCallbackses)
		{
			enterRoomTipChangedCallbackse.OnEnterRoomTipChanged(show: false);
		}
	}

	public void ReadGlobalConfig()
	{
		GlobalVariables.kReplayTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("ReplayTime", 10);
		int num = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("TrainAgentType", 0);
		trainAgentType = (TrainAgentType)num;
	}

	public void WarmUpShaders()
	{
		if (shaderVariantCollection != null)
		{
			shaderVariantCollection.WarmUp();
		}
	}

	public void MarkCoverBlankSlotNeedUpdate()
	{
		isCoverBlankSlotNeedUpdate = true;
		markCoverBlankSlotNeedUpdateTime = Time.realtimeSinceStartup;
	}

	public IEnumerator CheckInternetConnection()
	{
		Debug.LogFormat("[StaticGameInfo] CheckInternetConnection Application.internetReachability:{0}", Application.internetReachability);
		string pingAddress = ((SingletonMonoBehaviour<StaticGameInfo>.singleton.region == Region.Cn) ? "http://baidu.com" : "http://google.com");
		WWW www = new WWW(pingAddress);
		yield return www;
		if (www.error == null)
		{
			Debug.LogFormat("[StaticGameInfo] CheckInternetConnection success:{0}", pingAddress);
		}
		else
		{
			Debug.LogErrorFormat("[StaticGameInfo] CheckInternetConnection error:{0}", www.error);
		}
	}

	public void AddBlurInfoData(GameObject go)
	{
		if (!allBlurInfoData.ContainsKey(go))
		{
			Debug.Log($"[StaticGameInfo] AddBlurInfoData go:{go}");
			BlurInfoData value = new BlurInfoData
			{
				blurGo = go
			};
			allBlurInfoData.Add(go, value);
			UpdateCameraBlurValue();
		}
	}

	public void RemoveBlurInfoData(GameObject go)
	{
		if (allBlurInfoData.Remove(go))
		{
			Debug.Log($"[StaticGameInfo] RemoveBlurInfoData go:{go}");
			UpdateCameraBlurValue();
		}
	}

	public void SetBlurValue(GameObject go, float value)
	{
		if (allBlurInfoData.TryGetValue(go, out var value2))
		{
			value2.currentBlurValue = value;
			UpdateCameraBlurValue();
		}
	}

	public float GetBlurValue(GameObject go)
	{
		if (allBlurInfoData.TryGetValue(go, out var value))
		{
			return value.currentBlurValue;
		}
		return 0f;
	}

	private void UpdateCameraBlurValue()
	{
		if (translucentUICamera == null)
		{
			return;
		}
		if (allBlurInfoData.Count <= 0)
		{
			translucentUICamera.blurValue = 0f;
		}
		else
		{
			float blurValue = allBlurInfoData.Select((KeyValuePair<GameObject, BlurInfoData> keyValuePair) => keyValuePair.Value.currentBlurValue).Concat(new float[1]).Max();
			translucentUICamera.blurValue = blurValue;
		}
		translucentEnabled = translucentUICamera.blurValue > 0f;
	}

	private void OnApplicationQuit()
	{
		Debug.LogFormat("[StaticGameInfo] OnApplicationQuit");
		AccountManager.singleton.Clear();
	}

	public IEnumerator CheckSystemTime()
	{
		if (m_SystemTimeChecked)
		{
			yield break;
		}
		using UnityWebRequest webRequest = UnityWebRequest.Get("http://www.microsoft.com");
		yield return webRequest.SendWebRequest();
		if (webRequest.isNetworkError)
		{
			yield break;
		}
		string netTime = webRequest.GetResponseHeader("date");
		if (DateTime.TryParse(netTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTime))
		{
			TimeSpan timeOffset = dateTime - DateTime.Now;
			TimeSpan maxOffset = new TimeSpan(0, 0, 14, 0);
			if (timeOffset.Duration() > maxOffset)
			{
				string contentStr = ScriptLocalization.MessageBox.localTimeIncorrect;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(contentStr);
			}
			m_SystemTimeChecked = true;
		}
	}
}
