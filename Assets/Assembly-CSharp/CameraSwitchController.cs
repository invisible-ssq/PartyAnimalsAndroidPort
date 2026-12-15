using UnityEngine;

public class CameraSwitchController : SingletonMonoBehaviour<CameraSwitchController>
{
	private Camera m_LobbyCamera;

	private bool m_IsLobbyCamera = false;

	private bool m_IsDirty = false;

	public Camera lobbyCamera
	{
		get
		{
			return m_LobbyCamera;
		}
		set
		{
			m_LobbyCamera = value;
			Debug.LogFormat("[CameraSwitchController] LobbyCamera: {0}", m_LobbyCamera);
		}
	}

	public bool pauseSwitch { get; set; }

	public bool isLobbyCamera
	{
		get
		{
			return m_IsLobbyCamera;
		}
		set
		{
			if (m_IsLobbyCamera == value)
			{
				return;
			}
			m_IsLobbyCamera = value;
			Debug.LogFormat("[CameraSwitchController] new isLobbyCamera:{0}", m_IsLobbyCamera);
			isDirty = true;
			if (!m_IsLobbyCamera && !SingletonMonoBehaviour<FullScreenTransition>.singleton.isSkipLobbyTransition)
			{
				if (SingletonMonoBehaviour<SoundManager>.singleton != null)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.FadeInGameSoundsGroup(3f);
				}
				SingletonMonoBehaviour<FullScreenTransition>.singleton.StartGameCameraTransition();
			}
		}
	}

	public bool isDirty
	{
		get
		{
			return m_IsDirty;
		}
		set
		{
			m_IsDirty = value;
			Debug.LogFormat("[CameraSwitchController] isDirty: {0}", isDirty);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		pauseSwitch = false;
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<BaseGameController>.singleton == null || !SingletonMonoBehaviour<BaseGameController>.singleton.isAdditiveSceneLoaded || pauseSwitch)
		{
			return;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.TeleportCharacters || !SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
		{
			if (lobbyCamera != null)
			{
				isLobbyCamera = true;
			}
		}
		else
		{
			isLobbyCamera = false;
		}
		if (!isDirty)
		{
			return;
		}
		if (isLobbyCamera)
		{
			if (SingletonMonoBehaviour<CameraManager>.singleton != null)
			{
				SingletonMonoBehaviour<CameraManager>.singleton.EnableAllCamaeraItem(enable: false);
			}
			if (lobbyCamera != null)
			{
				lobbyCamera.gameObject.SetActive(value: true);
				isDirty = false;
			}
		}
		else
		{
			if (lobbyCamera != null)
			{
				lobbyCamera.gameObject.SetActive(value: false);
			}
			if (SingletonMonoBehaviour<CameraManager>.singleton != null && SingletonMonoBehaviour<CameraManager>.singleton.allCameras.Count > 0)
			{
				SingletonMonoBehaviour<CameraManager>.singleton.EnableAllCamaeraItem(enable: true);
				isDirty = false;
			}
		}
	}
}
