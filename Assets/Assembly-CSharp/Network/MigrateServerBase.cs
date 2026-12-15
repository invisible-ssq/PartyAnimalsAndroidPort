using System;
using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using Network.Account;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.OrchestratorAgent;
using UdpKit;
using Ui;
using UnityEngine;

namespace Network;

public class MigrateServerBase : MonoBehaviour, ClientManager.IDisconnectedCallbacks
{
	public bool m_MigrateServerRequested = false;

	public const float kWaitTimeForSyncMigrateInfoToClient = 2f;

	protected LoginToken loginToken { get; set; }

	public bool isInfoReceivedFromServer => loginToken != null;

	private void Awake()
	{
		Debug.LogFormat("[MigrateServerBase] Awake");
	}

	protected virtual void Start()
	{
		if (ClientManager.singleton != null)
		{
			ClientManager.singleton.AddDisconnectedCallback(this);
		}
	}

	protected void Update()
	{
		if (!BoltNetwork.isServer && loginToken == null && SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo != null && !string.IsNullOrEmpty(SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo.id) && !string.IsNullOrEmpty(SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo.ip) && SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo.port != 0)
		{
			SetNextConnectLoginToken();
		}
	}

	protected virtual void OnDestroy()
	{
		if (ClientManager.singleton != null)
		{
			ClientManager.singleton.RemoveDisconnectedCallback(this);
		}
	}

	public virtual void MigrateServerCreateDone(HeoGameProperty heoGameProperty)
	{
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.isMigrateServerDone = true;
		if (heoGameProperty == null)
		{
			Debug.LogFormat("[MigrateServerBase] MigrateServerCreateDone heoGameProperty is null.");
			return;
		}
		Debug.LogFormat("[MigrateServerBase] MigrateServerCreateDone heoGameProperty:{0}", heoGameProperty.ToString());
		if (string.IsNullOrEmpty(heoGameProperty.ip))
		{
			Debug.LogFormat("[MigrateServerBase] MigrateServerCreateDone heoGameProperty.ip is null.");
			return;
		}
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.migrateServerCreatedSuccessTime = Time.realtimeSinceStartup;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.isCreateNewRoomSucceed = true;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo.id = heoGameProperty.id;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo.ip = heoGameProperty.ip;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo.port = heoGameProperty.port;
		SetNewGamerSessionId(heoGameProperty);
	}

	public void BackupAllHeoGamersForLan()
	{
		Debug.Log("[MigrateServerBase] BackupAllHeoGamersForLan");
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.migratedGamer.Clear();
		List<HeoGamer> allGamers = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.GetAllGamers();
		for (int i = 0; i < allGamers.Count; i++)
		{
			HeoGamer heoGamer = allGamers[i];
			heoGamer.isReserved = true;
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.migratedGamer.Add(heoGamer.GetKey(), heoGamer);
		}
	}

	public void SetNewGamerSessionId(HeoGameProperty heoGameProperty)
	{
		Debug.LogFormat("[MigrateServerBase] SetNewGamerSessionId heoGameProperty:{0}", heoGameProperty);
		Dictionary<string, List<HeoGamer>> dictionary = new Dictionary<string, List<HeoGamer>>();
		List<HeoGamer> allGamers = heoGameProperty.GetAllGamers();
		for (int i = 0; i < allGamers.Count; i++)
		{
			HeoGamer heoGamer = allGamers[i];
			List<HeoGamer> value = null;
			if (!dictionary.TryGetValue(heoGamer.accountId, out value))
			{
				value = new List<HeoGamer>();
				dictionary.Add(heoGamer.accountId, value);
			}
			value.Add(heoGamer);
		}
		foreach (KeyValuePair<string, List<HeoGamer>> item in dictionary)
		{
			if (item.Key == "AiClientId")
			{
				continue;
			}
			NetworkAccountInfo networkAccountInfo = SingletonMonoBehaviour<NetworkAccountInfoManager>.singleton.GetNetworkAccountInfo(item.Key);
			if (networkAccountInfo != null)
			{
				for (int j = 0; j < 4; j++)
				{
					if (j < item.Value.Count)
					{
						networkAccountInfo.SetGamerSessionId(j, item.Value[j].sessionId);
					}
					else
					{
						networkAccountInfo.SetGamerSessionId(j, string.Empty);
					}
				}
			}
			else
			{
				Debug.LogFormat("[MigrateServerBase] No account info is found for account id {0}", item.Key);
			}
		}
	}

	public virtual void BackupHeoGamePropertyInfo()
	{
	}

	public void SaveAfkInt()
	{
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			gamerInfo.afkTimeInt = Mathf.FloorToInt(gamerInfo.afkTime);
		}
	}

	public void SetNextConnectLoginToken()
	{
		Debug.LogFormat("[MigrateServerBase] SetNextConnectLoginToken");
		loginToken = (LoginToken)ClientManager.currentConnection.AcceptToken;
		if (AccountManager.singleton != null && AccountManager.singleton.accountInfo != null)
		{
			loginToken.name = AccountManager.singleton.accountInfo.displayName;
		}
	}

	private IEnumerator ReconnectAfterShutDown()
	{
		Debug.LogFormat("[MigrateServerBase] ReconnectAfterShutDown");
		yield return new WaitUntil(() => loginToken != null);
		int index = 0;
		while (index < 4)
		{
			loginToken.localId[index] = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfLocalId(index);
			int num = index + 1;
			index = num;
		}
		yield return new WaitUntil(() => !BoltNetwork.isRunning);
		if (string.IsNullOrEmpty(SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo.ip))
		{
			Action<float, Action> onComplete3 = null;
			onComplete3 = (Action<float, Action>)Delegate.Combine(onComplete3, (Action<float, Action>)delegate
			{
				string failed_to_join = ScriptLocalization.MessageBox.Failed_to_join;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(failed_to_join, null, dontDestroyOnLoad: true);
			});
			Debug.LogFormat("[MigrateServerBase] ReconnectAfterShutDown currentActiveScene: {0}", SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene);
			onComplete3 = ((!HelperUtil.IsGameScene(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene)) ? ((Action<float, Action>)Delegate.Combine(onComplete3, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.OnlineGameToOnlineMenu))) : ((Action<float, Action>)Delegate.Combine(onComplete3, new Action<float, Action>(SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.BackToOnlineMenu))));
			ClientManager.singleton.BackToHallSceneCallback(StaticGameInfo.ShowHallSceneMode.RoomList, needAnim: false, onComplete3, 0f);
			yield break;
		}
		HeoGameProperty roomProperty = new HeoGameProperty
		{
			id = SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo.id,
			ip = SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo.ip,
			port = SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo.port
		};
		loginToken.afkTime = SingletonMonoBehaviour<StaticGameInfo>.singleton.afkTimeInt;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode)
		{
			loginToken.sessionId = SingletonMonoBehaviour<StaticGameInfo>.singleton.sessionId;
		}
		else
		{
			bool isSameSessionId = false;
			int index2 = 0;
			while (index2 < 4)
			{
				string loginSessionId = loginToken.sessionId[index2];
				Debug.LogFormat("[MigrateServerBase] ReconnectAfterShutDown loginSessionId:{0}", loginSessionId);
				string staticSessionId = SingletonMonoBehaviour<StaticGameInfo>.singleton.sessionId[index2];
				Debug.LogFormat("[MigrateServerBase] ReconnectAfterShutDown staticSessionId:{0}", staticSessionId);
				if (!string.IsNullOrEmpty(loginSessionId) && loginSessionId == staticSessionId)
				{
					isSameSessionId = true;
					break;
				}
				int num = index2 + 1;
				index2 = num;
			}
			Debug.LogFormat("[MigrateServerBase] ReconnectAfterShutDown isSameSessionId:{0}", isSameSessionId);
			if (isSameSessionId)
			{
				int index3 = 0;
				while (index3 < 4)
				{
					loginToken.sessionId[index3] = string.Empty;
					int num = index3 + 1;
					index3 = num;
				}
			}
			else
			{
				loginToken.sessionId = SingletonMonoBehaviour<StaticGameInfo>.singleton.sessionId;
			}
		}
		Debug.LogFormat("[MigrateServerBase] Client connectRoom, roomProperty:{0}, loginToken:{1}", roomProperty, loginToken);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode)
		{
			UdpEndPoint endPoint = UdpEndPoint.Parse($"{roomProperty.ip}:{roomProperty.port}");
			ClientManager.singleton.Connect(endPoint, loginToken);
		}
		else
		{
			AutoCreateSingleton<ConnectRoomHelper>.singleton.ConnectRoom(roomProperty, loginToken);
		}
	}

	protected IEnumerator CheckMigrateResult()
	{
		while (!SingletonMonoBehaviour<NetworkInfoManager>.singleton.isMigrateServerDone)
		{
			yield return new WaitForSeconds(0.1f);
		}
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.isCreateNewRoomSucceed)
		{
			for (float elapsedTime = Time.realtimeSinceStartup - SingletonMonoBehaviour<NetworkInfoManager>.singleton.migrateServerCreatedSuccessTime; elapsedTime < 2f; elapsedTime = Time.realtimeSinceStartup - SingletonMonoBehaviour<NetworkInfoManager>.singleton.migrateServerCreatedSuccessTime)
			{
				yield return new WaitForSeconds(0.1f);
			}
			ServerAgent.singleton.UpdateMigratedRoomName(delegate(bool success)
			{
				Debug.LogFormat("[MigrateServerBase] UpdateMigratedRoomName success:{0}", success);
			});
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.isMigrateProcessDone = true;
			ServerManager.singleton.DisconnectAllPlayer(StatusCode.MigrateServer_Server);
		}
		else
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.isMigrateProcessDone = true;
		}
	}

	void ClientManager.IDisconnectedCallbacks.OnDisconnected(StatusCode statusCode)
	{
		bool flag = false;
		switch (statusCode)
		{
		case StatusCode.MigrateServer_Server:
			flag = true;
			break;
		case StatusCode.Unknown:
			if (loginToken != null)
			{
				flag = true;
			}
			break;
		}
		if (flag)
		{
			StartCoroutine(ReconnectAfterShutDown());
		}
	}
}
