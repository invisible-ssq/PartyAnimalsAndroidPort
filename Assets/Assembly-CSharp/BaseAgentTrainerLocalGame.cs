#define UNITY_ASSERTIONS
using Character;
using UnityEngine;
using UnityEngine.Assertions;

public abstract class BaseAgentTrainerLocalGame : BaseAgentTrainer, GameStateManager.IGamePhaseChangeCallBacks
{
	private new const float kRangeSize = 5f;

	private const float kSpawnHeight = 2f;

	protected new bool m_IsEpisodeRunning = true;

	protected virtual string m_AgentPrefabName => string.Empty;

	private void Start()
	{
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	protected static void ResetMainController(MainController mainController)
	{
		float x = Random.Range(-5f, 5f);
		float z = Random.Range(-5f, 5f);
		Vector3 newPos = new Vector3(x, 2f, z);
		mainController.ResetPosition(newPos);
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			OnRoundBegin();
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.Ongoing)
		{
			CreateAgents();
		}
	}

	protected virtual void CreateAgents()
	{
	}

	protected virtual void OnRoundBegin()
	{
	}

	protected static PartyAnimalsAgent SpawnAgent(string prefabName)
	{
		Assert.IsFalse(string.IsNullOrEmpty(prefabName));
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("character", prefabName, prefabName);
		return gameObject.GetComponent<PartyAnimalsAgent>();
	}
}
