using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Bolt;
using I2.Loc;
using Network.Account;
using Recreate.Scripts.Network.DeJitter;
using Recreate.Scripts.Network.Utilities;
using UdpKit;
using Ui;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Network;

public class ClientManager : NetworkManager
{
	public interface IDisconnectedCallbacks
	{
		void OnDisconnected(StatusCode statusCode);
	}

	public interface IBackToHallSceneCallbacks
	{
		void OnBackToHallScene(StaticGameInfo.ShowHallSceneMode showHallSceneMode, bool needLoadingSceneAnim, Action<float, Action> onLoadingSceneAnimComplete, float animTime = 1f);
	}

	public interface IConnectionStatesCallback
	{
		void OnConnectSucceeded();

		void OnConnectFailed();
	}

	private HashSet<IDisconnectedCallbacks> m_DisconnectedCallbackses = new HashSet<IDisconnectedCallbacks>();

	private HashSet<IBackToHallSceneCallbacks> m_BackToHallSceneCallbackses = new HashSet<IBackToHallSceneCallbacks>();

	private static int s_RequestCounter = 0;

	private static ClientManager s_Singleton;

	public UdpEndPoint serverEndPoint;

	public LoginToken token;

	public static BoltConnection currentConnection;

	private IEnumerator m_ReloadCoroutine;

	private int m_MainThreadId;

	private bool m_IsLoadingScene;

	private bool m_IsConnectingToServer = false;

	private float m_ConnectStartTime;

	private Action<float, Action> m_OnLoadingSceneAnimComplete;

	private HashSet<IConnectionStatesCallback> m_IConnectionStatesCallbacks = new HashSet<IConnectionStatesCallback>();

	private HeoDejitterManager m_DejitterManager;

	public static ClientManager singleton => s_Singleton;

	public void AddDisconnectedCallback(IDisconnectedCallbacks callbacks)
	{
		m_DisconnectedCallbackses.Add(callbacks);
	}

	public void RemoveDisconnectedCallback(IDisconnectedCallbacks callbacks)
	{
		m_DisconnectedCallbackses.Remove(callbacks);
	}

	public void AddBackToHallSceneCallback(IBackToHallSceneCallbacks callbacks)
	{
		m_BackToHallSceneCallbackses.Add(callbacks);
	}

	public void RemoveBackToHallSceneCallback(IBackToHallSceneCallbacks callbacks)
	{
		m_BackToHallSceneCallbackses.Remove(callbacks);
	}

	public static void Init()
	{
		if (s_Singleton == null)
		{
			try
			{
				GameObject gameObject = new GameObject();
				gameObject.name = typeof(ClientManager).Name;
				GameObject gameObject2 = gameObject;
				gameObject2.AddComponent<ClientManager>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject2);
				s_Singleton = gameObject2.GetComponent<ClientManager>();
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("Failed to create ClientManager, Reason is {0}, Hint: {1}", ex.Message, " please call Init() in Main Thread before using Connect()");
			}
			singleton.m_MainThreadId = Thread.CurrentThread.ManagedThreadId;
		}
	}

	public void AddConnectionStatesCallback(IConnectionStatesCallback callback)
	{
		m_IConnectionStatesCallbacks.Add(callback);
	}

	public void RemoveConnectionStatesCallback(IConnectionStatesCallback callback)
	{
		m_IConnectionStatesCallbacks.Remove(callback);
	}

	private void Start()
	{
		SceneManager.activeSceneChanged += OnActiveSceneChanged;
	}

	protected override void OnDestroy()
	{
		currentConnection = null;
		SceneManager.activeSceneChanged -= OnActiveSceneChanged;
		if (m_DejitterManager != null)
		{
			UnityEngine.Object.Destroy(m_DejitterManager);
		}
		base.OnDestroy();
	}

	private IEnumerator WaitAndBackToHallScene(StaticGameInfo.ShowHallSceneMode mode, bool needAnim)
	{
		Debug.LogFormat("[ClientManager] WaitAndBackToHallScene showHallSceneMode: {0}, m_NeedLoadingSceneAnim: {1}", mode, needAnim);
		yield return new WaitWhile(() => m_IsLoadingScene);
		BackToHallSceneCallback(mode, needAnim, m_OnLoadingSceneAnimComplete);
	}

	private void OnActiveSceneChanged(Scene oldScene, Scene newScene)
	{
		m_IsLoadingScene = false;
	}

	private IEnumerator ReloadDelayed()
	{
		yield return new WaitForSeconds(2f);
		Debug.Log("Send reload event");
		ReloadEvent ev = ReloadEvent.Create();
		ev.Send();
	}

	public void Connect(UdpEndPoint endPoint, LoginToken token)
	{
		Debug.LogFormat("[ClientManager] Connect endPoint:{0}, loginToken:{1}", endPoint, token);
		serverEndPoint = endPoint;
		this.token = token;
		this.token.requestCounter = s_RequestCounter++;
		if (m_MainThreadId != Thread.CurrentThread.ManagedThreadId)
		{
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(ConnectInMainThread);
		}
		else
		{
			ConnectInMainThread();
		}
	}

	private void ConnectInMainThread()
	{
		Debug.LogFormat("[ClientManager] ConnectInMainThread");
		if (m_IsConnectingToServer)
		{
			Debug.LogErrorFormat("[ClientManager] is connecting server, cannot start connecting now.");
			return;
		}
		m_IsConnectingToServer = true;
		TryStartBolt();
	}

	private void TryStartBolt()
	{
		Debug.LogFormat("[ClientManager] TryStartBolt");
		if (BoltNetwork.isRunning)
		{
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(TryStartBolt, 1f);
		}
		else if (m_IsConnectingToServer)
		{
			Debug.LogFormat("[ClientManager] Start BoltNetwork Client");
			BoltLauncher.StartClient();
		}
	}

	private void ConnectToServer()
	{
		Debug.LogFormat("[ClientManager] ConnectToServer Connect to {0}:{1}, loginToken = {2}", serverEndPoint.Address, serverEndPoint.Port, token);
		StartCoroutine(SingletonMonoBehaviour<StaticGameInfo>.singleton.CheckInternetConnection());
		SingletonMonoBehaviour<StaticGameInfo>.singleton.SaveLastServerInfo(serverEndPoint.Address.ToString(), serverEndPoint.Port);
		BoltNetwork.Connect(serverEndPoint, token);
	}

	public void StartSearchLanGames()
	{
		serverEndPoint = default(UdpEndPoint);
		token = null;
		if (BoltNetwork.isRunning)
		{
			BoltNetwork.EnableLanBroadcast();
		}
		else
		{
			BoltLauncher.StartClient();
		}
	}

	public static void Disconnect()
	{
		Debug.LogFormat("[ClientManager] Disconnect");
		BoltLauncher.Shutdown();
	}

	public static void DisconnectConnection(DisconnectToken disconnectToken)
	{
		Debug.LogFormat("[ClientManager] DisconnectConnection disconnectToken:{0}", disconnectToken);
		currentConnection?.Disconnect(disconnectToken);
	}

	public override void BoltStartBegin()
	{
		base.BoltStartBegin();
	}

	public override void BoltStartDone()
	{
		Debug.LogFormat("[ClientManager] BoltStartDone");
		Debug.Log("[ClientManager] I am client!!!");
		if (serverEndPoint == default(UdpEndPoint))
		{
			Debug.LogFormat("[ClientManager] Start search Lan Game");
			StartSearchLanGames();
		}
		else
		{
			Debug.LogFormat("[ClientManager] BoltStartDone ConnectToServer");
			ConnectToServer();
		}
	}

	public override void BoltStartFailed()
	{
		Debug.LogErrorFormat("[ClientManager] Start Bolt failed! Any Bolt network feature will not be available");
	}

	public override void Connected(BoltConnection connection)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.greenPhysicsAndBehaviourManager != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.greenPhysicsAndBehaviourManager.physicsCountPerFixedUpdate = 1;
		}
		m_IsConnectingToServer = false;
		currentConnection = connection;
		LoginToken loginToken = (LoginToken)currentConnection.AcceptToken;
		Debug.LogFormat("[ClientManager] Connected loginToken:{0}", loginToken);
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
		if (SingletonMonoBehaviour<OtherGamerInfoManager>.singleton != null)
		{
			GameObject gameObject2 = SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.gameObject;
			OtherGamerInfoManagerNetworkEntity component2 = gameObject2.GetComponent<OtherGamerInfoManagerNetworkEntity>();
			if (component2 == null)
			{
				component2 = gameObject2.AddComponent<OtherGamerInfoManagerNetworkEntity>();
			}
		}
		SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId = loginToken.playerId;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected = true;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.anotherRoomId = string.Empty;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.previousSessionId = string.Empty;
		m_DejitterManager = base.gameObject.AddComponent<HeoDejitterManager>();
		foreach (IConnectionStatesCallback iConnectionStatesCallback in m_IConnectionStatesCallbacks)
		{
			iConnectionStatesCallback.OnConnectSucceeded();
		}
	}

	public override void ConnectFailed(UdpEndPoint endpoint, IProtocolToken token)
	{
		if (!m_IsConnectingToServer)
		{
			return;
		}
		m_IsConnectingToServer = false;
		Debug.LogWarningFormat("[ClientManager] Connect to {0}, failed, loginToken = {1}", endpoint, (LoginToken)token);
		SingletonMonoBehaviour<LoadingScene>.singleton.DestroyLoadingSceneUi();
		foreach (IConnectionStatesCallback iConnectionStatesCallback in m_IConnectionStatesCallbacks)
		{
			iConnectionStatesCallback.OnConnectFailed();
		}
		if (SceneManager.GetActiveScene().name != "HallScene")
		{
			Debug.LogFormat("[ClientManager] ConnectFailed currentActiveScene: {0}", SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene);
			Action<float, Action> a = null;
			a = ((!HelperUtil.IsGameScene(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene)) ? ((Action<float, Action>)Delegate.Combine(a, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.OnlineGameToOnlineMenu))) : ((Action<float, Action>)Delegate.Combine(a, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.BackToOnlineMenu))));
			BackToHallSceneCallback(StaticGameInfo.ShowHallSceneMode.RoomList, needAnim: false, a, 0f);
		}
		SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
		if (!AccountManager.singleton.accountInfo.isOnline)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.showIsOfflineMessageBox = true;
		}
	}

	public override void Disconnected(BoltConnection connection)
	{
		if (m_DejitterManager != null)
		{
			UnityEngine.Object.Destroy(m_DejitterManager);
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.greenPhysicsAndBehaviourManager != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.greenPhysicsAndBehaviourManager.physicsCountPerFixedUpdate = 2;
		}
		LoginToken arg = (LoginToken)connection.AcceptToken;
		StatusCode statusCode = StatusCode.Unknown;
		DisconnectToken disconnectToken = (DisconnectToken)connection.DisconnectToken;
		if (disconnectToken != null)
		{
			statusCode = disconnectToken.statusCode;
		}
		Debug.Log($"[ClientManager] Disconnected loginToken:{arg}, statusCode:{statusCode}");
		if ((statusCode == StatusCode.AwayFromKeyboard_Game_QuickMatch_Server || statusCode == StatusCode.AwayFromKeyboard_Game_Room_Server || statusCode == StatusCode.Esc_Match_Server || statusCode == StatusCode.Esc_Room_Server || statusCode == StatusCode.DisconnectForJoinOrAcceptInvite_Server || statusCode == StatusCode.DisconnectForJoinOrAcceptInvite_Client) && SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			SingletonMonoBehaviour<PlayStatistics>.singleton.ReportQuitEvent(SingletonMonoBehaviour<BaseGameController>.singleton.gameTimePassed);
		}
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
		currentConnection = null;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId = "LocalClientId";
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected = false;
		bool flag = true;
		bool flag2 = true;
		StaticGameInfo.ShowHallSceneMode showHallSceneMode = StaticGameInfo.ShowHallSceneMode.Default;
		if (statusCode != 0 && statusCode != StatusCode.DisconnectForLoadingTooLong_Client)
		{
			flag = IsNeedBackToHallScene(disconnectToken.statusCode);
			switch (disconnectToken.statusCode)
			{
			case StatusCode.PasswordIncorrect_Server:
				showHallSceneMode = StaticGameInfo.ShowHallSceneMode.RoomList;
				m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, (Action<float, Action>)delegate
				{
					string incorrect_password_for_the_lobby = ScriptLocalization.Tips.Incorrect_password_for_the_lobby;
					SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(incorrect_password_for_the_lobby);
				});
				break;
			case StatusCode.RoomFull_Server:
				showHallSceneMode = StaticGameInfo.ShowHallSceneMode.RoomList;
				m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, (Action<float, Action>)delegate
				{
					string this_game_is_full = ScriptLocalization.Tips.This_game_is_full;
					SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(this_game_is_full);
				});
				break;
			case StatusCode.AwayFromKeyboard_Room_Server:
			case StatusCode.AwayFromKeyboard_Game_Room_Server:
				m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, (Action<float, Action>)delegate
				{
					string kicked_out = ScriptLocalization.MessageBox.Kicked_out;
					SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(kicked_out, null, dontDestroyOnLoad: true);
				});
				break;
			case StatusCode.KickedOut_Server:
				m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, (Action<float, Action>)delegate
				{
					string removed_by_owner = ScriptLocalization.MessageBox.Removed_by_owner;
					SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(removed_by_owner, null, dontDestroyOnLoad: true);
				});
				break;
			case StatusCode.MigrateServer_Server:
				m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, (Action<float, Action>)delegate
				{
					string failed_to_join = ScriptLocalization.MessageBox.Failed_to_join;
					SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(failed_to_join, null, dontDestroyOnLoad: true);
				});
				break;
			case StatusCode.ForceEnd_Server:
				m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, (Action<float, Action>)delegate
				{
					string game_ended = ScriptLocalization.MessageBox.Game_ended;
					SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(game_ended, null, dontDestroyOnLoad: true);
				});
				break;
			}
			switch (disconnectToken.statusCode)
			{
			case StatusCode.KickedOut_Server:
			case StatusCode.ExitGame_Room_Custom_Server:
			case StatusCode.AwayFromKeyboard_Room_Server:
				flag2 = false;
				m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.OnlineGameToOnlineMenu));
				showHallSceneMode = StaticGameInfo.ShowHallSceneMode.RoomList;
				break;
			case StatusCode.AwayFromKeyboard_Game_Room_Server:
			case StatusCode.DisconnectForJoinOrAcceptInvite_Server:
			case StatusCode.Esc_Room_Server:
				flag2 = true;
				m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.BackToOnlineMenu));
				showHallSceneMode = StaticGameInfo.ShowHallSceneMode.RoomList;
				break;
			case StatusCode.PasswordIncorrect_Server:
			case StatusCode.RoomFull_Server:
			{
				string currentActiveScene = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene;
				bool flag3 = HelperUtil.IsGameScene(currentActiveScene);
				showHallSceneMode = StaticGameInfo.ShowHallSceneMode.RoomList;
				if (flag3)
				{
					flag2 = true;
					m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.BackToOnlineMenu));
				}
				else if (currentActiveScene == "RoomScene")
				{
					flag2 = false;
					m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.OnlineGameToOnlineMenu));
				}
				break;
			}
			case StatusCode.AwayFromKeyboard_Game_QuickMatch_Server:
				flag2 = true;
				m_OnLoadingSceneAnimComplete = SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.BackToMainMenu;
				showHallSceneMode = StaticGameInfo.ShowHallSceneMode.Default;
				break;
			case StatusCode.MigrateServer_Server:
			{
				MigrateServerBase migrateServerBase = UnityEngine.Object.FindObjectOfType<MigrateServerBase>();
				if (migrateServerBase == null || !migrateServerBase.isInfoReceivedFromServer)
				{
					Debug.LogFormat("[ClientManager] Disconnected MigrateServer");
					flag = true;
					flag2 = true;
					m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.BackToOnlineMenu));
					showHallSceneMode = StaticGameInfo.ShowHallSceneMode.RoomList;
				}
				break;
			}
			case StatusCode.ForceEnd_Server:
				if (SingletonMonoBehaviour<MenuUiRoot>.singleton.isInOnLineRoom())
				{
					flag2 = false;
					m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.OnlineGameToOnlineMenu));
				}
				else
				{
					flag2 = true;
					m_OnLoadingSceneAnimComplete = (Action<float, Action>)Delegate.Combine(m_OnLoadingSceneAnimComplete, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.BackToOnlineMenu));
				}
				showHallSceneMode = StaticGameInfo.ShowHallSceneMode.RoomList;
				break;
			}
			if ((disconnectToken.statusCode == StatusCode.PasswordIncorrect_Server || disconnectToken.statusCode == StatusCode.RoomFull_Server) && SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
			}
		}
		else
		{
			Debug.Log($"[ClientManager] Disconnected isOnline:{AccountManager.singleton.accountInfo.isOnline}");
			bool isOnline = AccountManager.singleton.accountInfo.isOnline;
			if (statusCode == StatusCode.Unknown || !isOnline)
			{
				if (SingletonMonoBehaviour<MenuUiRoot>.singleton.isInOnLineRoom())
				{
					flag2 = false;
					m_OnLoadingSceneAnimComplete = SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.OnlineGameToMainMenu;
				}
				else
				{
					m_OnLoadingSceneAnimComplete = SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.BackToMainMenu;
				}
				SingletonMonoBehaviour<StaticGameInfo>.singleton.showIsOfflineMessageBox = true;
			}
			switch (statusCode)
			{
			case StatusCode.DisconnectForLoadingTooLong_Client:
				showHallSceneMode = StaticGameInfo.ShowHallSceneMode.RoomList;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.showLoadingTooLongMessageBox = true;
				break;
			case StatusCode.DisconnectForJoinOrAcceptInvite_Client:
				if (isOnline)
				{
					flag2 = false;
					m_OnLoadingSceneAnimComplete = SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.OnlineGameToOnlineMenu;
					showHallSceneMode = StaticGameInfo.ShowHallSceneMode.RoomList;
				}
				break;
			}
		}
		foreach (IDisconnectedCallbacks disconnectedCallbackse in m_DisconnectedCallbackses)
		{
			disconnectedCallbackse.OnDisconnected(statusCode);
		}
		Debug.Log($"[ClientManager] Disconnected showHallSceneMode:{showHallSceneMode}, needLoadingSceneAnim:{flag2}");
		if (flag)
		{
			if (SceneManager.GetActiveScene().name == "HallScene")
			{
				if (m_IsLoadingScene)
				{
					StartCoroutine(WaitAndBackToHallScene(showHallSceneMode, flag2));
				}
				else
				{
					SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
				}
			}
			else
			{
				BackToHallSceneCallback(showHallSceneMode, flag2, m_OnLoadingSceneAnimComplete);
			}
		}
		m_OnLoadingSceneAnimComplete = null;
	}

	public override void SceneLoadLocalBegin(string scene)
	{
		m_IsLoadingScene = true;
		base.SceneLoadLocalBegin(scene);
		Scene activeScene = SceneManager.GetActiveScene();
		Debug.LogFormat("[ClientManager] SceneLoadLocalBegin newScene: {0}, currentScene: {1}", scene, activeScene.name);
		if (HelperUtil.IsGameScene(scene) || HelperUtil.IsGameScene(activeScene.name))
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(scene);
		}
		if (HelperUtil.IsGameScene(scene))
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
		}
	}

	public override void SceneLoadLocalDone(string scene)
	{
		m_IsLoadingScene = false;
		base.SceneLoadLocalDone(scene);
	}

	private bool IsNeedBackToHallScene(StatusCode statusCode)
	{
		if (statusCode == StatusCode.MigrateServer_Server)
		{
			return false;
		}
		return true;
	}

	public void BackToHallSceneCallback(StaticGameInfo.ShowHallSceneMode mode, bool needAnim, Action<float, Action> onComplete, float animTime = 1f)
	{
		Debug.LogFormat("[ClientManager] BackToHallSceneCallback showHallSceneMode: {0}, m_NeedLoadingSceneAnim: {1}, animTime: {2}", mode, needAnim, animTime);
		foreach (IBackToHallSceneCallbacks backToHallSceneCallbackse in m_BackToHallSceneCallbackses)
		{
			backToHallSceneCallbackse.OnBackToHallScene(mode, needAnim, onComplete, animTime);
		}
	}
}
