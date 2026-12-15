using FMOD.Studio;
using UnityEngine;

public class GameSceneBGM : MonoBehaviour, SoundManager.IStartGameSceneBGMCallbacks
{
	public string musicId;

	private bool m_IsPlaying;

	private EventInstance m_EventInstance;

	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
			PlayBGM();
		}
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.AddStartGameSceneBGMCallback(this);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.RemoveStartGameSceneBGMCallback(this);
			SingletonMonoBehaviour<SoundManager>.singleton.Stop2DSoundControlled(m_EventInstance, release: true);
		}
	}

	private void PlayBGM()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(musicId, out m_EventInstance))
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundControlled(m_EventInstance);
			m_IsPlaying = true;
		}
	}

	void SoundManager.IStartGameSceneBGMCallbacks.OnStartGameSceneBGM(bool start)
	{
		if (!m_IsPlaying && start)
		{
			PlayBGM();
		}
	}
}
