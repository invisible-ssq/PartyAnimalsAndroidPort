using System;
using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using UdpKit;
using Ui;
using UnityEngine;

namespace Network;

public class ConnectRoomHelper : AutoCreateSingleton<ConnectRoomHelper>
{
	public enum CheckRoomResultType
	{
		Success,
		RoomNotExist,
		RoomFull,
		Error
	}

	public struct CheckRoomResult
	{
		public CheckRoomResultType checkRoomResultType;

		public HeoGameProperty heoGameProperty;
	}

	public interface IConnectBeginCallbacks
	{
		void OnConnectBeginChanged();
	}

	public interface IConnectResultCallbacks
	{
		void OnConnectStateChanged(ConnectRoomResult connectRoomResultCode);
	}

	public enum ConnectType
	{
		Create,
		Join
	}

	private HashSet<IConnectBeginCallbacks> m_ConnectBeginCallbackses = new HashSet<IConnectBeginCallbacks>();

	private HashSet<IConnectResultCallbacks> m_ConnectResultCallbackses = new HashSet<IConnectResultCallbacks>();

	private PasswordInput m_PasswordInput;

	private HeoGameProperty m_RoomProperty;

	private LoginToken m_LoginToken;

	private bool m_ShowErrorTips = true;

	private ConnectType m_ConnectType = ConnectType.Join;

	private bool m_ShowConnectionTip = true;

	public bool showErrorTips
	{
		get
		{
			return m_ShowErrorTips;
		}
		set
		{
			if (m_ShowErrorTips != value)
			{
				m_ShowErrorTips = value;
			}
		}
	}

	public ConnectType connectType
	{
		get
		{
			return m_ConnectType;
		}
		set
		{
			if (m_ConnectType != value)
			{
				m_ConnectType = value;
				Debug.LogFormat("[ConnectRoomHelper] new connectType:{0}", m_ConnectType);
			}
		}
	}

	public bool showConnectionTip
	{
		get
		{
			return m_ShowConnectionTip;
		}
		set
		{
			if (m_ShowConnectionTip != value)
			{
				m_ShowConnectionTip = value;
			}
		}
	}

	public void AddConnectBeginCallback(IConnectBeginCallbacks callbacks)
	{
		m_ConnectBeginCallbackses.Add(callbacks);
	}

	public void RemoveConnectBeginCallback(IConnectBeginCallbacks callbacks)
	{
		m_ConnectBeginCallbackses.Remove(callbacks);
	}

	public void AddConnectResultCallback(IConnectResultCallbacks callbacks)
	{
		m_ConnectResultCallbackses.Add(callbacks);
	}

	public void RemoveConnectResultCallback(IConnectResultCallbacks callbacks)
	{
		m_ConnectResultCallbackses.Remove(callbacks);
	}

	public void ConnectRoom(HeoGameProperty heoGameProperty, LoginToken loginToken, ConnectType _connectType = ConnectType.Join)
	{
		Debug.LogFormat("[ConnectRoomHelper] ConnectRoom heoGameProperty:{0}, loginToken:{1}", heoGameProperty, loginToken);
		connectType = _connectType;
		foreach (IConnectBeginCallbacks connectBeginCallbackse in m_ConnectBeginCallbackses)
		{
			connectBeginCallbackse.OnConnectBeginChanged();
		}
		if (heoGameProperty.isLanMode)
		{
			UdpEndPoint endPoint = UdpEndPoint.Parse($"{heoGameProperty.ip}:{heoGameProperty.port}");
			ClientManager.singleton.Connect(endPoint, loginToken);
			return;
		}
		switch (_connectType)
		{
		case ConnectType.Join:
			ClientAgent.singleton.ConnectRoom(heoGameProperty, loginToken, ConnectRoomCallback);
			break;
		case ConnectType.Create:
			ClientAgent.singleton.ConnectRoomAsFirstOne(heoGameProperty, loginToken, ConnectRoomCallback);
			break;
		default:
			Debug.LogErrorFormat("[ConnectRoomHelper](ConnectRoom) Unhandled connect type {0}", _connectType);
			break;
		}
	}

	private void ConnectRoomCallback(ConnectRoomResult connectRoomResult)
	{
		Debug.LogFormat("[ConnectRoomHelper] ConnectRoom result:{0}", connectRoomResult);
		if (connectRoomResult.code == ConnectRoomResult.ConnectRoomResultCode.GamerAlreadyInGame)
		{
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton == null)
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.anotherRoomId = connectRoomResult.existRoom.id;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.previousSessionId = connectRoomResult.existPlayerSessionId;
				SingletonMonoBehaviour<RootCanvas>.singleton.InvokeJoinPreviousGame();
			}
		}
		else if (connectRoomResult.code != 0)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
			if (showErrorTips)
			{
				ShowErrorTips(connectRoomResult);
			}
			ShowOneButtonMessageBox(connectRoomResult);
		}
		foreach (IConnectResultCallbacks connectResultCallbackse in m_ConnectResultCallbackses)
		{
			connectResultCallbackse.OnConnectStateChanged(connectRoomResult);
		}
	}

	private static void ShowOneButtonMessageBox(ConnectRoomResult connectRoomResult)
	{
		ConnectRoomResult.ConnectRoomResultCode code = connectRoomResult.code;
		if (code == ConnectRoomResult.ConnectRoomResultCode.InvalidVersion)
		{
			string version_too_old = ScriptLocalization.MessageBox.Version_too_old;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(version_too_old, delegate
			{
				Application.Quit();
			});
		}
	}

	private static void ShowErrorTips(ConnectRoomResult connectRoomResult)
	{
		switch (connectRoomResult.code)
		{
		case ConnectRoomResult.ConnectRoomResultCode.PwdWrong:
			break;
		case ConnectRoomResult.ConnectRoomResultCode.RoomFull:
		{
			string this_game_no_longer_exists = ScriptLocalization.Tips.This_game_is_full;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(this_game_no_longer_exists);
			break;
		}
		case ConnectRoomResult.ConnectRoomResultCode.Error:
		{
			string this_game_no_longer_exists = ScriptLocalization.Tips.Failed_to_connect_to_game;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(this_game_no_longer_exists);
			break;
		}
		case ConnectRoomResult.ConnectRoomResultCode.GameExited:
		{
			string this_game_no_longer_exists = ScriptLocalization.Tips.This_game_no_longer_exists;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(this_game_no_longer_exists);
			break;
		}
		}
	}

	public void ConnectToHeoGameProperty(HeoGameProperty heoGameProperty, LoginToken loginToken)
	{
		if (BoltNetwork.isRunning)
		{
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null && SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty != null && SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.id == heoGameProperty.id)
			{
				string you_are_already_in_the_same_room = ScriptLocalization.Tips.You_are_already_in_the_same_room;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(you_are_already_in_the_same_room);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
			}
			else
			{
				SingletonMonoBehaviour<CoroutineManager>.singleton.StartCoroutine(DisconnectAndConnectToNewRoom(heoGameProperty, loginToken));
			}
			return;
		}
		if (string.IsNullOrEmpty(heoGameProperty.pwdHash))
		{
			ConnectRoom(heoGameProperty, loginToken);
			return;
		}
		m_RoomProperty = heoGameProperty;
		m_LoginToken = loginToken;
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "menuui";
		createUiItemTask.assetName = "PasswordInput";
		createUiItemTask.dontDestroyOnLoad = true;
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		m_PasswordInput = gameObject.GetComponent<PasswordInput>();
		m_PasswordInput.SetCallback(PasswordInputDone);
		m_PasswordInput.SetCancelCallback(PasswordInputCancel);
	}

	private void PasswordInputCancel()
	{
		Debug.Log("[ConnectRoomHelper] PasswordInputCancel");
		OnlineMenu onlineMenu = SingletonMonoBehaviour<MenuUiRoot>.singleton.onlineMenu;
		if (onlineMenu != null)
		{
			onlineMenu.shouldListRoom = true;
		}
		else
		{
			Debug.LogError("[ConnectRoomHelper] onlineMenu is null");
		}
	}

	private void PasswordInputDone(string password)
	{
		HeoGameProperty.VerifyPwdHash(password, m_RoomProperty.pwdHash, delegate(bool isCorrect)
		{
			Debug.LogFormat("[ConnectRoomHelper] PasswordInputDone isCorrect:{0}", isCorrect);
			if (isCorrect)
			{
				if (m_PasswordInput != null)
				{
					AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_PasswordInput.gameObject);
				}
				m_LoginToken.password = password;
				ConnectRoom(m_RoomProperty, m_LoginToken);
			}
			else if (m_PasswordInput != null)
			{
				m_PasswordInput.passwordInputField.ClearText();
				m_PasswordInput.ShakeOnWrongPwd();
			}
		});
	}

	private IEnumerator DisconnectAndConnectToNewRoom(HeoGameProperty heoGameProperty, LoginToken loginToken)
	{
		while (BoltNetwork.isRunning)
		{
			if (HelperUtil.IsGameScene(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene))
			{
				EventSender.SendClientToServerEvent(ServerEventId.ExitGame, StatusCode.DisconnectForJoinOrAcceptInvite_Server.ToString());
			}
			else
			{
				DisconnectToken disconnectToken = new DisconnectToken
				{
					statusCode = StatusCode.DisconnectForJoinOrAcceptInvite_Client
				};
				ClientManager.DisconnectConnection(disconnectToken);
			}
			yield return new WaitForSeconds(1f);
		}
		ConnectToHeoGameProperty(heoGameProperty, loginToken);
	}

	public static void TrackRoomProperty(string roomId, Action<CheckRoomResult> callback)
	{
		ClientAgent.singleton.TrackRoomProperty(roomId, delegate(HeoGameProperty newHeoGameProperty)
		{
			CheckRoomResult checkRoomResult = default(CheckRoomResult);
			checkRoomResult.heoGameProperty = newHeoGameProperty;
			CheckRoomResult obj = checkRoomResult;
			if (newHeoGameProperty == null)
			{
				obj.checkRoomResultType = CheckRoomResultType.Error;
			}
			else if (newHeoGameProperty.curGamerNum == 0)
			{
				obj.checkRoomResultType = CheckRoomResultType.RoomNotExist;
			}
			else
			{
				obj.checkRoomResultType = ((newHeoGameProperty.curGamerNum >= newHeoGameProperty.maxGamerNum) ? CheckRoomResultType.RoomFull : CheckRoomResultType.Success);
			}
			callback?.Invoke(obj);
		});
	}

	public void JoinRoom(string roomId)
	{
		string contentStr = string.Empty;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.enterRoomType = StaticGameInfo.EnterRoomType.JOINING;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowEnterRoomTip();
		TrackRoomProperty(roomId, delegate(CheckRoomResult checkRoomResult)
		{
			switch (checkRoomResult.checkRoomResultType)
			{
			case CheckRoomResultType.Error:
				SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
				contentStr = ScriptLocalization.MessageBox.Failed_to_join;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(contentStr);
				break;
			case CheckRoomResultType.RoomNotExist:
				contentStr = ScriptLocalization.Tips.This_game_no_longer_exists;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(contentStr);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
				break;
			case CheckRoomResultType.RoomFull:
				contentStr = ScriptLocalization.Tips.This_game_is_full;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(contentStr);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
				break;
			case CheckRoomResultType.Success:
			{
				LoginToken loginToken = LoginToken.DefaultLoginTokenForClient();
				ConnectToHeoGameProperty(checkRoomResult.heoGameProperty, loginToken);
				break;
			}
			}
		});
	}
}
