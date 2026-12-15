using Character;
using UnityEngine;

public class CharacterTray : MonoBehaviour, CharacterCollecterInTrigger.ICharacterEnterExitChangedCallback
{
	private CharacterCollecterInTrigger m_CharacterCollecterInTrigger;

	private void Awake()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			m_CharacterCollecterInTrigger = base.gameObject.AddComponent<CharacterCollecterInTrigger>();
			m_CharacterCollecterInTrigger.AddCharacterEnterExitChangedCallback(this);
		}
	}

	private void OnDestroy()
	{
		if (m_CharacterCollecterInTrigger != null)
		{
			m_CharacterCollecterInTrigger.RemoveCharacterEnterExitChangedCallback(this);
		}
	}

	void CharacterCollecterInTrigger.ICharacterEnterExitChangedCallback.OnCharacterEnter(MainController mainController)
	{
		if (mainController != null && SingletonMonoBehaviour<LobbyColliderRoot>.singleton != null)
		{
			SingletonMonoBehaviour<LobbyColliderRoot>.singleton.GetCharacterPosition(mainController, out var position);
			mainController.ResetPosition(position);
			mainController.ResetCharacterPose(Vector3.forward, Vector3.up);
		}
	}

	void CharacterCollecterInTrigger.ICharacterEnterExitChangedCallback.OnCharacterExit(MainController mainController)
	{
	}
}
