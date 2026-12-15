using UnityEngine;

public class SpeedController : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	public SimuLiquid water;

	public int changingSpeed = 0;

	private void Start()
	{
		water = GetComponent<SimuLiquid>();
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private void OnDestroy()
	{
		SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
	}

	private void Update()
	{
		if (Time.time % 1f < Time.deltaTime)
		{
			changingSpeed++;
		}
		water.waterFlowVector = new Vector3(0f, 0f, 0.028f * (float)changingSpeed);
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Ending)
		{
			changingSpeed = 0;
		}
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
