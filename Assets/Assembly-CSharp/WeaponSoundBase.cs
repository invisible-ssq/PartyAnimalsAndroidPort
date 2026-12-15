using System.Collections.Generic;
using Character;
using FMOD.Studio;
using Impact.Triggers;
using UnityEngine;

public class WeaponSoundBase : NetworkBehaviour
{
	public string weaponProcessId;

	public float hitSpeedTheshold;

	public const string kSpeed = "Speed";

	public const string kIsEquiped = "IS EQUIPED";

	public List<ImpactCollisionTrigger3D> impactCollisionTrigger3Ds = new List<ImpactCollisionTrigger3D>();

	private EventInstance m_EventInstance;

	private WeaponState m_WeaponState;

	private WeaponController m_WeaponController;

	private List<GameObject> m_WeaponGameObjects = new List<GameObject>();

	protected Rigidbody m_Rigidbody;

	private int m_WeaponOwnerIndex;

	public int weaponOwnerIndex
	{
		get
		{
			return m_WeaponOwnerIndex;
		}
		private set
		{
			if (m_WeaponOwnerIndex == value)
			{
				return;
			}
			m_WeaponOwnerIndex = value;
			Debug.LogFormat("[WeaponSoundBase] weaponOwnerIndex: {0}", m_WeaponOwnerIndex);
			if (m_WeaponOwnerIndex > 0 && SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				int num = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.FindIndex((MainController x) => x.index == m_WeaponOwnerIndex);
				if (num < 0)
				{
					return;
				}
				MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[num];
				if (!(mainController != null))
				{
					return;
				}
				if (impactCollisionTrigger3Ds != null)
				{
					for (int i = 0; i < impactCollisionTrigger3Ds.Count; i++)
					{
						ImpactCollisionTrigger3D impactCollisionTrigger3D = impactCollisionTrigger3Ds[i];
						if ((bool)impactCollisionTrigger3D && mainController.physicCharacterController != null)
						{
							impactCollisionTrigger3D.excludeCollisionGameObjects = new HashSet<GameObject>(mainController.physicCharacterController.AllBodyParts);
						}
					}
				}
				if (!(mainController.characterSoundManager != null))
				{
					return;
				}
				List<ImpactCollisionTrigger3D> characterImpactCollisionTrigger3Ds = mainController.characterSoundManager.characterImpactCollisionTrigger3Ds;
				if (characterImpactCollisionTrigger3Ds == null)
				{
					return;
				}
				for (int j = 0; j < characterImpactCollisionTrigger3Ds.Count; j++)
				{
					ImpactCollisionTrigger3D impactCollisionTrigger3D2 = characterImpactCollisionTrigger3Ds[j];
					if ((bool)impactCollisionTrigger3D2)
					{
						impactCollisionTrigger3D2.excludeCollisionGameObjects = new HashSet<GameObject>(m_WeaponGameObjects);
					}
				}
			}
			else
			{
				if (impactCollisionTrigger3Ds == null)
				{
					return;
				}
				for (int k = 0; k < impactCollisionTrigger3Ds.Count; k++)
				{
					ImpactCollisionTrigger3D impactCollisionTrigger3D3 = impactCollisionTrigger3Ds[k];
					if ((bool)impactCollisionTrigger3D3)
					{
						impactCollisionTrigger3D3.excludeCollisionGameObjects.Clear();
					}
				}
			}
		}
	}

	private void Awake()
	{
		m_Rigidbody = GetComponent<Rigidbody>();
	}

	protected virtual void Start()
	{
		m_WeaponState = GetComponent<WeaponState>();
		m_WeaponController = GetComponent<WeaponController>();
		for (int i = 0; i < m_WeaponController.weapons.Count; i++)
		{
			m_WeaponGameObjects.Add(m_WeaponController.weapons[i].gameObject);
		}
		if (weaponProcessId != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(weaponProcessId, out m_EventInstance);
		}
	}

	protected virtual void Update()
	{
		weaponOwnerIndex = m_WeaponState.ownerIndex;
	}

	protected virtual void OnDestroy()
	{
		if (weaponProcessId != "" && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			m_EventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
			m_EventInstance.release();
		}
	}
}
