using UnityEngine;

namespace Ui.GamepadIcon;

public class LobbyIconSwitch : MonoBehaviour
{
	public GameObject keyboardIcon;

	public GameObject joystickIcon;

	public bool disabledInTeamMode = false;

	private CanvasGroup m_CanvasGroup;

	private bool m_IsMultipleLocalPlayers;

	private void Start()
	{
		m_IsMultipleLocalPlayers = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Count > 1;
		keyboardIcon.SetActive(!m_IsMultipleLocalPlayers);
		joystickIcon.SetActive(m_IsMultipleLocalPlayers);
		m_CanvasGroup = GetComponent<CanvasGroup>();
	}

	private void Update()
	{
		if (m_CanvasGroup != null && disabledInTeamMode && SingletonMonoBehaviour<StaticGameInfo>.singleton.isTeamMode)
		{
			m_CanvasGroup.alpha = 0.1f;
		}
		if (!m_IsMultipleLocalPlayers && SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			bool flag = SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick();
			keyboardIcon.SetActive(!flag);
			joystickIcon.SetActive(flag);
		}
	}
}
