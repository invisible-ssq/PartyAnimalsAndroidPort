using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using Ui;
using Ui.GamepadIcon;
using Ui.JoystickEvents;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamepadManager : SingletonMonoBehaviour<GamepadManager>, CustomRewiredInputModule.IEventExecutedCallbacks, CustomRewiredInputModule.IPostInputProcessCallbacks
{
	public enum ControllerAssignType
	{
		None,
		Room,
		Passive
	}

	public enum ControllerDeviceType
	{
		Unknown,
		Keyboard,
		Xbox,
		Ps
	}

	public interface IPlayerButtonClickedCallbacks
	{
		void OnPlayerButtonClicked(int playerId, bool isPopupButtonSupported);
	}

	public interface ISetOnlyFirstPlayerResponseCallbacks
	{
		void OnSetOnlyFirstPlayerResponse(bool isOnlyFirstPlayer);
	}

	public interface IJoystickChangedCallbacks
	{
		void OnJoystickChanged(Joystick joystick, bool isUiController);
	}

	public interface IControllerChangedCallbacks
	{
		void OnControllerChanged(Controller controller);
	}

	public interface IUiControllerAddedCallbacks
	{
		void OnUiControllerAdded(Controller controller);
	}

	private GamepadAssigner m_GamepadAssigner;

	private IdleGamepadAssigner m_IdleGampadAssigner;

	private PassiveGamepadAssigner m_PassiveGamepadAssigner;

	private RoomGamepadAssigner m_RoomGamepadAssigner;

	private List<GamerInfo> m_GamerInfosWithIdZero = new List<GamerInfo>();

	private ControllerType m_LastSubmitControllerType = ControllerType.Mouse;

	private ControllerType m_LastControllerType = ControllerType.Mouse;

	private Joystick m_LastActiveJoystick;

	private GamepadIconSettings m_GamepadIconSettings;

	private bool m_IsBaseInputDisabled;

	private int[] m_BaseInputCategoryIds;

	private int[] m_SystemInputCategoryIds;

	private int m_DisableBaseInputRequestCount;

	private bool[] m_PlayerAnyButtonDown = new bool[4];

	private GamepadDataStore m_DataStore;

	private ControllerAssignType m_ControllerAssignType;

	private HashSet<IPlayerButtonClickedCallbacks> m_PlayerButtonClickedCallbackses = new HashSet<IPlayerButtonClickedCallbacks>();

	private HashSet<ISetOnlyFirstPlayerResponseCallbacks> m_SetOnlyFirstPlayerResponseCallbackses = new HashSet<ISetOnlyFirstPlayerResponseCallbacks>();

	private HashSet<IJoystickChangedCallbacks> m_JoystickChangedCallbackses = new HashSet<IJoystickChangedCallbacks>();

	private HashSet<IControllerChangedCallbacks> m_ControllerChangedCallbackses = new HashSet<IControllerChangedCallbacks>();

	private HashSet<IUiControllerAddedCallbacks> m_UiControllerAddedCallbackses = new HashSet<IUiControllerAddedCallbacks>();

	public GamepadDataStore dataStore => m_DataStore;

	public ControllerAssignType controllerAssignType
	{
		get
		{
			return m_ControllerAssignType;
		}
		set
		{
			if (m_ControllerAssignType != value)
			{
				Debug.LogFormat("[GamepadManager] New controller assign type: {0}", value);
				m_ControllerAssignType = value;
				GamepadAssigner gamepadAssigner = ((m_ControllerAssignType == ControllerAssignType.None) ? m_IdleGampadAssigner : ((m_ControllerAssignType != ControllerAssignType.Room) ? ((GamepadAssigner)m_PassiveGamepadAssigner) : ((GamepadAssigner)m_RoomGamepadAssigner)));
				if (gamepadAssigner != m_GamepadAssigner)
				{
					m_GamepadAssigner.OnDeactivate();
					m_GamepadAssigner = gamepadAssigner;
				}
				m_GamepadAssigner.OnReset();
			}
		}
	}

	public int localCharacterNum => SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Count;

	public void AddPlayerButtonClickedCallbacks(IPlayerButtonClickedCallbacks callbacks)
	{
		m_PlayerButtonClickedCallbackses.Add(callbacks);
	}

	public void RemovePlayerButtonClickedCallbacks(IPlayerButtonClickedCallbacks callbacks)
	{
		m_PlayerButtonClickedCallbackses.Remove(callbacks);
	}

	public void AddSetOnlyFirstPlayerResponseCallbacks(ISetOnlyFirstPlayerResponseCallbacks callbacks)
	{
		m_SetOnlyFirstPlayerResponseCallbackses.Add(callbacks);
	}

	public void RemoveSetOnlyFirstPlayerResponseCallbacks(ISetOnlyFirstPlayerResponseCallbacks callbacks)
	{
		m_SetOnlyFirstPlayerResponseCallbackses.Remove(callbacks);
	}

	public void AddJoystickChangedCallbacks(IJoystickChangedCallbacks callbacks)
	{
		m_JoystickChangedCallbackses.Add(callbacks);
	}

	public void RemoveJoystickChangedCallbacks(IJoystickChangedCallbacks callbacks)
	{
		m_JoystickChangedCallbackses.Remove(callbacks);
	}

	public void AddControllerChangedCallbacks(IControllerChangedCallbacks callbacks)
	{
		m_ControllerChangedCallbackses.Add(callbacks);
	}

	public void RemoveControllerChangedCallbacks(IControllerChangedCallbacks callbacks)
	{
		m_ControllerChangedCallbackses.Remove(callbacks);
	}

	public void AddUiControllerAddedCallbacks(IUiControllerAddedCallbacks callbacks)
	{
		m_UiControllerAddedCallbackses.Add(callbacks);
	}

	public void RemoveUiControllerAddedCallbacks(IUiControllerAddedCallbacks callbacks)
	{
		m_UiControllerAddedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		if (ServerHelper.IsHeadlessMode())
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		base.Awake();
		ReInput.ControllerConnectedEvent += OnControllerConnected;
		ReInput.ControllerPreDisconnectEvent += OnControllerPreDisconnected;
		ReInput.ControllerDisconnectedEvent += OnControllerDisconnected;
		m_IdleGampadAssigner = new IdleGamepadAssigner();
		m_PassiveGamepadAssigner = new PassiveGamepadAssigner();
		m_RoomGamepadAssigner = new RoomGamepadAssigner();
		m_GamepadAssigner = m_IdleGampadAssigner;
		m_DataStore = new GamepadDataStore();
		CustomRewiredInputModule.AddEventExecutedCallbacks(this);
		CustomRewiredInputModule.AddPostInputProcessCallbacks(this);
	}

	private void LastActiveControllerChanged(Controller controller)
	{
		if (controller == null)
		{
			return;
		}
		if (controller.type == ControllerType.Joystick)
		{
			Joystick joystick = controller as Joystick;
			if (m_LastActiveJoystick != joystick)
			{
				m_LastActiveJoystick = joystick;
				foreach (IJoystickChangedCallbacks joystickChangedCallbackse in m_JoystickChangedCallbackses)
				{
					joystickChangedCallbackse.OnJoystickChanged(joystick, IsUiController(joystick));
				}
			}
		}
		foreach (IControllerChangedCallbacks controllerChangedCallbackse in m_ControllerChangedCallbackses)
		{
			controllerChangedCallbackse.OnControllerChanged(controller);
		}
		m_LastControllerType = controller.type;
		EventSystem current3 = EventSystem.current;
		if (!(current3 == null) && !(current3.currentSelectedGameObject == null) && controller.type == ControllerType.Mouse)
		{
			Selectable component = current3.currentSelectedGameObject.GetComponent<Selectable>();
			if (!UiHelperUtility.IsInInputFieldFocus() && !(component is IgnoreUiEvents))
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
		}
	}

	private IEnumerator Start()
	{
		yield return new WaitUntil(() => ReInput.isReady);
		m_GamepadAssigner.AssignSystemPlayer();
		m_DataStore.Initialize();
		ReInput.controllers.AddLastActiveControllerChangedDelegate(LastActiveControllerChanged);
		m_GamepadAssigner.OnReset();
		SceneManager.sceneLoaded += OnSceneLoaded;
		m_SystemInputCategoryIds = new int[2];
		m_SystemInputCategoryIds[0] = 7;
		m_SystemInputCategoryIds[1] = 9;
		m_BaseInputCategoryIds = new int[2];
		m_BaseInputCategoryIds[0] = 0;
		m_BaseInputCategoryIds[1] = 8;
		Player firstPlayer = ReInput.players.GetPlayer(0);
		firstPlayer?.controllers.maps.SetMapsEnabled(state: true, 0);
		firstPlayer?.controllers.maps.SetMapsEnabled(state: true, 4);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync("gamepadicon", "GamepadIconSettings", delegate(GamepadIconSettings settings)
		{
			m_GamepadIconSettings = settings;
		});
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name == "HallScene")
		{
			controllerAssignType = ControllerAssignType.None;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		SceneManager.sceneLoaded -= OnSceneLoaded;
		ReInput.ControllerConnectedEvent -= OnControllerConnected;
		ReInput.ControllerPreDisconnectEvent -= OnControllerPreDisconnected;
		ReInput.ControllerDisconnectedEvent -= OnControllerDisconnected;
		CustomRewiredInputModule.RemoveEventExecutedCallbacks(this);
		CustomRewiredInputModule.RemovePostInputProcessCallbacks(this);
	}

	private void LateUpdate()
	{
		AutoCreateSingleton<GamepadIconHintManager>.singleton.InternalUpdate();
	}

	private void OnControllerConnected(ControllerStatusChangedEventArgs controller)
	{
		if (controller.controllerType == ControllerType.Joystick)
		{
			m_GamepadAssigner.OnJoystickConnected(controller.controllerId);
		}
	}

	private void OnControllerPreDisconnected(ControllerStatusChangedEventArgs controller)
	{
		if (controller.controllerType == ControllerType.Joystick)
		{
			m_GamepadAssigner.OnJoystickPreDisconnected(controller.controllerId);
		}
	}

	private void OnControllerDisconnected(ControllerStatusChangedEventArgs controller)
	{
		if (controller.controllerType == ControllerType.Joystick)
		{
			m_GamepadAssigner.OnJoystickDisconnected(controller.controllerId);
		}
	}

	private void CheckControllerButtons()
	{
		bool isPopupButtonSupported = DefaultSelectable.IsPopupFromButtonSupported();
		float unscaledTime = Time.unscaledTime;
		IList<Player> players = ReInput.players.Players;
		for (int i = 0; i < players.Count; i++)
		{
			bool flag = false;
			Player player = players[i];
			if (player.controllers.joystickCount > 0)
			{
				IList<Joystick> joysticks = player.controllers.Joysticks;
				for (int j = 0; j < joysticks.Count; j++)
				{
					Joystick joystick = joysticks[j];
					if (joystick.GetAnyButtonDown())
					{
						flag = true;
						break;
					}
					double lastTimeAnyAxisActive = joystick.GetLastTimeAnyAxisActive();
					if ((double)unscaledTime - lastTimeAnyAxisActive < 0.009999999776482582)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag && !m_PlayerAnyButtonDown[i])
			{
				foreach (IPlayerButtonClickedCallbacks playerButtonClickedCallbackse in m_PlayerButtonClickedCallbackses)
				{
					playerButtonClickedCallbackse.OnPlayerButtonClicked(i, isPopupButtonSupported);
				}
			}
			m_PlayerAnyButtonDown[i] = flag;
		}
	}

	public void AutoAssignPlayers(int playerCount)
	{
		m_GamepadAssigner.AutoAssignPlayers(playerCount);
	}

	public void OnGamerControllerGained(GamerInfo gamerInfo)
	{
		int localId = gamerInfo.localId;
		if (localId == 0)
		{
			m_GamerInfosWithIdZero.Add(gamerInfo);
		}
		else
		{
			m_GamepadAssigner.AssignNewPlayer(localId);
		}
	}

	public void OnGamerLocalIdChanged(GamerInfo gamerInfo)
	{
		if (m_GamerInfosWithIdZero.Contains(gamerInfo) && gamerInfo.localId != 0)
		{
			m_GamerInfosWithIdZero.Remove(gamerInfo);
			m_GamerInfosWithIdZero.RemoveAll((GamerInfo item) => item == null);
			int localId = gamerInfo.localId;
			m_GamepadAssigner.AssignNewPlayer(localId);
		}
	}

	public void OnPlayerControllerLost(int playerId)
	{
		m_GamepadAssigner.RemoveDeletingPlayer(playerId);
	}

	public void RemovePlayer(int playerId)
	{
		if (playerId == 0)
		{
			Debug.LogWarning("Cannot remove the first player");
		}
		else if (localCharacterNum == 1)
		{
			Debug.LogWarning("Cannot remove the only player");
		}
		else
		{
			m_GamepadAssigner.RequestRemovePlayer(playerId);
		}
	}

	public void SetOnlyResponseFirstPlayer(bool isOnlyFirstPlayer)
	{
		foreach (ISetOnlyFirstPlayerResponseCallbacks setOnlyFirstPlayerResponseCallbackse in m_SetOnlyFirstPlayerResponseCallbackses)
		{
			setOnlyFirstPlayerResponseCallbackse.OnSetOnlyFirstPlayerResponse(isOnlyFirstPlayer);
		}
	}

	public bool IsControlledByMouse()
	{
		return m_LastControllerType == ControllerType.Mouse;
	}

	public bool IsLastSubmitByJoystick()
	{
		return m_LastSubmitControllerType == ControllerType.Joystick;
	}

	public bool IsInJoystick()
	{
		return m_LastControllerType == ControllerType.Joystick;
	}

	public ControllerDeviceType GetLastControllerDeviceType()
	{
		if (m_LastControllerType != ControllerType.Joystick)
		{
			return ControllerDeviceType.Keyboard;
		}
		return GetTypeOfJoystick(m_LastActiveJoystick);
	}

	public ControllerDeviceType GetControllerDeviceType(Controller controller)
	{
		if (controller.type != ControllerType.Joystick)
		{
			return ControllerDeviceType.Keyboard;
		}
		return GetTypeOfJoystick(controller as Joystick);
	}

	private ControllerDeviceType GetTypeOfJoystick(Joystick joystick)
	{
		if (joystick == null)
		{
			return ControllerDeviceType.Keyboard;
		}
		Guid[] s_XboxHardwareGuids = GlobalVariables.s_XboxHardwareGuids;
		foreach (Guid guid in s_XboxHardwareGuids)
		{
			if (joystick.hardwareTypeGuid == guid)
			{
				return ControllerDeviceType.Xbox;
			}
		}
		Guid[] s_PlayStationHardwareGuids = GlobalVariables.s_PlayStationHardwareGuids;
		foreach (Guid guid2 in s_PlayStationHardwareGuids)
		{
			if (joystick.hardwareTypeGuid == guid2)
			{
				return ControllerDeviceType.Ps;
			}
		}
		return ControllerDeviceType.Unknown;
	}

	public void SaveControllers()
	{
		if (ReInput.isReady)
		{
			IList<Player> players = ReInput.players.Players;
			for (int i = 0; i < players.Count; i++)
			{
				PlayerPrefs.SetInt("PlayerController" + i, GetControllerId(players[i]));
			}
		}
	}

	private int GetControllerId(Player player)
	{
		if (player.controllers.joystickCount > 0)
		{
			return player.controllers.Joysticks[0].id;
		}
		return -1;
	}

	public List<int> GetSavedControllers(List<int> controllerIds)
	{
		if (!ReInput.isReady)
		{
			return null;
		}
		IList<Player> players = ReInput.players.Players;
		if (controllerIds == null || controllerIds.Count != players.Count)
		{
			controllerIds = new List<int>();
		}
		for (int i = 0; i < players.Count; i++)
		{
			int @int = PlayerPrefs.GetInt("PlayerController" + i, -1);
			controllerIds.Add(@int);
		}
		return controllerIds;
	}

	public int GetJoystickCount()
	{
		int num = 0;
		IList<Joystick> joysticks = ReInput.controllers.Joysticks;
		for (int i = 0; i < joysticks.Count; i++)
		{
			if (joysticks[i].templateCount > 0)
			{
				num++;
			}
		}
		return num;
	}

	public Joystick GetFirstUsingJoystick()
	{
		IList<Player> players = ReInput.players.Players;
		for (int i = 0; i < players.Count; i++)
		{
			Player player = players[i];
			if (player.controllers.joystickCount <= 0)
			{
				continue;
			}
			IList<Joystick> joysticks = player.controllers.Joysticks;
			for (int j = 0; j < joysticks.Count; j++)
			{
				if (joysticks[j].templateCount > 0)
				{
					return joysticks[j];
				}
			}
		}
		return null;
	}

	public Player GetFirstPlayer()
	{
		return ReInput.players.GetPlayer(0);
	}

	void CustomRewiredInputModule.IEventExecutedCallbacks.OnMouseClickEventExecuted()
	{
		m_LastSubmitControllerType = ControllerType.Mouse;
	}

	void CustomRewiredInputModule.IEventExecutedCallbacks.OnSubmitEventExecuted(ControllerType controllerType, GameObject currentSelectedGameObject)
	{
		m_LastSubmitControllerType = m_LastControllerType;
	}

	void CustomRewiredInputModule.IEventExecutedCallbacks.OnMouseEnterEventExecuted(GameObject currentHoveredGameObject)
	{
	}

	void CustomRewiredInputModule.IPostInputProcessCallbacks.PostInputProcess()
	{
		m_GamepadAssigner.AssignActiveControllersToPlayers();
		CheckControllerButtons();
	}

	public void ChangeLastSubmitControllerType(ControllerType controllerType)
	{
		m_LastSubmitControllerType = controllerType;
	}

	private int[] GetUiPlayerIds()
	{
		if (EventSystem.current == null)
		{
			return null;
		}
		BaseInputModule currentInputModule = EventSystem.current.currentInputModule;
		if (currentInputModule != null)
		{
			CustomRewiredInputModule customRewiredInputModule = currentInputModule as CustomRewiredInputModule;
			if (customRewiredInputModule != null)
			{
				return customRewiredInputModule.RewiredPlayerIds;
			}
		}
		return null;
	}

	public bool IsUiController(Controller controller)
	{
		int[] uiPlayerIds = GetUiPlayerIds();
		if (uiPlayerIds == null)
		{
			return false;
		}
		for (int i = 0; i < uiPlayerIds.Length; i++)
		{
			Player player = ReInput.players.GetPlayer(uiPlayerIds[i]);
			if (player != null && player.controllers.ContainsController(controller))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetDefaultButtonDown(int actionId)
	{
		if (!ReInput.isReady)
		{
			return false;
		}
		IList<Player> players = ReInput.players.Players;
		for (int i = 0; i < players.Count; i++)
		{
			if (players[i].GetButtonDown(actionId))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetDefaultButton(int actionId)
	{
		if (!ReInput.isReady)
		{
			return false;
		}
		IList<Player> players = ReInput.players.Players;
		for (int i = 0; i < players.Count; i++)
		{
			if (players[i].GetButton(actionId))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetUiButtonDown(ControllerButton controllerButton)
	{
		int[] uiPlayerIds = GetUiPlayerIds();
		if (uiPlayerIds == null)
		{
			return false;
		}
		int actionId = controllerButton.GetActionId();
		if (actionId < 0)
		{
			return false;
		}
		for (int i = 0; i < uiPlayerIds.Length; i++)
		{
			Player player = ReInput.players.GetPlayer(uiPlayerIds[i]);
			if (player != null && player.GetButtonDown(actionId))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetUiButton(string actionName)
	{
		int[] uiPlayerIds = GetUiPlayerIds();
		if (uiPlayerIds == null)
		{
			return false;
		}
		for (int i = 0; i < uiPlayerIds.Length; i++)
		{
			Player player = ReInput.players.GetPlayer(uiPlayerIds[i]);
			if (player != null && player.GetButton(actionName))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetUiButtonUp(string actionName)
	{
		int[] uiPlayerIds = GetUiPlayerIds();
		if (uiPlayerIds == null)
		{
			return false;
		}
		for (int i = 0; i < uiPlayerIds.Length; i++)
		{
			Player player = ReInput.players.GetPlayer(uiPlayerIds[i]);
			if (player != null && player.GetButtonUp(actionName))
			{
				return true;
			}
		}
		return false;
	}

	public Sprite GetJoystickIconSprite(string actionName)
	{
		if (m_GamepadIconSettings == null)
		{
			return null;
		}
		return m_GamepadIconSettings.Get(actionName);
	}

	public Joystick GetLastActiveJoystick()
	{
		return m_LastActiveJoystick;
	}

	private void SetAllPlayersBaseInputState()
	{
		if (!ReInput.isReady)
		{
			return;
		}
		Debug.LogFormat("[GamepadManager] Change base input state: {0}", !m_IsBaseInputDisabled);
		IList<Player> players = ReInput.players.Players;
		for (int i = 0; i < players.Count; i++)
		{
			Player player = players[i];
			int[] baseInputCategoryIds = m_BaseInputCategoryIds;
			foreach (int categoryId in baseInputCategoryIds)
			{
				player.controllers.maps.SetMapsEnabled(!m_IsBaseInputDisabled, categoryId);
			}
		}
		Player systemPlayer = ReInput.players.SystemPlayer;
		if (systemPlayer != null)
		{
			int[] systemInputCategoryIds = m_SystemInputCategoryIds;
			foreach (int categoryId2 in systemInputCategoryIds)
			{
				systemPlayer.controllers.maps.SetMapsEnabled(!m_IsBaseInputDisabled, categoryId2);
			}
		}
	}

	public void RequestDisableBaseInput()
	{
		Debug.Log("[GamepadManager] request to disable input.");
		m_DisableBaseInputRequestCount++;
		if (m_DisableBaseInputRequestCount > 0)
		{
			DisableBaseInput();
		}
	}

	public void RequestEnableBaseInput()
	{
		Debug.Log("[GamepadManager] request to enable input.");
		m_DisableBaseInputRequestCount--;
		if (m_DisableBaseInputRequestCount <= 0)
		{
			EnableBaseInput();
		}
	}

	private void EnableBaseInput()
	{
		if (m_IsBaseInputDisabled)
		{
			m_IsBaseInputDisabled = false;
			SetAllPlayersBaseInputState();
		}
	}

	private void DisableBaseInput()
	{
		if (!m_IsBaseInputDisabled)
		{
			m_IsBaseInputDisabled = true;
			SetAllPlayersBaseInputState();
		}
	}

	public void OnControllerAdded(Player player, Controller controller)
	{
		if (player != null && m_BaseInputCategoryIds != null)
		{
			int[] baseInputCategoryIds = m_BaseInputCategoryIds;
			foreach (int categoryId in baseInputCategoryIds)
			{
				player.controllers.maps.SetMapsEnabled(!m_IsBaseInputDisabled, categoryId);
			}
		}
		Player systemPlayer = ReInput.players.SystemPlayer;
		if (systemPlayer != null && m_SystemInputCategoryIds != null)
		{
			int[] systemInputCategoryIds = m_SystemInputCategoryIds;
			foreach (int categoryId2 in systemInputCategoryIds)
			{
				systemPlayer.controllers.maps.SetMapsEnabled(!m_IsBaseInputDisabled, categoryId2);
			}
		}
		if (!IsUiController(controller))
		{
			return;
		}
		foreach (IUiControllerAddedCallbacks uiControllerAddedCallbackse in m_UiControllerAddedCallbackses)
		{
			uiControllerAddedCallbackse.OnUiControllerAdded(controller);
		}
	}

	public ActionElementMap GetActionIdentifier(ControllerType controllerType, int controllerId, int actionId, bool fromSystemPlayer)
	{
		if (!ReInput.isReady)
		{
			return null;
		}
		return (fromSystemPlayer ? ReInput.players.SystemPlayer : GetFirstPlayer())?.controllers.maps.GetFirstElementMapWithAction(controllerType, controllerId, actionId, skipDisabledMaps: false);
	}

	public int GetActionIdentifiers(ControllerType controllerType, int controllerId, int actionId, bool fromSystemPlayer, List<ActionElementMap> elementMaps)
	{
		if (!ReInput.isReady)
		{
			return 0;
		}
		return (fromSystemPlayer ? ReInput.players.SystemPlayer : GetFirstPlayer())?.controllers.maps.GetElementMapsWithAction(controllerType, controllerId, actionId, skipDisabledMaps: false, elementMaps) ?? 0;
	}
}
