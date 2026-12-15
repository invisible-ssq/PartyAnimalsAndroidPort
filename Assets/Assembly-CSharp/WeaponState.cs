using System.Collections.Generic;
using System.Linq;
using Character;
using Network;
using UnityEngine;

public class WeaponState : PropGrabMonitor, Weapon.IOwnerChangedCallback
{
	public interface IIsInUseChangedCallbacks
	{
		void OnIsInUseChanged(bool isInUse);
	}

	private HashSet<IIsInUseChangedCallbacks> m_IsInUseChangedCallbackses = new HashSet<IIsInUseChangedCallbacks>();

	private WeaponController m_WeaponController;

	public List<Rigidbody> WeaponRigidbodies;

	private WeaponRecycleMonitor m_WeaponRecycleMonitor;

	private int m_OwnerIndex = 0;

	public Rigidbody[] rigidbodiesSetKinematicAtRecyclePosition;

	private bool m_IsInUse;

	private Weapon[] weaponArray { get; set; }

	public WeaponRecycleManager weaponRecycleManager { get; set; }

	[SyncField]
	public int ownerIndex
	{
		get
		{
			return m_OwnerIndex;
		}
		set
		{
			if (m_OwnerIndex != value)
			{
				m_OwnerIndex = value;
			}
		}
	}

	public bool isInUse
	{
		get
		{
			return m_IsInUse;
		}
		set
		{
			if (m_IsInUse == value)
			{
				return;
			}
			m_IsInUse = value;
			Debug.LogFormat("[WeaponState] name: {0}, isInUse: {1}", base.gameObject.name, m_IsInUse);
			foreach (IIsInUseChangedCallbacks isInUseChangedCallbackse in m_IsInUseChangedCallbackses)
			{
				isInUseChangedCallbackse.OnIsInUseChanged(m_IsInUse);
			}
		}
	}

	public void AddIsInUseChangedCallback(IIsInUseChangedCallbacks callbacks)
	{
		m_IsInUseChangedCallbackses.Add(callbacks);
	}

	public void RemoveIsInUseChangedCallback(IIsInUseChangedCallbacks callbacks)
	{
		m_IsInUseChangedCallbackses.Remove(callbacks);
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			base.gameObject.AddComponent<WeaponStateNetworkEntity>();
		}
		m_WeaponController = GetComponent<WeaponController>();
		weaponArray = GetComponentsInChildren<Weapon>();
		if (weaponArray == null)
		{
			return;
		}
		for (int i = 0; i < weaponArray.Length; i++)
		{
			Weapon weapon = weaponArray[i];
			if (weapon != null)
			{
				weapon.AddOwnerChangedCallback(this);
			}
		}
	}

	public void UpdateLogic()
	{
		if (m_WeaponRecycleMonitor == null)
		{
			m_WeaponRecycleMonitor = GetComponent<WeaponRecycleMonitor>();
		}
		if (m_WeaponRecycleMonitor != null)
		{
			m_WeaponRecycleMonitor.UpdateLogic();
		}
	}

	public void OnDestroy()
	{
		if (weaponArray == null)
		{
			return;
		}
		for (int i = 0; i < weaponArray.Length; i++)
		{
			Weapon weapon = weaponArray[i];
			if (weapon != null)
			{
				weapon.RemoveOwnerChangedCallback(this);
			}
		}
	}

	public void SetRigidBodiesToKinematic(bool isKinematic)
	{
		foreach (Rigidbody weaponRigidbody in WeaponRigidbodies)
		{
			weaponRigidbody.isKinematic = isKinematic;
		}
	}

	public void SetRgbKinematicAtRecyclePos(bool isKinematic)
	{
		if (rigidbodiesSetKinematicAtRecyclePosition == null || rigidbodiesSetKinematicAtRecyclePosition.Length == 0)
		{
			return;
		}
		Rigidbody[] array = rigidbodiesSetKinematicAtRecyclePosition;
		foreach (Rigidbody rigidbody in array)
		{
			if (rigidbody != null)
			{
				rigidbody.isKinematic = isKinematic;
			}
		}
	}

	private void ForceCharactersToUngrab()
	{
		List<MainController> list = m_GrabbingChars.Select((KeyValuePair<MainController, SideState> character) => character.Key).ToList();
		if (list.Count > 0)
		{
			foreach (MainController item in list)
			{
				item.ForceUngrabAll();
			}
		}
		if (m_WeaponController.WeaponOwner != null)
		{
			m_WeaponController.WeaponOwner.GetComponent<MainController>().ForceUngrabAll();
		}
	}

	public void Recycle(Vector3 pos)
	{
		if (weaponArray != null)
		{
			for (int i = 0; i < weaponArray.Length; i++)
			{
				Weapon weapon = weaponArray[i];
				if (weapon != null)
				{
					weapon.DetachWeaponExternal();
					if (weapon.Owner != null)
					{
						PhysicCharacterController component = weapon.Owner.GetComponent<PhysicCharacterController>();
						component.CharacterDropWeapon();
					}
				}
			}
		}
		ForceCharactersToUngrab();
		WeaponController component2 = GetComponent<WeaponController>();
		if (component2 != null)
		{
			component2.SetPosition(pos);
			component2.SetRotation(Quaternion.identity);
		}
		SetRigidBodiesToKinematic(isKinematic: true);
		SetRgbKinematicAtRecyclePos(isKinematic: true);
	}

	void Weapon.IOwnerChangedCallback.OnOwnerChanged(GameObject owner)
	{
		int num = 0;
		for (int i = 0; i < weaponArray.Length; i++)
		{
			Weapon weapon = weaponArray[i];
			if (!(weapon != null) || !(weapon.Owner != null))
			{
				continue;
			}
			MainController component = weapon.Owner.GetComponent<MainController>();
			if (component != null)
			{
				num = component.index;
				if (num > 0)
				{
					break;
				}
			}
		}
		ownerIndex = num;
	}
}
