using UnityEngine;

namespace Recreate.T_Temp.Abzar;

public class StartTriggerByPlayer : SingletonMonoBehaviour<StartTriggerByPlayer>, GameStateManager.IGamePhaseChangeCallBacks
{
	public bool isStratTime = false;

	public GameObject susBridge;

	private bool isFirstRound = true;

	private void Start()
	{
		susBridge = GameObject.Find("SusBridge");
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			isStratTime = true;
			if (isFirstRound)
			{
				isFirstRound = false;
				return;
			}
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				Object.Destroy(susBridge);
				susBridge = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("suspensionbridge", "SusBridge", "susBridge");
			}
		}
		if (roundState == GameStateManager.RoundState.Ending)
		{
			isStratTime = false;
		}
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
