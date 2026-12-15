using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Recreate.Scripts.Network.OrchestratorAgent.Lambda;
using Bolt;
using Character;
using NeoAi;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.Account;
using Recreate.Scripts.Network.OrchestratorAgent;
using UdpKit;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Network;

public class ServerManager : NetworkManager, IEventHandler<ServerEventId>, GamerInfo.ICharacterAfkCallbacks
{
	public interface IClientConnectionCallbacks
	{
		void OnClientConnected(BoltConnection boltConnection);

		void OnClientDisconnected(BoltConnection boltConnection);
	}

	public interface IClientCallbacks
	{
		void OnClientSceneLoadDone(BoltConnection boltConnection);
	}

	public interface IServerSceneCallbacks
	{
		void OnServerSceneLoadDone(string sceneName);
	}

	public interface IDisconnectAllClientsCallbacks
	{
		void OnDisconnectAllClients(StatusCode statusCode);
	}

	private HashSet<IClientConnectionCallbacks> m_ClientConnectionCallbacks = new HashSet<IClientConnectionCallbacks>();

	private HashSet<IClientCallbacks> m_ClientCallbackses = new HashSet<IClientCallbacks>();

	private HashSet<IServerSceneCallbacks> m_ServerSceneCallbackses = new HashSet<IServerSceneCallbacks>();

	private HashSet<IDisconnectAllClientsCallbacks> m_DisconnectAllClientsCallbackses = new HashSet<IDisconnectAllClientsCallbacks>();

	private float m_MaxAfkTimeInGame = 180f;

	private readonly HashSet<string> m_ClientIdToDelete = new HashSet<string>();

	private readonly List<ServerCreatePlayerSessionRequest> m_CreatePlayerSessionRequests = new List<ServerCreatePlayerSessionRequest>();

	private ServerCreatePlayerSessionRequest m_CurrentCreatingPlayerSessionRequest;

	private float m_Fps;

	private string m_CurrentSceneName = string.Empty;

	private bool m_DestroyGamerWhenDisconnected = false;

	private HashSet<BoltEntity> m_Services = new HashSet<BoltEntity>();

	public readonly Dictionary<string, BoltConnection> clientIdToConnectionDic = new Dictionary<string, BoltConnection>();

	private readonly Dictionary<string, List<Item>> accountItemsDic = new Dictionary<string, List<Item>>();

	public readonly HashSet<string> newSceneLoadRemoteDoneAccountIdSet = new HashSet<string>();

	public readonly HashSet<string> newGameSceneLoadDoneAccountIdSet = new HashSet<string>();

	public readonly HashSet<string> gameSceneLoadDoneAccountIdSet = new HashSet<string>();

	private bool m_IsServerReadyToMigrate = false;

	private bool m_IsServerEnded = false;

	private float m_RegetAccountInfoNextTime = 0f;

	private float m_RegetAccountInfoCurrentTime = 0f;

	private List<string> m_NeedRegetAccountList = new List<string>();

	private float m_RegetTimeInterval = 1f;

	public static ServerManager singleton { get; private set; }

	public bool isSceneLoaded { get; private set; }

	private bool destroyGamerWhenDisconnected
	{
		get
		{
			return m_DestroyGamerWhenDisconnected;
		}
		set
		{
			if (m_DestroyGamerWhenDisconnected != value)
			{
				m_DestroyGamerWhenDisconnected = value;
				Debug.LogFormat("[ServerManager] new destroyGamerWhenDisconnected:{0}", m_DestroyGamerWhenDisconnected);
			}
		}
	}

	public Dictionary<BoltConnection, CameraTrackerNetworkEntity> conToCharacterTracker { get; } = new Dictionary<BoltConnection, CameraTrackerNetworkEntity>();


	public Dictionary<BoltConnection, CameraTrackerNetworkEntity> conToObserverTracker { get; } = new Dictionary<BoltConnection, CameraTrackerNetworkEntity>();


	public bool isServerReadyToMigrate
	{
		get
		{
			return m_IsServerReadyToMigrate;
		}
		set
		{
			if (m_IsServerReadyToMigrate != value)
			{
				m_IsServerReadyToMigrate = value;
				Debug.LogFormat("[ServerManager] new isServerReadyToMigrate:{0}", m_IsServerReadyToMigrate);
			}
		}
	}

	public bool isServerEnded
	{
		get
		{
			return m_IsServerEnded;
		}
		set
		{
			if (m_IsServerEnded != value)
			{
				m_IsServerEnded = value;
				Debug.LogFormat("[ServerManager] new isServerEnded:{0}", m_IsServerEnded);
			}
		}
	}

	public void AddClientConnectionCallbacks(IClientConnectionCallbacks callbacks)
	{
		m_ClientConnectionCallbacks.Add(callbacks);
	}

	public void RemoveClientConnectionCallback(IClientConnectionCallbacks callbacks)
	{
		m_ClientConnectionCallbacks.Remove(callbacks);
	}

	public void AddClientCallbacksCallbacks(IClientCallbacks callbacks)
	{
		m_ClientCallbackses.Add(callbacks);
	}

	public void RemoveClientCallbacksCallbacks(IClientCallbacks callbacks)
	{
		m_ClientCallbackses.Remove(callbacks);
	}

	public void AddServerSceneCallbacksCallbacks(IServerSceneCallbacks callbacks)
	{
		m_ServerSceneCallbackses.Add(callbacks);
	}

	public void RemoveServerSceneCallbacksCallbacks(IServerSceneCallbacks callbacks)
	{
		m_ServerSceneCallbackses.Remove(callbacks);
	}

	public void AddServerSceneDisconnectAllClientsCallbacksCallbacks(IDisconnectAllClientsCallbacks callbacks)
	{
		m_DisconnectAllClientsCallbackses.Add(callbacks);
	}

	public void RemoveDisconnectAllClientsCallbacksCallbacks(IDisconnectAllClientsCallbacks callbacks)
	{
		m_DisconnectAllClientsCallbackses.Remove(callbacks);
	}

	public static void Init()
	{
		if (singleton == null)
		{
			try
			{
				GameObject gameObject = new GameObject();
				gameObject.name = typeof(ServerManager).Name;
				GameObject gameObject2 = gameObject;
				gameObject2.AddComponent<ServerManager>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject2);
				singleton = gameObject2.GetComponent<ServerManager>();
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("Failed to create ServerManager, Reason is {0}, Hint: {1}", ex.Message, " please call Init() in Main Thread before using Connect()");
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 60;
	}

	private void Start()
	{
		m_MaxAfkTimeInGame = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("MaxAfkTimeInGame", 180);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ExitGame, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.AddAi, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.RemoveAi, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.BackToRoomScene, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.GameSceneLoadDone, this);
		SceneManager.activeSceneChanged += ActiveSceneChanged;
		SceneManager.sceneUnloaded += SceneUnloaded;
	}

	private void Update()
	{
	}

	protected override void OnDestroy()
	{
		singleton = null;
		Debug.LogFormat("[ServerManager] clientIdToConnectionDic clear.");
		clientIdToConnectionDic.Clear();
		m_ClientCallbackses.Clear();
		m_ServerSceneCallbackses.Clear();
		m_ClientConnectionCallbacks.Clear();
		SceneManager.activeSceneChanged -= ActiveSceneChanged;
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ExitGame, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.AddAi, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.RemoveAi, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.BackToRoomScene, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.GameSceneLoadDone, this);
		base.OnDestroy();
	}

	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect(Screen.width - Screen.width / 10, Screen.height - Screen.height / 10, 100f, 100f));
		GUIStyle style = new GUIStyle(GUI.skin.label)
		{
			fontSize = 30
		};
		GUILayout.Label(Math.Round(m_Fps).ToString(CultureInfo.InvariantCulture), style);
		GUILayout.EndArea();
	}

	public override void ConnectRequest(UdpEndPoint endpoint, IProtocolToken token)
	{
	}

	public override void Connected(BoltConnection connection)
	{
	}

	public override void Disconnected(BoltConnection connection)
	{
	}

	public override void SceneLoadLocalBegin(string map)
	{
		Debug.LogFormat("[ServerManager] SceneLoadLocalBegin, map:{0}", map);
		base.SceneLoadLocalBegin(map);
		isSceneLoaded = false;
		m_CurrentSceneName = map;
		newSceneLoadRemoteDoneAccountIdSet.Clear();
		newGameSceneLoadDoneAccountIdSet.Clear();
		gameSceneLoadDoneAccountIdSet.Clear();
	}

	public override void SceneLoadLocalDone(string map)
	{
	}

	public override void SceneLoadRemoteDone(BoltConnection connection)
	{
	}

	public override void OnEvent(ReloadEvent evnt)
	{
	}

	public override void BoltStartDone()
	{
		if (BoltNetwork.isClient)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		base.BoltStartDone();
		Debug.Log("I am server!!!");
		CreateNetworkInfoManager();
		CreateNetworkAccountInfoManager();
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			GameObject gameObject = SingletonMonoBehaviour<GamerInfoManager>.singleton.gameObject;
			GamerInfoManagerNetworkEntity component = gameObject.GetComponent<GamerInfoManagerNetworkEntity>();
			if (component == null)
			{
				component = gameObject.AddComponent<GamerInfoManagerNetworkEntity>();
			}
		}
		SingletonMonoBehaviour<AssetLoader>.singleton.gameObject.AddComponent<AssetLoaderNetworkEntity>();
		BoltNetwork.Instantiate(BoltPrefabs.NetworkInfoManagerNetworkEntity);
		BoltNetwork.Instantiate(BoltPrefabs.LoadingSceneNetworkEntity);
		HelperUtil.BoltLoadScene("NetworkDefaultScene");
		Debug.LogFormat("Server Start listen on port {0}", BoltNetwork.UdpSocket.LanEndPoint.Port);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.SaveLastServerInfo(HelperUtil.GetLocalIPAddress(), BoltNetwork.UdpSocket.LanEndPoint.Port);
		ServerAgent.singleton.OnServerStarted(BoltNetwork.UdpSocket.LanEndPoint.Port);
	}

	public override void BoltShutdownBegin(AddCallback registerDoneCallback)
	{
		base.BoltShutdownBegin(registerDoneCallback);
		DestroyNetworkInfoManager();
		DestroyNetworkAccountInfoManager();
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			GameObject gameObject = SingletonMonoBehaviour<GamerInfoManager>.singleton.gameObject;
			GamerInfoManagerNetworkEntity component = gameObject.GetComponent<GamerInfoManagerNetworkEntity>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void SyncAllServiceToClient(BoltConnection connection)
	{
	}

	private static void SendAllScoreToClient(BoltConnection connection)
	{
		connection.SetStreamBandwidth(20480);
	}

	public BoltConnection GetConnection(string playerId)
	{
		BoltConnection value = null;
		if (clientIdToConnectionDic.TryGetValue(playerId, out value))
		{
			return value;
		}
		return null;
	}

	private void ClearConToCharacter()
	{
	}

	private void ClearConToObserver()
	{
	}

	public void AddNewCameraTracker(BoltConnection connection, CameraTrackerNetworkEntity cameraTrackerEntity)
	{
	}

	public void RemoveCameraTracker(BoltConnection connection)
	{
	}

	public void AddNewLocalPlayer(BoltConnection connection, int joystickId)
	{
	}

	public GamerInfo CreateNewGamerInfo(string accountId, int localIndex, int indexInRoom)
	{
		return null;
	}

	private GamerInfo AddNewGamerInfo(BoltConnection connection, int localId, string playerSessionId, int indexInRoom)
	{
		return null;
	}

	private void AddNewGamerInfo(BoltConnection connection)
	{
		LoginToken loginToken = (LoginToken)connection.AcceptToken;
		Debug.LogFormat("[ServerManager] AddNewGamerInfo loginToken:{0}", loginToken);
		for (int i = 0; i < 4; i++)
		{
			string text = loginToken.sessionId[i];
			if (string.IsNullOrEmpty(text))
			{
				break;
			}
			HeoGamer gamer = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.GetGamer(loginToken.playerId, text);
			if (gamer != null)
			{
				Debug.LogFormat("[ServerManager] AddNewGamerInfo find heoGamer:{0}", gamer);
				AddNewGamerInfo(connection, gamer.localId, gamer.sessionId, gamer.roomIndex);
			}
			else
			{
				Debug.LogErrorFormat("heoGamer does not exist. accountId:{0}, sessionid:{1}", loginToken.playerId, text);
			}
		}
	}

	public void RemoveAllAccountGamer(string accountId)
	{
	}

	public void RemoveGamerForClient(int gamerIndex, string callerClientId)
	{
	}

	private void DestroyGamerForClient(string clientId)
	{
		Debug.LogFormat("[ServerManager] DestroyGamerForClient clientId:{0}", clientId);
		List<GamerInfo> gamerInfoList = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoList(clientId);
		if (gamerInfoList != null)
		{
			for (int i = 0; i < gamerInfoList.Count; i++)
			{
				DestroyGamer(gamerInfoList[i]);
			}
		}
	}

	public void DestroyGamer(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[ServerManager] DestroyGamer gamerInfo:{0}", gamerInfo);
		if (!gamerInfo.isDirty)
		{
			gamerInfo.isDirty = true;
			if (!string.IsNullOrEmpty(gamerInfo.sessionId) && !isServerEnded)
			{
				ServerAgent.singleton.RemoveGamer(gamerInfo.accountId, gamerInfo.sessionId);
			}
			UnityEngine.Object.Destroy(gamerInfo.gameObject);
		}
	}

	public void DestroyDisconnectedGamers()
	{
		List<GamerInfo> allGamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo;
		m_ClientIdToDelete.Clear();
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			string accountId = gamerInfo.accountId;
			if (!(accountId == "AiClientId") && GetConnection(accountId) == null)
			{
				m_ClientIdToDelete.Add(accountId);
			}
		}
		foreach (string item in m_ClientIdToDelete)
		{
			DestroyGamerForClient(item);
		}
	}

	public void RegisterService(BoltEntity service)
	{
		m_Services.Add(service);
	}

	public void DisconnectAllPlayer(StatusCode statusCode)
	{
	}

	private void DisconnectClient(string clientId, StatusCode statusCode)
	{
	}

	private void GenerateAiGamerInfo(int indexInRoom, int aiLocalIndex, GlobalVariables.AiDifficulty aiDifficulty, string gamerSessionId)
	{
		Debug.LogFormat("[ServerManager] GenerateAiGamerInfo, indexInRoom:{0}, aiLocalIndex:{1}, aiDifficulty:{2}, gamerSessionId:{3}", indexInRoom, aiLocalIndex, aiDifficulty, gamerSessionId);
		HeoGamer gamer = new HeoGamer("AiClientId", aiLocalIndex)
		{
			sessionId = gamerSessionId,
			isAi = true,
			aiDifficulty = aiDifficulty
		};
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.GetCharacterNum() < SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.maxCharacterNum)
		{
			if (ServerAgent.singleton.TryAddGamer(gamer))
			{
				GamerInfo gamerInfo = CreateNewGamerInfo("AiClientId", aiLocalIndex, indexInRoom);
				gamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.HostedAi;
				gamerInfo.aiDifficulty = aiDifficulty;
				gamerInfo.sessionId = gamerSessionId;
				SingletonMonoBehaviour<GamerInfoManager>.singleton.AssignTeamToGamerInfo(gamerInfo);
				Debug.LogFormat("[ServerManager] GenerateAiGamerInfo gamerInfo:{0}", gamerInfo);
			}
		}
		else if (ServerAgent.singleton.TryAddGamer(gamer))
		{
			ServerAgent.singleton.RemoveGamer("AiClientId", gamerSessionId);
		}
	}

	private void GenerateAiGamerInfo(int indexInRoom, int aiLocalIndex, string gamerSessionId)
	{
		GenerateAiGamerInfo(indexInRoom, aiLocalIndex, GlobalVariables.AiDifficulty.Normal, gamerSessionId);
	}

	private void GenerateAiGamerInfo(int indexInRoom, string gamerSessionId)
	{
		Debug.LogFormat("[ServerManager] GenerateAiGamerInfo, indexInRoom:{0}, gamerSessionId:{1}", indexInRoom, gamerSessionId);
		int nextValidLocalId = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetNextValidLocalId("AiClientId");
		GenerateAiGamerInfo(indexInRoom, nextValidLocalId, gamerSessionId);
	}

	private void GenerateAiGamerInfo(int indexInRoom)
	{
		Debug.LogFormat("[ServerManager] GenerateAiGamerInfo, indexInRoom:{0}", indexInRoom);
		if (IsCreatePlayerSessionExist("AiClientId", 0))
		{
			Debug.LogFormat("[ServerManager] Adding ai request is already existed, canceling...");
			return;
		}
		m_CreatePlayerSessionRequests.Add(new ServerCreatePlayerSessionRequest("AiClientId", delegate(string gamerSessionId)
		{
			if (!string.IsNullOrEmpty(gamerSessionId))
			{
				GenerateAiGamerInfo(indexInRoom, gamerSessionId);
			}
		}));
	}

	public void GenerateAiGamerInfo(HeoGamer heoGamer)
	{
		Debug.LogFormat("[ServerManager] GenerateAiGamerInfo, heoGamer:{0}", heoGamer);
		m_CreatePlayerSessionRequests.Add(new ServerCreatePlayerSessionRequest("AiClientId", delegate(string gamerSessionId)
		{
			if (string.IsNullOrEmpty(gamerSessionId))
			{
				Debug.LogFormat("[ServerManager] Create gamer session failed, GenerateAiGamerInfo, heoGamer:{0}", heoGamer);
				GenerateAiGamerInfo(heoGamer);
			}
			else
			{
				GenerateAiGamerInfo(heoGamer.roomIndex, heoGamer.localId, heoGamer.aiDifficulty, gamerSessionId);
			}
		}));
	}

	private bool RemoveAiGamerInfo()
	{
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.ClientIdExist("AiClientId"))
		{
			List<GamerInfo> gamerInfoList = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoList("AiClientId");
			if (gamerInfoList.Count > 0)
			{
				GamerInfo gamerInfo = gamerInfoList[gamerInfoList.Count - 1];
				gamerInfoList.RemoveAt(gamerInfoList.Count - 1);
				Debug.LogFormat("[ServerManager] RemoveAiGamerInfo gamerInfo:{0}", gamerInfo);
				DestroyGamer(gamerInfo);
				return true;
			}
		}
		return false;
	}

	private static bool IsAnyGamerSessionIdValid(LoginToken loginToken)
	{
		bool result = false;
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			string text = loginToken.sessionId[i];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			int num2 = loginToken.localId[i];
			if (num2 < 0)
			{
				num2 = 0;
			}
			if ((num & (1 << num2)) != 0)
			{
				for (int j = 0; j < 4; j++)
				{
					if ((num & (1 << j)) == 0)
					{
						num2 = j;
						break;
					}
				}
			}
			num |= 1 << num2;
			HeoGamer heoGamer = new HeoGamer(loginToken.playerId, num2);
			heoGamer.sessionId = text;
			heoGamer.roomIndex = loginToken.indexInRoom;
			if (ServerAgent.singleton.TryAddGamer(heoGamer))
			{
				result = true;
			}
		}
		return result;
	}

	private void ConnectedAfterCheckPassword(BoltConnection connection)
	{
		LoginToken loginToken = (LoginToken)connection.AcceptToken;
		Debug.LogFormat("[ServerManager] ConnectedAfterCheckPassword, loginToken:{0}", loginToken);
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count >= SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNum)
		{
			DisconnectToken disconnectToken = new DisconnectToken
			{
				statusCode = StatusCode.RoomFull_Server
			};
			connection.Disconnect(disconnectToken);
			return;
		}
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode)
		{
			m_NeedRegetAccountList.Add(loginToken.playerId);
			m_RegetAccountInfoCurrentTime = 0f;
			m_RegetAccountInfoNextTime = 0f;
			m_RegetTimeInterval = 1f;
		}
		BoltEntity boltEntity = BoltNetwork.Instantiate(BoltPrefabs.NetworkAccountInfoNetworkEntity);
		boltEntity.SetScope(connection, inScope: true);
		NetworkAccountInfo component = boltEntity.GetComponent<NetworkAccountInfo>();
		component.accountId = loginToken.playerId;
		component.invitationToken = UnityEngine.Random.Range(0, 100000).ToString();
		for (int i = 0; i < 4; i++)
		{
			component.SetGamerSessionId(i, loginToken.sessionId[i]);
		}
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.ClientIdExist(loginToken.playerId))
		{
			List<GamerInfo> gamerInfoList = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoList(loginToken.playerId);
			if (gamerInfoList != null)
			{
				for (int j = 0; j < gamerInfoList.Count; j++)
				{
					GamerInfo gamerInfo = gamerInfoList[j];
					gamerInfo.isMarkToDestroy = false;
					BoltEntity component2 = gamerInfo.GetComponent<BoltEntity>();
					component2.AssignControl(connection);
					Debug.LogFormat("[ServerManager] AssignControl gamerInfo:{0}, accountId:{1}", gamerInfo, loginToken.playerId);
					if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
					{
						MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.GetMainController(gamerInfo);
						if (mainController != null)
						{
							BoltEntity component3 = mainController.GetComponent<BoltEntity>();
							component3.AssignControl(connection);
							mainController.isAboutToDestroy = false;
						}
					}
				}
			}
		}
		else
		{
			AddNewGamerInfo(connection);
		}
		foreach (GamerInfo item in SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo)
		{
			item.GetComponent<BoltEntity>().SetScope(connection, inScope: true);
		}
		foreach (IClientConnectionCallbacks clientConnectionCallback in m_ClientConnectionCallbacks)
		{
			clientConnectionCallback.OnClientConnected(connection);
		}
		if (clientIdToConnectionDic.ContainsKey(loginToken.playerId))
		{
			clientIdToConnectionDic[loginToken.playerId] = connection;
			Debug.LogFormat("[ServerManager] ConnectedAfterCheckPassword clientIdToConnectionDic replace loginToken.playerId:{0}", loginToken.playerId);
		}
		else
		{
			Debug.LogFormat("[ServerManager] clientIdToConnectionDic add:{0}", loginToken.playerId);
			clientIdToConnectionDic.Add(loginToken.playerId, connection);
		}
	}

	private void AccountItemsReceived(Dictionary<string, List<Item>> data)
	{
		if (data == null)
		{
			Debug.LogErrorFormat("[ServerManager] AccountItemsReceived data is null");
			return;
		}
		foreach (KeyValuePair<string, List<Item>> datum in data)
		{
			if (datum.Value == null)
			{
				Debug.LogFormat("[ServerManager] AccountItemsReceived need get again accountId:{0}", datum.Key);
				continue;
			}
			m_NeedRegetAccountList.Remove(datum.Key);
			if (accountItemsDic.ContainsKey(datum.Key))
			{
				accountItemsDic.Remove(datum.Key);
			}
			accountItemsDic.Add(datum.Key, datum.Value);
			Debug.LogFormat("[ServerManager] AccountItemsReceived success:{0}", datum.Key);
		}
	}

	public static void SetRoomSeatState(int seatIndex, bool isClosed)
	{
		Debug.LogFormat("[ServerManager] Close seat index:{0}", seatIndex);
		if (seatIndex < 0 || seatIndex >= 12)
		{
			Debug.LogFormat("[ServerManager] Seat index out of bounds:{0}", seatIndex);
		}
		else if (SingletonMonoBehaviour<GamerInfoManager>.singleton.IsIndexInRoomUsed(seatIndex + 1) && isClosed)
		{
			Debug.LogFormat("[ServerManager] Target closing seat is already used:{0}", seatIndex);
		}
		else
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState[seatIndex] == isClosed)
			{
				return;
			}
			HeoGameProperty heoGameProperty = new HeoGameProperty(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
			RoomSeatsState roomSeatsState = SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState;
			roomSeatsState[seatIndex] = isClosed;
			heoGameProperty.closedSeatsMask = roomSeatsState.GetClosedSeatsMask();
			ServerAgent.singleton.UpdateGameProperty(heoGameProperty, delegate(bool success)
			{
				Debug.LogFormat("[ServerManager] UpdateGameProperty result:{0}, new heoGameProperty:{1}", success, SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
				if (success)
				{
					SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState = roomSeatsState;
				}
			});
		}
	}

	private static void RemoveAllGamerSessionId(LoginToken loginToken)
	{
		for (int i = 0; i < 4; i++)
		{
			string text = loginToken.sessionId[i];
			if (!string.IsNullOrEmpty(text))
			{
				ServerAgent.singleton.RemoveGamer(loginToken.playerId, text);
			}
		}
	}

	private static IEnumerator SendGameStartTimeDelay(LoginToken loginToken)
	{
		yield return new WaitForSeconds(1f);
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			EventSender.SendServerToSpecialClientEvent(ClientEventId.GameTimeCountingDown, loginToken.playerId, $"{SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown}|{SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault}");
		}
	}

	private bool IsCreatePlayerSessionExist(string accountId, int joystickId)
	{
		return false;
	}

	public bool OwnItem(string accountId, string shortCode)
	{
		return false;
	}

	private void ActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		if (newScene.name == "RoomScene")
		{
			destroyGamerWhenDisconnected = true;
		}
		else
		{
			destroyGamerWhenDisconnected = false;
		}
	}

	private void SceneUnloaded(Scene scene)
	{
		if (SceneManager.GetActiveScene() == scene)
		{
			ClearConToObserver();
		}
	}

	private static void UpdatePlayerSessionForServer(string playerId, string playerSessionId)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode)
		{
			return;
		}
		HeoGameProperty heoGameProperty = ServerAgent.singleton.heoGameProperty;
		Debug.LogFormat("UpdatePlayerSessionForServer: {0}, {1}, {2}, {3}, {4}", playerId, playerSessionId, heoGameProperty.id, heoGameProperty.ip, heoGameProperty.port);
		AwsLambdaClientForServer.singleton.UpdatePlayerSession(playerId, playerSessionId, heoGameProperty.id, heoGameProperty.ip, heoGameProperty.port, delegate(bool success)
		{
			if (success)
			{
				Debug.Log("UpdatePlayerSessionForServer: success");
			}
			else
			{
				Debug.LogError("UpdatePlayerSessionForServer: error");
			}
		});
	}

	private static void ClearPlayerSessionForServer(string playerId)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode)
		{
			return;
		}
		Debug.LogFormat("ClearPlayerSessionForServer: {0}", playerId);
		AwsLambdaClientForServer.singleton.ClearPlayerSession(playerId, delegate(bool success)
		{
			if (success)
			{
				Debug.Log("ClearPlayerSessionForServer: success");
			}
			else
			{
				Debug.LogError("ClearPlayerSessionForServer: error");
			}
		});
	}

	private void CheckGamerSessionId(BoltConnection connection)
	{
		LoginToken loginToken = (LoginToken)connection.AcceptToken;
		if (IsAnyGamerSessionIdValid(loginToken))
		{
			ConnectedAfterCheckGamerSessionId(connection);
			return;
		}
		DisconnectToken disconnectToken = new DisconnectToken
		{
			statusCode = StatusCode.InvalidPlayerSessionId_Server
		};
		connection.Disconnect(disconnectToken);
		Debug.LogFormat("[ServerManager] Disconnect InvalidPlayerSessionId, loginToken:{0}", loginToken);
	}

	private void ConnectedAfterCheckGamerSessionId(BoltConnection connection)
	{
		LoginToken loginToken = (LoginToken)connection.AcceptToken;
		if (string.IsNullOrEmpty(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.pwdHash))
		{
			ConnectedAfterCheckPassword(connection);
			return;
		}
		bool flag = false;
		for (int i = 0; i < 4; i++)
		{
			string text = loginToken.sessionId[i];
			if (!string.IsNullOrEmpty(text))
			{
				HeoGamer gamer = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.GetGamer(loginToken.playerId, text);
				if (gamer != null && gamer.isReserved)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			ConnectedAfterCheckPassword(connection);
			return;
		}
		if (string.IsNullOrEmpty(loginToken.inviterAccountInfoId))
		{
			HeoGameProperty.VerifyPwdHash(loginToken.password, SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.pwdHash, delegate(bool passwordCorrect)
			{
				if (passwordCorrect)
				{
					ConnectedAfterCheckPassword(connection);
				}
				else
				{
					DisconnectToken disconnectToken3 = new DisconnectToken
					{
						statusCode = StatusCode.PasswordIncorrect_Server
					};
					connection.Disconnect(disconnectToken3);
					RemoveAllGamerSessionId(loginToken);
					Debug.LogFormat("[ServerManager] Disconnect PasswordIncorrect, loginToken:{0}", loginToken);
				}
			});
			return;
		}
		NetworkAccountInfo networkAccountInfo = SingletonMonoBehaviour<NetworkAccountInfoManager>.singleton.GetNetworkAccountInfo(loginToken.inviterAccountInfoId);
		if (networkAccountInfo != null)
		{
			HeoGameProperty.VerifyInvitationToken(loginToken.invitationToken, networkAccountInfo.invitationToken, delegate(bool tokenCorrect)
			{
				if (tokenCorrect)
				{
					ConnectedAfterCheckPassword(connection);
				}
				else
				{
					DisconnectToken disconnectToken2 = new DisconnectToken
					{
						statusCode = StatusCode.PasswordIncorrect_Server
					};
					connection.Disconnect(disconnectToken2);
					RemoveAllGamerSessionId(loginToken);
					Debug.LogFormat("[ServerManager] Disconnect PasswordIncorrect, loginToken:{0}", loginToken);
				}
			});
		}
		else
		{
			DisconnectToken disconnectToken = new DisconnectToken
			{
				statusCode = StatusCode.PasswordIncorrect_Server
			};
			connection.Disconnect(disconnectToken);
			RemoveAllGamerSessionId(loginToken);
			Debug.LogFormat("[ServerManager] Disconnect PasswordIncorrect, loginToken:{0}", loginToken);
		}
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		string clientId = eventTemplate.GetStringParam(0);
		switch (eventId)
		{
		case ServerEventId.ExitGame:
		{
			List<GamerInfo> list = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Where((GamerInfo gamerInfo) => gamerInfo.accountId == clientId).ToList();
			for (int i = 0; i < list.Count; i++)
			{
				GamerInfo gamerInfo2 = list[i];
				if (SingletonMonoBehaviour<GameStateManager>.singleton == null || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.TeleportCharacters || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState > GameStateManager.GameState.WinnerGenerated)
				{
					DestroyGamer(gamerInfo2);
				}
				else if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
				{
					MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.GetMainController(gamerInfo2);
					if (mainController != null)
					{
						mainController.isAboutToDestroy = true;
					}
				}
			}
			if (clientIdToConnectionDic.TryGetValue(clientId, out var value))
			{
				DisconnectToken disconnectToken = new DisconnectToken();
				string stringParam2 = eventTemplate.GetStringParam(1);
				if (!string.IsNullOrEmpty(stringParam2))
				{
					if (Enum.IsDefined(typeof(StatusCode), stringParam2))
					{
						disconnectToken.statusCode = (StatusCode)Enum.Parse(typeof(StatusCode), stringParam2);
					}
					else
					{
						disconnectToken.statusCode = StatusCode.Unknown;
					}
				}
				value.Disconnect(disconnectToken);
			}
			else
			{
				Debug.LogErrorFormat("[ServerManager] does not contains clientId:{0}", clientId);
			}
			break;
		}
		case ServerEventId.AddAi:
		{
			int intParam = eventTemplate.GetIntParam(0);
			if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.gameModeType))
			{
				switch (intParam)
				{
				case 1:
					if (SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam1 < SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.maxCharacterNumInTeam1)
					{
						GenerateAiGamerInfo(intParam);
					}
					else
					{
						Debug.Log("[ServerManager] ServerEventId.AddAi fail team1 is full, can't add ai");
					}
					break;
				case 2:
					if (SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam2 < SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.maxCharacterNumInTeam2)
					{
						GenerateAiGamerInfo(intParam);
					}
					else
					{
						Debug.Log("[ServerManager] ServerEventId.AddAi fail team2 is full, can't add ai");
					}
					break;
				default:
					Debug.LogFormat("[ServerManager] ServerEventId.AddAi fail, invalid start index: {0}", intParam);
					break;
				}
			}
			else if (SingletonMonoBehaviour<GamerInfoManager>.singleton.GetCharacterNum() < SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.maxCharacterNum)
			{
				GenerateAiGamerInfo(intParam);
			}
			else
			{
				Debug.Log("[ServerManager] ServerEventId.AddAi fail, max players, can't add ai");
			}
			break;
		}
		case ServerEventId.RemoveAi:
			RemoveAiGamerInfo();
			break;
		case ServerEventId.GameSceneLoadDone:
		{
			string stringParam = eventTemplate.GetStringParam(1);
			Debug.Log("[ServerManager] newGameSceneLoadDoneAccountIdSet accountId:" + clientId + ", mapName:" + stringParam);
			if (stringParam == m_CurrentSceneName)
			{
				newGameSceneLoadDoneAccountIdSet.Add(clientId);
				gameSceneLoadDoneAccountIdSet.Add(clientId);
			}
			break;
		}
		}
	}

	void GamerInfo.ICharacterAfkCallbacks.OnCharacterAfkWarning(GamerInfo gamerInfo)
	{
		int num = 0;
		List<GamerInfo> gamerInfoList = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoList(gamerInfo.accountId);
		for (int i = 0; i < gamerInfoList.Count; i++)
		{
			GamerInfo gamerInfo2 = gamerInfoList[i];
			if (gamerInfo2.isAfkWarning)
			{
				num++;
			}
		}
		if (gamerInfo.isAfkWarning)
		{
			if (num == 1)
			{
				EventSender.SendServerToSpecialClientEvent(ClientEventId.AfkWarningInGameBegin, gamerInfo.accountId);
			}
		}
		else if (num == 0)
		{
			EventSender.SendServerToSpecialClientEvent(ClientEventId.AfkWarningInGameEnd, gamerInfo.accountId);
		}
	}

	void GamerInfo.ICharacterAfkCallbacks.OnCharacterAfk(GamerInfo gamerInfo)
	{
		List<GamerInfo> gamerInfoList = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoList(gamerInfo.accountId);
		for (int i = 0; i < gamerInfoList.Count; i++)
		{
			GamerInfo gamerInfo2 = gamerInfoList[i];
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.TeleportCharacters)
			{
				DestroyGamer(gamerInfo2);
			}
			else if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.GetMainController(gamerInfo2);
				if (mainController != null)
				{
					mainController.isAboutToDestroy = true;
				}
			}
		}
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.MatchMode)
		{
			DisconnectClient(gamerInfo.accountId, StatusCode.AwayFromKeyboard_Game_QuickMatch_Server);
		}
		else
		{
			DisconnectClient(gamerInfo.accountId, StatusCode.AwayFromKeyboard_Game_Room_Server);
		}
	}
}
