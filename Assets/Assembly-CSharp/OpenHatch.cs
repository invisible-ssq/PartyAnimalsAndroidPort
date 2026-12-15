using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
using Replay;
using UnityEngine;

public class OpenHatch : NetworkBehaviour, ReplayManager.IEnterReplayVideoCallbacks, GreenBehaviour.IGreenBehaviour
{
	public string greenToRedSound;

	public string redToGreenSound;

	public string tierodSwitchSoundId;

	public Rigidbody door1;

	public Rigidbody door2;

	public GameObject handle;

	public Renderer lightColor;

	public Light pointLight;

	[SyncField]
	public bool redLightOn;

	private bool m_RedLightOnClientSync;

	public float lightIntensity = 3f;

	public Color colorRed;

	public Color colorGreen;

	public float openSpeed = 1f;

	public float cdTime = 10f;

	private const float m_StartAngle = 405f;

	private const float m_EndAngle = 330f;

	private float m_AngleDelta;

	private EventInstance m_TierodSwitchSoundInstance;

	private bool m_IsSoundCreate;

	private float m_OpenPercent;

	private bool m_IsOpening;

	private PLAYBACK_STATE m_PlayState;

	private Queue<float> m_CachedAngle = new Queue<float>(10);

	private List<float> m_CachedList = new List<float>(10);

	private const int kCachedFrameCount = 10;

	private Harvester m_Harvester;

	private IEnumerator m_OpenDoorProcess;

	public int soundManagerActionType;

	public float soundManagerActionOpenPercent;

	public EventInstance soundManagerActionInstance;

	private bool m_IsEnteringReplay = false;

	private bool redLightOnClientSync
	{
		get
		{
			return m_RedLightOnClientSync;
		}
		set
		{
			if (m_RedLightOnClientSync != value)
			{
				m_RedLightOnClientSync = value;
				Debug.LogFormat("[OpenHatch] redLightOnClientSync: {0}", m_RedLightOnClientSync);
				PlayLightSound(m_RedLightOnClientSync);
			}
		}
	}

	public string kOpenPercent { get; } = "OpenPercent";


	protected virtual void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
		m_Harvester = door1.transform.parent.GetComponentInChildren<Harvester>();
		if (m_Harvester != null)
		{
			m_Harvester.gameObject.SetActive(value: true);
		}
		for (int i = 0; i < 10; i++)
		{
			m_CachedList.Add(405f);
		}
	}

	private IEnumerator Start()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.AddEnterReplayVideoCallbacks(this);
		}
		yield return new WaitForSeconds(2f);
		m_AngleDelta = 75f;
		if (tierodSwitchSoundId != "" && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_IsSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(tierodSwitchSoundId, out m_TierodSwitchSoundInstance);
		}
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
		if (m_IsSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_TierodSwitchSoundInstance, release: true);
		}
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.RemoveEnterReplayVideoCallbacks(this);
		}
	}

	private bool IsOpenHatch()
	{
		int num = 0;
		foreach (float item in m_CachedAngle)
		{
			m_CachedList[num] = item;
			num++;
		}
		for (int i = 0; i < m_CachedList.Count - 1; i++)
		{
			if (m_CachedList[i] <= m_CachedList[i + 1])
			{
				return false;
			}
		}
		return true;
	}

	private IEnumerator OpenDoorAndDropTreasures()
	{
		redLightOn = true;
		if (m_Harvester != null)
		{
			m_Harvester.gameObject.SetActive(value: false);
		}
		int time = (int)(2f / openSpeed);
		int i = 0;
		while (i < time)
		{
			while (SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
			{
				yield return null;
			}
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				door1.MovePosition(door1.position + new Vector3(0f, 0f, openSpeed));
				door2.MovePosition(door2.position + new Vector3(0f, 0f, 0f - openSpeed));
			}
			i++;
			yield return new WaitForFixedUpdate();
		}
		yield return new WaitForSeconds(2f);
		while (i > 0)
		{
			while (SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
			{
				yield return null;
			}
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				door1.MovePosition(door1.position + new Vector3(0f, 0f, 0f - openSpeed));
				door2.MovePosition(door2.position + new Vector3(0f, 0f, openSpeed));
			}
			i--;
			yield return new WaitForFixedUpdate();
		}
		if (m_Harvester != null)
		{
			m_Harvester.gameObject.SetActive(value: true);
		}
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			float timeWaited = 0f;
			while (timeWaited <= cdTime)
			{
				if (!SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
				{
					yield return new WaitForSeconds(0.2f);
					timeWaited += 0.2f;
				}
				else
				{
					yield return new WaitUntil(() => !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying);
				}
			}
		}
		else
		{
			yield return new WaitForSeconds(cdTime);
		}
		redLightOn = false;
		m_OpenDoorProcess = null;
	}

	private void PlayLightSound(bool redOn)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer || m_IsEnteringReplay || !(SingletonMonoBehaviour<SoundManager>.singleton != null))
		{
			return;
		}
		if (redOn)
		{
			if (!string.IsNullOrEmpty(greenToRedSound))
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(greenToRedSound, handle.transform);
			}
		}
		else if (!string.IsNullOrEmpty(redToGreenSound))
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(redToGreenSound, handle.transform);
		}
	}

	void ReplayManager.IEnterReplayVideoCallbacks.OnEnterReplayVideoStart()
	{
		m_IsEnteringReplay = true;
	}

	void ReplayManager.IEnterReplayVideoCallbacks.OnEnterReplayVideoEnd()
	{
		m_IsEnteringReplay = false;
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		bool flag = false;
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			flag = SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying;
		}
		float num = handle.transform.eulerAngles.z;
		if (num >= 300f && num <= 330f && m_OpenDoorProcess == null && !flag)
		{
			m_OpenDoorProcess = OpenDoorAndDropTreasures();
			StartCoroutine(m_OpenDoorProcess);
		}
		if (lightColor != null)
		{
			lightColor.material.SetColor("_EmissionColor", (redLightOn ? colorRed : colorGreen) * lightIntensity);
		}
		if (pointLight != null)
		{
			pointLight.color = (redLightOn ? colorRed : colorGreen);
		}
		redLightOnClientSync = redLightOn;
		if (!m_IsSoundCreate || flag)
		{
			return;
		}
		if (num < 300f)
		{
			num += 360f;
		}
		if (m_CachedAngle.Count >= 10)
		{
			m_CachedAngle.Dequeue();
			m_CachedAngle.Enqueue(num);
			m_IsOpening = IsOpenHatch();
			m_OpenPercent = Mathf.Clamp01((405f - num) / m_AngleDelta);
			if (m_IsOpening)
			{
				m_TierodSwitchSoundInstance.getPlaybackState(out m_PlayState);
				if (m_PlayState == PLAYBACK_STATE.PLAYING)
				{
					if (SingletonMonoBehaviour<SoundManager>.singleton != null)
					{
						SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_TierodSwitchSoundInstance, kOpenPercent, m_OpenPercent);
					}
					soundManagerActionType = 1;
					soundManagerActionOpenPercent = m_OpenPercent;
					soundManagerActionInstance = m_TierodSwitchSoundInstance;
				}
				else
				{
					if (SingletonMonoBehaviour<SoundManager>.singleton != null)
					{
						SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_TierodSwitchSoundInstance, base.transform, null, kOpenPercent, m_OpenPercent);
					}
					soundManagerActionType = 2;
					soundManagerActionOpenPercent = m_OpenPercent;
					soundManagerActionInstance = m_TierodSwitchSoundInstance;
				}
			}
			else
			{
				if (SingletonMonoBehaviour<SoundManager>.singleton != null)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_TierodSwitchSoundInstance, release: false);
				}
				soundManagerActionType = 3;
				soundManagerActionInstance = m_TierodSwitchSoundInstance;
			}
		}
		else
		{
			m_CachedAngle.Enqueue(num);
		}
	}
}
