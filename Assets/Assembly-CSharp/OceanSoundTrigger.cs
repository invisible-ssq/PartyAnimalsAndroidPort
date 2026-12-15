using FMOD.Studio;
using UnityEngine;

public class OceanSoundTrigger : MonoBehaviour
{
	public string oceanSoundId;

	public const string kOceanDistance = "OceanDistance";

	public const string kOceanRisingTime = "OceanRisingTime";

	private EventInstance m_EventInstance;

	private bool m_CreateSucceed;

	public void PlaySound()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_CreateSucceed = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(oceanSoundId, out m_EventInstance);
			if (m_CreateSucceed)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_EventInstance, base.transform, null);
			}
		}
	}

	public void StopSound()
	{
		if (m_CreateSucceed && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_EventInstance, release: true);
		}
	}

	public void UpdateSoundParameterOceanHeight(float oceanHeight)
	{
		if (m_CreateSucceed && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_EventInstance, "OceanDistance", oceanHeight);
		}
	}

	public void UpdateSoundParameterRisingTime(float risingTime)
	{
		if (m_CreateSucceed && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_EventInstance, "OceanRisingTime", risingTime);
		}
	}
}
