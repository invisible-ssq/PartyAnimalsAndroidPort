using UnityEngine.EventSystems;

namespace Ui.GamepadIcon;

public class UiSubmitIconDescriptionOnWaitingCharacter : UiSubmitIconDescription
{
	public string moveDescription;

	public string moveToDescription;

	private WaitingCharacterItem m_WaitingCharacterItem;

	private void Awake()
	{
		m_WaitingCharacterItem = GetComponent<WaitingCharacterItem>();
	}

	private void Update()
	{
		SetupDescription();
	}

	private void SetupDescription()
	{
		if (!(m_WaitingCharacterItem == null) && !(m_WaitingCharacterItem.waitingCharactersUiRoot == null) && !(EventSystem.current == null) && !(EventSystem.current.currentSelectedGameObject != base.gameObject))
		{
			if (m_WaitingCharacterItem.waitingCharactersUiRoot.selectedGamerForMove != null)
			{
				description = moveToDescription;
			}
			else if (m_WaitingCharacterItem.waitingCharacter == null)
			{
				description = moveToDescription;
			}
			else
			{
				description = moveDescription;
			}
		}
	}
}
