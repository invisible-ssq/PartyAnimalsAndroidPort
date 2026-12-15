using FMOD.Studio;
using UnityEngine;

public class DeceleratorEffect : MonoBehaviour
{
	public string deceleratorEffectSound;

	public ParticleSystem particleSystemLeft1;

	public ParticleSystem particleSystemLeft2;

	public ParticleSystem particleSystemRight1;

	public ParticleSystem particleSystemRight2;

	private bool m_IsSoundCreate;

	private EventInstance m_SoundInstance;

	private bool m_IsPlaying;

	public bool isPlaying
	{
		get
		{
			return m_IsPlaying;
		}
		set
		{
			if (m_IsPlaying == value)
			{
				return;
			}
			m_IsPlaying = value;
			if (m_IsSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				if (m_IsPlaying)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundControlled(m_SoundInstance);
				}
				else
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Stop2DSoundControlled(m_SoundInstance, release: false);
				}
			}
		}
	}

	private void Start()
	{
		if (!(deceleratorEffectSound != "") || !(SingletonMonoBehaviour<StaticGameInfo>.singleton != null) || SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer || !(SingletonMonoBehaviour<SoundManager>.singleton != null))
		{
			return;
		}
		m_IsSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(deceleratorEffectSound, out m_SoundInstance);
		if (m_IsSoundCreate)
		{
			if (isPlaying)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundControlled(m_SoundInstance);
			}
			else
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Stop2DSoundControlled(m_SoundInstance, release: false);
			}
		}
	}

	private void OnDestroy()
	{
		if (m_IsSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop2DSoundControlled(m_SoundInstance, release: true);
		}
	}

	public void Play()
	{
		if (!isPlaying)
		{
			isPlaying = true;
			particleSystemLeft1.Play();
			particleSystemLeft2.Play();
			particleSystemRight1.Play();
			particleSystemRight2.Play();
		}
	}

	public void Stop()
	{
		isPlaying = false;
		particleSystemLeft1.Stop();
		particleSystemLeft2.Stop();
		particleSystemRight1.Stop();
		particleSystemRight2.Stop();
	}
}
