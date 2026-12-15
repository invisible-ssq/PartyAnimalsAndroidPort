using System;
using Recreate.Scripts.Network.Account;

namespace Network.Account;

public class HeadlessAccountManager : AccountManager
{
	public HeadlessAccountManager()
	{
		accountInfo = null;
	}

	~HeadlessAccountManager()
	{
	}

	public override void Login(string userName, string password, LoginType type, AccountInfo.Role role = AccountInfo.Role.Consumer)
	{
	}

	public override void Register(string displayName, string userName, string pwd, RegisterType type, AccountInfo.Role role = AccountInfo.Role.Consumer)
	{
	}

	public override void LoginByExamination(string userName, string password)
	{
	}

	public override void RegisterByExamination(string displayName, string userName, string pwd)
	{
	}

	public override void UpdateState(AccountInfo.State state)
	{
	}

	public override void UpdateRoomId(string roomId)
	{
	}

	public override void ChangeDisplayName(string name, Action<bool> callback)
	{
	}

	public override void ChangeRegion(StaticGameInfo.Region region, Action<bool> callback)
	{
	}

	public override void FakeLogin()
	{
	}

	public override void LoginForTestMode(string userName)
	{
	}

	public void DeviceLogin(string displayName = "")
	{
	}

	public override void Clear()
	{
	}

	public override void UpdateGameTimeByDay(int minutes, Action<bool> callback)
	{
	}

	public override void UpdateIdCardNumber(string id, Action<bool> callback)
	{
	}

	public override void GetServerTime(Action<bool> callback)
	{
	}

	public override void GetServerTimeByCallback(Action<DateTime?> callback)
	{
	}

	public override void SendPinToEmail(string email, Action<ResponseCode> callback)
	{
	}

	public override void ResetPasswordWithPin(string email, string password, string pin, Action<ResponseCode> callback)
	{
	}

	public override void StopServerQueueCheck()
	{
	}

	public override void GetServerInfo(Action<ServerInfoResult> callback)
	{
	}
}
