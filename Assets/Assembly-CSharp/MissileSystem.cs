using System.Collections;
using FMOD.Studio;
using Replay;
using UnityEngine;

public class MissileSystem : NetworkBehaviour, MissileController.IShouldLaunchCallbacks, GameControllerUtility.IAdditiveSceneLoadDoneCallbacks, GreenBehaviour.IGreenBehaviour
{
	public enum CoverStatus
	{
		Idle,
		Opening,
		Holding,
		Closing,
		Relifting,
		Smashing
	}

	public string missileCoverOpenSoundId;

	public string missileCoverCloseSoundId;

	public string missileLaunchSoundId;

	public GameObject cover;

	private Rigidbody coverRb;

	public float openSpeed;

	public float launchForce;

	private Vector3 m_LastMissilePos;

	private CoverStatus m_CurrentCoverStatus;

	public GameObject missile;

	private Vector3 m_OrigMissilePos;

	public GameObject harvester;

	private AnimationCurve m_MissileCoverSpeed;

	private AnimationCurve m_MissileRisingSpeed;

	private float m_MissileLaunchCd;

	private float m_MissileLaunchDelayed;

	private float m_CoverCloseDelayed;

	private float launchTimer = 0f;

	[SyncField]
	public int currentStateIndex;

	public bool isReplaying;

	private bool isStarted;

	private Rigidbody m_MissileRb;

	private bool m_MissileLaunched;

	private float m_ReliftRotZ = 253f;

	private float m_ClosingTimer;

	private float m_SmashingTimer;

	private EventInstance m_MissileCoverOpenInstance;

	private EventInstance m_MissileCoverCloseInstance;

	private const string kZRotation = "MissileCoverZRotation";

	public CoverStatus currentCoverStatus
	{
		get
		{
			return m_CurrentCoverStatus;
		}
		set
		{
			if (m_CurrentCoverStatus == value)
			{
				return;
			}
			m_CurrentCoverStatus = value;
			Debug.LogFormat("Cover state switched to: {0}", m_CurrentCoverStatus);
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				switch (m_CurrentCoverStatus)
				{
				case CoverStatus.Idle:
					StartCoroutine(StopMissileCoverSoundDelay());
					break;
				case CoverStatus.Opening:
				case CoverStatus.Relifting:
					StopCloseCoverSound();
					PlayOpenCoverSound();
					break;
				case CoverStatus.Closing:
				case CoverStatus.Smashing:
					StopOpenCoverSound();
					PlayCloseCoverSound();
					break;
				case CoverStatus.Holding:
					break;
				}
			}
		}
	}

	public bool missileLaunched
	{
		get
		{
			return m_MissileLaunched;
		}
		set
		{
			if (m_MissileLaunched != value)
			{
				m_MissileLaunched = value;
			}
		}
	}

	public void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			base.gameObject.AddComponent<MissileSystemReplayHelper>();
		}
	}

	private void Start()
	{
		coverRb = cover.GetComponent<Rigidbody>();
		m_MissileRb = missile.GetComponent<Rigidbody>();
		m_OrigMissilePos = missile.transform.position;
		isStarted = true;
		SingletonMonoBehaviour<GameControllerUtility>.singleton.AddAdditiveSceneLoadDoneCallback(this);
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void OnAdditiveSceneLoadDone()
	{
		if (SingletonMonoBehaviour<MissileController>.singleton != null)
		{
			SingletonMonoBehaviour<MissileController>.singleton.AddShouldLaunchCallbacks(this);
			if (SingletonMonoBehaviour<MissileController>.singleton.config != null)
			{
				m_MissileCoverSpeed = SingletonMonoBehaviour<MissileController>.singleton.config.coverSpeed;
				m_MissileRisingSpeed = SingletonMonoBehaviour<MissileController>.singleton.config.missileSpeed;
				m_MissileLaunchCd = SingletonMonoBehaviour<MissileController>.singleton.config.missileLaunchCd;
			}
		}
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ongoing)
		{
			if (m_LastMissilePos == m_OrigMissilePos && missile.transform.position != m_OrigMissilePos)
			{
				PlayMissileLaunchSound();
			}
			m_LastMissilePos = missile.transform.position;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			currentStateIndex = (int)currentCoverStatus;
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (!isReplaying)
			{
				currentCoverStatus = (CoverStatus)currentStateIndex;
				switch (currentCoverStatus)
				{
				case CoverStatus.Opening:
				case CoverStatus.Relifting:
					UpdateOpenCoverSound();
					break;
				case CoverStatus.Closing:
				case CoverStatus.Smashing:
					UpdateCloseCoverSound();
					break;
				case CoverStatus.Holding:
					break;
				}
			}
			return;
		}
		if (!isStarted || isReplaying)
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
			m_MissileCoverSpeed = SingletonMonoBehaviour<MissileController>.singleton.config.coverSpeed;
			m_MissileRisingSpeed = SingletonMonoBehaviour<MissileController>.singleton.config.missileSpeed;
			m_MissileLaunchCd = SingletonMonoBehaviour<MissileController>.singleton.config.missileLaunchCd;
		}
		switch (currentCoverStatus)
		{
		case CoverStatus.Idle:
			coverRb.angularVelocity = new Vector3(0f, 0f, 0f - openSpeed);
			break;
		case CoverStatus.Opening:
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				UpdateOpenCoverSound();
			}
			if (!Mathf.Approximately(253f, coverRb.transform.rotation.eulerAngles.z))
			{
				float time = (cover.transform.rotation.eulerAngles.z - 253f) / 107f;
				coverRb.angularVelocity = new Vector3(0f, 0f, openSpeed * m_MissileCoverSpeed.Evaluate(time));
			}
			else
			{
				currentCoverStatus = CoverStatus.Holding;
			}
			break;
		case CoverStatus.Holding:
			if (m_MissileLaunchDelayed < SingletonMonoBehaviour<MissileController>.singleton.config.missileLaunchDelay)
			{
				m_MissileLaunchDelayed += GreenUtility.DeltaTime;
			}
			else
			{
				m_MissileLaunchDelayed = 0f;
				missileLaunched = true;
				m_MissileRb.isKinematic = false;
			}
			if (m_MissileRb.transform.position.y > 5f)
			{
				if (m_CoverCloseDelayed < SingletonMonoBehaviour<MissileController>.singleton.config.coverCloseDelay)
				{
					m_CoverCloseDelayed += GreenUtility.DeltaTime;
				}
				else
				{
					currentCoverStatus = CoverStatus.Closing;
					coverRb.mass = 300f;
					m_CoverCloseDelayed = 0f;
				}
			}
			coverRb.angularVelocity = new Vector3(0f, 0f, openSpeed);
			break;
		case CoverStatus.Closing:
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				UpdateCloseCoverSound();
			}
			if (360f - cover.transform.rotation.eulerAngles.z > 0.1f)
			{
				float time2 = (cover.transform.rotation.eulerAngles.z - 253f) / 107f;
				coverRb.angularVelocity = new Vector3(0f, 0f, (0f - openSpeed) * m_MissileCoverSpeed.Evaluate(time2));
				m_ClosingTimer += GreenUtility.DeltaTime;
				if (m_ClosingTimer > 6f)
				{
					currentCoverStatus = CoverStatus.Relifting;
					m_ReliftRotZ = Mathf.Max(coverRb.transform.rotation.eulerAngles.z - 30f, 253f);
					m_ClosingTimer = 0f;
				}
			}
			else
			{
				m_ClosingTimer = 0f;
				currentCoverStatus = CoverStatus.Idle;
				if (SingletonMonoBehaviour<MissileController>.singleton.missileSystemInLaunch)
				{
					SingletonMonoBehaviour<MissileController>.singleton.missileSystemInLaunch = false;
				}
			}
			break;
		case CoverStatus.Relifting:
			UpdateOpenCoverSound();
			if (cover.transform.rotation.eulerAngles.z > m_ReliftRotZ && cover.transform.rotation.eulerAngles.z > 0.1f)
			{
				coverRb.angularVelocity = new Vector3(0f, 0f, openSpeed * 2f);
			}
			else
			{
				currentCoverStatus = CoverStatus.Smashing;
			}
			break;
		case CoverStatus.Smashing:
			UpdateCloseCoverSound();
			if (360f - cover.transform.rotation.eulerAngles.z > 0.1f)
			{
				coverRb.angularVelocity += new Vector3(0f, 0f, (0f - openSpeed) * 0.8f);
				m_SmashingTimer += GreenUtility.DeltaTime;
				if (m_SmashingTimer >= 2f)
				{
					currentCoverStatus = CoverStatus.Relifting;
					m_ReliftRotZ = Mathf.Max(coverRb.transform.rotation.eulerAngles.z - 30f, 253f);
					m_SmashingTimer = 0f;
				}
			}
			else
			{
				m_SmashingTimer = 0f;
				currentCoverStatus = CoverStatus.Idle;
				if (SingletonMonoBehaviour<MissileController>.singleton.missileSystemInLaunch)
				{
					SingletonMonoBehaviour<MissileController>.singleton.missileSystemInLaunch = false;
				}
				m_ReliftRotZ = 253f;
			}
			break;
		}
		if (missileLaunched)
		{
			if (missile.transform.position.y < SingletonMonoBehaviour<MissileController>.singleton.config.missileMaxHeight)
			{
				launchTimer += GreenUtility.DeltaTime;
				m_MissileRb.velocity = new Vector3(0f, m_MissileRisingSpeed.Evaluate(launchTimer), 0f);
			}
			else
			{
				m_MissileRb.velocity = Vector3.zero;
				m_MissileRb.isKinematic = true;
				launchTimer = 0f;
				if (currentCoverStatus == CoverStatus.Idle)
				{
					missileLaunched = false;
					missile.transform.position = m_OrigMissilePos;
				}
			}
		}
		if (currentCoverStatus == CoverStatus.Idle)
		{
			harvester.SetActive(value: true);
		}
		else
		{
			harvester.SetActive(value: false);
		}
	}

	public void OnShouldLaunchInvoke()
	{
		Debug.Log("[MissileSystem] OnShouldLaunchInvoke");
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && currentCoverStatus == CoverStatus.Idle && !missileLaunched)
		{
			currentCoverStatus = CoverStatus.Opening;
			coverRb.mass = 1500f;
			SingletonMonoBehaviour<MissileController>.singleton.missileSystemInLaunch = true;
		}
	}

	public void OnCancelLaunchInvoke()
	{
		if (currentCoverStatus == CoverStatus.Opening)
		{
			currentCoverStatus = CoverStatus.Closing;
		}
	}

	private IEnumerator StopMissileCoverSoundDelay()
	{
		yield return new WaitForSeconds(1f);
		StopOpenCoverSound();
		StopCloseCoverSound();
	}

	private void PlayOpenCoverSound()
	{
		float num = coverRb.transform.localRotation.eulerAngles.z - 360f;
		Debug.LogFormat("[MissileSystem] PlayOpenCoverSound: {0}", num);
		if (SingletonMonoBehaviour<SoundManager>.singleton != null && SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(missileCoverOpenSoundId, out m_MissileCoverOpenInstance))
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_MissileCoverOpenInstance, coverRb.transform, coverRb, "MissileCoverZRotation", num);
		}
	}

	public void UpdateOpenCoverSound()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			float paramValue = coverRb.transform.localRotation.eulerAngles.z - 360f;
			SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_MissileCoverOpenInstance, "MissileCoverZRotation", paramValue);
		}
	}

	private void StopOpenCoverSound()
	{
		Debug.LogFormat("[MissileSystem] StopOpenCoverSound");
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_MissileCoverOpenInstance, release: true);
		}
	}

	private void PlayCloseCoverSound()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			float num = coverRb.transform.localRotation.eulerAngles.z - 360f;
			Debug.LogFormat("[MissileSystem] PlayCloseCoverSound: {0}", num);
			if (SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(missileCoverCloseSoundId, out m_MissileCoverCloseInstance))
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_MissileCoverCloseInstance, coverRb.transform, coverRb, "MissileCoverZRotation", num);
			}
		}
	}

	public void UpdateCloseCoverSound()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			float paramValue = coverRb.transform.localRotation.eulerAngles.z - 360f;
			SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_MissileCoverCloseInstance, "MissileCoverZRotation", paramValue);
		}
	}

	private void StopCloseCoverSound()
	{
		Debug.LogFormat("[MissileSystem] StopCloseCoverSound");
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_MissileCoverCloseInstance, release: true);
		}
	}

	private void PlayMissileLaunchSound()
	{
		Debug.LogFormat("[MissileSystem] PlayMissileLaunchSound");
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(missileLaunchSoundId, m_MissileRb.transform, m_MissileRb);
		}
	}
}
