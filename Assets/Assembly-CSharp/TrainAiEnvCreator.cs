using System.Collections;
using NeoAi;
using Replay;
using UnityEngine;
using UnityEngine.EventSystems;

public class TrainAiEnvCreator : MonoBehaviour
{
	public GameObject camHolderPrefab;

	public GameObject spawnPointsPrefab;

	public GameObject rewiredInputManagerPrefab;

	public GameObject dontDestroyOnLoadPrefab;

	private IEnumerator Start()
	{
		if (SingletonMonoBehaviour<AssetLoader>.singleton != null)
		{
			yield return SingletonMonoBehaviour<AssetLoader>.singleton.Initialize();
		}
		yield return new WaitUntil(() => SingletonMonoBehaviour<ConfigDataManager>.singleton.isReadDone);
		SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.Ongoing;
		SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState = GameStateManager.RoundState.Fighting;
		AutoCreateSingleton<SkinLoadManager>.singleton.LoadAllSkins();
		AutoCreateSingleton<SkinLoadManager>.singleton.LoadAllSkinParameters();
		SingletonMonoBehaviour<BaseAgentTrainer>.singleton.CreateCharacterAndAgents();
	}

	[ContextMenu("Prepare")]
	public void Prepare()
	{
		while (base.transform.childCount > 0)
		{
			Transform child = base.transform.GetChild(0);
			Object.DestroyImmediate(child.gameObject);
		}
		Camera[] array = Object.FindObjectsOfType<Camera>();
		foreach (Camera camera in array)
		{
			camera.transform.root.gameObject.SetActive(value: false);
		}
		Object.Instantiate(camHolderPrefab, base.transform);
		Object.Instantiate(spawnPointsPrefab, base.transform);
		GameObject gameObject = new GameObject("Common");
		gameObject.transform.parent = base.transform;
		gameObject.AddComponent<CharacterListManager>();
		gameObject.AddComponent<ReplayManager>();
		gameObject.AddComponent<CameraManager>();
		gameObject.AddComponent<EventSystem>();
		gameObject.AddComponent<StandaloneInputModule>();
		gameObject.AddComponent<AiSceneController>();
		gameObject.AddComponent<TeamScoreManager>();
		gameObject.AddComponent<ReplayRequester>();
		gameObject.AddComponent<GameStateManager>();
		gameObject.AddComponent<GameControllerUtility>();
		gameObject.AddComponent<RecreateInput>();
		Object.Instantiate(rewiredInputManagerPrefab, base.transform);
		Object.Instantiate(dontDestroyOnLoadPrefab, base.transform);
	}
}
