using System;
using System.Collections;
using System.Collections.Generic;
using ConfigData;
using Network;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameModeLoader : MonoBehaviour, StaticGameInfo.ICurrentMapIndexChangedCallbacks
{
	private Dictionary<int, SelectableScene> m_SelectableScenes = new Dictionary<int, SelectableScene>();

	private bool m_InGameScene;

	private int m_MapIndexInLastScene = 0;

	private void Awake()
	{
		Debug.LogFormat("[GameModeLoader] Awake");
	}

	private IEnumerator Start()
	{
		yield return new WaitUntil(() => SingletonMonoBehaviour<ConfigDataManager>.singleton.isReadDone);
		SceneManager.activeSceneChanged += OnActiveSceneChanged;
		m_SelectableScenes = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllSelectableScene();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddCurrentMapIndexChangeCallback(this);
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveCurrentMapIndexChangeCallback(this);
		}
	}

	private void OnActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		if (newScene.name == "DemoScene")
		{
			return;
		}
		if (!HelperUtil.IsGameScene(newScene.name) && m_MapIndexInLastScene != 0)
		{
			m_MapIndexInLastScene = 0;
			Debug.LogFormat("[GameModeLoader] OnActiveSceneChanged m_MapIndexInLastScene:{0}", m_MapIndexInLastScene);
		}
		foreach (SelectableScene value in m_SelectableScenes.Values)
		{
			if (!(value.sceneName == newScene.name))
			{
				continue;
			}
			GameObject gameObject = new GameObject("SceneLoader");
			if (UnityEngine.Object.FindObjectOfType<BaseSceneLoader>() != null)
			{
				Debug.LogFormat("SceneLoader already exists");
				return;
			}
			gameObject.AddComponent<BaseSceneLoader>();
			gameObject.AddComponent<BaseSceneLoaderNetworkEntity>();
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapIndex != m_MapIndexInLastScene)
			{
				CreateGameController(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapIndex);
			}
			else
			{
				m_InGameScene = true;
			}
			return;
		}
		m_InGameScene = false;
	}

	void StaticGameInfo.ICurrentMapIndexChangedCallbacks.OnCurrentMapIndexChanged(int index)
	{
		if (m_InGameScene)
		{
			CreateGameController(index);
		}
	}

	private void CreateGameController(int index)
	{
		Debug.LogFormat("[GameModeLoader] CreateGameController index:{0}", index);
		m_MapIndexInLastScene = index;
		if (UnityEngine.Object.FindObjectOfType<BaseGameController>() != null)
		{
			Debug.LogErrorFormat("GameController already exists.");
			return;
		}
		GlobalVariables.GameModeType gameModeType = GlobalVariables.GameModeType.Unknown;
		SelectableScene selectableSceneBy = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetSelectableSceneBy(index);
		if (selectableSceneBy != null)
		{
			gameModeType = (GlobalVariables.GameModeType)Enum.Parse(typeof(GlobalVariables.GameModeType), selectableSceneBy.gameModeType);
		}
		GameObject gameObject = new GameObject("GameController");
		switch (gameModeType)
		{
		case GlobalVariables.GameModeType.CaptureTheFlagTeamMode:
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene == "101_LollipopFactory")
			{
				gameObject.AddComponent<LollipopGameController>();
			}
			else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene == "102_SteamTrainRush")
			{
				gameObject.AddComponent<TrainGameController>();
			}
			else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene == "103_AirportLobby")
			{
				gameObject.AddComponent<AirportGameController>();
			}
			else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene == "104_BalloonRunner")
			{
				gameObject.AddComponent<BalloonGameController>();
			}
			else
			{
				gameObject.AddComponent<ScrambleGameController>();
			}
			break;
		case GlobalVariables.GameModeType.DeathMatchSolo:
			gameObject.AddComponent<LsDeathMatchController>();
			break;
		case GlobalVariables.GameModeType.DeathMatchTeamMode:
			gameObject.AddComponent<LsDeathMatchController>();
			break;
		case GlobalVariables.GameModeType.RoundBaseSolo:
			gameObject.AddComponent<LsRoundBasedController>();
			break;
		}
	}
}
