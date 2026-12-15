using System.Collections;
using Impact.Triggers;
using Replay;
using UnityEngine;

public class WeaponSoundProjectile : NetworkBehaviour, ArrowPlunger.IArrowPlungerAttachCallback
{
	public string shootSoundId;

	public string attachedSoundId;

	public int delayFrames;

	public float impactCollisionEnableDuration;

	public ArrowPlunger arrowPlunger;

	private ImpactCollisionTrigger3D m_ImpactTrigger;

	private Rigidbody m_Rigidbody;

	private BaseSceneConfig m_Config;

	private Vector3 m_LastPos;

	[SyncField]
	public bool isAttached;

	private bool m_IsClientAttachedSync;

	private Coroutine m_Coroutine;

	private Transform m_SelfTransform;

	public bool isClientAttachedSync
	{
		get
		{
			return m_IsClientAttachedSync;
		}
		set
		{
			if (m_IsClientAttachedSync != value)
			{
				m_IsClientAttachedSync = value;
				if (m_IsClientAttachedSync)
				{
					PlayAttached();
				}
			}
		}
	}

	private void Awake()
	{
		m_Rigidbody = GetComponent<Rigidbody>();
		m_ImpactTrigger = GetComponent<ImpactCollisionTrigger3D>();
		m_SelfTransform = GetComponent<Transform>();
		if (arrowPlunger != null)
		{
			arrowPlunger.AddArrowPlungerAttachCallback(this);
		}
	}

	private void Start()
	{
		PlayShoot();
		m_Coroutine = StartCoroutine(PlayImpactTriggerDelay());
	}

	private void Update()
	{
		if (!(SingletonMonoBehaviour<ReplayManager>.singleton != null) || !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			isClientAttachedSync = isAttached;
		}
	}

	private void OnDestroy()
	{
		if (arrowPlunger != null)
		{
			arrowPlunger.RemoveArrowPlungerAttachCallback(this);
		}
		if (m_Coroutine != null)
		{
			StopCoroutine(m_Coroutine);
		}
	}

	private void FixedUpdate()
	{
		if (m_Config == null && SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton != null)
		{
			m_Config = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig;
		}
		Vector3 position = m_SelfTransform.position;
		if (m_Config != null)
		{
			float num = Vector3.Distance(position, m_Config.recycleWeaponPosition);
			float num2 = Vector3.Distance(m_LastPos, m_Config.recycleWeaponPosition);
			if (num > 0.1f && num2 < 0.1f)
			{
				PlayShoot();
				if (m_Coroutine != null)
				{
					StopCoroutine(m_Coroutine);
				}
				m_Coroutine = StartCoroutine(PlayImpactTriggerDelay());
			}
		}
		m_LastPos = position;
	}

	private IEnumerator PlayImpactTriggerDelay()
	{
		if (!(m_ImpactTrigger == null))
		{
			for (int i = 0; i < delayFrames; i++)
			{
				yield return null;
			}
			m_ImpactTrigger.Enabled = true;
			yield return new WaitForSeconds(impactCollisionEnableDuration);
			m_ImpactTrigger.Enabled = false;
		}
	}

	private void PlayShoot()
	{
		PlaySound(shootSoundId);
	}

	private void PlayAttached()
	{
		PlaySound(attachedSoundId);
	}

	private void PlaySound(string soundId)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.printWeaponImpact)
		{
			Debug.LogErrorFormat("[WeaponSoundArrow] OnShoot");
		}
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(soundId, m_Rigidbody.transform, m_Rigidbody);
		}
	}

	void ArrowPlunger.IArrowPlungerAttachCallback.OnAttach(bool isAttached)
	{
		Debug.LogFormat("[WeaponSoundProjectile] OnAttach isAttached: {0}", isAttached);
		this.isAttached = isAttached;
	}
}
