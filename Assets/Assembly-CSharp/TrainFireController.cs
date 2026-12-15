using System.Collections;
using FMOD.Studio;
using UnityEngine;

public class TrainFireController : MonoBehaviour
{
	public string fireSoundId;

	private bool m_IsSoundCreate;

	private EventInstance m_EventInstance;

	private bool m_IsBoosting;

	private bool m_LastFrameStatus;

	private Vector3 m_FireSizeMin1 = new Vector3(0.01f, 0.01f, 0.01f);

	private Vector3 m_FireSizeMin2 = new Vector3(0.01f, 0.01f, 0.01f);

	private Vector3 m_FireSizeMax1 = new Vector3(0.3f, 1f, 0.3f);

	private Vector3 m_FireSizeMax2 = new Vector3(0.7f, 1.3f, 0.7f);

	private Vector2 m_FireEmissionRateRange = new Vector2(10f, 15f);

	private Vector2 m_EmberEmissionRateRange = new Vector2(10f, 100f);

	private ParticleSystem m_FireParticleSys;

	private ParticleSystem m_EmberParticleSys;

	public ParticleSystem burstParticleSystem;

	public ParticleSystem[] m_trainSteamParticleSystems;

	public bool isBoosting
	{
		get
		{
			return m_IsBoosting;
		}
		set
		{
			if (m_IsBoosting == value)
			{
				return;
			}
			m_IsBoosting = value;
			if (m_IsSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				if (m_IsBoosting)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_EventInstance, base.transform, null);
				}
				else
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_EventInstance, release: false);
				}
			}
		}
	}

	private IEnumerator Start()
	{
		m_FireParticleSys = base.gameObject.GetComponent<ParticleSystem>();
		m_EmberParticleSys = base.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>();
		ChangePartSys(m_FireSizeMin1, m_FireSizeMin2, m_FireEmissionRateRange.x, m_EmberEmissionRateRange.x);
		ParticleSystem[] trainSteamParticleSystems = m_trainSteamParticleSystems;
		foreach (ParticleSystem part in trainSteamParticleSystems)
		{
			part.Stop();
		}
		yield return new WaitForSeconds(3f);
		if (SingletonMonoBehaviour<SoundManager>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			m_IsSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(fireSoundId, out m_EventInstance);
		}
	}

	private void OnDestroy()
	{
		if (m_IsSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_EventInstance, release: true);
		}
	}

	private void Update()
	{
		if (!m_LastFrameStatus && isBoosting)
		{
			ChangePartSys(m_FireSizeMax1, m_FireSizeMax2, m_FireEmissionRateRange.y, m_EmberEmissionRateRange.y);
			ParticleSystem[] trainSteamParticleSystems = m_trainSteamParticleSystems;
			foreach (ParticleSystem particleSystem in trainSteamParticleSystems)
			{
				particleSystem.Play();
			}
		}
		if (m_LastFrameStatus && !isBoosting)
		{
			ChangePartSys(m_FireSizeMin1, m_FireSizeMin2, m_FireEmissionRateRange.x, m_EmberEmissionRateRange.x);
			ParticleSystem[] trainSteamParticleSystems2 = m_trainSteamParticleSystems;
			foreach (ParticleSystem particleSystem2 in trainSteamParticleSystems2)
			{
				particleSystem2.Stop();
			}
		}
		m_LastFrameStatus = isBoosting;
	}

	private void ChangePartSys(Vector3 fireParticleSize1, Vector3 fireParticleSize2, float fireEmissionRate, float emberEmissionRate)
	{
		ParticleSystem.EmissionModule emission = m_FireParticleSys.emission;
		emission.rateOverTime = fireEmissionRate;
		ParticleSystem.MainModule main = m_FireParticleSys.main;
		main.startSizeX = new ParticleSystem.MinMaxCurve(fireParticleSize1.x, fireParticleSize2.x);
		main.startSizeY = new ParticleSystem.MinMaxCurve(fireParticleSize1.y, fireParticleSize2.y);
		main.startSizeZ = new ParticleSystem.MinMaxCurve(fireParticleSize1.z, fireParticleSize2.z);
		emission = m_EmberParticleSys.emission;
		emission.rateOverTime = emberEmissionRate;
	}

	public void TriggerBurst()
	{
		burstParticleSystem.Play();
	}
}
