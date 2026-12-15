using System.Collections.Generic;
using System.Text;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.Managers;
using Recreate.Scripts.Network.OrchestratorAgent;
using Recreate.Scripts.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Network;

public class NetworkInfoManager : SingletonMonoBehaviour<NetworkInfoManager>, IEventHandler<ServerEventId>, IEventHandler<ClientEventId>, ServerAgent.IServerAgentCallbacks
{
	public interface INetworkTypeChangedCallbacks
	{
		void OnNetworkTypeChanged(NetworkType networkType);
	}

	public interface IOwnerAccountIdChangedCallback
	{
		void OnOwnerAccountIdChanged(string ownerAccountId);
	}

	public enum NetworkType
	{
		Unknown,
		MatchMode,
		RoomMode
	}

	private HashSet<INetworkTypeChangedCallbacks> m_NetworkTypeChangedCallbackses = new HashSet<INetworkTypeChangedCallbacks>();

	private HashSet<IOwnerAccountIdChangedCallback> m_OwnerAccountIdChangedCallbackses = new HashSet<IOwnerAccountIdChangedCallback>();

	public const int kMaxGameCountToMigrateToRoom = 40;

	private NetworkType m_NetworkType = NetworkType.Unknown;

	private HeoGameProperty m_HeoGameProperty;

	private int m_LoadedGameSceneCount = 0;

	private GameObject m_MapsLoopControllerGo;

	private string m_OwnerAccountId = string.Empty;

	private bool m_IsReceivedForceEndMessage = false;

	private float m_ForceEndTime = 60f;

	private float m_MigrateServerCreatedSuccessTime = 0f;

	private bool m_IsTryMigrated = false;

	private bool m_IsMigrateServerDone = false;

	private bool m_IsMigrateProcessDone = false;

	private bool m_IsCreateNewRoomSucceed = false;

	private int m_ConnectedCarbonBasedHeoGamersCountInLastFrame = 0;

	private const float kTimeToEndServer = 30f;

	private float m_CountDownTimeToEndServer = 30f;

	private bool m_EndServer = false;

	public NetworkType networkType
	{
		get
		{
			return m_NetworkType;
		}
		set
		{
			if (m_NetworkType == value)
			{
				return;
			}
			m_NetworkType = value;
			Debug.LogFormat("[NetworkInfoManager] New networkType:{0}", m_NetworkType);
			foreach (INetworkTypeChangedCallbacks networkTypeChangedCallbackse in m_NetworkTypeChangedCallbackses)
			{
				networkTypeChangedCallbackse.OnNetworkTypeChanged(m_NetworkType);
			}
			if (m_NetworkType == NetworkType.RoomMode && BoltNetwork.isServer)
			{
				BoltEntity boltEntity = BoltNetwork.Instantiate(BoltPrefabs.MapsLoopControllerNetworkEntity);
				boltEntity.SetScopeAll(inScope: true);
			}
		}
	}

	public HeoGameProperty heoGameProperty
	{
		get
		{
			return m_HeoGameProperty;
		}
		set
		{
			if (m_HeoGameProperty != value)
			{
				m_HeoGameProperty = value;
				if (m_HeoGameProperty != null)
				{
					Debug.LogFormat("[NetworkInfoManager] new heoGameProperty:{0}", m_HeoGameProperty);
				}
				else
				{
					Debug.LogFormat("[NetworkInfoManager] heoGameProperty set to null.");
				}
			}
		}
	}

	public int loadedGameSceneCount
	{
		get
		{
			return m_LoadedGameSceneCount;
		}
		set
		{
			if (m_LoadedGameSceneCount != value)
			{
				m_LoadedGameSceneCount = value;
				Debug.Log($"[NetworkInfoManager] loadedGameSceneCount:{m_LoadedGameSceneCount}");
			}
		}
	}

	public string ownerAccountId
	{
		get
		{
			return m_OwnerAccountId;
		}
		set
		{
			if (!(m_OwnerAccountId != value))
			{
				return;
			}
			m_OwnerAccountId = value;
			Debug.LogFormat("[NetworkInfoManager] new ownerAccountId:{0}", m_OwnerAccountId);
			foreach (IOwnerAccountIdChangedCallback ownerAccountIdChangedCallbackse in m_OwnerAccountIdChangedCallbackses)
			{
				ownerAccountIdChangedCallbackse.OnOwnerAccountIdChanged(m_OwnerAccountId);
			}
		}
	}

	public bool isLanMode
	{
		get
		{
			if (BoltNetwork.isServer)
			{
				return heoGameProperty.isLanMode;
			}
			if (BoltNetwork.isClient)
			{
				return SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode;
			}
			return false;
		}
	}

	public float migrateServerCreatedSuccessTime
	{
		get
		{
			return m_MigrateServerCreatedSuccessTime;
		}
		set
		{
			if (m_MigrateServerCreatedSuccessTime != value)
			{
				m_MigrateServerCreatedSuccessTime = value;
				Debug.LogFormat("[NetworkInfoManager] new migrateServerCreatedSuccessTime:{0}", m_MigrateServerCreatedSuccessTime);
			}
		}
	}

	public bool isTryMigrated
	{
		get
		{
			return m_IsTryMigrated;
		}
		set
		{
			if (m_IsTryMigrated != value)
			{
				m_IsTryMigrated = value;
				Debug.LogFormat("[NetworkInfoManager] new isTryMigrated:{0}", m_IsTryMigrated);
			}
		}
	}

	public bool isMigrateServerDone
	{
		get
		{
			return m_IsMigrateServerDone;
		}
		set
		{
			if (m_IsMigrateServerDone != value)
			{
				m_IsMigrateServerDone = value;
				Debug.LogFormat("[NetworkInfoManager] new isMigrateServerDone:{0}", m_IsMigrateServerDone);
			}
		}
	}

	public bool isMigrateProcessDone
	{
		get
		{
			return m_IsMigrateProcessDone;
		}
		set
		{
			if (m_IsMigrateProcessDone != value)
			{
				m_IsMigrateProcessDone = value;
				Debug.LogFormat("[NetworkInfoManager] new isMigrateProcessDone:{0}", m_IsMigrateProcessDone);
			}
		}
	}

	public bool isCreateNewRoomSucceed
	{
		get
		{
			return m_IsCreateNewRoomSucceed;
		}
		set
		{
			if (m_IsCreateNewRoomSucceed != value)
			{
				m_IsCreateNewRoomSucceed = value;
				Debug.LogFormat("[NetworkInfoManager] new isCreateNewRoomSucceed:{0}", m_IsCreateNewRoomSucceed);
			}
		}
	}

	public void AddNetworkTypeChangeCallback(INetworkTypeChangedCallbacks callbacks)
	{
		m_NetworkTypeChangedCallbackses.Add(callbacks);
	}

	public void RemoveNetworkTypeChangeCallback(INetworkTypeChangedCallbacks callbacks)
	{
		m_NetworkTypeChangedCallbackses.Remove(callbacks);
	}

	public void AddOwnerAccountIdChangedCallback(IOwnerAccountIdChangedCallback callbacks)
	{
		m_OwnerAccountIdChangedCallbackses.Add(callbacks);
	}

	public void RemoveOwnerAccountIdChangedCallback(IOwnerAccountIdChangedCallback callbacks)
	{
		m_OwnerAccountIdChangedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.RequestAllLogText, this);
		loadedGameSceneCount = 0;
		SceneManager.activeSceneChanged += ActiveSceneChanged;
		if (BoltNetwork.isServer)
		{
			ServerAgent.singleton.RegisterServerAgentCallbacks(this);
		}
		else if (BoltNetwork.isClient)
		{
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ServerForceToEnd, this);
		}
	}

	private void Update()
	{
		if (heoGameProperty == null)
		{
			if (BoltNetwork.isServer)
			{
				if (ServerAgent.singleton.heoGameProperty != null)
				{
					if (ServerAgent.singleton.heoGameProperty.isLanMode)
					{
						ServerAgent.singleton.heoGameProperty.pwdHash = SingletonMonoBehaviour<StaticGameInfo>.singleton.passwordHash;
						ServerAgent.singleton.heoGameProperty.ip = HelperUtil.GetLocalIPAddress();
						ServerAgent.singleton.heoGameProperty.port = BoltNetwork.UdpSocket.LanEndPoint.Port;
					}
					heoGameProperty = ServerAgent.singleton.heoGameProperty;
					if (m_HeoGameProperty.isRoomMode)
					{
						networkType = NetworkType.RoomMode;
					}
					else
					{
						networkType = NetworkType.MatchMode;
					}
					GenerateAllMigrateAiGamer();
				}
			}
			else if (BoltNetwork.isClient)
			{
				heoGameProperty = new HeoGameProperty();
			}
		}
		if (BoltNetwork.isServer)
		{
			if (!m_EndServer && heoGameProperty != null && !heoGameProperty.isLanMode)
			{
				int allConnectedCarbonBasedHeoGamersCount = heoGameProperty.GetAllConnectedCarbonBasedHeoGamersCount();
				if (networkType == NetworkType.RoomMode && m_ConnectedCarbonBasedHeoGamersCountInLastFrame > 0 && allConnectedCarbonBasedHeoGamersCount == 0 && (!heoGameProperty.isMigratedRoom || heoGameProperty.migratedGamer.Count == 0))
				{
					m_EndServer = true;
					Debug.LogFormat("[NetworkInfoManager] end server because of account disconnected");
				}
				if (!m_EndServer)
				{
					if (allConnectedCarbonBasedHeoGamersCount == 0)
					{
						if (m_CountDownTimeToEndServer > 0f)
						{
							m_CountDownTimeToEndServer -= Time.deltaTime;
							if (m_CountDownTimeToEndServer <= 0f)
							{
								m_CountDownTimeToEndServer = 0f;
								m_EndServer = true;
								Debug.LogFormat("[NetworkInfoManager] end server because of time out");
							}
						}
					}
					else
					{
						m_CountDownTimeToEndServer = 30f;
					}
				}
				if (m_EndServer)
				{
					ServerManager.singleton.isServerEnded = true;
					ServerAgent.singleton.EndServer();
				}
				if (m_ConnectedCarbonBasedHeoGamersCountInLastFrame != allConnectedCarbonBasedHeoGamersCount)
				{
					m_ConnectedCarbonBasedHeoGamersCountInLastFrame = allConnectedCarbonBasedHeoGamersCount;
					Debug.LogFormat("[NetworkInfoManager] new ConnectedCarbonBasedHeoGamersCountInLastFrame:{0}", m_ConnectedCarbonBasedHeoGamersCountInLastFrame);
				}
			}
			if (m_IsReceivedForceEndMessage && m_ForceEndTime > 0f)
			{
				m_ForceEndTime -= Time.unscaledDeltaTime;
				if (m_ForceEndTime <= 0f)
				{
					ServerAgent.singleton.StopBackFill();
					ServerManager.singleton.DisconnectAllPlayer(StatusCode.ForceEnd_Server);
				}
			}
		}
		AutoCreateSingleton<NetworkHelperManager>.singleton.Update();
		AutoCreateSingleton<DetachedBaseNetworkEntityManager>.singleton.Update();
		AutoCreateSingleton<BaseRecycleMonitorNetworkEntityManager>.singleton.Update();
		AutoCreateSingleton<CharacterNetworkEntityManager>.singleton.Update();
	}

	private void FixedUpdate()
	{
		AutoCreateSingleton<DetachedWeaponNetworkEntityManager>.singleton.FixedUpdate();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			AutoCreateSingleton<DetachedTransNetworkEntityManager>.singleton.FixedUpdateServerLogic();
		}
		AutoCreateSingleton<CharacterNetworkEntityManager>.singleton.FixedUpdate();
		AutoCreateSingleton<DetachedPrimitiveTypeNetworkEntityManager>.singleton.FixedUpdate();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		DestroyMapsLoopController();
		m_NetworkTypeChangedCallbackses.Clear();
		m_OwnerAccountIdChangedCallbackses.Clear();
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.RequestAllLogText, this);
		if (!BoltNetwork.isServer && BoltNetwork.isClient)
		{
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ServerForceToEnd, this);
		}
		SceneManager.activeSceneChanged -= ActiveSceneChanged;
	}

	private void GenerateAllMigrateAiGamer()
	{
		List<HeoGamer> allGamers = heoGameProperty.GetAllGamers();
		Debug.LogFormat("[NetworkInfoManager] GenerateAllMigrateAiGamer:{0}", allGamers.Count);
		for (int i = 0; i < allGamers.Count; i++)
		{
			HeoGamer heoGamer = allGamers[i];
			if (heoGamer.isReserved && heoGamer.accountId == "AiClientId")
			{
				ServerManager.singleton.GenerateAiGamerInfo(heoGamer);
			}
		}
	}

	private void DestroyMapsLoopController()
	{
		Object.Destroy(m_MapsLoopControllerGo);
		m_MapsLoopControllerGo = null;
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		if (eventId == ServerEventId.RequestAllLogText)
		{
			string allLogStr = SingletonMonoBehaviour<LogHelper>.singleton.GetAllLogStr();
			string stringParam = eventTemplate.GetStringParam(0);
			BoltConnection connection = ServerManager.singleton.GetConnection(stringParam);
			connection.SetStreamBandwidth(20480);
			byte[] bytes = Encoding.UTF8.GetBytes(allLogStr);
			connection.StreamBytes(NetworkManager.serverLogChannelName, bytes);
		}
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId eventId, EventParamTemplate eventTemplate)
	{
	}

	private void ActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		if (BoltNetwork.isServer)
		{
			string text = newScene.name;
			if (text != "NetworkDefaultScene" && heoGameProperty != null && heoGameProperty.isLanMode && SingletonMonoBehaviour<GamerInfoManager>.singleton.allAiGamerInfo.Count == 0)
			{
				GenerateAllMigrateAiGamer();
			}
			if (HelperUtil.IsGameScene(text))
			{
				loadedGameSceneCount++;
			}
		}
	}

	void ServerAgent.IServerAgentCallbacks.OnServerIsForcedToEnd()
	{
		m_IsReceivedForceEndMessage = true;
		EventSender.SendServerToAllClientEvent(ClientEventId.ServerForceToEnd);
	}
}
