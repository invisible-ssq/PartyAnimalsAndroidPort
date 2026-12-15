using System.Collections;
using FMOD.Studio;
using UnityEngine;

public class FloatingBalloon : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public string balloonRopeStrainSound;

	public string balloonFlappingSound;

	private Rigidbody rb;

	public float FloatingForce;

	public float AccLifting;

	public float HorizonSpeed;

	private bool m_IsRopeSoundCreate;

	private EventInstance m_RopeSoundInstance;

	private bool m_IsballoonSoundCreate;

	private EventInstance m_BalloonSoundInstance;

	private const float kMax = 5.6f;

	private const float kMin = 0f;

	private float m_Intenstiy;

	public void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
		StartCoroutine(InitSoundInstanceDelay());
	}

	private void OnDestroy()
	{
		if (m_IsRopeSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_RopeSoundInstance, release: true);
		}
		if (m_IsballoonSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_BalloonSoundInstance, release: true);
		}
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private IEnumerator InitSoundInstanceDelay()
	{
		yield return new WaitForSeconds(2f);
		if (SingletonMonoBehaviour<SoundManager>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			if (balloonRopeStrainSound != "")
			{
				m_IsRopeSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(balloonRopeStrainSound, out m_RopeSoundInstance);
			}
			if (balloonFlappingSound != "")
			{
				m_IsballoonSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(balloonFlappingSound, out m_BalloonSoundInstance);
			}
		}
		if (m_IsRopeSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_RopeSoundInstance, base.transform, rb);
		}
		if (m_IsballoonSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_BalloonSoundInstance, base.transform, rb);
		}
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		HorizonSpeed = Mathf.Sqrt(Mathf.Pow(rb.velocity.x, 2f) + Mathf.Pow(rb.velocity.z, 2f));
		rb.AddForce(new Vector3(0f, FloatingForce + HorizonSpeed * AccLifting, 0f), ForceMode.Force);
		if (m_IsRopeSoundCreate || m_IsballoonSoundCreate)
		{
			m_Intenstiy = NormalizeIntensity(HorizonSpeed);
		}
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			if (m_IsRopeSoundCreate)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_RopeSoundInstance, "Intensity", m_Intenstiy);
			}
			if (m_IsballoonSoundCreate)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_BalloonSoundInstance, "Intensity", m_Intenstiy);
			}
		}
	}

	private float NormalizeIntensity(float val)
	{
		if (val <= 0f)
		{
			return 0f;
		}
		if (val >= 5.6f)
		{
			return 1f;
		}
		return (val - 0f) / 5.6f;
	}
}
