using Network;
using Network.Account;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerOnlineStateManager : SingletonMonoBehaviour<PlayerOnlineStateManager>, NetworkInfoManager.INetworkTypeChangedCallbacks
{
	public enum OnlineState
	{
		Idle,
		InCustomGameRoom,
		InLocalGameRoom,
		InQuickMatchGame,
		InCustomGameGame,
		InLocalGameGame
	}

	private OnlineState m_OnlineState = OnlineState.Idle;

	private bool m_IsInvisible = false;

	public OnlineState onlineState
	{
		get
		{
			return m_OnlineState;
		}
		private set
		{
			if (m_OnlineState != value)
			{
				m_OnlineState = value;
				Debug.LogFormat("[PlayerOnlineStateManager] new onlineState:{0}", m_OnlineState);
				UpdateAccountState();
			}
		}
	}

	public bool isInvisible
	{
		get
		{
			return m_IsInvisible;
		}
		set
		{
			if (m_IsInvisible != value)
			{
				m_IsInvisible = value;
				Debug.LogFormat("[PlayerOnlineStateManager] new isInvisible:{0}", m_IsInvisible);
				UpdateAccountState();
			}
		}
	}

	private void Start()
	{
		SceneManager.activeSceneChanged += OnActiveSceneChanged;
	}

	private void OnActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		if (HelperUtil.IsGameScene(newScene.name))
		{
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
			{
				onlineState = OnlineState.InLocalGameGame;
			}
			else if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.MatchMode)
			{
				onlineState = OnlineState.InQuickMatchGame;
			}
			else if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.RoomMode)
			{
				onlineState = OnlineState.InCustomGameGame;
			}
			else
			{
				SingletonMonoBehaviour<NetworkInfoManager>.singleton.AddNetworkTypeChangeCallback(this);
			}
		}
		else if (newScene.name == "RoomScene")
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
			{
				onlineState = OnlineState.InCustomGameRoom;
			}
			else
			{
				onlineState = OnlineState.InLocalGameRoom;
			}
		}
		else if (newScene.name == "HallScene")
		{
			onlineState = OnlineState.Idle;
		}
	}

	public void UpdateAccountState()
	{
		Debug.LogFormat("[PlayerOnlineStateManager] UpdateAccountState");
		if (AccountManager.singleton.isAuthenticated)
		{
			AccountInfo.State state = AccountInfo.State.Idle;
			switch (onlineState)
			{
			case OnlineState.Idle:
				state = AccountInfo.State.Idle;
				break;
			case OnlineState.InCustomGameRoom:
				state = AccountInfo.State.InRoom;
				break;
			case OnlineState.InLocalGameRoom:
				state = AccountInfo.State.Idle;
				break;
			case OnlineState.InQuickMatchGame:
				state = AccountInfo.State.InRoom;
				break;
			case OnlineState.InCustomGameGame:
				state = AccountInfo.State.InRoom;
				break;
			case OnlineState.InLocalGameGame:
				state = AccountInfo.State.Idle;
				break;
			}
			AccountManager.singleton.UpdateState(state);
		}
	}

	void NetworkInfoManager.INetworkTypeChangedCallbacks.OnNetworkTypeChanged(NetworkInfoManager.NetworkType networkType)
	{
		switch (networkType)
		{
		case NetworkInfoManager.NetworkType.MatchMode:
			onlineState = OnlineState.InQuickMatchGame;
			break;
		case NetworkInfoManager.NetworkType.RoomMode:
			onlineState = OnlineState.InCustomGameGame;
			break;
		}
	}
}
