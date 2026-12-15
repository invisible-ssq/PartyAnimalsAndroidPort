using System.Collections;
using Network;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SubSceneLoader : MonoBehaviour
{
	public const string kLobbySceneArtSceneName = "LobbySceneArtScene";

	public bool isSendEvent = true;

	private bool m_LobbyArtSceneUnloaded = false;

	private bool m_LobbyArtSceneLoadDone = false;

	public bool loadArtLightScene { get; set; } = true;


	public bool loadArtScene { get; set; } = true;


	public bool loadAudioScene { get; set; } = true;


	public bool lobbyArtSceneCouldUnload { get; set; }

	private IEnumerator Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.SetUiBackgroundActive(active: false);
		}
		string currentSceneName = SceneManager.GetActiveScene().name;
		foreach (AdditiveSceneInfo additiveSceneInfo in SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAdditiveSceneInfo(currentSceneName))
		{
			string artLightSceneName = currentSceneName + "-ArtLight";
			string artSceneName = currentSceneName + "-Art";
			string audioSceneName = currentSceneName + "-Audio";
			string aiSceneName = currentSceneName + "-Ai";
			string aiMlAgentsSceneName = currentSceneName + "-Ai-MlAgents";
			if ((additiveSceneInfo.sceneName == artLightSceneName && !loadArtLightScene) || (additiveSceneInfo.sceneName == artSceneName && !loadArtScene) || (additiveSceneInfo.sceneName == audioSceneName && !loadAudioScene))
			{
				continue;
			}
			if (currentSceneName == "Ichiban")
			{
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.trainAgentType == StaticGameInfo.TrainAgentType.Unknown)
				{
					if (additiveSceneInfo.sceneName == aiMlAgentsSceneName)
					{
						continue;
					}
				}
				else if (additiveSceneInfo.sceneName == aiSceneName)
				{
					continue;
				}
			}
			yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevelAsync(additiveSceneInfo.assetBundleName, additiveSceneInfo.sceneName, isAdditive: true);
			if (!(additiveSceneInfo.sceneName == artLightSceneName))
			{
				continue;
			}
			GameObject[] allRootGameObjects = SceneManager.GetSceneByName(artLightSceneName).GetRootGameObjects();
			if (allRootGameObjects == null)
			{
				continue;
			}
			int index = 0;
			while (index < allRootGameObjects.Length)
			{
				GameObject rootGo = allRootGameObjects[index];
				if (rootGo.activeSelf)
				{
					SingletonMonoBehaviour<GameControllerUtility>.singleton.allArtSceneGoSet.Add(rootGo);
				}
				int num = index + 1;
				index = num;
			}
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isTutorialMode)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.InvokeAdditiveSceneLoadDoneCallbackses();
			SingletonMonoBehaviour<StaticGameInfo>.singleton.WarmUpShaders();
			yield break;
		}
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevelAsync("ScoreBoard3DBackground", "ScoreBoard3DBackground", isAdditive: true);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.SetScoreBoard3DBackgroundActive(active: false);
		yield return new WaitUntil(() => SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<BaseGameController>.singleton.whetherLoadLobby != BaseGameController.WhetherLoadLobby.Unknown);
		if (SingletonMonoBehaviour<BaseGameController>.singleton.whetherLoadLobby == BaseGameController.WhetherLoadLobby.Yes)
		{
			if (SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.TransitionToSnapShotsSelectionCharacter();
			}
			if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
			{
				SingletonMonoBehaviour<GameControllerUtility>.singleton.ActiveAllArtSceneGoSet(active: false);
			}
			SingletonMonoBehaviour<BaseGameController>.singleton.ProcessSceneBeforeLoadLobby();
			GameObject go = new GameObject("LightProbesExchanger");
			LightProbesExchanger lightProbesExchanger = go.AddComponent<LightProbesExchanger>();
			lightProbesExchanger.BackupLightProbes();
			Debug.Log("[SubSceneLoader] Start load lobby scene");
			yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevelAsync("LobbySceneArtScene", "LobbySceneArtScene", isAdditive: true);
			Debug.Log("[SubSceneLoader] lobby scene load done");
			LightProbes.Tetrahedralize();
			m_LobbyArtSceneLoadDone = true;
			if (SingletonMonoBehaviour<CameraManager>.singleton != null)
			{
				LobbySceneReferences lobbySceneReferences = SingletonMonoBehaviour<BaseGameController>.singleton.lobbySceneReferences;
				SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera = lobbySceneReferences.lobbyCamera;
				SingletonMonoBehaviour<CameraSwitchController>.singleton.lobbyCamera = lobbySceneReferences.lobbyCamera;
			}
		}
		else
		{
			LightProbes.Tetrahedralize();
		}
		SingletonMonoBehaviour<BaseGameController>.singleton.OnAllAdditiveSceneLoaded();
		if (isSendEvent)
		{
			EventSender.SendClientToServerEvent(ServerEventId.GameSceneLoadDone, SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene);
		}
	}

	private void Update()
	{
		if (!m_LobbyArtSceneUnloaded && SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<BaseGameController>.singleton.whetherLoadLobby == BaseGameController.WhetherLoadLobby.Yes && lobbyArtSceneCouldUnload && m_LobbyArtSceneLoadDone && SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame() && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ongoing)
		{
			StartCoroutine(UnloadAsyncScene("LobbySceneArtScene"));
			m_LobbyArtSceneUnloaded = true;
		}
	}

	private void OnDestroy()
	{
		Debug.Log("[SubSceneLoader] OnDestroy");
	}

	private static IEnumerator UnloadAsyncScene(string sceneName)
	{
		yield return new WaitForSeconds(1f);
		Debug.LogFormat("[SubSceneLoader] UnloadAsyncScene: {0}", sceneName);
		yield return SceneManager.UnloadSceneAsync(sceneName);
	}
}
