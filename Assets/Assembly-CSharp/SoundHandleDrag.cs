using System;
using FMOD.Studio;
using Ui;
using UnityEngine;

public class SoundHandleDrag : MonoBehaviour
{
	public string soundHandleDrag;

	private SpriteButton m_SpriteButton;

	private EventInstance m_DragInstance;

	private bool m_SoundCreate;

	private bool m_IsPlayingDrag;

	private void Start()
	{
		m_SpriteButton = GetComponent<SpriteButton>();
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onButtonDown = (Action<bool>)Delegate.Combine(spriteButton.onButtonDown, new Action<bool>(PlayDragSound));
		if (soundHandleDrag != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_SoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(soundHandleDrag, out m_DragInstance);
		}
	}

	private void OnDisable()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			StopDragSound(isSelected: true);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			StopDragSound(isSelected: true);
		}
	}

	private void Update()
	{
		if (m_SoundCreate && m_IsPlayingDrag && KMInput.GetMouseButtonUp(0))
		{
			StopDragSound(isSelected: true);
		}
	}

	private void PlayDragSound(bool isSelected)
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null && m_SoundCreate)
		{
			m_IsPlayingDrag = true;
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundControlled(m_DragInstance);
		}
	}

	private void StopDragSound(bool isSelected)
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null && m_SoundCreate)
		{
			m_IsPlayingDrag = false;
			SingletonMonoBehaviour<SoundManager>.singleton.Stop2DSoundControlled(m_DragInstance, release: false);
		}
	}
}
