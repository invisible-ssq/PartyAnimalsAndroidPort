using System;
using System.Collections.Generic;
using System.Timers;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Network.Account;
using Network.OrchestratorAgent;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.Account;

public class AwsLambdaAccountManager : AccountManager, SteamScript.IGetAuthSessionTicketCallback
{
	private enum AuthType
	{
		Register,
		Login
	}

	private bool m_IsAchievementsProcessed = false;

	private bool m_IsItemsProcessed = false;

	private bool m_IsBasicDataProcessed = false;

	private AccountRegisterResult m_TempRegisterResult;

	private AccountLoginResult m_TempLoginResult;

	private CheckNetworkStateHelper m_CheckNetworkStateHelper;

	private Timer m_GetAuthSessionTicketTimer = null;

	private bool m_EnableSteamConnectResponseFlag = false;

	private AccountInfo.Role m_Role;

	private CheckLoginQueueInfoTask m_CheckLoginQueueInfoTask;

	private AuthType m_AuthType;

	public AwsLambdaAccountManager()
	{
		AutoCreateSingleton<SteamScript>.singleton.AddGetAuthSessionTicketCallback(this);
		m_CheckLoginQueueInfoTask = new CheckLoginQueueInfoTask();
		m_CheckNetworkStateHelper = new CheckNetworkStateHelper(CheckNetworkStateHelperHandler);
		m_GetAuthSessionTicketTimer = new Timer();
		m_GetAuthSessionTicketTimer.Interval = 30000.0;
		m_GetAuthSessionTicketTimer.Elapsed += OnGetAuthSessionTicketTimerEnd;
		m_GetAuthSessionTicketTimer.AutoReset = false;
		accountInfo = AccountInfo.fakeAccount;
		AwsLambdaClient.singleton.needReloginCallback = NeedReloginCallback;
	}

	private void NeedReloginCallback(string obj)
	{
		foreach (INeedReloginCallback needReloginCallback in needReloginCallbacks)
		{
			needReloginCallback.OnNeedRelogin();
		}
	}

	public override void LoginForTestMode(string userName)
	{
		ClientAgent.Init();
		Debug.LogFormat("AwsLambdaAccountManager.LoginForTestMode: userName = {0}", userName);
		if (!m_IsAuthenticated)
		{
			accountInfo = AccountInfo.fakeAccount;
			authChannel = AuthChannel.AWS_LAMBDA;
			if (string.IsNullOrEmpty(userName))
			{
				Register(accountInfo.userName, accountInfo.userName, "", RegisterType.AWS_LAMBDA, AccountInfo.Role.Developer);
			}
			else
			{
				LoginByAwsLambda("", userName, AccountInfo.Role.Developer);
			}
		}
	}

	public override void Login(string userName, string password, LoginType type, AccountInfo.Role role = AccountInfo.Role.Consumer)
	{
		ClientAgent.Init();
		Debug.LogFormat("AwsLambdaAccountManager.Login: type = {0}, role = {1}", type, role);
		m_AuthType = AuthType.Login;
		switch (type)
		{
		case LoginType.AWS_LAMBDA:
			authChannel = AuthChannel.AWS_LAMBDA;
			LoginByAwsLambda("", userName, role);
			break;
		case LoginType.STEAM:
			authChannel = AuthChannel.STEAM;
			LoginBySteam(role);
			break;
		}
	}

	private void LoginBySteam(AccountInfo.Role role)
	{
		if (AutoCreateSingleton<SteamScript>.singleton.Check())
		{
			m_EnableSteamConnectResponseFlag = true;
			m_Role = role;
			AutoCreateSingleton<SteamScript>.singleton.GetAuthSessionTicket();
			StartGetAuthSessionTicketTimer();
		}
		else
		{
			LoginCallback(null);
		}
	}

	private void LoginByAwsLambda(string sessionTicket, string userId, AccountInfo.Role role)
	{
		m_AuthType = AuthType.Login;
		m_Role = role;
		AwsLambdaClient.singleton.Auth(sessionTicket, userId, m_Role.ToString(), delegate(JObject result)
		{
			LoginCallback(result);
		});
	}

	private void LoginCallback(JObject response)
	{
		m_IsItemsProcessed = false;
		m_IsAchievementsProcessed = false;
		if (response == null)
		{
			m_IsAuthenticated = false;
			Debug.LogErrorFormat("Login Failed, error = No response");
			AccountLoginResult accountLoginResult = new AccountLoginResult();
			if (m_CheckLoginQueueInfoTask.IsStarted() && m_CheckLoginQueueInfoTask.CanContinue())
			{
				Debug.LogFormat("Continue queue for no response");
				accountLoginResult.code = AccountLoginResult.AccountLoginResultCode.ContinueQueue;
				accountLoginResult.reason = "Continue queue for no response";
				m_CheckLoginQueueInfoTask.Continue();
			}
			else
			{
				accountLoginResult.code = AccountLoginResult.AccountLoginResultCode.NoResponse;
				accountLoginResult.reason = "No response";
				m_CheckLoginQueueInfoTask.Stop();
			}
			foreach (ILoginCallback loginCallback in loginCallbacks)
			{
				loginCallback.OnLoginResult(accountLoginResult);
			}
			HandleTempAuthCallback(authSuccess: false);
		}
		else
		{
			JObject jObject = (JObject)response["targetData"];
			if (AwsLambdaResponseErrorChecker.HasError((string)jObject["code"]) || AwsLambdaResponseErrorChecker.IsInQueue((string)jObject["code"]))
			{
				m_IsAuthenticated = false;
				Debug.LogErrorFormat("Login Failed, error = {0}", jObject);
				AccountLoginResult accountLoginResult2 = new AccountLoginResult();
				if (AwsLambdaResponseErrorChecker.IsInQueue((string)jObject["code"]))
				{
					accountLoginResult2.code = AccountLoginResult.AccountLoginResultCode.InQueue;
					accountLoginResult2.numberInLine = (long)jObject["queuePosition"];
					accountLoginResult2.timeInLine = (long)jObject["estimateTime"];
				}
				else if (AwsLambdaResponseErrorChecker.IsInvalidVersionError((string)jObject["code"]))
				{
					accountLoginResult2.code = AccountLoginResult.AccountLoginResultCode.InvalidVersion;
				}
				else
				{
					accountLoginResult2.code = AccountLoginResult.AccountLoginResultCode.Error;
				}
				accountLoginResult2.reason = (string)jObject["code"];
				accountLoginResult2.SetServerConfig((JObject)response["serverConfig"]);
				foreach (ILoginCallback loginCallback2 in loginCallbacks)
				{
					loginCallback2.OnLoginResult(accountLoginResult2);
				}
				if (AwsLambdaResponseErrorChecker.IsInQueue((string)jObject["code"]))
				{
					m_CheckLoginQueueInfoTask.Start(LoginCallback);
				}
				else
				{
					m_CheckLoginQueueInfoTask.Stop();
				}
				HandleTempAuthCallback(authSuccess: false);
			}
			else
			{
				m_IsAuthenticated = true;
				m_CheckLoginQueueInfoTask.Stop();
				Debug.LogFormat("Login success, response = {0}", response);
				List<string> destinationIds = DataHelpers.ConvertJArray((JArray)jObject["fleets"]);
				accountInfo = new AccountInfo
				{
					id = (string)jObject["userId"],
					roomQueueName = (string)jObject["roomQueueName"],
					destinationIds = destinationIds,
					role = m_Role,
					serverTime = DataHelpers.ConvertJsDateToDateTime(long.Parse((string)jObject["now"]) * 1000)
				};
				Debug.LogFormat("AwsLambdaAccountManager.LoginCallback: accountInfo = {0}", accountInfo);
				m_TempLoginResult = new AccountLoginResult();
				m_TempLoginResult.code = AccountLoginResult.AccountLoginResultCode.Success;
				m_TempLoginResult.reason = (string)jObject["code"];
				m_TempLoginResult.SetServerConfig((JObject)response["serverConfig"]);
				SingletonMonoBehaviour<PlayerOnlineStateManager>.singleton.UpdateAccountState();
				InitAchievements();
				InitItems();
				InitBasicData();
				StartCheckNetworkAvailableTimer();
			}
		}
		UpdateOnlineStatus();
	}

	public override void Register(string displayName, string userName, string pwd, RegisterType type, AccountInfo.Role role = AccountInfo.Role.Consumer)
	{
		ClientAgent.Init();
		m_AuthType = AuthType.Register;
		authChannel = AuthChannel.AWS_LAMBDA;
		m_Role = role;
		AwsLambdaClient.singleton.Auth("", userName, m_Role.ToString(), delegate(JObject result)
		{
			RegisterCallback(result);
		});
	}

	private void RegisterCallback(JObject response)
	{
		m_IsItemsProcessed = false;
		m_IsAchievementsProcessed = false;
		if (response == null)
		{
			m_IsAuthenticated = false;
			Debug.LogErrorFormat("Register Failed, error = No response");
			AccountRegisterResult accountRegisterResult = new AccountRegisterResult();
			if (m_CheckLoginQueueInfoTask.IsStarted() && m_CheckLoginQueueInfoTask.CanContinue())
			{
				Debug.LogFormat("Continue queue for no response");
				accountRegisterResult.code = AccountRegisterResult.AccountRegisterResultCode.ContinueQueue;
				accountRegisterResult.reason = "Continue queue for no response";
				m_CheckLoginQueueInfoTask.Continue();
			}
			else
			{
				accountRegisterResult.code = AccountRegisterResult.AccountRegisterResultCode.NoResponse;
				accountRegisterResult.reason = "No response";
				m_CheckLoginQueueInfoTask.Stop();
			}
			foreach (IRegisterCallback registerCallback in registerCallbacks)
			{
				registerCallback.OnRegisterResult(accountRegisterResult);
			}
			HandleTempAuthCallback(authSuccess: false);
		}
		else
		{
			JObject jObject = (JObject)response["targetData"];
			if (AwsLambdaResponseErrorChecker.HasError((string)jObject["code"]) || AwsLambdaResponseErrorChecker.IsInQueue((string)jObject["code"]))
			{
				m_IsAuthenticated = false;
				Debug.LogErrorFormat("Register Failed, error = {0}", jObject);
				AccountRegisterResult accountRegisterResult2 = new AccountRegisterResult();
				if (AwsLambdaResponseErrorChecker.IsInQueue((string)jObject["code"]))
				{
					accountRegisterResult2.code = AccountRegisterResult.AccountRegisterResultCode.InQueue;
					accountRegisterResult2.numberInLine = (long)jObject["queuePosition"];
					accountRegisterResult2.timeInLine = (long)jObject["estimateTime"];
				}
				else if (AwsLambdaResponseErrorChecker.IsInvalidVersionError((string)jObject["code"]))
				{
					accountRegisterResult2.code = AccountRegisterResult.AccountRegisterResultCode.InvalidVersion;
				}
				else
				{
					accountRegisterResult2.code = AccountRegisterResult.AccountRegisterResultCode.Error;
				}
				accountRegisterResult2.reason = (string)jObject["code"];
				accountRegisterResult2.SetServerConfig((JObject)response["serverConfig"]);
				foreach (IRegisterCallback registerCallback2 in registerCallbacks)
				{
					registerCallback2.OnRegisterResult(accountRegisterResult2);
				}
				if (AwsLambdaResponseErrorChecker.IsInQueue((string)jObject["code"]))
				{
					m_CheckLoginQueueInfoTask.Start(RegisterCallback);
				}
				else
				{
					m_CheckLoginQueueInfoTask.Stop();
				}
				HandleTempAuthCallback(authSuccess: false);
			}
			else
			{
				m_IsAuthenticated = true;
				m_CheckLoginQueueInfoTask.Stop();
				Debug.LogFormat("Register success, response = {0}", response);
				List<string> destinationIds = DataHelpers.ConvertJArray((JArray)jObject["fleets"]);
				accountInfo = new AccountInfo
				{
					id = (string)jObject["userId"],
					roomQueueName = (string)jObject["roomQueueName"],
					destinationIds = destinationIds,
					role = m_Role,
					serverTime = DataHelpers.ConvertJsDateToDateTime(long.Parse((string)jObject["now"]) * 1000)
				};
				Debug.LogFormat("AwsLambdaAccountManager.RegisterCallback: accountInfo = {0}", accountInfo);
				m_TempRegisterResult = new AccountRegisterResult();
				m_TempRegisterResult.code = AccountRegisterResult.AccountRegisterResultCode.Success;
				m_TempRegisterResult.reason = (string)jObject["code"];
				m_TempRegisterResult.SetServerConfig((JObject)response["serverConfig"]);
				SingletonMonoBehaviour<PlayerOnlineStateManager>.singleton.UpdateAccountState();
				InitAchievements();
				InitItems();
				InitBasicData();
				StartCheckNetworkAvailableTimer();
			}
		}
		UpdateOnlineStatus();
	}

	private void HandleTempAuthCallback(bool authSuccess)
	{
		Debug.LogFormat("AwsLambdaAccountManager.HandleTempAuthCallback: authSuccess = {0}", authSuccess);
		ClearPlayerRichPresence();
		UpdateOnlineStatus();
		UpdateState(AccountInfo.State.Idle);
		PlayerFriendsManager.singleton.Init();
		if (!authSuccess)
		{
			return;
		}
		if (m_AuthType == AuthType.Login)
		{
			foreach (ILoginCallback loginCallback in loginCallbacks)
			{
				loginCallback.OnLoginResult(m_TempLoginResult);
			}
			return;
		}
		foreach (IRegisterCallback registerCallback in registerCallbacks)
		{
			registerCallback.OnRegisterResult(m_TempRegisterResult);
		}
	}

	private StaticGameInfo.Region GetRegionFromCognitoId(string cognitoId)
	{
		string[] array = cognitoId.Split(':');
		if (array[0].Contains("cn-north"))
		{
			return StaticGameInfo.Region.Cn;
		}
		return StaticGameInfo.Region.Na;
	}

	private string GetIdentityPoolIdFromRegion(StaticGameInfo.Region region)
	{
		switch (region)
		{
		case StaticGameInfo.Region.Cn:
			return "cn-north-1:0468ae47-4d27-4da4-81d3-7cbfbe2c2ebe";
		case StaticGameInfo.Region.Na:
			return "us-east-1:d3768800-173d-4905-9b64-a66fd59bcea7";
		default:
			Debug.LogErrorFormat("GetIdentityPoolIdFromRegion: bad region = {0}", region);
			return "cn-north-1:0468ae47-4d27-4da4-81d3-7cbfbe2c2ebe";
		}
	}

	private string GetIdentityProviderNameFromRegion(StaticGameInfo.Region region)
	{
		switch (region)
		{
		case StaticGameInfo.Region.Cn:
			return "cognito-identity.cn-north-1.amazonaws.com.cn";
		case StaticGameInfo.Region.Na:
			return "cognito-identity.amazonaws.com";
		default:
			Debug.LogErrorFormat("GetIdentityProviderNameFromRegion: bad region = {0}", region);
			return "cognito-identity.cn-north-1.amazonaws.com.cn";
		}
	}

	private void InitAchievements()
	{
		m_IsAchievementsReady = true;
		m_IsAchievementsProcessed = true;
		HandleAuthProcess();
	}

	private void InitItems()
	{
		m_IsItemsReady = true;
		m_IsItemsProcessed = true;
		HandleAuthProcess();
	}

	private void InitBasicData()
	{
		AwsLambdaClient.singleton.GetBasicData(delegate(JObject response)
		{
			HandleBasicData(response);
		});
	}

	private void HandleBasicData(JObject data)
	{
		Debug.LogFormat("HandleBasicData: {0}", data);
		if (data == null || AwsLambdaResponseErrorChecker.HasError((string)data["code"]))
		{
			Debug.LogErrorFormat("HandleBasicData: invalid data = {0}", data);
			m_IsBasicDataReady = false;
			m_IsBasicDataProcessed = true;
			HandleAuthProcess();
		}
		else if ((string)data["DisplayName"] == "")
		{
			accountInfo.isDisplayNameChanged = false;
			if (authChannel == AuthChannel.STEAM)
			{
				string personalName = AutoCreateSingleton<SteamScript>.singleton.GetPersonalName();
				accountInfo.displayName = personalName;
				ContinueHandleBasicData(data);
			}
			else
			{
				accountInfo.displayName = Environment.MachineName;
				ContinueHandleBasicData(data);
			}
		}
		else
		{
			accountInfo.isDisplayNameChanged = true;
			accountInfo.displayName = (string)data["DisplayName"];
			ContinueHandleBasicData(data);
		}
	}

	private void ContinueHandleBasicData(JObject data)
	{
		if (authChannel == AuthChannel.STEAM)
		{
			PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("DisplayName", accountInfo.displayName);
			PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("Avatar", data["AvatarId"].ToString());
		}
		AutoCreateSingleton<PlayerBasicDataManager>.singleton.data = new PlayerBasicData
		{
			level = (int)data["Level"],
			experience = (int)data["Experience"]
		};
		AutoCreateSingleton<ItemManager>.singleton.currentAvatar = new Item
		{
			shortCode = string.Concat((object)data["AvatarId"]),
			type = Item.Type.Avatar
		};
		if (m_AuthType == AuthType.Login && data["GameData"] != null)
		{
			JObject jObject = (JObject)data["GameData"];
			LoginResultInfo info = new LoginResultInfo
			{
				GameSessionId = (string)jObject["GameSessionId"],
				PlayerSessionId = (string)jObject["PlayerSessionId"],
				Ip = (string)jObject["Ip"],
				Port = (string)jObject["Port"]
			};
			m_TempLoginResult.info = info;
		}
		m_IsBasicDataReady = true;
		m_IsBasicDataProcessed = true;
		HandleAuthProcess();
	}

	private void HandleAuthProcess()
	{
		if (m_IsAchievementsProcessed && m_IsItemsProcessed && m_IsBasicDataProcessed)
		{
			HandleTempAuthCallback(authSuccess: true);
		}
	}

	private void UpdateOnlineStatus()
	{
		bool flag = false;
		if (base.isAuthenticated && m_CheckNetworkStateHelper.State == CheckNetworkStateHelper.NetworkState.Online)
		{
			flag = true;
		}
		else
		{
			Debug.LogFormat("AwsLambdaAccountManager.UpdateOnlineStatus: isAuthenticated = {0}, m_CheckNetworkStateHelper.state = {1}, m_IsAuthenticated = {2}, m_IsItemsReady = {3}, m_IsAchievementsReady = {4}, m_IsBasicDataReady = {5}", base.isAuthenticated, m_CheckNetworkStateHelper.State, m_IsAuthenticated, m_IsItemsReady, m_IsAchievementsReady, m_IsBasicDataReady);
		}
		if (flag == accountInfo.isOnline)
		{
			return;
		}
		Debug.LogFormat("AwsLambdaAccountManager.UpdateOnlineStatus: isOnline changed = {0}", flag);
		accountInfo.isOnline = flag;
		foreach (IOnlineStatusChangedCallback onlineStatusChangedCallback in onlineStatusChangedCallbacks)
		{
			onlineStatusChangedCallback.OnOnlineStatusChanged(accountInfo.isOnline);
		}
		if (flag)
		{
			PlayerFriendsManager.singleton.Refresh();
		}
	}

	public override void UpdateState(AccountInfo.State state)
	{
		if (!m_IsAuthenticated)
		{
			Debug.LogWarning("AwsLambdaAccountManager.UpdateState: should authenticate before update state");
			return;
		}
		accountInfo.state = state;
		if (authChannel == AuthChannel.STEAM)
		{
			switch (state)
			{
			case AccountInfo.State.Idle:
				PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("status", "Idle");
				break;
			case AccountInfo.State.InRoom:
				PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("status", "In Room");
				break;
			default:
				PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("status", "");
				break;
			}
			PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("State", state.ToString());
		}
	}

	public override void UpdateRoomId(string roomId)
	{
		if (authChannel == AuthChannel.STEAM)
		{
			if (!string.IsNullOrEmpty(roomId))
			{
				PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("connect", "ji-" + AutoCreateSingleton<SteamScript>.singleton.GetSteamId());
			}
			else
			{
				PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("connect", "");
			}
			PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("GameSessionId", roomId);
		}
	}

	public override void ChangeDisplayName(string name, Action<bool> callback)
	{
		AwsLambdaClient.singleton.ChangeDisplayName(name, delegate(JObject response)
		{
			if (response == null || AwsLambdaResponseErrorChecker.HasError((string)response["code"]))
			{
				Debug.LogErrorFormat("AwsLambdaClient.ChangeDisplayName: error = {0}", response);
				callback?.Invoke(obj: false);
			}
			else
			{
				accountInfo.displayName = name;
				accountInfo.isDisplayNameChanged = true;
				PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("DisplayName", name);
				callback?.Invoke(obj: true);
			}
		});
	}

	public override void ChangeRegion(StaticGameInfo.Region region, Action<bool> callback)
	{
		throw new NotImplementedException();
	}

	public override void Clear()
	{
		m_CheckNetworkStateHelper.Stop();
	}

	public override void LoginByExamination(string userName, string password)
	{
		throw new NotImplementedException();
	}

	public override void RegisterByExamination(string displayName, string userName, string pwd)
	{
		throw new NotImplementedException();
	}

	public override void UpdateIdCardNumber(string id, Action<bool> callback)
	{
		throw new NotImplementedException();
	}

	public override void UpdateGameTimeByDay(int minutes, Action<bool> callback)
	{
		throw new NotImplementedException();
	}

	public override void GetServerTime(Action<bool> callback)
	{
		throw new NotImplementedException();
	}

	public override void GetServerTimeByCallback(Action<DateTime?> callback)
	{
		throw new NotImplementedException();
	}

	public override void SendPinToEmail(string email, Action<ResponseCode> callback)
	{
		throw new NotImplementedException();
	}

	public override void ResetPasswordWithPin(string email, string password, string pin, Action<ResponseCode> callback)
	{
		throw new NotImplementedException();
	}

	private void StartCheckNetworkAvailableTimer()
	{
		m_CheckNetworkStateHelper.Start();
	}

	private void CheckNetworkStateHelperHandler(CheckNetworkStateHelper.NetworkState state)
	{
		UpdateOnlineStatus();
	}

	private void OnGetAuthSessionTicketTimerEnd(object resource, ElapsedEventArgs e)
	{
		Debug.LogWarning("AwsLambdaAccountManager.OnGetAuthSessionTicketTimerEnd: login overtime");
		m_EnableSteamConnectResponseFlag = false;
		SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(delegate
		{
			AccountLoginResult result = new AccountLoginResult
			{
				code = AccountLoginResult.AccountLoginResultCode.Overtime,
				reason = "overtime"
			};
			foreach (ILoginCallback loginCallback in loginCallbacks)
			{
				loginCallback.OnLoginResult(result);
			}
			HandleTempAuthCallback(authSuccess: false);
		});
	}

	public void OnGetAuthSessionTicket(string ticket)
	{
		if (!m_EnableSteamConnectResponseFlag)
		{
			Debug.LogWarningFormat("AwsLambdaAccountManager.OnGetAuthSessionTicket: duplicate OnGetAuthSessionTicket!");
			return;
		}
		m_EnableSteamConnectResponseFlag = false;
		StopGetAuthSessionTicketTimer();
		string userId = AutoCreateSingleton<SteamScript>.singleton.GetUserId();
		LoginByAwsLambda(ticket, userId, m_Role);
	}

	private void StartGetAuthSessionTicketTimer()
	{
		m_GetAuthSessionTicketTimer.Stop();
		m_GetAuthSessionTicketTimer.Start();
	}

	private void StopGetAuthSessionTicketTimer()
	{
		m_GetAuthSessionTicketTimer.Stop();
	}

	private void ClearPlayerRichPresence()
	{
		PlayerFriendsManager.singleton.ClearPlayerInfoOnPlatform();
	}

	public override void StopServerQueueCheck()
	{
		m_CheckLoginQueueInfoTask.Stop();
	}

	public override void GetServerInfo(Action<ServerInfoResult> callback)
	{
		AwsLambdaClient.singleton.GetServerInfo(callback);
	}
}
