using System;
using System.Collections.Generic;
using I2.Loc;
using Network;
using Network.OrchestratorAgent;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ui;

public class RootCanvas : SingletonMonoBehaviour<RootCanvas>, IEventHandler<ClientEventId>, ClientManager.IConnectionStatesCallback, ClientManager.IDisconnectedCallbacks, LoadingScene.IShowLoadingSceneCallbacks, CustomRewiredInputModule.IBeforeInputProcessCallbacks
{
	public interface IWindowShowCallbacks
	{
		void OnWindowShow(bool show);
	}

	private HashSet<IWindowShowCallbacks> m_WindowShowCallbackses = new HashSet<IWindowShowCallbacks>();

	public Transform canvas2D;

	public Transform destroyOnLoad2D;

	public Transform canvas3D;

	public Transform destroyOnLoad3D;

	public GameObject disableJoystickInput;

	private Tips m_Tips;

	private OneButtonMessageBox m_OneButtonMessageBox;

	private MessageBox m_MessageBox;

	private ReconnectMessageBox m_ReconnectMessageBox;

	private JoiningMessageBox m_JoiningMessageBox;

	private AccountInfoRoot m_AccountInfoRoot;

	private float m_TipsCountDown;

	private const float kTipsCountDownTimeDefault = 2f;

	private const float kGameEndsCountDownTime = 7f;

	private const float kGameEndsShowTime = 5f;

	private SetModeAndMapsRoot m_SetModeAndMapsRoot;

	private RoomSettingRoot m_RoomSettingRoot;

	private List<WindowUiBase> m_CurrentWindowList = new List<WindowUiBase>();

	private Font englishFont;

	private Font chineseFont;

	private bool m_ShowBackToRoomTip = false;

	private AfkWarning m_AfkWarning;

	private bool m_IsClientManagerConnectedCallbackRegistered = false;

	private Dictionary<UiBase.UiType, HashSet<GameObject>> m_AllUiDic = new Dictionary<UiBase.UiType, HashSet<GameObject>>();

	private ControllerButton m_PauseButton = new ControllerButton("Pause");

	public int currentWindowListCount => m_CurrentWindowList.Count;

	public Options options { get; set; }

	public ControllerTutorialRoot controllerTutorialRoot { get; set; }

	public bool isShowingMessageBox => m_MessageBox != null;

	public PauseMenu3D pauseMenu3D { get; private set; }

	public void AddWindowShowCallback(IWindowShowCallbacks callbacks)
	{
		m_WindowShowCallbackses.Add(callbacks);
	}

	public void RemoveWindowShowCallback(IWindowShowCallbacks callbacks)
	{
		m_WindowShowCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		SceneManager.activeSceneChanged += ActiveSceneChanged;
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ChangeToOwner, this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.CharacterNumNotEnough, this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ReadyToStartGame, this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.WillBackToRoomScene, this);
		englishFont = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Font>("Font", "MohrRounded-Bold");
	}

	private void Start()
	{
		SingletonMonoBehaviour<LoadingScene>.singleton.AddShowLoadingSceneCallback(this);
		CustomRewiredInputModule.AddBeforeInputProcessCallbacks(this);
	}

	private void Update()
	{
		if (!m_IsClientManagerConnectedCallbackRegistered && ClientManager.singleton != null)
		{
			m_IsClientManagerConnectedCallbackRegistered = true;
			ClientManager.singleton.AddConnectionStatesCallback(this);
			ClientManager.singleton.AddDisconnectedCallback(this);
		}
		if (m_Tips != null && m_TipsCountDown > 0f)
		{
			m_TipsCountDown -= Time.unscaledDeltaTime;
			if (m_TipsCountDown <= 0f)
			{
				DestroyTips();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ChangeToOwner, this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.CharacterNumNotEnough, this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ReadyToStartGame, this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.WillBackToRoomScene, this);
		CustomRewiredInputModule.RemoveBeforeInputProcessCallbacks(this);
		if (m_IsClientManagerConnectedCallbackRegistered && ClientManager.singleton != null)
		{
			ClientManager.singleton.RemoveConnectionStatesCallback(this);
			ClientManager.singleton.RemoveDisconnectedCallback(this);
		}
		if (SingletonMonoBehaviour<LoadingScene>.singleton != null)
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.RemoveShowLoadingSceneCallback(this);
		}
	}

	private void ActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		EnableGraphicRaycaster(enable: true);
		while (destroyOnLoad2D.childCount > 0)
		{
			Transform child = destroyOnLoad2D.GetChild(0);
			child.SetParent(null);
			UnityEngine.Object.Destroy(child.gameObject);
		}
		while (destroyOnLoad3D.childCount > 0)
		{
			Transform child2 = destroyOnLoad3D.GetChild(0);
			child2.SetParent(null);
			UnityEngine.Object.Destroy(child2.gameObject);
		}
		if (!(SingletonMonoBehaviour<MenuUiRoot>.singleton != null))
		{
			string text = newScene.name;
			if (text == "HallScene")
			{
				CreateUiItemTask createUiItemTask = new CreateUiItemTask();
				createUiItemTask.assetBundleName = "ui";
				createUiItemTask.assetName = "MenuUiRoot";
				createUiItemTask.parentTransform = base.transform;
				AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			}
		}
	}

	private void DestroyTips()
	{
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_Tips.gameObject);
		m_Tips = null;
	}

	public void ShowTips(string str, float duration = 2f, float currentShowTime = 0f)
	{
		Debug.LogFormat("[RootCanvas] ShowTips str:{0}", str);
		m_TipsCountDown = duration;
		if (m_Tips == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "Tips";
			createUiItemTask.dontDestroyOnLoad = true;
			createUiItemTask.createUiDelegateAfterCreate = (UiRootController.CreateUiDelegate)Delegate.Combine(createUiItemTask.createUiDelegateAfterCreate, (UiRootController.CreateUiDelegate)delegate(GameObject go)
			{
				m_Tips = go.GetComponent<Tips>();
				m_Tips.showTipStr = str;
				m_Tips.currentTime = currentShowTime;
			});
			AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		}
		else
		{
			m_Tips.showTipStr = str;
			m_Tips.currentTime = currentShowTime;
		}
	}

	public void ShowReconnectMessageBox()
	{
		Debug.Log("[RootCanvas] ShowReconnectMessageBox");
		if (m_ReconnectMessageBox == null)
		{
			Debug.Log("[RootCanvas] ShowReconnectMessageBox show");
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "ReconnectMessageBox";
			createUiItemTask.dontDestroyOnLoad = true;
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_ReconnectMessageBox = gameObject.GetComponent<ReconnectMessageBox>();
		}
	}

	public void DestroyReconnectMessageBox()
	{
		Debug.Log("[RootCanvas] DestroyReconnectMessageBox");
		if (m_ReconnectMessageBox != null)
		{
			Debug.Log("[RootCanvas] DestroyReconnectMessageBox Destroy");
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_ReconnectMessageBox.gameObject);
		}
	}

	public void ShowJoiningMessageBox()
	{
		Debug.Log("[RootCanvas] ShowJoiningMessageBox");
		if (m_JoiningMessageBox == null)
		{
			Debug.Log("[RootCanvas] ShowJoiningMessageBox show");
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "JoiningMessageBox";
			createUiItemTask.dontDestroyOnLoad = true;
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_JoiningMessageBox = gameObject.GetComponent<JoiningMessageBox>();
		}
	}

	public void DestroyJoiningMessageBox()
	{
		Debug.Log("[RootCanvas] DestroyJoiningMessageBox");
		if (m_JoiningMessageBox != null)
		{
			Debug.Log("[RootCanvas] DestroyJoiningMessageBox Destroy");
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_JoiningMessageBox.gameObject);
		}
	}

	public void ShowOneButtonMessageBox(string str)
	{
		ShowOneButtonMessageBox(str, null);
	}

	public void ShowOneButtonMessageBox(string str, Action okAction, bool dontDestroyOnLoad = false)
	{
		if (m_OneButtonMessageBox == null)
		{
			Debug.LogFormat("[RootCanvas] ShowOneButtonMessageBox str:{0}", str);
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "OneButtonMessageBox";
			createUiItemTask.dontDestroyOnLoad = dontDestroyOnLoad;
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			OneButtonMessageBox component = gameObject.GetComponent<OneButtonMessageBox>();
			component.SetText(str);
			component.SetOkButtonClickedAction(okAction);
			m_OneButtonMessageBox = component;
		}
	}

	public MessageBox ShowDeleteFriendMessageBox(string friendName, Action<bool> okAction)
	{
		return ShowMessageBox("MessageBox_Delete", friendName, okAction);
	}

	public MessageBox ShowQuitMessgeBox(string str, Action<bool> okAction, bool dontDestroyOnLoad = false)
	{
		return ShowMessageBox("MessageBox_Quit", str, okAction, dontDestroyOnLoad);
	}

	public MessageBox ShowMessgeBox(string str, Action<bool> okAction, bool dontDestroyOnLoad = false, MessageBox.IconSpriteType iconSpriteType = MessageBox.IconSpriteType.Default, float autoCancelTime = 0f)
	{
		return ShowMessageBox("MessageBox", str, okAction, dontDestroyOnLoad, iconSpriteType, autoCancelTime);
	}

	private MessageBox ShowMessageBox(string assetName, string str, Action<bool> okAction, bool dontDestroyOnLoad = false, MessageBox.IconSpriteType iconSpriteType = MessageBox.IconSpriteType.Default, float autoCancelTime = 0f)
	{
		Debug.LogFormat("[RootCanvas] ShowMessageBox str:{0}", str);
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = assetName;
		createUiItemTask.dontDestroyOnLoad = dontDestroyOnLoad;
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		MessageBox component = gameObject.GetComponent<MessageBox>();
		component.SetText(str);
		component.SetClickAction(okAction);
		component.iconSpriteType = iconSpriteType;
		if (autoCancelTime > 0f)
		{
			component.needAutoCancel = true;
			component.remainTime = autoCancelTime;
			Debug.LogFormat("ShowMessageBox autoCancelTime: {0}, {1}", autoCancelTime, Time.realtimeSinceStartup);
		}
		m_MessageBox = component;
		return component;
	}

	public void DestroyMessageBoxCompleteAction(Action onComplete)
	{
		if (m_MessageBox != null)
		{
			m_MessageBox.DestroySelfCompleteAction(onComplete);
			m_MessageBox = null;
		}
	}

	public void InvokeWindowShowCallback(bool show, WindowUiBase windowUiBase)
	{
		if (show)
		{
			m_CurrentWindowList.Add(windowUiBase);
		}
		else
		{
			for (int i = 0; i < m_CurrentWindowList.Count; i++)
			{
				WindowUiBase windowUiBase2 = m_CurrentWindowList[i];
				if (windowUiBase2 == windowUiBase)
				{
					m_CurrentWindowList.RemoveAt(i);
					break;
				}
			}
		}
		foreach (IWindowShowCallbacks windowShowCallbackse in m_WindowShowCallbackses)
		{
			windowShowCallbackse.OnWindowShow(m_CurrentWindowList.Count > 0);
		}
	}

	public void CreateAccountInfoRoot(AccountInfoRoot.BackFromSource backFromSource = AccountInfoRoot.BackFromSource.Default)
	{
		if (!(m_AccountInfoRoot == null))
		{
			return;
		}
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "AccountInfoRoot";
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		AutoNavigatePanel component = gameObject.GetComponent<AutoNavigatePanel>();
		m_AccountInfoRoot = gameObject.GetComponent<AccountInfoRoot>();
		if (m_AccountInfoRoot != null && component != null)
		{
			switch (backFromSource)
			{
			case AccountInfoRoot.BackFromSource.NameEditor:
				component.targetSelectable = m_AccountInfoRoot.editAccountNameButton;
				break;
			case AccountInfoRoot.BackFromSource.AvatarChanger:
				component.targetSelectable = m_AccountInfoRoot.editAccountPortraitButton;
				break;
			}
		}
	}

	public void DestroyAccountInfoRoot()
	{
		if (m_AccountInfoRoot != null)
		{
			m_AccountInfoRoot.DestroySelf();
		}
	}

	public bool IsAccountInfoOpened()
	{
		return m_AccountInfoRoot != null;
	}

	public void EnableGraphicRaycaster(bool enable)
	{
		Debug.LogFormat("[RootCanvas] EnableGraphicRaycaster enable:{0}", enable);
		GraphicRaycaster component = canvas2D.GetComponent<GraphicRaycaster>();
		component.enabled = enable;
		component = canvas3D.GetComponent<GraphicRaycaster>();
		component.enabled = enable;
		disableJoystickInput.SetActive(!enable);
	}

	public SetModeAndMapsRoot ShowSetModeAndMapsRoot(SetModeAndMapsRoot.UiPurposeType uiPurposeType)
	{
		if (m_SetModeAndMapsRoot == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "SetModeAndMapsRoot";
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_SetModeAndMapsRoot = gameObject.GetComponent<SetModeAndMapsRoot>();
			m_SetModeAndMapsRoot.uiPurposeType = uiPurposeType;
		}
		return m_SetModeAndMapsRoot;
	}

	public void DestroySetModeAndMapsRoot()
	{
		if (m_SetModeAndMapsRoot != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_SetModeAndMapsRoot.gameObject);
		}
	}

	public RoomSettingRoot ShowRoomSettingRoot()
	{
		if (m_RoomSettingRoot == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "RoomSetting";
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_RoomSettingRoot = gameObject.GetComponent<RoomSettingRoot>();
		}
		return m_RoomSettingRoot;
	}

	public void DestroyRoomSettingRoot()
	{
		if (m_RoomSettingRoot != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_RoomSettingRoot.gameObject);
		}
	}

	public Options ShowOptions()
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "systemconfig";
		createUiItemTask.assetName = "Options";
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		options = gameObject.GetComponent<Options>();
		return options;
	}

	public ControllerTutorialRoot ShowControllerTutorial()
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "ControllerTutorial";
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		controllerTutorialRoot = gameObject.GetComponent<ControllerTutorialRoot>();
		return controllerTutorialRoot;
	}

	public void CreateAfkWarning()
	{
		if (m_AfkWarning == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "AfkWarning";
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_AfkWarning = gameObject.GetComponent<AfkWarning>();
			float countDownTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("AfkWarningTimeInRoom", 10f);
			m_AfkWarning.countDownTime = countDownTime;
		}
	}

	public void DestroyAfkWarning()
	{
		if (m_AfkWarning != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_AfkWarning.gameObject);
		}
	}

	public void InvokeJoinPreviousGame()
	{
		string contentStr = ScriptLocalization.MessageBox.Rejoin_now;
		ShowMessgeBox(contentStr, delegate(bool isOk)
		{
			if (isOk)
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.enterRoomType = StaticGameInfo.EnterRoomType.JOINING;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowEnterRoomTip(isReconnect: true);
				ConnectRoomHelper.TrackRoomProperty(SingletonMonoBehaviour<StaticGameInfo>.singleton.anotherRoomId, delegate(ConnectRoomHelper.CheckRoomResult checkRoomResult)
				{
					switch (checkRoomResult.checkRoomResultType)
					{
					case ConnectRoomHelper.CheckRoomResultType.Error:
						SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
						contentStr = ScriptLocalization.MessageBox.Failed_to_join;
						ShowOneButtonMessageBox(contentStr);
						break;
					case ConnectRoomHelper.CheckRoomResultType.RoomNotExist:
						contentStr = ScriptLocalization.Tips.This_game_no_longer_exists;
						ShowTips(contentStr);
						SingletonMonoBehaviour<StaticGameInfo>.singleton.anotherRoomId = string.Empty;
						SingletonMonoBehaviour<StaticGameInfo>.singleton.previousSessionId = string.Empty;
						SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
						break;
					case ConnectRoomHelper.CheckRoomResultType.RoomFull:
						contentStr = ScriptLocalization.Tips.This_game_is_full;
						ShowTips(contentStr);
						SingletonMonoBehaviour<StaticGameInfo>.singleton.anotherRoomId = string.Empty;
						SingletonMonoBehaviour<StaticGameInfo>.singleton.previousSessionId = string.Empty;
						SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
						break;
					case ConnectRoomHelper.CheckRoomResultType.Success:
					{
						LoginToken loginToken = LoginToken.DefaultLoginTokenForClient();
						loginToken.sessionId[0] = SingletonMonoBehaviour<StaticGameInfo>.singleton.previousSessionId;
						checkRoomResult.heoGameProperty.pwdHash = string.Empty;
						AutoCreateSingleton<ConnectRoomHelper>.singleton.ConnectToHeoGameProperty(checkRoomResult.heoGameProperty, loginToken);
						break;
					}
					}
				});
			}
			else
			{
				ClientAgent.singleton.ClearPreviousGameConnectData();
			}
		});
		SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
	}

	public void RegisterUi(UiBase.UiType selfUiType, GameObject go)
	{
		Debug.LogFormat("[RootCanvas] RegisterUi:{0}, go:{1}", selfUiType, (go == null) ? "null" : go.name);
		if (!m_AllUiDic.TryGetValue(selfUiType, out var value))
		{
			value = new HashSet<GameObject>();
			m_AllUiDic.Add(selfUiType, value);
		}
		value.Add(go);
	}

	public void UnregisterUi(UiBase.UiType selfUiType, GameObject go)
	{
		Debug.LogFormat("[RootCanvas] UnregisterUi:{0}, go:{1}", selfUiType, (go == null) ? "null" : go.name);
		if (m_AllUiDic.TryGetValue(selfUiType, out var value))
		{
			value.Remove(go);
		}
	}

	public void DestroyUiType(HashSet<UiBase.UiType> typeSet, HashSet<GameObject> exceptSet)
	{
		if (typeSet == null || typeSet.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<UiBase.UiType, HashSet<GameObject>> item in m_AllUiDic)
		{
			if (!typeSet.Contains(item.Key))
			{
				continue;
			}
			foreach (GameObject item2 in item.Value)
			{
				if (exceptSet == null || !exceptSet.Contains(item2))
				{
					AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(item2);
				}
			}
		}
	}

	public void ShowPauseMenu3D(PauseMenu3D.BackType backType = PauseMenu3D.BackType.Continue)
	{
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("pausemenu", "PauseMenu3D", "PauseMenu3D");
		pauseMenu3D = gameObject.GetComponent<PauseMenu3D>();
		pauseMenu3D.ResetNavigatePanelTarget(backType);
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId eventId, EventParamTemplate eventTemplate)
	{
		switch (eventId)
		{
		case ClientEventId.ChangeToOwner:
		{
			string not_enough_players = ScriptLocalization.Tips.You_are_the_new_game_owner;
			ShowTips(not_enough_players);
			break;
		}
		case ClientEventId.CharacterNumNotEnough:
		{
			string not_enough_players = ScriptLocalization.Tips.Not_enough_players;
			ShowTips(not_enough_players, 7f, 5f);
			break;
		}
		case ClientEventId.ReadyToStartGame:
			EnableGraphicRaycaster(enable: false);
			break;
		case ClientEventId.WillBackToRoomScene:
			m_ShowBackToRoomTip = true;
			break;
		case ClientEventId.AfkWarningInGameBegin:
		case ClientEventId.AfkWarningInGameEnd:
			break;
		}
	}

	void ClientManager.IConnectionStatesCallback.OnConnectSucceeded()
	{
	}

	void ClientManager.IConnectionStatesCallback.OnConnectFailed()
	{
		if (AutoCreateSingleton<ConnectRoomHelper>.singleton.connectType == ConnectRoomHelper.ConnectType.Create)
		{
			string failed_to_create = ScriptLocalization.MessageBox.Failed_to_create;
			ShowOneButtonMessageBox(failed_to_create, null, dontDestroyOnLoad: true);
		}
		else
		{
			string failed_to_join = ScriptLocalization.MessageBox.Failed_to_join;
			ShowOneButtonMessageBox(failed_to_join, null, dontDestroyOnLoad: true);
		}
	}

	void ClientManager.IDisconnectedCallbacks.OnDisconnected(StatusCode statusCode)
	{
		EnableGraphicRaycaster(enable: true);
	}

	void LoadingScene.IShowLoadingSceneCallbacks.OnShowLoadingScene()
	{
	}

	void LoadingScene.IShowLoadingSceneCallbacks.OnSlideOutEnd()
	{
		if (m_ShowBackToRoomTip)
		{
			string game_owner_has_ended_the_game = ScriptLocalization.Tips.Game_owner_has_ended_the_game;
			ShowTips(game_owner_has_ended_the_game);
			m_ShowBackToRoomTip = false;
		}
	}

	bool CustomRewiredInputModule.IBeforeInputProcessCallbacks.BeforeInputProcess()
	{
		string currentActiveScene = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene;
		if (currentActiveScene != "RoomScene" && currentActiveScene != "000_Tutorial")
		{
			return false;
		}
		if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_PauseButton))
		{
			if (pauseMenu3D == null)
			{
				if (!DefaultSelectable.IsPopupFromButtonSupported())
				{
					return false;
				}
				ShowPauseMenu3D();
				return true;
			}
			pauseMenu3D.SlideOutAndDestroy();
			return true;
		}
		return false;
	}
}
