using FMOD.Studio;
using UnityEngine;

public class BladeSoundTrigger : MonoBehaviour
{
	public string bladeSoundId;

	public string bladeSpeedUpSound;

	private const string kIsBalloonEntered = "IsBalloonEntered";

	private bool m_IsBladeSoundCreate;

	private bool m_IsSpeedUpSoundCreate;

	private EventInstance m_BladeSoundInstance;

	private EventInstance m_SpeedUpSoundInstance;

	private void Start()
	{
		if (!(SingletonMonoBehaviour<StaticGameInfo>.singleton != null) || SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer || !(SingletonMonoBehaviour<SoundManager>.singleton != null))
		{
			return;
		}
		if (bladeSoundId != "")
		{
			m_IsBladeSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(bladeSoundId, out m_BladeSoundInstance);
			if (m_IsBladeSoundCreate)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_BladeSoundInstance, base.transform, null, "IsBalloonEntered", 0f);
			}
		}
		if (bladeSpeedUpSound != "")
		{
			m_IsSpeedUpSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(bladeSpeedUpSound, out m_SpeedUpSoundInstance);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			if (m_IsBladeSoundCreate)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_BladeSoundInstance, release: true);
			}
			if (m_IsSpeedUpSoundCreate)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_SpeedUpSoundInstance, release: true);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (m_IsSpeedUpSoundCreate)
		{
			FloatingBalloon component = other.gameObject.GetComponent<FloatingBalloon>();
			if (component != null)
			{
				PlayBalloonSpeedUpSound(1);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (m_IsSpeedUpSoundCreate)
		{
			FloatingBalloon component = other.gameObject.GetComponent<FloatingBalloon>();
			if (component != null)
			{
				PlayBalloonSpeedUpSound(0);
			}
		}
	}

	private void PlayBalloonSpeedUpSound(int isEnter)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			Debug.LogFormat("[BladeSoundTrigger] isEnter: {0}", isEnter);
			if (isEnter == 1)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_SpeedUpSoundInstance, base.transform, null, "IsBalloonEntered", isEnter);
			}
			else
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_SpeedUpSoundInstance, "IsBalloonEntered", isEnter);
			}
		}
	}
}
