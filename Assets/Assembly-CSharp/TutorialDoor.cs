using FMOD.Studio;
using UnityEngine;

public class TutorialDoor : MonoBehaviour
{
	public string openDoorSoundId;

	public string closeDoorSoundId;

	public Transform soundPlayPos;

	private EventInstance m_OpenDoorInstance;

	private EventInstance m_CloseDoorInstance;

	private bool m_OpenDoorSoundCreateSucceed;

	private bool m_CloseDoorSoundCreateSucceed;

	private GameObject m_LeftDoor;

	private GameObject m_RightDoor;

	public int roomIndex;

	public AnimationCurve curve;

	private float m_Speed;

	private float m_OpenTimer;

	private bool m_IsPassable;

	private bool m_CharacterNearby;

	private bool m_ShouldReopen = false;

	private float m_ReopenCd;

	public bool isPassableByDefault;

	private int m_ColliderCount;

	private float m_Offset = 2f;

	private Renderer m_LightRenderer;

	public Texture redLight;

	public Texture greenLight;

	private bool m_PlayOpenDoorSound;

	private bool m_PlayCloseDoorSound;

	public bool isPassable
	{
		get
		{
			return m_IsPassable;
		}
		set
		{
			m_IsPassable = value;
			m_LightRenderer.material.SetTexture("_EmissionMap", m_IsPassable ? greenLight : redLight);
		}
	}

	public bool shouldOpen
	{
		get
		{
			if (m_ShouldReopen)
			{
				return true;
			}
			if (isPassableByDefault)
			{
				return m_CharacterNearby;
			}
			return isPassable && SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentInRoom == roomIndex;
		}
	}

	public bool shouldClose
	{
		get
		{
			if (m_ShouldReopen)
			{
				return false;
			}
			if (isPassableByDefault)
			{
				return !m_CharacterNearby;
			}
			return !isPassable || SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentInRoom != roomIndex;
		}
	}

	public bool isCharacterStuck { get; set; }

	public bool isClosed => m_Offset >= 2f;

	public bool playOpenDoorSound
	{
		get
		{
			return m_PlayOpenDoorSound;
		}
		set
		{
			if (m_PlayOpenDoorSound != value)
			{
				m_PlayOpenDoorSound = value;
				PlayOpenDoorSound(m_PlayOpenDoorSound);
			}
		}
	}

	public bool playCloseDoorSound
	{
		get
		{
			return m_PlayCloseDoorSound;
		}
		set
		{
			if (m_PlayCloseDoorSound != value)
			{
				m_PlayCloseDoorSound = value;
				PlayCloseDoorSound(m_PlayCloseDoorSound);
			}
		}
	}

	private void Start()
	{
		m_LeftDoor = base.transform.Find("01570_AutomaticDoor_Left").gameObject;
		m_RightDoor = base.transform.Find("01570_AutomaticDoor_Right").gameObject;
		m_LightRenderer = base.transform.Find("Static").Find("LEDIndicator").GetComponent<Renderer>();
		m_LightRenderer.material.SetTexture("_EmissionMap", isPassableByDefault ? greenLight : redLight);
		if (openDoorSoundId != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_OpenDoorSoundCreateSucceed = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(openDoorSoundId, out m_OpenDoorInstance);
		}
		if (closeDoorSoundId != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_CloseDoorSoundCreateSucceed = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(closeDoorSoundId, out m_CloseDoorInstance);
		}
	}

	private void OnDestroy()
	{
		if (m_OpenDoorSoundCreateSucceed && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_OpenDoorInstance, release: true);
		}
		if (m_CloseDoorSoundCreateSucceed && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_CloseDoorInstance, release: true);
		}
	}

	private void Update()
	{
		float b;
		if (shouldOpen && m_Offset > 0f)
		{
			if (m_OpenTimer < 0.5f)
			{
				m_OpenTimer += Time.deltaTime;
				return;
			}
			b = curve.Evaluate(m_Offset);
			playOpenDoorSound = true;
			playCloseDoorSound = false;
		}
		else
		{
			if (!shouldClose || !(m_Offset <= 2f))
			{
				playOpenDoorSound = false;
				playCloseDoorSound = false;
				if (m_Offset <= 0f && m_ShouldReopen)
				{
					if (m_ReopenCd < 1f)
					{
						m_ReopenCd += Time.deltaTime;
					}
					else
					{
						m_ShouldReopen = false;
						m_ReopenCd = 0f;
					}
				}
				m_Speed = 0f;
				m_OpenTimer = 0f;
				return;
			}
			b = (0f - curve.Evaluate(m_Offset)) * 2f;
			if (isCharacterStuck)
			{
				m_ShouldReopen = true;
			}
			playCloseDoorSound = true;
			playOpenDoorSound = false;
		}
		m_Speed = Mathf.Lerp(m_Speed, b, 0.5f);
		m_LeftDoor.transform.position += new Vector3(m_Speed * Time.deltaTime, 0f, 0f);
		m_RightDoor.transform.position -= new Vector3(m_Speed * Time.deltaTime, 0f, 0f);
		m_Offset -= m_Speed * Time.deltaTime;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == LayerMask.NameToLayer("Character"))
		{
			m_ColliderCount++;
			m_CharacterNearby = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.layer == LayerMask.NameToLayer("Character"))
		{
			m_ColliderCount--;
			if (m_ColliderCount == 0)
			{
				m_CharacterNearby = false;
			}
		}
	}

	private void PlayOpenDoorSound(bool isPlay)
	{
		if (m_OpenDoorSoundCreateSucceed)
		{
			if (isPlay)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_OpenDoorInstance, soundPlayPos, null);
			}
			else
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_OpenDoorInstance, release: false);
			}
		}
	}

	private void PlayCloseDoorSound(bool isPlay)
	{
		if (m_CloseDoorSoundCreateSucceed)
		{
			if (isPlay)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_CloseDoorInstance, soundPlayPos, null);
			}
			else
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_CloseDoorInstance, release: false);
			}
		}
	}
}
