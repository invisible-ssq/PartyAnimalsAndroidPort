using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using SystemConfig;
using I2.Loc;
using Network.Account;
using Recreate.Scripts.Network;
using Recreate.Scripts.Network.Account;
using UdpKit;
using Ui;
using UnityEngine;

public class MenuSceneLoader : MonoBehaviour, AccountManager.ILoginCallback, AccountManager.IRegisterCallback
{
	private enum ModeType
	{
		Unknown,
		Steam,
		Dev
	}

	public bool skipVideo = false;

	private LogoVideoCanvas m_LogoVideoCanvas;

	private bool m_IsLoginOrRegisterSuccess = false;

	private bool m_AutoEnterTutorial = false;

	private ModeType m_ModeType = ModeType.Unknown;

	private bool m_IsSteamOffline = false;

	private ServerInfoResult m_ServerInfoResult = null;

	private IEnumerator Start()
	{
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.Initialize();
		bool isHeadlessMode = ServerHelper.IsHeadlessMode();
		if (!isHeadlessMode)
		{
			if (Application.isEditor)
			{
				m_ModeType = ModeType.Unknown;
			}
			else
			{
				string[] commandParams = Environment.CommandLine.Split(' ');
				if (HelperUtil.IsRedPillExist() && !commandParams.Contains("-steam"))
				{
					m_ModeType = ModeType.Unknown;
				}
				else
				{
					m_ModeType = ModeType.Steam;
				}
			}
			if (m_ModeType == ModeType.Steam)
			{
				if (AutoCreateSingleton<SteamScript>.singleton.Check())
				{
					SingletonMonoBehaviour<StaticGameInfo>.singleton.stage = ((AutoCreateSingleton<SteamScript>.singleton.appId == 1301350) ? StaticGameInfo.Stage.Test : StaticGameInfo.Stage.Product);
					Debug.LogFormat("Region = {0}, Stage = {1}", SingletonMonoBehaviour<StaticGameInfo>.singleton.region, SingletonMonoBehaviour<StaticGameInfo>.singleton.stage);
				}
				else
				{
					Debug.Log("Steam should be open before starting game");
					m_IsSteamOffline = true;
				}
			}
			else
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.stage = StaticGameInfo.Stage.Dev;
			}
			if (AutoCreateSingleton<DisplayConfig>.singleton.language == Language.Unknown)
			{
				_ = string.Empty;
				SystemLanguage systemLanguage = Application.systemLanguage;
				string languageStr2;
				switch (systemLanguage)
				{
				case SystemLanguage.ChineseSimplified:
					languageStr2 = "zh-cn";
					break;
				case SystemLanguage.ChineseTraditional:
					languageStr2 = "zh-tw";
					break;
				default:
					languageStr2 = Thread.CurrentThread.CurrentCulture.Name;
					languageStr2 = languageStr2.ToLower();
					break;
				}
				Debug.LogFormat("[MenuSceneLoader] systemLanguage:{0}, languageStr:{1}", systemLanguage, languageStr2);
				switch (languageStr2)
				{
				case "zh-cn":
					LocalizationManager.CurrentLanguage = "Chinese (Simplified)";
					AutoCreateSingleton<DisplayConfig>.singleton.language = Language.ChineseSimplified;
					break;
				case "zh-tw":
				case "zh-hk":
				case "zh-mo":
					LocalizationManager.CurrentLanguage = "Chinese (Traditional)";
					AutoCreateSingleton<DisplayConfig>.singleton.language = Language.ChineseTraditional;
					break;
				default:
					LocalizationManager.CurrentLanguage = "English (United States)";
					AutoCreateSingleton<DisplayConfig>.singleton.language = Language.English;
					break;
				}
				Debug.LogFormat("[MenuSceneLoader] CurrentLanguage:{0}", LocalizationManager.CurrentLanguage);
			}
			yield return SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectAsync("ui", "LogoVideoCanvas", "LogoVideoCanvas", null, delegate(GameObject logoVideoCanvasGo)
			{
				m_LogoVideoCanvas = logoVideoCanvasGo.GetComponent<LogoVideoCanvas>();
			});
			yield return new WaitUntil(() => m_LogoVideoCanvas.loadingFirstStateDone);
			if (m_IsSteamOffline)
			{
				m_LogoVideoCanvas.ShowReconnectButton(LogoVideoCanvas.LoginFailedType.SteamOffline);
				yield break;
			}
			AccountManager.singleton.GetServerInfo(delegate(ServerInfoResult result)
			{
				m_ServerInfoResult = result;
			});
			int enterTutorial = global::SystemConfig.SystemConfig.GetInt("Tutorial", "Tutorial", 0);
			m_AutoEnterTutorial = enterTutorial != 1;
			yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevelAsync("uibackground", "U2001_Menu_Sofa", isAdditive: true);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.BackupLightMap();
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.gameObject.SetActive(!m_AutoEnterTutorial);
			yield return SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "FpsPingCanvas", "FpsPingCanvas");
		}
		Application.targetFrameRate = (isHeadlessMode ? 60 : 500);
		yield return null;
		yield return new WaitUntil(() => SingletonMonoBehaviour<ConfigDataManager>.singleton.isReadDone);
		yield return AutoCreateSingleton<SkinLoadManager>.singleton.LoadAllSkinsAsync();
		AutoCreateSingleton<SkinLoadManager>.singleton.LoadAllSkinParameters();
		AutoCreateSingleton<AccountPortraitLoadManager>.singleton.LoadAllPortraits();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.ReadGlobalConfig();
		GameObject go = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("plugins", "BWF", "BWF");
		UnityEngine.Object.DontDestroyOnLoad(go);
		go = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("scoreboard3dcollider", "ScoreBoard3DCollider", "ScoreBoard3DCollider");
		go.transform.position = GlobalVariables.kScoreboardPosInGame;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.scoreBoard3DCollider = go.GetComponent<ScoreBoard3DCollider>();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.SetScoreBoardColliderActive(active: false);
		UnityEngine.Object.DontDestroyOnLoad(go);
		Debug.LogFormat("[MenuSceneLoader](Start) isHeadlessMode = {0}", isHeadlessMode);
		if (isHeadlessMode)
		{
			List<string> args = ServerHelper.CommandLineArgs;
			int port = -1;
			for (int i = 0; i < args.Count; i++)
			{
				if (args[i] == "-port")
				{
					try
					{
						port = Convert.ToInt32(args[i + 1]);
					}
					catch (Exception)
					{
						Debug.LogErrorFormat("[MenuSceneLoader] Wrong port in command line, use default value");
						port = 27000;
					}
				}
			}
			if (port == -1)
			{
				Debug.LogFormat("[MenuSceneLoader](Start) -port is not specified or set to -1, assume LAN mode");
				port = 27000;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode = true;
			}
			SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType = StaticGameInfo.ApplicationType.Server;
			BoltLauncher.StartServer(UdpEndPoint.Parse("0.0.0.0:" + port));
			yield break;
		}
		ShaderVariantCollection shaderVariantCollection = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<ShaderVariantCollection>("shader", "HeoShaderVariants", releaseAfterLoad: false);
		shaderVariantCollection.WarmUp();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.shaderVariantCollection = shaderVariantCollection;
		GameObject dummyCamera = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("menuui", "DummyCamera", string.Empty);
		UnityEngine.Object.DontDestroyOnLoad(dummyCamera);
		foreach (Transform tr in dummyCamera.transform)
		{
			tr.gameObject.hideFlags = HideFlags.HideInHierarchy;
		}
		dummyCamera.hideFlags = HideFlags.HideInHierarchy;
		yield return CreateMenuUi();
	}

	private IEnumerator CreateMenuUi()
	{
		SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "RootCanvas", "RootCanvas");
		if (m_ServerInfoResult != null && m_ServerInfoResult.code == ServerInfoResult.ServerInfoResultCode.Success && !string.IsNullOrEmpty(m_ServerInfoResult.serverNotice) && m_LogoVideoCanvas != null)
		{
			m_LogoVideoCanvas.ShowNotice(m_ServerInfoResult.serverNotice);
			yield return new WaitUntil(() => m_LogoVideoCanvas.noticeOkClicked);
		}
		if (m_ModeType == ModeType.Steam)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType = StaticGameInfo.ApplicationType.Client;
			AccountManager.singleton.AddLoginCallback(this);
			AccountManager.singleton.Login(null, null, AccountManager.LoginType.STEAM, AccountInfo.Role.Tester);
			if (m_LogoVideoCanvas != null)
			{
				LogoVideoCanvas logoVideoCanvas = m_LogoVideoCanvas;
				logoVideoCanvas.reconnectButtonClickedAction = (Action)Delegate.Combine(logoVideoCanvas.reconnectButtonClickedAction, new Action(Reconnect));
			}
			yield return new WaitUntil(() => m_IsLoginOrRegisterSuccess || SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalGameMode);
			if (m_LogoVideoCanvas != null)
			{
				m_LogoVideoCanvas.ContinueVideo();
				yield return new WaitUntil(() => m_LogoVideoCanvas.videoEnded);
			}
			if (m_IsLoginOrRegisterSuccess)
			{
				SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.LoginInDone(success: true);
			}
			if (m_AutoEnterTutorial)
			{
				SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi("000_Tutorial");
				SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = "000_Tutorial";
				SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
				{
					StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevelAsync("scene", "000_Tutorial", isAdditive: false));
				});
				global::SystemConfig.SystemConfig.SetInt("Tutorial", "Tutorial", 1);
				global::SystemConfig.SystemConfig.SaveIniFile();
			}
			else
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default);
			}
			yield break;
		}
		if (m_ModeType == ModeType.Dev)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType = StaticGameInfo.ApplicationType.Client;
			AccountManager.singleton.AddRegisterCallback(this);
			AccountManager.singleton.LoginForTestMode(string.Empty);
			yield return new WaitUntil(() => m_IsLoginOrRegisterSuccess || SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalGameMode);
			if (m_LogoVideoCanvas != null)
			{
				m_LogoVideoCanvas.ContinueVideo();
				yield return new WaitUntil(() => m_LogoVideoCanvas.videoEnded);
			}
			if (m_IsLoginOrRegisterSuccess)
			{
				SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.RegisterDone(success: true);
			}
			if (m_AutoEnterTutorial)
			{
				string tutorialSceneName = "000_Tutorial";
				SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(tutorialSceneName);
				SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = tutorialSceneName;
				SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
				{
					StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevelAsync("scene", "000_Tutorial", isAdditive: false));
				});
				global::SystemConfig.SystemConfig.SetInt("Tutorial", "Tutorial", 1);
				global::SystemConfig.SystemConfig.SaveIniFile();
			}
			else
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default);
			}
			yield break;
		}
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "menuui",
			assetName = "DebugModeEntry"
		};
		if (m_LogoVideoCanvas != null)
		{
			m_LogoVideoCanvas.ContinueVideo();
			yield return new WaitUntil(() => m_LogoVideoCanvas.videoEnded);
		}
		if (m_AutoEnterTutorial)
		{
			string tutorialSceneName2 = "000_Tutorial";
			SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(tutorialSceneName2);
			SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = tutorialSceneName2;
			SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
			{
				StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevelAsync("scene", "000_Tutorial", isAdditive: false));
			});
			global::SystemConfig.SystemConfig.SetInt("Tutorial", "Tutorial", 1);
			global::SystemConfig.SystemConfig.SaveIniFile();
		}
		else
		{
			AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		}
	}

	private static void Reconnect()
	{
		Debug.LogFormat("[MenuSceneLoader] Reconnect");
		AccountManager.singleton.Login(null, null, AccountManager.LoginType.STEAM, AccountInfo.Role.Tester);
	}

	void AccountManager.ILoginCallback.OnLoginResult(AccountLoginResult result)
	{
		Debug.LogFormat("[MenuSceneLoader] OnLoginResult:{0}", result);
		m_IsLoginOrRegisterSuccess = result.code == AccountLoginResult.AccountLoginResultCode.Success;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanValid = result.code == AccountLoginResult.AccountLoginResultCode.Success;
		if (m_LogoVideoCanvas != null)
		{
			m_LogoVideoCanvas.ShowQueue(result.code == AccountLoginResult.AccountLoginResultCode.InQueue || result.code == AccountLoginResult.AccountLoginResultCode.ContinueQueue);
		}
		switch (result.code)
		{
		case AccountLoginResult.AccountLoginResultCode.Success:
		case AccountLoginResult.AccountLoginResultCode.ContinueQueue:
			break;
		case AccountLoginResult.AccountLoginResultCode.InQueue:
			if (m_LogoVideoCanvas != null)
			{
				m_LogoVideoCanvas.UpdateQueueInfo(result.numberInLine, result.timeInLine);
			}
			break;
		default:
			if (m_LogoVideoCanvas != null)
			{
				m_LogoVideoCanvas.ShowReconnectButton((result.code == AccountLoginResult.AccountLoginResultCode.InvalidVersion) ? LogoVideoCanvas.LoginFailedType.InvalidVersion : LogoVideoCanvas.LoginFailedType.LoginFailed);
			}
			break;
		}
	}

	void AccountManager.IRegisterCallback.OnRegisterResult(AccountRegisterResult result)
	{
		Debug.Log($"[MenuSceneLoader] OnRegisterResult result:{result}");
		m_IsLoginOrRegisterSuccess = result.code == AccountRegisterResult.AccountRegisterResultCode.Success;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanValid = result.code == AccountRegisterResult.AccountRegisterResultCode.Success;
		if (m_LogoVideoCanvas != null)
		{
			m_LogoVideoCanvas.ShowQueue(result.code == AccountRegisterResult.AccountRegisterResultCode.InQueue);
		}
		AccountRegisterResult.AccountRegisterResultCode code = result.code;
		if (code == AccountRegisterResult.AccountRegisterResultCode.InQueue && m_LogoVideoCanvas != null)
		{
			m_LogoVideoCanvas.UpdateQueueInfo(result.numberInLine, result.timeInLine);
		}
	}
}
