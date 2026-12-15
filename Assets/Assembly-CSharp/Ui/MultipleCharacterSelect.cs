using Character;
using UnityEngine;

namespace Ui;

public class MultipleCharacterSelect : MonoBehaviour, CharacterListManager.IControlGainedCharactersSortedCallbacks, GameStateManager.IGamePhaseChangeCallBacks
{
	private CharacterSelectRoot m_CharacterSelectRoot;

	private void Start()
	{
		m_CharacterSelectRoot = null;
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.WinnerGenerated)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		GenerateCharacterSelectRoot();
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddControlGainedCharactersSortedCallback(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private void OnDestroy()
	{
		m_CharacterSelectRoot = null;
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveControlGainedCharactersSortedCallback(this);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	private void GenerateCharacterSelectRoot()
	{
		if (m_CharacterSelectRoot == null)
		{
			GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("characterselectroot", "CharacterSelectRoot", "CharacterSelectRoot", base.transform);
			m_CharacterSelectRoot = gameObject.GetComponent<CharacterSelectRoot>();
		}
		m_CharacterSelectRoot.isMultiLocalPlayer = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count > 1;
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[i];
			if (!m_CharacterSelectRoot.ContainMainController(mainController))
			{
				m_CharacterSelectRoot.AddMainController(mainController);
			}
		}
	}

	void CharacterListManager.IControlGainedCharactersSortedCallbacks.OnControlGainedCharactersSorted()
	{
		GenerateCharacterSelectRoot();
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState >= GameStateManager.GameState.WinnerGenerated)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
