using System.Collections.Generic;
using Recreate.Scripts.Network.Entities;

public class DetachedWeaponNetworkEntityManager : AutoCreateSingleton<DetachedWeaponNetworkEntityManager>
{
	private HashSet<DetachedWeaponNetworkEntity> m_AllDetachedWeaponNetworkEntities = new HashSet<DetachedWeaponNetworkEntity>();

	public void FixedUpdate()
	{
		if (!(SingletonMonoBehaviour<StaticGameInfo>.singleton != null) || !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		foreach (DetachedWeaponNetworkEntity allDetachedWeaponNetworkEntity in m_AllDetachedWeaponNetworkEntities)
		{
			allDetachedWeaponNetworkEntity.FixedUpdateClientLogic();
		}
	}

	public void AddDetachedWeaponNetworkEntity(DetachedWeaponNetworkEntity detachedWeaponNetworkEntity)
	{
		m_AllDetachedWeaponNetworkEntities.Add(detachedWeaponNetworkEntity);
	}

	public void RemoveDetachedWeaponNetworkEntity(DetachedWeaponNetworkEntity detachedWeaponNetworkEntity)
	{
		m_AllDetachedWeaponNetworkEntities.Remove(detachedWeaponNetworkEntity);
	}
}
