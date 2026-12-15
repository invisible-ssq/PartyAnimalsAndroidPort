using System;
using System.Collections.Generic;
using SystemConfig;
using AssetBundles;
using ConfigData;
using RecreateMLAgents;
using Replay;
using Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class BaseSceneLoader : MonoBehaviour
{
	private GameObject m_CommonManagerGo;

	private bool m_IsShadowmaskOverridden;

	public bool isDisabled { get; set; }

	public bool slowMotioDisabled { get; set; }

	public GameObject commonManagerGo
	{
		get
		{
			if (m_CommonManagerGo == null)
			{
				m_CommonManagerGo = new GameObject("Common");
			}
			return m_CommonManagerGo;
		}
	}

	public CharacterSpawner characterSpawner { get; set; }

	protected virtual void Awake()
	{
		string text = SceneManager.GetActiveScene().name;
		Debug.Log("[BaseSceneLoader] Awake activeSceneName:" + text);
		BaseSceneConfigGetter baseSceneConfigGetter = AddConfigGetter();
		if (baseSceneConfigGetter != null)
		{
			BaseSceneConfig baseSceneConfig = AssetBundleManager.LoadAssetFromFile<BaseSceneConfig>("sceneconfig", text);
			baseSceneConfigGetter.baseSceneConfig = baseSceneConfig;
		}
		commonManagerGo.AddComponent<GameControllerUtility>();
		commonManagerGo.AddComponent<GameStateManager>();
		commonManagerGo.AddComponent<GameConfigManager>();
		commonManagerGo.AddComponent<CameraManager>();
		commonManagerGo.AddComponent<ReplayManager>();
		commonManagerGo.AddComponent<PhysicsStateController>();
		commonManagerGo.AddComponent<CharacterListManager>();
		commonManagerGo.AddComponent<AccountInfoInGameManager>();
		commonManagerGo.AddComponent<TeamScoreManager>();
		commonManagerGo.AddComponent<SubSceneLoader>();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.trainAgentType != 0 && text == "Ichiban")
		{
			commonManagerGo.AddComponent<LastStandAgentManager>();
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			commonManagerGo.AddComponent<GameControllerReplayHelper>();
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			commonManagerGo.AddComponent<StandaloneInputModule>();
			commonManagerGo.AddComponent<EventSystem>();
			commonManagerGo.AddComponent<CameraSwitchController>();
			commonManagerGo.AddComponent<ReplayRequester>();
			GameObject gameObject = new GameObject("Common Effect");
			gameObject.AddComponent<CommonEffectManager>();
		}
		GameObject gameObject2 = new GameObject("CharacterSpawner");
		characterSpawner = gameObject2.AddComponent<CharacterSpawner>();
		if (baseSceneConfigGetter != null && baseSceneConfigGetter.baseSceneConfig != null && baseSceneConfigGetter.baseSceneConfig.overrideShadowmaskMode)
		{
			AutoCreateSingleton<VideoConfig>.singleton.OverrideShadowmaskMode(baseSceneConfigGetter.baseSceneConfig.shadowmaskMode);
			m_IsShadowmaskOverridden = true;
		}
	}

	public void CollectTeamSpawnPoint(Transform teamTrans, string teamName)
	{
		Transform transform = teamTrans.Find(teamName);
		for (int i = 0; i < 4; i++)
		{
			Transform child = transform.GetChild(i);
			SingletonMonoBehaviour<BaseGameController>.singleton.teamModeSpawnPointsDic[teamName][i] = child.gameObject;
			Debug.LogFormat("[BaseSceneLoader] teamName:{0}, index:{1}, pos:{2}", teamName, i, child.position);
		}
	}

	private void ShufflePointsArray(GameObject[] pointsArray)
	{
		if (pointsArray != null && pointsArray.Length > 1)
		{
			for (int i = 0; i < pointsArray.Length - 1; i++)
			{
				int max = pointsArray.Length;
				int num = UnityEngine.Random.Range(i, max);
				GameObject gameObject = pointsArray[i];
				pointsArray[i] = pointsArray[num];
				pointsArray[num] = gameObject;
			}
		}
	}

	public void ShuffleSpawnPoints()
	{
		ShufflePointsArray(SingletonMonoBehaviour<BaseGameController>.singleton.soloModeSpawnPoints);
		ShufflePointsArray(SingletonMonoBehaviour<BaseGameController>.singleton.teamModeSpawnPointsDic["Team1"]);
		ShufflePointsArray(SingletonMonoBehaviour<BaseGameController>.singleton.teamModeSpawnPointsDic["Team2"]);
	}

	protected virtual BaseSceneConfigGetter AddConfigGetter()
	{
		return commonManagerGo.AddComponent<BaseSceneConfigGetter>();
	}

	protected virtual void Start()
	{
		commonManagerGo.AddComponent<KdaManager>();
		commonManagerGo.AddComponent<CharacterScoreManager>();
		if (!isDisabled)
		{
			GameObject gameObject = new GameObject("CharacterNameUi");
			gameObject.AddComponent<CharacterNameUi>();
			SingletonMonoBehaviour<MenuUiRoot>.singleton.characterNameUiRoot = gameObject;
			SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "VideoPlayCanvas", "VideoPlayCanvas");
			SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "MainCanvasForLs", "MainCanvasForLs");
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "In Game Footer";
			AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		}
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected || !BoltNetwork.isClient)
		{
			CreateAiSceneController(commonManagerGo);
		}
		if (!slowMotioDisabled)
		{
			SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("slowmotion", "SlowMotionManager", "SlowMotionManager");
		}
		SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("lobbycloud", "LobbyCloud", string.Empty);
		SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("lobbycollider", "Lobby", string.Empty);
	}

	protected virtual void OnDestroy()
	{
		if (m_IsShadowmaskOverridden)
		{
			AutoCreateSingleton<VideoConfig>.singleton.RevertShadowmaskMode();
		}
	}

	protected virtual BaseGameController AddGameController(GameControllerTypes gameControllerTypes)
	{
		return null;
	}

	protected virtual int GetGameMode()
	{
		return 0;
	}

	protected static void CreateAiSceneController(GameObject obj)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentSelectableScene == null)
		{
			return;
		}
		string sceneName = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentSelectableScene.sceneName;
		string text = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType.ToString();
		Dictionary<int, AiSceneAotLoadData> allAiSceneAotLoadData = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllAiSceneAotLoadData();
		foreach (AiSceneAotLoadData value in allAiSceneAotLoadData.Values)
		{
			if (value.map.ToLower().Contains(sceneName.ToLower()) && value.gameType.ToLower().Contains(text.ToLower()))
			{
				Type type = Type.GetType(value.sceneCtrl);
				if (type == null)
				{
					throw new Exception("AiSceneController type can't find which is " + value.sceneCtrl);
				}
				obj.AddComponent(type);
				break;
			}
		}
	}
}
