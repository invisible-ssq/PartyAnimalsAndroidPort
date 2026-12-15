using UnityEngine;

public class LobbySceneReferences : MonoBehaviour
{
	public Camera lobbyCamera;

	private void Awake()
	{
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			SingletonMonoBehaviour<BaseGameController>.singleton.lobbySceneReferences = this;
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.StopLobbyMusic();
		}
	}
}
