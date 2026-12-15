using System;
using FMOD.Studio;
using UnityEngine;

public class IntroOutroSound : MonoBehaviour
{
	[Header("Intro")]
	public string openWindowId;

	[Header("Outro")]
	public string closeWindowId;

	[Header("MenuTransition")]
	public string menuTransition;

	[Header("PauseMenu3D")]
	public string pauseMenuOpen;

	public string pauseMenuClose;

	[Header("CharacterList")]
	public string characterListOpen;

	public string characterListClose;

	private EventInstance m_CurrentEvent;

	private void Start()
	{
		PlayIntroSound();
	}

	private void PlayIntroSound()
	{
		Play(openWindowId);
	}

	public void PlayOutroSound()
	{
		Play(closeWindowId);
	}

	public void PlayMenuTransitionSound()
	{
		Play(menuTransition);
	}

	public void PlayPauseMenu3DOpenSound()
	{
		Play(pauseMenuOpen);
	}

	public void PlayPauseMenu3DCloseSound()
	{
		Play(pauseMenuClose);
	}

	public void PlayCharacterListOpenSound()
	{
		Play(characterListOpen);
	}

	public void PlayCharacterListCloseSound()
	{
		Play(characterListClose);
	}

	private void Play(string id)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			Guid result;
			if (id == "")
			{
				Debug.LogWarningFormat("[CustomEventEmitter] name: {0} has empty sound event", base.gameObject.name);
			}
			else if (!Guid.TryParse(id, out result))
			{
				Debug.LogWarningFormat("[CustomEventEmitter] name: {0} has invalid sound event guid: {1}", base.gameObject.name, id);
			}
			else if (SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.PlayCustomEvent(m_CurrentEvent, result);
			}
		}
	}
}
