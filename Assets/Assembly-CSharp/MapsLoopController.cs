using System;
using System.Collections.Generic;
using ConfigData;
using Network.OrchestratorAgent;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapsLoopController : SingletonMonoBehaviour<MapsLoopController>, GameControllerUtility.IReloadSceneCallbacks, IEventHandler<ServerEventId>, GameStateManager.IGamePhaseChangeCallBacks
{
	public interface IRandomMapListGeneratedCallbacks
	{
		void OnRandomMapListGenerated(int[] mapIndexArray);
	}

	public delegate void PreChangeScene(bool isGaming);

	private HashSet<IRandomMapListGeneratedCallbacks> m_RandomMapListGeneratedCallbackses = new HashSet<IRandomMapListGeneratedCallbacks>();

	private int m_SceneIndex = 0;

	public PreChangeScene preChangeScene;

	private bool m_SkipReloadCallback = false;

	public Action loadNextMapAction;

	public bool showLoadingScene = true;

	public HashSet<string> alreadyHasSkinAccountIdSet = new HashSet<string>();

	public HashSet<GamerInfo> alrealdyHasSkinGamerInfoSet = new HashSet<GamerInfo>();

	public int sceneIndex
	{
		get
		{
			return m_SceneIndex;
		}
		set
		{
			if (m_SceneIndex != value)
			{
				m_SceneIndex = value;
				Debug.LogFormat("[MapsLoopController] new sceneIndex:{0}", m_SceneIndex);
			}
		}
	}

	public bool isSkipLobby => sceneIndex > 2;

	public void AddRandomMapListGeneratedCallback(IRandomMapListGeneratedCallbacks callbacks)
	{
		m_RandomMapListGeneratedCallbackses.Add(callbacks);
	}

	public void RemoveRandomMapListGeneratedCallback(IRandomMapListGeneratedCallbacks callbacks)
	{
		m_RandomMapListGeneratedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		Debug.Log("[MapsLoopController] Awake");
		base.Awake();
		loadNextMapAction = LoadNextMapActionImpl;
	}

	private void Start()
	{
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.UpdateRoomSettings, this);
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.BackToRoomScene, this);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			SetMapIndexListStr(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexListStr);
		}
	}

	protected override void OnDestroy()
	{
		Debug.Log("[MapsLoopController] OnDestroy");
		base.OnDestroy();
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.UpdateRoomSettings, this);
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.BackToRoomScene, this);
		SceneManager.sceneLoaded -= SceneLoaded;
		loadNextMapAction = null;
	}

	public void RegisterSceneLoadedCallback()
	{
		SceneManager.sceneLoaded += SceneLoaded;
		SceneManager.activeSceneChanged += ActiveSceneChanged;
	}

	public void StartGame()
	{
		Debug.LogFormat("StartGame");
		RegisterSceneLoadedCallback();
		LoadNextScene();
	}

	public void SetRoomInfo(HeoGameProperty heoGameProperty)
	{
		Debug.LogFormat("[MapsLoopController] SetRoomInfo heoGameProperty:{0}", heoGameProperty);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType = heoGameProperty.gameModeType;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState = new RoomSeatsState(heoGameProperty.closedSeatsMask);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(heoGameProperty.mapIndexListStr);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.reselectCharacterEveryGame = heoGameProperty.reselectCharacterEveryGame;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.teamSizeBalancing = heoGameProperty.teamSizeBalancing;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.isImmuneToDizzy = heoGameProperty.isImmuneToDizzy;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.disableWeapon = heoGameProperty.disableWeapon;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.gameTimeRatio = HelperUtil.IntToPercent(heoGameProperty.gameTimeRatio);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxHealthRatio = HelperUtil.IntToPercent(heoGameProperty.maxHealthRatio);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxPowerRatio = HelperUtil.IntToPercent(heoGameProperty.maxPowerRatio);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.powerRegenRatio = HelperUtil.IntToPercent(heoGameProperty.powerRegenRatio);
	}

	public void SetMapIndexListStr(string mapIndexListStr)
	{
		Debug.LogFormat("[MapsLoopController] SetMapIndexListStr: {0}", mapIndexListStr);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(mapIndexListStr);
	}

	private void LoadNextScene()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList == null || SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length == 0)
		{
			Debug.LogErrorFormat("[MapsLoopController] LoadNextScene mapIndexList error");
			return;
		}
		int key = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList[0];
		SelectableScene selectableSceneBy = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetSelectableSceneBy(key);
		if (selectableSceneBy != null)
		{
			string sceneName = selectableSceneBy.sceneName;
			SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = sceneName;
			if (showLoadingScene)
			{
				SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(sceneName);
				SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(ChangeScene);
			}
			else
			{
				ChangeScene();
			}
		}
	}

	private void SceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
	{
		if (loadSceneMode == LoadSceneMode.Single)
		{
			m_SkipReloadCallback = false;
			if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
			{
				SingletonMonoBehaviour<GameControllerUtility>.singleton.AddReloadSceneCallbacks(this);
			}
			if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
			{
				SingletonMonoBehaviour<BaseGameController>.singleton.gameModeType = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType;
			}
			if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
			{
				SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
			}
		}
	}

	private void ActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		if (!HelperUtil.IsGameScene(newScene.name))
		{
			alreadyHasSkinAccountIdSet.Clear();
			alrealdyHasSkinGamerInfoSet.Clear();
		}
	}

	private void EndGame()
	{
		Debug.LogFormat("EndGame");
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapIndex = 0;
		SceneManager.sceneLoaded -= SceneLoaded;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = "RoomScene";
			SceneManager.LoadSceneAsync("RoomScene");
		}
		else
		{
			HelperUtil.BoltLoadScene("NetworkDefaultScene");
		}
	}

	public void ChangeScene()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList == null)
		{
			return;
		}
		if (sceneIndex > SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length)
		{
			preChangeScene?.Invoke(isGaming: false);
			EndGame();
			return;
		}
		preChangeScene?.Invoke(isGaming: true);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapIndex = GetMapIndex(sceneIndex);
		SelectableScene currentSelectableScene = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentSelectableScene;
		string sceneName = currentSelectableScene.sceneName;
		SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = sceneName;
		Debug.LogFormat("[MapsLoopController] load next scene:{0}", sceneName);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			SceneManager.LoadSceneAsync(sceneName);
		}
		else
		{
			HelperUtil.BoltLoadScene(sceneName);
		}
		if (++sceneIndex <= SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length)
		{
			return;
		}
		int[] array = null;
		array = ((SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType != GlobalVariables.GameModeType.RandomSolo && SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType != GlobalVariables.GameModeType.RandomTeam) ? HelperUtil.ShuffleIndexes(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList) : HelperUtil.GenerateRandomMapList(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType, SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList[SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length - 1]));
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(HelperUtil.MapIndexListToStr(array));
		foreach (IRandomMapListGeneratedCallbacks randomMapListGeneratedCallbackse in m_RandomMapListGeneratedCallbackses)
		{
			randomMapListGeneratedCallbackse.OnRandomMapListGenerated(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList);
		}
	}

	public void SkipReloadCallback()
	{
		m_SkipReloadCallback = true;
	}

	void GameControllerUtility.IReloadSceneCallbacks.OnReloadSceneInvoke()
	{
		if (!m_SkipReloadCallback && loadNextMapAction != null)
		{
			loadNextMapAction();
		}
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		switch (eventId)
		{
		case ServerEventId.UpdateRoomSettings:
		{
			string stringParam = eventTemplate.GetStringParam(1);
			string[] array = stringParam.Split('|');
			bool flag = false;
			bool flag2 = false;
			foreach (string text in array)
			{
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string[] array2 = text.Split('=');
				if (array2.Length != 2)
				{
					Debug.LogErrorFormat("[MapsLoopControllerNetworkEntity] UpdateGamePropertyParam param error, keitemStry:{0}", text);
					continue;
				}
				string text2 = array2[0];
				string text3 = array2[1];
				switch (text2)
				{
				case "GMT":
				{
					GlobalVariables.GameModeType gameModeType = (GlobalVariables.GameModeType)Enum.Parse(typeof(GlobalVariables.GameModeType), text3);
					if (SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType != gameModeType)
					{
						flag = true;
						SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType = gameModeType;
						if (SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType == GlobalVariables.GameModeType.RandomSolo || SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType == GlobalVariables.GameModeType.RandomTeam)
						{
							flag2 = true;
						}
					}
					break;
				}
				case "MIL":
					if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexListStr != text3 && !string.IsNullOrEmpty(text3))
					{
						flag = true;
						SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(HelperUtil.ShuffleMapIndexListStr(text3));
					}
					break;
				case "RC":
					SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.reselectCharacterEveryGame = bool.Parse(text3);
					break;
				case "TB":
					SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.teamSizeBalancing = bool.Parse(text3);
					break;
				case "DKO":
					SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.isImmuneToDizzy = bool.Parse(text3);
					break;
				case "DW":
					SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.disableWeapon = bool.Parse(text3);
					break;
				case "GL":
					SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.gameTimeRatio = HelperUtil.IntToPercent(int.Parse(text3));
					break;
				case "MH":
					SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxHealthRatio = HelperUtil.IntToPercent(int.Parse(text3));
					break;
				case "MS":
					SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxPowerRatio = HelperUtil.IntToPercent(int.Parse(text3));
					break;
				case "SRS":
					SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.powerRegenRatio = HelperUtil.IntToPercent(int.Parse(text3));
					break;
				default:
					Debug.LogErrorFormat("[MapsLoopControllerNetworkEntity] UpdateGamePropertyParam param error, key:{0}, value:{1}", text2, text3);
					break;
				}
			}
			if (flag && flag2)
			{
				int[] mapIndexList = HelperUtil.GenerateRandomMapList(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(HelperUtil.MapIndexListToStr(mapIndexList));
			}
			break;
		}
		case ServerEventId.BackToRoomScene:
			sceneIndex = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length + 1;
			SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = "RoomScene";
			if (SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName))
			{
				SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
				{
					ChangeScene();
				});
			}
			else
			{
				ChangeScene();
			}
			break;
		}
	}

	public bool IsMapIndexValid(int listIndex)
	{
		if (listIndex <= 0 || listIndex > SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length)
		{
			return false;
		}
		return true;
	}

	public int GetMapIndex(int listIndex)
	{
		if (IsMapIndexValid(listIndex))
		{
			return SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList[listIndex - 1];
		}
		Debug.LogErrorFormat("listIndex invalid:{0}", listIndex);
		return -1;
	}

	public string GetNextSceneName()
	{
		if (IsMapIndexValid(sceneIndex))
		{
			int mapIndex = GetMapIndex(sceneIndex);
			SelectableScene selectableSceneBy = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetSelectableSceneBy(mapIndex);
			return selectableSceneBy.sceneName;
		}
		return string.Empty;
	}

	private void LoadNextMapActionImpl()
	{
		ChangeScene();
	}

	private void BackUpAllGamerInfo()
	{
		alreadyHasSkinAccountIdSet.Clear();
		alrealdyHasSkinGamerInfoSet.Clear();
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			if (gamerInfo.waitingCharacterType == WaitingCharacterType.Player)
			{
				alreadyHasSkinAccountIdSet.Add(gamerInfo.accountId);
				alrealdyHasSkinGamerInfoSet.Add(gamerInfo);
			}
		}
		Debug.Log($"[MapsLoopController] BackUpAllGamerInfo alreadyHasSkinAccountIdSet:{alreadyHasSkinAccountIdSet.Count}");
		Debug.Log($"[MapsLoopController] BackUpAllGamerInfo alreadyHasSkinGamerInfoSet:{alrealdyHasSkinGamerInfoSet.Count}");
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		switch (gameState)
		{
		case GameStateManager.GameState.WinnerGenerated:
		{
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton.IsRoomModeCouldStart())
			{
				break;
			}
			sceneIndex = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length + 1;
			int[] array = null;
			array = ((SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType != GlobalVariables.GameModeType.RandomSolo && SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType != GlobalVariables.GameModeType.RandomTeam) ? HelperUtil.ShuffleIndexes(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList) : HelperUtil.GenerateRandomMapList(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType, SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList[SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length - 1]));
			SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(HelperUtil.MapIndexListToStr(array));
			{
				foreach (IRandomMapListGeneratedCallbacks randomMapListGeneratedCallbackse in m_RandomMapListGeneratedCallbackses)
				{
					randomMapListGeneratedCallbackse.OnRandomMapListGenerated(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList);
				}
				break;
			}
		}
		case GameStateManager.GameState.Ending:
			SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = GetNextSceneName();
			BackUpAllGamerInfo();
			break;
		}
	}
}
