using UnityEngine;

public class Initialize : SingletonMonoBehaviour<Initialize>, GameStateManager.IGamePhaseChangeCallBacks
{
	private bool isFirstRound = true;

	public GameObject PlatformGroup;

	public bool isStartTime = false;

	private void Start()
	{
		PlatformGroup = GameObject.Find("PlatformGroup");
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	protected override void OnDestroy()
	{
		SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		switch (roundState)
		{
		case GameStateManager.RoundState.Fighting:
			isStartTime = true;
			if (isFirstRound)
			{
				isFirstRound = false;
			}
			else if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				Object.Destroy(PlatformGroup);
				PlatformGroup = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("platformwaterpark", "PlatformGroup", "PlatformGroup");
			}
			break;
		case GameStateManager.RoundState.Ending:
			isStartTime = false;
			break;
		}
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
