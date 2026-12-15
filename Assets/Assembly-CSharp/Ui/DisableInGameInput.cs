using UnityEngine;

namespace Ui;

public class DisableInGameInput : MonoBehaviour
{
	private bool m_IsRequested = false;

	private void Start()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			m_IsRequested = true;
			SingletonMonoBehaviour<GamepadManager>.singleton.RequestDisableBaseInput();
		}
	}

	private void OnDestroy()
	{
		if (m_IsRequested && SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RequestEnableBaseInput();
		}
	}
}
