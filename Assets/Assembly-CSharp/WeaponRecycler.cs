using UnityEngine;

public class WeaponRecycler : MonoBehaviour
{
	public bool instantRecycle;

	private void OnTriggerEnter(Collider other)
	{
		if (other.attachedRigidbody == null || other.attachedRigidbody.isKinematic)
		{
			return;
		}
		GameObject gameObject = other.gameObject;
		if (gameObject.layer != LayerMask.NameToLayer("Weapon"))
		{
			return;
		}
		WeaponRecycleMonitor weaponRecycleMonitor = gameObject.GetComponent<WeaponRecycleMonitor>();
		if (weaponRecycleMonitor == null)
		{
			weaponRecycleMonitor = gameObject.GetComponentInParent<WeaponRecycleMonitor>();
		}
		if (!(weaponRecycleMonitor != null))
		{
			return;
		}
		WeaponState component = weaponRecycleMonitor.GetComponent<WeaponState>();
		if (!component.isInUse)
		{
			return;
		}
		if (instantRecycle)
		{
			if (!weaponRecycleMonitor.waitingToRecycle)
			{
				weaponRecycleMonitor.recycleManager?.RecycleWeapon();
			}
		}
		else
		{
			weaponRecycleMonitor.colliderInHarvester++;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		GameObject gameObject = other.gameObject;
		if (gameObject.layer == LayerMask.NameToLayer("Weapon") && !instantRecycle)
		{
			WeaponRecycleMonitor weaponRecycleMonitor = gameObject.GetComponent<WeaponRecycleMonitor>();
			if (weaponRecycleMonitor == null)
			{
				weaponRecycleMonitor = gameObject.GetComponentInParent<WeaponRecycleMonitor>();
			}
			if (weaponRecycleMonitor != null)
			{
				weaponRecycleMonitor.colliderInHarvester--;
			}
		}
	}
}
