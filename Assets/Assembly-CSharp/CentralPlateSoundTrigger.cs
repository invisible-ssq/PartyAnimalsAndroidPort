using FMOD.Studio;
using UnityEngine;

public class CentralPlateSoundTrigger : MonoBehaviour
{
	public string centralPlateCreakSound;

	public string centralPlateChainSound;

	public string targetObjName;

	private Transform m_CentralPlate;

	private Vector3 m_LastPos;

	private const int kMultiplier = 100;

	private const float kMax = 2.08f;

	private const float kMin = 0f;

	private float m_Delta;

	private bool m_IsCreakSoundCreate;

	private bool m_IsChainSoundCreate;

	private EventInstance m_CreakSoundInstance;

	private EventInstance m_ChainSoundInstance;

	private void Start()
	{
		m_CentralPlate = GameObject.Find(targetObjName).transform;
		m_LastPos = m_CentralPlate.position;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			if (centralPlateCreakSound != "")
			{
				m_IsCreakSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(centralPlateCreakSound, out m_CreakSoundInstance);
			}
			if (centralPlateChainSound != "")
			{
				m_IsChainSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(centralPlateChainSound, out m_ChainSoundInstance);
			}
		}
		if (m_IsCreakSoundCreate)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_CreakSoundInstance, base.transform, null);
		}
		if (m_IsChainSoundCreate)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_ChainSoundInstance, base.transform, null);
		}
	}

	private void Update()
	{
		if (m_CentralPlate != null)
		{
			if (m_IsCreakSoundCreate || m_IsChainSoundCreate)
			{
				Vector3 position = m_CentralPlate.position;
				m_Delta = NormalizeIntensity((position - m_LastPos).magnitude * 100f);
				m_LastPos = position;
			}
			if (m_IsCreakSoundCreate)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_CreakSoundInstance, "Intensity", m_Delta);
			}
			if (m_IsChainSoundCreate)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_ChainSoundInstance, "Intensity", m_Delta);
			}
		}
	}

	private void OnDestroy()
	{
		if (m_IsCreakSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_CreakSoundInstance, release: true);
		}
		if (m_IsChainSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_ChainSoundInstance, release: true);
		}
	}

	private float NormalizeIntensity(float val)
	{
		if (val <= 0f)
		{
			return 0f;
		}
		if (val >= 2.08f)
		{
			return 1f;
		}
		return (val - 0f) / 2.08f;
	}
}
