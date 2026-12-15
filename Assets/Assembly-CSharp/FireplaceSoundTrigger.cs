using System.Collections;
using FMOD.Studio;
using UnityEngine;

public class FireplaceSoundTrigger : MonoBehaviour
{
	public string fireplaceSound;

	private bool m_IsSoundCreate;

	private EventInstance m_SoundInstance;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(3f);
		if (fireplaceSound != "" && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_IsSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(fireplaceSound, out m_SoundInstance);
			if (m_IsSoundCreate)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_SoundInstance, base.transform, null);
			}
		}
	}

	private void OnDestroy()
	{
		if (m_IsSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_SoundInstance, release: true);
		}
	}
}
