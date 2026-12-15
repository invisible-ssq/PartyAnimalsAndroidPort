using Network.Account;
using Recreate.Scripts.Network;
using Recreate.Scripts.Network.Account;
using UnityEngine;

namespace Ui;

public class AutoLogin : MonoBehaviour, AccountManager.IRegisterCallback, AccountManager.ILoginCallback
{
	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanDebugMode)
		{
			if (string.IsNullOrEmpty(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountId))
			{
				AccountManager.singleton.AddRegisterCallback(this);
			}
			else
			{
				AccountManager.singleton.AddLoginCallback(this);
			}
			AccountManager.singleton.LoginForTestMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountId);
		}
		else if (AutoCreateSingleton<SteamScript>.singleton.Check())
		{
			AccountManager.singleton.AddLoginCallback(this);
			AccountManager.singleton.Login(null, null, AccountManager.LoginType.STEAM, AccountInfo.Role.Tester);
		}
		else
		{
			Debug.LogError("Steam should be open before starting game");
		}
	}

	private void Update()
	{
		base.transform.Rotate(0f, 0f, -2f);
	}

	private void OnDestroy()
	{
		if (!(SingletonMonoBehaviour<StaticGameInfo>.singleton != null))
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanDebugMode)
		{
			if (AccountManager.singleton != null)
			{
				if (string.IsNullOrEmpty(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountId))
				{
					AccountManager.singleton.RemoveRegisterCallback(this);
				}
				else
				{
					AccountManager.singleton.RemoveLoginCallback(this);
				}
			}
		}
		else if (AccountManager.singleton != null)
		{
			AccountManager.singleton.RemoveLoginCallback(this);
		}
	}

	void AccountManager.IRegisterCallback.OnRegisterResult(AccountRegisterResult result)
	{
		if (result.code == AccountRegisterResult.AccountRegisterResultCode.Success)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanValid = true;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default);
			SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.RegisterDone(success: true);
		}
		else if (result.code == AccountRegisterResult.AccountRegisterResultCode.InvalidVersion)
		{
			string str = "Login failed, invalid version.";
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(str, delegate
			{
				Application.Quit();
			});
		}
		else
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanValid = false;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default);
			SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.RegisterDone(success: false);
		}
	}

	void AccountManager.ILoginCallback.OnLoginResult(AccountLoginResult result)
	{
		if (result.code == AccountLoginResult.AccountLoginResultCode.Success)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanValid = true;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default);
			SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.LoginInDone(success: true);
		}
		else if (result.code == AccountLoginResult.AccountLoginResultCode.InvalidVersion)
		{
			string str = "Login failed, invalid version.";
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(str, delegate
			{
				Application.Quit();
			});
		}
		else
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanValid = false;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default);
			SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.LoginInDone(success: false);
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox("登录失败，以离线模式进行游戏!");
		}
	}
}
