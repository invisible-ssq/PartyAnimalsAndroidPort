using UnityEngine;

namespace Network;

public class CameraManagerNetworkEntity : BaseNetworkEntityWithoutState, CharacterListManager.IIsAllControlledCharactersReadyToPlayChangedCallbacks
{
	private CameraManager m_CameraManager;

	protected override void Awake()
	{
		base.Awake();
		if (BoltNetwork.isServer)
		{
			m_CameraManager = GetComponent<CameraManager>();
			Object.Destroy(m_CameraManager);
		}
	}

	private void Start()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddIsAllControlledCharactersReadyToPlayChangedCallback(this);
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveIsAllControlledCharactersReadyToPlayChangedCallback(this);
		}
	}

	void CharacterListManager.IIsAllControlledCharactersReadyToPlayChangedCallbacks.OnIsAllControlledCharactersReadyToPlayChanged(bool isAllControlledCharactersReadyToPlay)
	{
		if (!isAllControlledCharactersReadyToPlay || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.Ongoing)
		{
			return;
		}
		foreach (CameraItem allCamera in SingletonMonoBehaviour<CameraManager>.singleton.allCameras)
		{
			CamTargetManager camTargetManager = allCamera.camTargetManager;
			camTargetManager.BackToOverview();
		}
	}
}
