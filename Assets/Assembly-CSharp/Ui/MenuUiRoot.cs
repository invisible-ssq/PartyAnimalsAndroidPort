using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SystemConfig;
using Assets.Recreate.Scripts.Network.Account;
using DG.Tweening;
using I2.Loc;
using Network;
using Network.Account;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.Account;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ui;

public class MenuUiRoot : SingletonMonoBehaviour<MenuUiRoot>, ClientManager.IBackToHallSceneCallbacks, AccountManager.IOnlineStatusChangedCallback, AccountManager.ILoginCallback, AccountManager.IRegisterCallback
{
	public enum ShowWindowType
	{
		Unknown,
		UserAgreenment,
		SetName,
		CheckAlreadyInGame,
		CheckSteamInvitation,
		WishList,
		End
	}

	public interface IMenuUiInitCallbacks
	{
		void OnMenuUiInitCallback();
	}

	public Transform teamInfoUiRoot;

	public Action onOnlineRoomToMainMenu;

	public Action onOnlineGameToMainMenu;

	public Action onLocalGameToMainMenu;

	public const string mainMenu3DName = "HomeMenu3D";

	public const string onlineMenu3DName = "OnlineMenu3D";

	public const string onlineGame3DName = "WaitingSceneUiRoot3D_OnlineGame";

	public const string localGame3DName = "WaitingSceneUiRoot3D_LocalGame";

	private List<string> m_Ui3DList;

	private GameObject m_CurrentShowGo;

	private UiType m_CurrentShowGoUiType;

	private string m_CurrentMenuName;

	private Ui3DCameraGroup m_Ui3DCameraGroup;

	public Vector3 uiBackgroundPos = Vector3.zero;

	public static Dictionary<string, GameObject> s_Menu3DUiDic = new Dictionary<string, GameObject>();

	private Action m_OnCameraAnimComplete;

	private MainCanvasInReconnectScene m_MainCanvasInReconnectScene;

	public float lastTimeEnterOnlineMenu = float.MinValue;

	private const float kMaxRefreshOnlineMenuInterval = 10f;

	public float extraDelay = 3.5f;

	private const float kShowScoreboardDelay = 0.07f;

	public float scoreboardOutSightPosX = -3f;

	public float scoreboardInSightPosX = -0.25f;

	public float mainMenuCameraMoveToFarPosTime = 1f;

	public float menuAnimationDelay = 0.1f;

	private Coroutine m_DisableOnlineMenuCoroutine;

	private UserAgreementUiRoot m_UserAgreementUiRoot;

	private AccountNameUiRoot m_AccountNameUiRoot;

	private ShowWindowType m_ShowWindowType = ShowWindowType.Unknown;

	private HashSet<IMenuUiInitCallbacks> m_MenuUiInitCallbackses = new HashSet<IMenuUiInitCallbacks>();

	public WaitingSceneUiRoot waitingSceneUiRootOnline { get; set; }

	public WaitingSceneUiRoot waitingSceneUiRootLocal { get; set; }

	public CameraAnimation cameraAnimation { get; set; }

	public string lastMenuName { get; set; }

	public Camera mainCamera { get; set; }

	public Camera uiCamera { get; set; }

	public GameObject characterNameUiRoot { get; set; }

	public bool isCreatingGameUi { get; set; }

	public bool needCameraZoomAnim { get; set; }

	public CanvasGroup scoreBoardCanvasGroup { get; set; }

	public OnlineMenu onlineMenu { get; set; }

	public Ui3DCameraGroup ui3DCameraGroup
	{
		get
		{
			return m_Ui3DCameraGroup;
		}
		set
		{
			m_Ui3DCameraGroup = value;
			if (m_Ui3DCameraGroup != null)
			{
				mainCamera = m_Ui3DCameraGroup.mainCamera;
				uiCamera = m_Ui3DCameraGroup.uiCamera;
				cameraAnimation.postProcessLayer = m_Ui3DCameraGroup.uiPostProcessLayer;
				SingletonMonoBehaviour<RootCanvas>.singleton.canvas3D.GetComponent<Canvas>().worldCamera = uiCamera;
			}
		}
	}

	public bool needExtraDelay { get; set; }

	public bool isInitMenuUiInRoomSceneDone { get; set; }

	public int acceptUserAgreement { get; set; }

	public GameObject pingTipGo { get; set; }

	public GameObject moveTipGo { get; set; }

	public ShowWindowType showWindowType
	{
		get
		{
			return m_ShowWindowType;
		}
		set
		{
			if (m_ShowWindowType == value)
			{
				return;
			}
			m_ShowWindowType = value;
			Debug.Log($"[MenuUiRoot] showWindowType:{m_ShowWindowType}");
			if (showWindowType == ShowWindowType.UserAgreenment)
			{
				showWindowType = ShowWindowType.SetName;
			}
			else if (showWindowType == ShowWindowType.SetName)
			{
				if (AccountManager.singleton.accountInfo.isDisplayNameChanged)
				{
					showWindowType = ShowWindowType.CheckAlreadyInGame;
				}
				else if (m_AccountNameUiRoot == null)
				{
					m_AccountNameUiRoot = ShowSetNameUi();
				}
			}
			else if (showWindowType == ShowWindowType.CheckAlreadyInGame)
			{
				if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isGameLaunchCheckInRoomDone && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalGameMode && AccountManager.singleton.accountInfo.isOnline && AccountManager.singleton.isAuthenticated && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected && m_CurrentMenuName == "HomeMenu3D")
				{
					CheckAndConnect(delegate(CheckIfPlayerInRoomResult.ResultCode result)
					{
						if (result == CheckIfPlayerInRoomResult.ResultCode.NotInRoom)
						{
							showWindowType = ShowWindowType.CheckSteamInvitation;
						}
					});
				}
				SingletonMonoBehaviour<StaticGameInfo>.singleton.isGameLaunchCheckInRoomDone = true;
			}
			else if (showWindowType == ShowWindowType.CheckSteamInvitation)
			{
				bool flag = PlayerFriendsManager.singleton.CheckInvitation();
				if (!flag)
				{
					flag = LobbyManager.singleton.CheckInvitation();
				}
				showWindowType = (flag ? ShowWindowType.End : ShowWindowType.WishList);
			}
			else if (showWindowType == ShowWindowType.WishList)
			{
				if (AutoCreateSingleton<PlayerConfig>.singleton.launchNumber >= 4 && AutoCreateSingleton<PlayerConfig>.singleton.launchTime >= 60 && !AutoCreateSingleton<PlayerConfig>.singleton.hasShowed)
				{
					global::SystemConfig.SystemConfig.SetBoolean("Player", "HasShowed", value: true);
					CreateUiItemTask createUiItemTask = new CreateUiItemTask
					{
						assetBundleName = "ui",
						assetName = "MessageBox_Wishlist"
					};
					AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
				}
				showWindowType = ShowWindowType.End;
			}
		}
	}

	public void AddMenuUiInitCallbacks(IMenuUiInitCallbacks callbacks)
	{
		m_MenuUiInitCallbackses.Add(callbacks);
	}

	public void RemoveMenuUiInitCallbacks(IMenuUiInitCallbacks callbacks)
	{
		m_MenuUiInitCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		needCameraZoomAnim = true;
		cameraAnimation = GetComponent<CameraAnimation>();
		InstantiateUi3DCameraGroup();
		cameraAnimation.SaveAntialiasing();
		m_Ui3DList = new List<string> { "HomeMenu3D", "OnlineMenu3D", "WaitingSceneUiRoot3D_OnlineGame", "WaitingSceneUiRoot3D_LocalGame" };
		DOTween.Init().SetCapacity(500, 125);
	}

	private IEnumerator Start()
	{
		CreateTeamInfoUiRoot();
		needCameraZoomAnim = true;
		ShowMenu("HomeMenu3D");
		yield return StartCoroutine(InitMenuUiRootInHallScene());
		if (AccountManager.singleton.isAuthenticated)
		{
			showWindowType = ShowWindowType.UserAgreenment;
		}
		else
		{
			AccountManager.singleton.AddLoginCallback(this);
			AccountManager.singleton.AddRegisterCallback(this);
		}
		AccountManager.singleton.AddOnlineStatusChangedCallback(this);
		if (ClientManager.singleton != null)
		{
			ClientManager.singleton.AddBackToHallSceneCallback(this);
		}
		SceneManager.activeSceneChanged += ActiveSceneChanged;
		cameraAnimation.MainMenuCameraMoveToFarPos(mainMenuCameraMoveToFarPosTime);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.TweenPostProcessVolume();
		}
	}

	public IEnumerator EnableRaycasterDelay()
	{
		SingletonMonoBehaviour<RootCanvas>.singleton.EnableGraphicRaycaster(enable: false);
		yield return new WaitForSeconds(menuAnimationDelay);
		SingletonMonoBehaviour<RootCanvas>.singleton.EnableGraphicRaycaster(enable: true);
	}

	public static AccountNameUiRoot ShowSetNameUi()
	{
		Debug.LogFormat("[MenuUiRoot] ShowSetNameUi");
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "ui",
			assetName = "AccountNameUiRoot"
		};
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		AccountNameUiRoot component = gameObject.GetComponent<AccountNameUiRoot>();
		component.uiPurposeType = AccountNameUiRoot.UiPurposeType.Set;
		return component;
	}

	private void ActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		switch (newScene.name)
		{
		case "HallScene":
			isCreatingGameUi = true;
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(InitMenuUiRootInHallSceneDelay());
			break;
		case "RoomScene":
			isCreatingGameUi = true;
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(InitMenuUiRootInRoomScene());
			break;
		default:
			DestroyAll3DUi();
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground != null)
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.SetUiBackgroundActive(active: false);
			}
			if (ui3DCameraGroup != null)
			{
				UnityEngine.Object.Destroy(ui3DCameraGroup.gameObject);
				ui3DCameraGroup = null;
			}
			m_CurrentMenuName = string.Empty;
			break;
		case "Menu":
		case "NetworkDefaultScene":
		case "VoteScene":
			break;
		}
		if (newScene.name == "Menu" || newScene.name == "HallScene" || newScene.name == "NetworkDefaultScene" || newScene.name == "VoteScene" || newScene.name == "RoomScene")
		{
			CreateTeamInfoUiRoot();
		}
		else if (teamInfoUiRoot != null)
		{
			UnityEngine.Object.Destroy(teamInfoUiRoot.gameObject);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (ClientManager.singleton != null)
		{
			ClientManager.singleton.RemoveBackToHallSceneCallback(this);
		}
		AccountManager.singleton.RemoveLoginCallback(this);
		AccountManager.singleton.RemoveRegisterCallback(this);
		AccountManager.singleton.RemoveOnlineStatusChangedCallback(this);
	}

	private void InstantiateUi3DCameraGroup()
	{
		if (ui3DCameraGroup == null)
		{
			GameObject target = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("menuui", "Ui3DCameraGroup", "Ui3DCameraGroup");
			UnityEngine.Object.DontDestroyOnLoad(target);
		}
	}

	public GameObject CreateWaitingSceneUiOnline()
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "roomsceneui3d",
			assetName = "WaitingSceneUiRoot3D_OnlineGame",
			dontDestroyOnLoad = true,
			uiType = UiType._3D
		};
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		waitingSceneUiRootOnline = gameObject.GetComponent<WaitingSceneUiRoot>();
		waitingSceneUiRootOnline.isLocalGame = false;
		s_Menu3DUiDic.Add("WaitingSceneUiRoot3D_OnlineGame", gameObject);
		return gameObject;
	}

	public GameObject CreateWaitingSceneUiLocal()
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "roomsceneui3d",
			assetName = "WaitingSceneUiRoot3D_LocalGame",
			dontDestroyOnLoad = true,
			uiType = UiType._3D
		};
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		waitingSceneUiRootLocal = gameObject.GetComponent<WaitingSceneUiRoot>();
		waitingSceneUiRootLocal.isLocalGame = true;
		s_Menu3DUiDic.Add("WaitingSceneUiRoot3D_LocalGame", gameObject);
		return gameObject;
	}

	private void CreateWaitingSceneUi(string sceneName)
	{
		if (!s_Menu3DUiDic.TryGetValue("WaitingSceneUiRoot3D_OnlineGame", out var value))
		{
			value = CreateWaitingSceneUiOnline();
			if (sceneName == "RoomScene")
			{
				cameraAnimation.SetLocalPosX(value, cameraAnimation.spotPosX + (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode ? cameraAnimation.offsetX : 0f));
			}
			else if (sceneName == "HallScene")
			{
				cameraAnimation.SetLocalPosX(value, cameraAnimation.spotPosX + cameraAnimation.offsetX);
			}
		}
		if (!s_Menu3DUiDic.TryGetValue("WaitingSceneUiRoot3D_LocalGame", out value))
		{
			value = CreateWaitingSceneUiLocal();
			if (sceneName == "RoomScene")
			{
				cameraAnimation.SetLocalPosX(value, cameraAnimation.spotPosX + (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode ? 0f : cameraAnimation.offsetX));
			}
			else if (sceneName == "HallScene")
			{
				cameraAnimation.SetLocalPosX(value, cameraAnimation.spotPosX + cameraAnimation.offsetX);
			}
		}
	}

	private IEnumerator InitMenuUiRootInHallScene()
	{
		Debug.LogFormat("[MenuUiRoot] InitMenuUiRootInHallScene showHallSceneMode:{0}", SingletonMonoBehaviour<StaticGameInfo>.singleton.showHallSceneMode);
		Debug.LogFormat("[MenuUiRoot] InitMenuUiRootInHallScene showIsOfflineMessageBox:{0}", SingletonMonoBehaviour<StaticGameInfo>.singleton.showIsOfflineMessageBox);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.showHallSceneMode == StaticGameInfo.ShowHallSceneMode.Default)
		{
			Vector3 menuPos = (needCameraZoomAnim ? new Vector3(cameraAnimation.menuPosition.x, cameraAnimation.menuPosition.y, cameraAnimation.cameraNearPosZ) : cameraAnimation.menuPosition);
			cameraAnimation.baseFov = cameraAnimation.mainMenuFov;
			cameraAnimation.UpdateCameraFov();
			cameraAnimation.UpdateCameraTransform(menuPos, cameraAnimation.menuRotation);
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.showIsOfflineMessageBox)
			{
				string contentStr = ScriptLocalization.MessageBox.You_are_offline;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(contentStr);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.showIsOfflineMessageBox = false;
			}
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.showHallSceneMode == StaticGameInfo.ShowHallSceneMode.RoomList)
		{
			cameraAnimation.baseFov = cameraAnimation.nonMainMenuFov;
			cameraAnimation.UpdateCameraFov();
			cameraAnimation.UpdateCameraTransform(cameraAnimation.onlineMenuPosition, cameraAnimation.onlineMenuRotation);
			if (!s_Menu3DUiDic.TryGetValue("OnlineMenu3D", out var onlineMenuGo))
			{
				onlineMenuGo = Create3DUi("OnlineMenu3D");
				ShowMenu("OnlineMenu3D");
			}
			cameraAnimation.SetLocalPosX(onlineMenuGo, cameraAnimation.spotPosX);
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.showLoadingTooLongMessageBox)
			{
				string contentStr2 = ScriptLocalization.MessageBox.Failed_to_join;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(contentStr2);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.showLoadingTooLongMessageBox = false;
			}
		}
		needCameraZoomAnim = false;
		if (m_CurrentShowGo != null)
		{
			CanvasGroup cg = m_CurrentShowGo.GetComponent<CanvasGroup>();
			if (cg != null)
			{
				cg.blocksRaycasts = true;
				Debug.LogFormat("[MenuUiRoot] InitMenuUiRootInHallScene onlineMenu blockRaycasts enabled: {0}", m_CurrentShowGo.name);
			}
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.transform.position = uiBackgroundPos;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.SetUiBackgroundActive(active: true);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.sofaGo.SetActive(value: true);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.winnerPlatformGo.SetActive(value: false);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.LoadBackgroundLightmaps();
		}
		CreateWaitingSceneUi("HallScene");
		yield return null;
		isCreatingGameUi = false;
		s_Menu3DUiDic["WaitingSceneUiRoot3D_OnlineGame"].SetActive(value: false);
		s_Menu3DUiDic["WaitingSceneUiRoot3D_LocalGame"].SetActive(value: false);
	}

	private IEnumerator InitMenuUiRootInHallSceneDelay()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.TransitionToSnapShotsNormal();
		}
		if (ui3DCameraGroup == null)
		{
			InstantiateUi3DCameraGroup();
			yield return null;
		}
		yield return StartCoroutine(InitMenuUiRootInHallScene());
	}

	private void DestroyAll3DUi()
	{
		foreach (KeyValuePair<string, GameObject> item in s_Menu3DUiDic.Where((KeyValuePair<string, GameObject> item) => item.Value != null))
		{
			UnityEngine.Object.Destroy(item.Value);
		}
		s_Menu3DUiDic.Clear();
		waitingSceneUiRootLocal = null;
		waitingSceneUiRootOnline = null;
	}

	private void CreateTeamInfoUiRoot()
	{
		if (teamInfoUiRoot == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask
			{
				assetBundleName = "menuui",
				assetName = "TeamInfoUiRoot",
				uiType = UiType._2D,
				dontDestroyOnLoad = true
			};
			teamInfoUiRoot = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask).transform;
		}
		SelfAccountInfoUiRoot component = teamInfoUiRoot.GetComponent<SelfAccountInfoUiRoot>();
		SingletonMonoBehaviour<NotificationManager>.singleton.redPointOnSelfAccount = component.redPoint;
		SingletonMonoBehaviour<NotificationManager>.singleton.ShowRedPointTip();
		teamInfoUiRoot.SetAsLastSibling();
	}

	private IEnumerator InitMenuUiRootInRoomScene()
	{
		isInitMenuUiInRoomSceneDone = false;
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.TransitionToSnapShotsNormal();
		}
		InstantiateUi3DCameraGroup();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.transform.position = uiBackgroundPos;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.SetUiBackgroundActive(active: true);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.sofaGo.SetActive(value: true);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.winnerPlatformGo.SetActive(value: false);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground.LoadBackgroundLightmaps();
		}
		CreateWaitingSceneUi("RoomScene");
		yield return null;
		Debug.LogFormat("[MenuUiRoot] InitMenuUiRootInRoomScene currentMenuName: {0}, lastMenuName: {1}", m_CurrentMenuName, lastMenuName);
		if (m_CurrentMenuName != "HomeMenu3D")
		{
			cameraAnimation.baseFov = cameraAnimation.nonMainMenuFov;
			cameraAnimation.UpdateCameraFov();
		}
		isCreatingGameUi = false;
		s_Menu3DUiDic["WaitingSceneUiRoot3D_OnlineGame"].SetActive(!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode);
		s_Menu3DUiDic["WaitingSceneUiRoot3D_LocalGame"].SetActive(SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode);
		ResetUiByGameModeType();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			cameraAnimation.UpdateCameraTransform(cameraAnimation.localGamePosition, cameraAnimation.localGameRotation);
			ShowMenu("WaitingSceneUiRoot3D_LocalGame");
			waitingSceneUiRootLocal.Init();
			waitingSceneUiRootLocal.AddCallbacks();
		}
		else
		{
			ShowMenu("WaitingSceneUiRoot3D_OnlineGame");
			waitingSceneUiRootOnline.Init();
			waitingSceneUiRootOnline.AddCallbacks();
		}
		if (m_CurrentShowGo != null)
		{
			CanvasGroup cg = m_CurrentShowGo.GetComponent<CanvasGroup>();
			if (cg != null)
			{
				cg.blocksRaycasts = true;
			}
		}
		isInitMenuUiInRoomSceneDone = true;
	}

	public void ResetUiByGameModeType()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			waitingSceneUiRootLocal.ResetUi();
		}
		else
		{
			waitingSceneUiRootOnline.ResetUi();
		}
	}

	public bool IsNeedRefreshOnlineMenu()
	{
		bool flag = Time.realtimeSinceStartup - lastTimeEnterOnlineMenu > 10f;
		Debug.LogFormat("[MenuUiRoot] IsNeedRefreshOnlineMenu needRefresh: {0}", flag);
		return flag;
	}

	public void ShowMenu(string menuName)
	{
		ChangeToMenuUi(menuName);
	}

	private bool ChangeToMenuUi(string menuUiName)
	{
		Debug.LogFormat("[MenuUiRoot] ChangeToMenuUi menuUiName:{0}, currentMenuName: {1}, lastMenuName: {2}", menuUiName, m_CurrentMenuName, lastMenuName);
		if (string.IsNullOrEmpty(menuUiName))
		{
			return false;
		}
		if (!Is3DMenuUi(menuUiName) && 0 == 0)
		{
			bool needHideCurrentShowGo = !string.IsNullOrEmpty(m_CurrentMenuName) && s_Menu3DUiDic.ContainsKey(m_CurrentMenuName);
			ShowNewUiItem(menuUiName, needHideCurrentShowGo);
		}
		else
		{
			ShowNew3DUiItem(menuUiName, hideCurrentShowGo: false);
		}
		if (menuUiName == "OnlineMenu3D")
		{
			EnableOnlineMenu();
		}
		if (menuUiName == m_CurrentMenuName)
		{
			return false;
		}
		lastMenuName = m_CurrentMenuName;
		m_CurrentMenuName = menuUiName;
		if (lastMenuName == "OnlineMenu3D")
		{
			lastTimeEnterOnlineMenu = Time.realtimeSinceStartup;
		}
		foreach (IMenuUiInitCallbacks menuUiInitCallbackse in m_MenuUiInitCallbackses)
		{
			menuUiInitCallbackse.OnMenuUiInitCallback();
		}
		return true;
	}

	private void ShowNewUiItem(string newMenuUiName, bool needHideCurrentShowGo)
	{
		if (m_CurrentShowGo != null)
		{
			if (m_CurrentShowGoUiType == UiType._2D)
			{
				AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_CurrentShowGo);
			}
			else
			{
				m_CurrentShowGo.SetActive(!needHideCurrentShowGo);
			}
		}
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "menuui",
			assetName = newMenuUiName,
			uiType = UiType._2D
		};
		m_CurrentShowGo = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		m_CurrentShowGoUiType = UiType._2D;
		SingletonMonoBehaviour<NotificationManager>.singleton.SetNotificationGoAsLastSibling();
	}

	private void ShowNew3DUiItem(string newMenuUiName, bool hideCurrentShowGo)
	{
		if (m_CurrentShowGo != null)
		{
			if (m_CurrentShowGoUiType == UiType._2D)
			{
				AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_CurrentShowGo);
			}
			else
			{
				AutoNavigatePanel[] components = m_CurrentShowGo.GetComponents<AutoNavigatePanel>();
				AutoNavigatePanel[] array = components;
				foreach (AutoNavigatePanel autoNavigatePanel in array)
				{
					autoNavigatePanel.enabled = false;
				}
				BackEventListener[] componentsInChildren = m_CurrentShowGo.GetComponentsInChildren<BackEventListener>();
				BackEventListener[] array2 = componentsInChildren;
				foreach (BackEventListener backEventListener in array2)
				{
					backEventListener.enabled = false;
				}
			}
		}
		if (!string.IsNullOrEmpty(newMenuUiName) && s_Menu3DUiDic.ContainsKey(newMenuUiName))
		{
			m_CurrentShowGo = s_Menu3DUiDic[newMenuUiName];
			m_CurrentShowGo.SetActive(value: true);
			AutoNavigatePanel[] components2 = m_CurrentShowGo.GetComponents<AutoNavigatePanel>();
			AutoNavigatePanel[] array3 = components2;
			foreach (AutoNavigatePanel autoNavigatePanel2 in array3)
			{
				autoNavigatePanel2.enabled = true;
			}
			BackEventListener[] componentsInChildren2 = m_CurrentShowGo.GetComponentsInChildren<BackEventListener>();
			BackEventListener[] array4 = componentsInChildren2;
			foreach (BackEventListener backEventListener2 in array4)
			{
				backEventListener2.enabled = true;
			}
		}
		else
		{
			m_CurrentShowGo = Create3DUi(newMenuUiName);
		}
		m_CurrentShowGoUiType = UiType._3D;
		SingletonMonoBehaviour<NotificationManager>.singleton.SetNotificationGoAsLastSibling();
	}

	public GameObject Create3DUi(string menuUiName)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "menuui",
			assetName = menuUiName,
			uiType = UiType._3D,
			dontDestroyOnLoad = true
		};
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		s_Menu3DUiDic.Add(menuUiName, gameObject);
		return gameObject;
	}

	private bool Is3DMenuUi(string menuUiName)
	{
		return m_Ui3DList.Any((string t) => t.Equals(menuUiName));
	}

	private void InitFinishtUi(GameObject go)
	{
		m_MainCanvasInReconnectScene = go.GetComponent<MainCanvasInReconnectScene>();
		m_MainCanvasInReconnectScene.nextLocalCounting.animationTime = (int)SingletonMonoBehaviour<BaseGameController>.singleton.startReloadSceneAfterEnding;
		m_MainCanvasInReconnectScene.nextOnlineCounting.animationTime = (int)SingletonMonoBehaviour<BaseGameController>.singleton.startReloadSceneAfterEnding;
	}

	private void StartScoreboardCountingAnimation()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			m_MainCanvasInReconnectScene.nextLocalCounting.StartAnimation(1f, 0);
		}
		else
		{
			m_MainCanvasInReconnectScene.nextOnlineCounting.StartAnimation(1f, 0);
		}
	}

	public IEnumerator ShowFinishUi()
	{
		StartCoroutine(SetScoreboardPos(scoreboardOutSightPosX));
		yield return new WaitForSecondsRealtime(SingletonMonoBehaviour<UiAnimationConfig>.singleton.showScoreboardDelay);
		SingletonMonoBehaviour<FullScreenTransition>.singleton.ShowFullScreenTransitionScoreboard();
		SingletonMonoBehaviour<FullScreenTransition>.singleton.SetScoreboardTransitionSlideInCompleteCallback(delegate
		{
			StartCoroutine(OnFullScreenTransitionComplete());
		});
		SingletonMonoBehaviour<FullScreenTransition>.singleton.SetScoreboardTransitionSlideOutCompleteCallback(delegate
		{
			StartScoreboardCountingAnimation();
			if (SingletonMonoBehaviour<MainCanvas>.singleton != null && SingletonMonoBehaviour<MainCanvas>.singleton.uiCamera != null)
			{
				UnityEngine.Object.Destroy(SingletonMonoBehaviour<MainCanvas>.singleton.uiCamera.gameObject);
			}
		});
	}

	private IEnumerator OnFullScreenTransitionComplete()
	{
		if (SingletonMonoBehaviour<MainCanvas>.singleton != null)
		{
			Transform scoreboardTrans = SingletonMonoBehaviour<FullScreenTransition>.singleton.GetScoreboardTransitionTransform();
			for (int i = 0; i < SingletonMonoBehaviour<MainCanvas>.singleton.transform.childCount; i++)
			{
				Transform childTrans = SingletonMonoBehaviour<MainCanvas>.singleton.transform.GetChild(i);
				if (!(childTrans == scoreboardTrans))
				{
					UnityEngine.Object.Destroy(childTrans.gameObject);
				}
			}
			SingletonMonoBehaviour<MainCanvas>.singleton.startupTopShouldBeDestroyed = true;
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			SingletonMonoBehaviour<BaseGameController>.singleton.isTeleportToScoreBoard = true;
		}
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.ActiveAllArtSceneGoSet(active: false);
		}
		CamTargetManager camTargetManager = SingletonMonoBehaviour<FullScreenTransition>.singleton.camTargetManager;
		if (camTargetManager != null)
		{
			UnityEngine.Object.Destroy(camTargetManager.gameObject);
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.scoreBoard3DBackground != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.SetScoreBoard3DBackgroundActive(active: true);
			FindAndDisableLightInMainScene();
		}
		GameObject go = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("menuui", "Ui3DCameraGroupScoreBoard", "Ui3DCameraGroupScoreBoard");
		Ui3DCameraGroup ui3DCameraGroup = go.GetComponent<Ui3DCameraGroup>();
		if (SingletonMonoBehaviour<CameraManager>.singleton != null)
		{
			SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera = ui3DCameraGroup.uiCamera;
		}
		cameraAnimation.baseFov = cameraAnimation.mainMenuFov;
		cameraAnimation.UpdateCameraFov();
		yield return null;
		StartCoroutine(SetScoreboardPos(scoreboardInSightPosX, 0.07f));
		SingletonMonoBehaviour<FullScreenTransition>.singleton.DestroyFullScreenTransitionScoreboard();
	}

	private void FindAndDisableLightInMainScene()
	{
		Light[] array = UnityEngine.Object.FindObjectsOfType<Light>();
		Light[] array2 = array;
		foreach (Light light in array2)
		{
			if (!(light.gameObject.scene.name == "DontDestroyOnLoad") && !(light.gameObject.scene.name == "ScoreBoard3DBackground"))
			{
				light.enabled = false;
			}
		}
	}

	private void CreateScoreboard()
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "menuui";
		createUiItemTask.assetName = "ReconnectMenu3D";
		createUiItemTask.uiType = UiType._3D;
		createUiItemTask.parentTransform = SingletonMonoBehaviour<RootCanvas>.singleton.destroyOnLoad3D;
		createUiItemTask.createUiDelegateAfterCreate = InitFinishtUi;
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		scoreBoardCanvasGroup = gameObject.GetComponent<CanvasGroup>();
		BlocksRaycastsScoreBoard(blocksRaycasts: false);
	}

	private IEnumerator SetScoreboardPos(float posX, float delay = 0f)
	{
		yield return new WaitForSecondsRealtime(delay);
		if (scoreBoardCanvasGroup != null)
		{
			Transform scoreboardTrans = scoreBoardCanvasGroup.transform;
			Vector3 localPosition2 = scoreboardTrans.localPosition;
			localPosition2 = new Vector3(posX, localPosition2.y, localPosition2.z);
			scoreboardTrans.localPosition = localPosition2;
		}
	}

	public void BlocksRaycastsScoreBoard(bool blocksRaycasts)
	{
		if (scoreBoardCanvasGroup != null)
		{
			scoreBoardCanvasGroup.blocksRaycasts = blocksRaycasts;
		}
	}

	public UserAgreementUiRoot ShowUserAgreement()
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "UserAgreement";
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		return gameObject.GetComponent<UserAgreementUiRoot>();
	}

	public void DisableOnlineMenu()
	{
		Debug.Log("[MenuUiRoot] DisableOnlineMenu");
		if (m_DisableOnlineMenuCoroutine == null)
		{
			m_DisableOnlineMenuCoroutine = StartCoroutine(DisableOnlineMenuDelay());
		}
	}

	public void EnableOnlineMenu()
	{
		Debug.Log("[MenuUiRoot] EnableOnlineMenu");
		if (m_DisableOnlineMenuCoroutine != null)
		{
			StopCoroutine(m_DisableOnlineMenuCoroutine);
			m_DisableOnlineMenuCoroutine = null;
		}
		if (onlineMenu != null)
		{
			onlineMenu.gameObject.SetActive(value: true);
		}
	}

	private IEnumerator DisableOnlineMenuDelay()
	{
		while (onlineMenu != null && !onlineMenu.isRefreshingEnd)
		{
			yield return new WaitForSeconds(0.5f);
		}
		if (onlineMenu != null)
		{
			onlineMenu.gameObject.SetActive(value: false);
		}
		m_DisableOnlineMenuCoroutine = null;
		Debug.Log("[MenuUiRoot] DisableOnlineMenuDelay End");
	}

	public bool isInOnLineRoom()
	{
		Debug.LogFormat("[MenuUiRoot] isInOnLineRoom CurrentMenuName:{0}", m_CurrentMenuName);
		return m_CurrentMenuName == "WaitingSceneUiRoot3D_OnlineGame";
	}

	public string GetCurrentMenuName()
	{
		return m_CurrentMenuName;
	}

	public static void CheckAndConnect(Action<CheckIfPlayerInRoomResult.ResultCode> callback = null)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isCheckingInRoom)
		{
			return;
		}
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isCheckingInRoom = true;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.anotherRoomId = string.Empty;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.previousSessionId = string.Empty;
		ClientAgent.Init();
		ClientAgent.singleton.CheckIfPlayerInRoom(delegate(CheckIfPlayerInRoomResult result)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.isCheckingInRoom = false;
			if (result != null)
			{
				Debug.LogFormat("[MenuUiRoot] CheckIfPlayerInRoom:{0}", result);
				if (result.code == CheckIfPlayerInRoomResult.ResultCode.Error)
				{
					CheckAndConnect(callback);
				}
				else
				{
					callback?.Invoke(result.code);
					if (result.code == CheckIfPlayerInRoomResult.ResultCode.AlreadyInRoom)
					{
						SingletonMonoBehaviour<StaticGameInfo>.singleton.anotherRoomId = result.property.id;
						SingletonMonoBehaviour<StaticGameInfo>.singleton.previousSessionId = result.playerSessionId;
						SingletonMonoBehaviour<RootCanvas>.singleton.InvokeJoinPreviousGame();
					}
				}
			}
			else
			{
				CheckAndConnect(callback);
			}
		});
	}

	public void DestroyMoveTip()
	{
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(moveTipGo);
		moveTipGo = null;
	}

	void ClientManager.IBackToHallSceneCallbacks.OnBackToHallScene(StaticGameInfo.ShowHallSceneMode showHallSceneMode, bool needLoadingSceneAnim, Action<float, Action> onLoadingSceneAnimComplete, float animTime)
	{
		m_OnCameraAnimComplete = delegate
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(showHallSceneMode, async: true);
		};
		if (needLoadingSceneAnim)
		{
			string nextMenu3DName;
			if (showHallSceneMode == StaticGameInfo.ShowHallSceneMode.RoomList)
			{
				nextMenu3DName = "OnlineMenu3D";
			}
			else
			{
				nextMenu3DName = "HomeMenu3D";
			}
			SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = "HallScene";
			if (SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(string.Empty))
			{
				SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
				{
					if (nextMenu3DName == "HomeMenu3D")
					{
						SingletonMonoBehaviour<MenuUiRoot>.singleton.needCameraZoomAnim = true;
					}
					if (m_OnCameraAnimComplete != null)
					{
						m_OnCameraAnimComplete();
					}
				});
			}
			else
			{
				if (nextMenu3DName == "HomeMenu3D")
				{
					SingletonMonoBehaviour<MenuUiRoot>.singleton.needCameraZoomAnim = true;
				}
				if (m_OnCameraAnimComplete != null)
				{
					m_OnCameraAnimComplete();
				}
			}
			SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationBeginDestroyCallback(delegate
			{
				if (onLoadingSceneAnimComplete != null)
				{
					onLoadingSceneAnimComplete(0f, null);
				}
			});
			if (nextMenu3DName == "HomeMenu3D")
			{
				SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationEndDestroyCallback(delegate
				{
					SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.MainMenuCameraMoveToFarPos(animTime);
				});
			}
		}
		else if (onLoadingSceneAnimComplete != null)
		{
			onLoadingSceneAnimComplete(animTime, m_OnCameraAnimComplete);
		}
		else
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(showHallSceneMode, async: true);
		}
	}

	void AccountManager.IOnlineStatusChangedCallback.OnOnlineStatusChanged(bool isOnline)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalGameMode)
		{
			return;
		}
		if (isOnline)
		{
			if (AccountManager.singleton.isAuthenticated && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
			{
				string you_are_online = ScriptLocalization.Tips.You_are_online;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(you_are_online);
				if (m_CurrentMenuName == "HomeMenu3D")
				{
					CheckAndConnect();
				}
			}
		}
		else
		{
			if (!(SceneManager.GetActiveScene().name == "HallScene"))
			{
				return;
			}
			if (m_CurrentMenuName == "OnlineMenu3D")
			{
				SingletonMonoBehaviour<RootCanvas>.singleton.DestroySetModeAndMapsRoot();
				SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
				string contentStr = ScriptLocalization.MessageBox.You_are_offline;
				cameraAnimation.OnlineMenuToMainMenu(delegate
				{
					SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(contentStr);
				});
			}
			else if (m_CurrentMenuName == "HomeMenu3D")
			{
				string you_are_offline = ScriptLocalization.MessageBox.You_are_offline;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(you_are_offline);
			}
		}
	}

	void AccountManager.ILoginCallback.OnLoginResult(AccountLoginResult result)
	{
		Debug.Log($"[MenuUiRoot] OnLoginResult result:{result}");
		if (result.code == AccountLoginResult.AccountLoginResultCode.Success)
		{
			showWindowType = ShowWindowType.UserAgreenment;
		}
	}

	void AccountManager.IRegisterCallback.OnRegisterResult(AccountRegisterResult result)
	{
		Debug.Log($"[MenuUiRoot] OnRegisterResult result:{result}");
		if (result.code == AccountRegisterResult.AccountRegisterResultCode.Success)
		{
			showWindowType = ShowWindowType.UserAgreenment;
		}
	}
}
