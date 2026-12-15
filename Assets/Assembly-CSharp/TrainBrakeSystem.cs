using System.Collections;
using System.Collections.Generic;
using Character;
using FMOD.Studio;
using Replay;
using UnityEngine;

public class TrainBrakeSystem : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public string brakeSwitchSound;

	public string SirencallSound;

	public string brakePullingSound;

	public string brakeResetSound;

	public Transform trainTransform;

	public Rigidbody trainRigidbody;

	public Transform LeverTransform;

	public Rigidbody grabRigidbody;

	public float angleRange = 53f;

	public float brakeSpeedRaio = 0.3f;

	public int teamIndex = 0;

	private Quaternion m_OriQuaternion;

	private float m_BrakingDuration = 3f;

	private const float kBrakingInterval = 3f;

	private bool m_ValidateStartSirencall = false;

	private bool m_IsBraking;

	private const float m_StartAngle = 0f;

	private const float m_EndAngle = 45f;

	private float m_AngleDelta;

	private EventInstance m_BrakePullingSoundInstance;

	private bool m_IsSoundCreate;

	private float m_OpenPercent;

	private bool m_IsPulling;

	private PLAYBACK_STATE m_PlayState;

	private Queue<float> m_CachedAngle = new Queue<float>(10);

	private List<float> m_CachedList = new List<float>(10);

	private const int kCachedFrameCount = 10;

	public bool isBraking
	{
		get
		{
			return m_IsBraking;
		}
		set
		{
			if (m_IsBraking == value)
			{
				return;
			}
			m_IsBraking = value;
			if (m_IsBraking)
			{
				if (SingletonMonoBehaviour<SoundManager>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(brakeSwitchSound);
				}
			}
			else
			{
				PlayBrakeResetSound();
			}
		}
	}

	private GrabDataRoot grabDataRoot { get; set; }

	public string kOpenPercent { get; } = "OpenPercent";


	private void Awake()
	{
		m_OriQuaternion = LeverTransform.rotation;
		for (int i = 0; i < 10; i++)
		{
			m_CachedList.Add(0f);
		}
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private IEnumerator Start()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			grabDataRoot = grabRigidbody.gameObject.AddComponent<GrabDataRoot>();
		}
		m_AngleDelta = 45f;
		yield return new WaitForSeconds(2f);
		if (brakePullingSound != "" && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_IsSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(brakePullingSound, out m_BrakePullingSoundInstance);
		}
	}

	private void OnDestroy()
	{
		if (m_IsSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_BrakePullingSoundInstance, release: true);
		}
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private bool IsPulling()
	{
		int num = 0;
		foreach (float item in m_CachedAngle)
		{
			m_CachedList[num] = item;
			num++;
		}
		for (int i = 0; i < m_CachedList.Count - 1; i++)
		{
			if (m_CachedList[i] >= m_CachedList[i + 1])
			{
				return false;
			}
		}
		return true;
	}

	private void CheckAndPlaySirencall()
	{
		if (m_ValidateStartSirencall)
		{
			if (SingletonMonoBehaviour<SoundManager>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(SirencallSound);
			}
			m_ValidateStartSirencall = false;
		}
	}

	private void PlayBrakeResetSound()
	{
		if (brakeResetSound != "" && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(brakeResetSound, LeverTransform, GetComponent<Rigidbody>());
		}
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		float num = Quaternion.Angle(LeverTransform.rotation, m_OriQuaternion);
		if (num >= angleRange)
		{
			Vector3 position = trainTransform.position;
			float num2 = Time.fixedUnscaledDeltaTime * brakeSpeedRaio;
			position += trainTransform.right * num2;
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && (SingletonMonoBehaviour<ReplayManager>.singleton == null || !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying))
			{
				if (SingletonMonoBehaviour<TrainScoreController>.singleton != null)
				{
					int num3 = 0;
					if (teamIndex == 1)
					{
						num3 = 2;
					}
					else if (teamIndex == 2)
					{
						num3 = 1;
					}
					if (num3 != 0)
					{
						MainController lastGrabbedCharacter = grabDataRoot.GetLastGrabbedCharacter(num3);
						SingletonMonoBehaviour<TrainScoreController>.singleton.AddScorePoint(lastGrabbedCharacter, num2);
					}
				}
				trainRigidbody.MovePosition(position);
			}
			isBraking = true;
			m_BrakingDuration += Time.fixedDeltaTime;
			m_ValidateStartSirencall = m_BrakingDuration >= 3f;
		}
		else
		{
			isBraking = false;
			m_BrakingDuration = 0f;
			CheckAndPlaySirencall();
		}
		if (!m_IsSoundCreate)
		{
			return;
		}
		if (m_CachedAngle.Count >= 10)
		{
			m_CachedAngle.Dequeue();
			m_CachedAngle.Enqueue(num);
			m_IsPulling = IsPulling();
			m_OpenPercent = Mathf.Clamp01((num - 0f) / m_AngleDelta);
			if (m_IsPulling)
			{
				m_BrakePullingSoundInstance.getPlaybackState(out m_PlayState);
				if (m_PlayState == PLAYBACK_STATE.PLAYING)
				{
					if (SingletonMonoBehaviour<SoundManager>.singleton != null)
					{
						SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_BrakePullingSoundInstance, kOpenPercent, m_OpenPercent);
					}
				}
				else if (SingletonMonoBehaviour<SoundManager>.singleton != null)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_BrakePullingSoundInstance, base.transform, null, kOpenPercent, m_OpenPercent);
				}
			}
			else if (SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_BrakePullingSoundInstance, release: false);
			}
		}
		else
		{
			m_CachedAngle.Enqueue(num);
		}
	}
}
