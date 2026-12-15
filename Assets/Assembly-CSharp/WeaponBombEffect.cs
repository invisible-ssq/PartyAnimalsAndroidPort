using System.Collections.Generic;
using Recreate.Scripts.Core.Managers;
using Replay;
using UnityEngine;

public class WeaponBombEffect : MonoBehaviour
{
	public string igniteSoundId;

	public string explosionSoundId;

	public GameObject explosionParticle;

	private ParticleSystem explosionPs;

	private ParticleSystem[] explosionSubPses;

	public GameObject ignitionParticle;

	private ParticleSystem ignitionPs;

	private ParticleSystem[] ignitionSubPses;

	private Rigidbody m_Rigidbody;

	public Transform myTransform;

	private ParticleSystem particle;

	private int m_ignitionProgress = 0;

	private BaseSceneConfig config;

	private ReplayManager m_replayManager;

	public WeaponBombEffectSync weaponBombEffectSync;

	public List<Transform> blastingFuses;

	private float _blastingFuseTotalLength;

	private Dictionary<Transform, float> blastingFuseTransToLengthDic = new Dictionary<Transform, float>();

	public Renderer bombRenderer;

	[Range(0f, 100f)]
	public int glowEffectStartAt = 70;

	private float m_particlePlaybackSpeed = 1f;

	private Vector3 _lastPos;

	private readonly Quaternion _sparkLocalRot = Quaternion.Euler(0f, 0f, 90f);

	private static readonly int Phase = Shader.PropertyToID("_Phase");

	private static readonly int GlowIntensity = Shader.PropertyToID("_BombGlowIntensity");

	public int IgnitionProgress
	{
		get
		{
			return m_ignitionProgress;
		}
		set
		{
			if (m_ignitionProgress == value)
			{
				return;
			}
			if (value > 0 && value < glowEffectStartAt)
			{
				if (!ignitionPs.isPlaying)
				{
					ignitionPs.Play();
					PlayIgniteSound();
					MoveIgnitionParticle();
				}
			}
			else
			{
				ignitionPs.Stop();
				if (value == 0)
				{
					bombRenderer.material.SetFloat(Phase, 0f);
					bombRenderer.material.SetFloat(GlowIntensity, 0f);
				}
			}
			m_ignitionProgress = value;
		}
	}

	private float _particlePlaybackSpeed
	{
		set
		{
			if (m_particlePlaybackSpeed != value)
			{
				ParticleSystem[] array = explosionSubPses;
				foreach (ParticleSystem particleSystem in array)
				{
					ParticleSystem.MainModule main = particleSystem.main;
					main.simulationSpeed = value;
				}
				ParticleSystem[] array2 = ignitionSubPses;
				foreach (ParticleSystem particleSystem2 in array2)
				{
					ParticleSystem.MainModule main2 = particleSystem2.main;
					main2.simulationSpeed = value;
				}
				m_particlePlaybackSpeed = value;
			}
		}
	}

	private void Start()
	{
		explosionPs = Object.Instantiate(explosionParticle, Vector3.zero, Quaternion.identity).GetComponent<ParticleSystem>();
		ignitionPs = Object.Instantiate(ignitionParticle, Vector3.zero, Quaternion.identity).GetComponent<ParticleSystem>();
		config = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig;
		m_replayManager = SingletonMonoBehaviour<ReplayManager>.singleton;
		float num = 0f;
		for (int i = 0; i < blastingFuses.Count - 1; i++)
		{
			float num2 = Vector3.Distance(blastingFuses[i].position, blastingFuses[i + 1].position);
			num += num2;
			blastingFuseTransToLengthDic.Add(blastingFuses[i], num);
		}
		_blastingFuseTotalLength = num;
		explosionSubPses = explosionPs.gameObject.GetComponentsInChildren<ParticleSystem>();
		ignitionSubPses = ignitionPs.gameObject.GetComponentsInChildren<ParticleSystem>();
		m_Rigidbody = GetComponent<Rigidbody>();
	}

	private void OnDestroy()
	{
		if ((bool)explosionPs)
		{
			Object.Destroy(explosionPs.gameObject);
		}
		if ((bool)ignitionPs)
		{
			Object.Destroy(ignitionPs.gameObject);
		}
	}

	private void SetParticlePlaySpeed()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			_particlePlaybackSpeed = SingletonMonoBehaviour<ReplayManager>.singleton.replaySpeed;
		}
		if (!(SingletonMonoBehaviour<HeoSlowMotionManager>.singleton != null))
		{
			return;
		}
		if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.isSlowMotion)
		{
			if (Time.timeScale == 1f)
			{
				_particlePlaybackSpeed = SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.slowMotionSpeed;
			}
			else
			{
				_particlePlaybackSpeed = 1f;
			}
		}
		else
		{
			_particlePlaybackSpeed = 1f;
		}
	}

	private void Update()
	{
		IgnitionProgress = weaponBombEffectSync.ignitionProgressForSync;
		if (ignitionPs.isPlaying)
		{
			MoveIgnitionParticle();
		}
		if (ignitionPs.isPlaying || explosionPs.isPlaying)
		{
			SetParticlePlaySpeed();
		}
		if (IgnitionProgress >= glowEffectStartAt)
		{
			PlayGlowEffect();
		}
	}

	private void FixedUpdate()
	{
		if (config == null && SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton != null)
		{
			config = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig;
		}
		if (config != null)
		{
			Vector3 position = myTransform.position;
			if (Vector3.Distance(position, config.recycleWeaponPosition) < 0.1f && Vector3.Distance(_lastPos, config.recycleWeaponPosition) > 0.1f && !SingletonMonoBehaviour<ReplayManager>.singleton.isStartVideoInProgress && !SingletonMonoBehaviour<ReplayManager>.singleton.isEndVideoInProgress)
			{
				PlayExplosionParticle(_lastPos);
				PlayExplosionSound(_lastPos);
			}
			_lastPos = position;
		}
	}

	private void PlayExplosionSound(Vector3 pos)
	{
		if (!(explosionSoundId == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(explosionSoundId, pos);
		}
	}

	private void PlayIgniteSound()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(igniteSoundId, m_Rigidbody.transform, m_Rigidbody);
		}
	}

	private void MoveIgnitionParticle()
	{
		Transform transform = ignitionPs.transform;
		float num = 1f - (float)(IgnitionProgress - 1) / (float)glowEffectStartAt;
		if (IgnitionProgress == 0)
		{
			num = 1f;
		}
		float num2 = _blastingFuseTotalLength * num;
		for (int i = 0; i < blastingFuses.Count - 1; i++)
		{
			if (i == 0)
			{
				if (num2 < blastingFuseTransToLengthDic[blastingFuses[0]])
				{
					transform.parent = blastingFuses[0];
					transform.localRotation = _sparkLocalRot;
					transform.position = blastingFuses[0].position + blastingFuses[0].right * (0f - _blastingFuseTotalLength * num);
					break;
				}
			}
			else if (num2 > blastingFuseTransToLengthDic[blastingFuses[i - 1]] && num2 < blastingFuseTransToLengthDic[blastingFuses[i]])
			{
				transform.parent = blastingFuses[i];
				transform.localRotation = _sparkLocalRot;
				transform.position = blastingFuses[i].position + blastingFuses[i].right * (0f - (_blastingFuseTotalLength * num - blastingFuseTransToLengthDic[blastingFuses[i - 1]]));
				break;
			}
		}
		bombRenderer.material.SetFloat(Phase, 0.468f * (1f - num) + 0.2f);
	}

	private void PlayGlowEffect()
	{
		float num = 100f - (float)glowEffectStartAt;
		if (!(num <= 0f))
		{
			float value = (float)(IgnitionProgress - glowEffectStartAt) / num;
			bombRenderer.material.SetFloat(GlowIntensity, Mathf.Clamp01(value));
		}
	}

	private void PlayExplosionParticle(Vector3 pos)
	{
		if (explosionPs != null)
		{
			explosionPs.Play();
			Transform transform = explosionPs.transform;
			transform.position = pos;
			transform.rotation = Quaternion.identity;
		}
	}
}
