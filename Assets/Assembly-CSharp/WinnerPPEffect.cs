using Character;
using UnityEngine;

public class WinnerPPEffect : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	private Camera m_Camera;

	public MainController mainController { get; set; }

	private void Awake()
	{
		m_Camera = GetComponent<Camera>();
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.Ending && ((mainController != null && mainController.readyToPlay) || SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode) && m_Camera != null)
		{
			PostProcessingController component = m_Camera.GetComponent<PostProcessingController>();
			component.SetExposure(-6f);
			component.CrimsonEffect(0f);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}
}
