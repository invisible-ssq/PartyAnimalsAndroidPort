using UnityEngine;

public class FlagTurnIn : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	public int Team;

	private void Start()
	{
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Energy"))
		{
			CtfGameControllerRoot.singleton.FlagTurnedIn(Team);
			other.GetComponent<UnstableCore>().FlagTurnedIn();
			GetComponent<BoxCollider>().enabled = false;
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			GetComponent<BoxCollider>().enabled = true;
		}
	}
}
