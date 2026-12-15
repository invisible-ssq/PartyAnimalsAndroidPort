using Rewired;
using UnityEngine;

namespace Ui;

public class SetupRewiredInputModule : MonoBehaviour, GamepadManager.ISetOnlyFirstPlayerResponseCallbacks
{
	public CustomRewiredInputModule inputModule;

	public bool dontDestroyOnLoad;

	private int[] m_SystemPlayerIds = new int[1];

	private int[] m_FirstPlayerIds = new int[1];

	private void Awake()
	{
		if (dontDestroyOnLoad)
		{
			Object.DontDestroyOnLoad(base.gameObject);
		}
		if (inputModule == null)
		{
			inputModule = GetComponent<CustomRewiredInputModule>();
		}
		if (!(inputModule == null))
		{
			m_SystemPlayerIds[0] = ReInput.players.GetSystemPlayer().id;
			m_FirstPlayerIds[0] = 0;
			inputModule.RewiredInputManager = Object.FindObjectOfType<InputManager_Base>();
			inputModule.RewiredPlayerIds = m_SystemPlayerIds;
		}
	}

	private void Start()
	{
		SingletonMonoBehaviour<GamepadManager>.singleton.AddSetOnlyFirstPlayerResponseCallbacks(this);
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RemoveSetOnlyFirstPlayerResponseCallbacks(this);
		}
	}

	void GamepadManager.ISetOnlyFirstPlayerResponseCallbacks.OnSetOnlyFirstPlayerResponse(bool isOnlyFirstPlayer)
	{
		inputModule.RewiredPlayerIds = (isOnlyFirstPlayer ? m_FirstPlayerIds : m_SystemPlayerIds);
	}
}
