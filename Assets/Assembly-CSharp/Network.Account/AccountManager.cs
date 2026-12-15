using System;
using System.Collections.Generic;
using Recreate.Scripts.Network.Account;

namespace Network.Account;

public abstract class AccountManager : AccountManager.ILoginCallback, AccountManager.IRegisterCallback
{
	public interface ILoginCallback
	{
		void OnLoginResult(AccountLoginResult result);
	}

	public interface IRegisterCallback
	{
		void OnRegisterResult(AccountRegisterResult result);
	}

	public interface IOnlineStatusChangedCallback
	{
		void OnOnlineStatusChanged(bool isOnline);
	}

	public interface INeedReloginCallback
	{
		void OnNeedRelogin();
	}

	public enum LoginType
	{
		EXAMINATION,
		STEAM,
		AWS_LAMBDA
	}

	public enum RegisterType
	{
		EXAMINATION,
		GAME_SPARKS,
		AWS_LAMBDA
	}

	public enum AuthChannel
	{
		STEAM,
		AWS_LAMBDA
	}

	public enum ResponseCode
	{
		SUCCESS,
		ERROR,
		RESET_PASSWORD_PIN_ERROR,
		INVALID_EMAIL_ERROR,
		UNKNOWN
	}

	protected static AccountManager s_Singleton;

	protected bool m_IsAchievementsReady = false;

	protected bool m_IsItemsReady = false;

	protected bool m_IsBasicDataReady = false;

	protected bool m_IsAuthenticated = false;

	protected HashSet<ILoginCallback> loginCallbacks = new HashSet<ILoginCallback>();

	protected HashSet<IRegisterCallback> registerCallbacks = new HashSet<IRegisterCallback>();

	protected HashSet<IOnlineStatusChangedCallback> onlineStatusChangedCallbacks = new HashSet<IOnlineStatusChangedCallback>();

	protected HashSet<INeedReloginCallback> needReloginCallbacks = new HashSet<INeedReloginCallback>();

	public AuthChannel authChannel = AuthChannel.AWS_LAMBDA;

	public AccountInfo accountInfo;

	public static AccountManager singleton
	{
		get
		{
			if (s_Singleton == null)
			{
				if (ServerHelper.IsHeadlessMode())
				{
					s_Singleton = new HeadlessAccountManager();
				}
				else
				{
					s_Singleton = new AwsLambdaAccountManager();
				}
			}
			return s_Singleton;
		}
	}

	public bool isAuthenticated => m_IsAuthenticated && m_IsItemsReady && m_IsAchievementsReady && m_IsBasicDataReady;

	protected AccountManager()
	{
		AddLoginCallback(this);
		AddRegisterCallback(this);
	}

	public void AddLoginCallback(ILoginCallback callback)
	{
		loginCallbacks.Add(callback);
	}

	public void RemoveLoginCallback(ILoginCallback callback)
	{
		loginCallbacks.Remove(callback);
	}

	public void AddRegisterCallback(IRegisterCallback callback)
	{
		registerCallbacks.Add(callback);
	}

	public void RemoveRegisterCallback(IRegisterCallback callback)
	{
		registerCallbacks.Remove(callback);
	}

	public void AddOnlineStatusChangedCallback(IOnlineStatusChangedCallback callback)
	{
		onlineStatusChangedCallbacks.Add(callback);
	}

	public void RemoveOnlineStatusChangedCallback(IOnlineStatusChangedCallback callback)
	{
		onlineStatusChangedCallbacks.Remove(callback);
	}

	public void AddNeedReloginCallback(INeedReloginCallback callback)
	{
		needReloginCallbacks.Add(callback);
	}

	public void RemoveNeedReloginCallback(INeedReloginCallback callback)
	{
		needReloginCallbacks.Remove(callback);
	}

	public abstract void LoginForTestMode(string userName);

	public abstract void Login(string userName, string password, LoginType type, AccountInfo.Role role = AccountInfo.Role.Consumer);

	public abstract void Register(string displayName, string userName, string pwd, RegisterType type, AccountInfo.Role role = AccountInfo.Role.Consumer);

	public abstract void UpdateState(AccountInfo.State state);

	public abstract void UpdateRoomId(string roomId);

	public abstract void ChangeDisplayName(string name, Action<bool> callback);

	public abstract void ChangeRegion(StaticGameInfo.Region region, Action<bool> callback);

	public abstract void Clear();

	public abstract void LoginByExamination(string userName, string password);

	public abstract void RegisterByExamination(string displayName, string userName, string pwd);

	public abstract void UpdateIdCardNumber(string id, Action<bool> callback);

	public abstract void UpdateGameTimeByDay(int minutes, Action<bool> callback);

	public abstract void GetServerTime(Action<bool> callback);

	public abstract void GetServerTimeByCallback(Action<DateTime?> callback);

	public abstract void SendPinToEmail(string email, Action<ResponseCode> callback);

	public abstract void ResetPasswordWithPin(string email, string password, string pin, Action<ResponseCode> callback);

	public abstract void StopServerQueueCheck();

	public abstract void GetServerInfo(Action<ServerInfoResult> callback);

	public void OnLoginResult(AccountLoginResult result)
	{
		if (result.code == AccountLoginResult.AccountLoginResultCode.Success)
		{
			PlayerFriendsManager.singleton.Refresh();
		}
	}

	public void OnRegisterResult(AccountRegisterResult result)
	{
		if (result.code == AccountRegisterResult.AccountRegisterResultCode.Success)
		{
			PlayerFriendsManager.singleton.Refresh();
		}
	}

	public virtual void FakeLogin()
	{
		accountInfo = AccountInfo.fakeAccount;
	}
}
