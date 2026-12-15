using System.Collections.Generic;
using Recreate.Scripts.Network.Entities;

public class DetachedPrimitiveTypeNetworkEntityManager : AutoCreateSingleton<DetachedPrimitiveTypeNetworkEntityManager>
{
	private HashSet<DetachedPrimitiveTypeNetworkEntity> m_AllDetachedPrimitiveTypeNetworkEntities = new HashSet<DetachedPrimitiveTypeNetworkEntity>();

	public void FixedUpdate()
	{
		foreach (DetachedPrimitiveTypeNetworkEntity allDetachedPrimitiveTypeNetworkEntity in m_AllDetachedPrimitiveTypeNetworkEntities)
		{
			allDetachedPrimitiveTypeNetworkEntity.FixedUpdateLogic();
		}
	}

	public void AddDetachedWeaponNetworkEntity(DetachedPrimitiveTypeNetworkEntity detachedPrimitiveTypeNetworkEntity)
	{
		m_AllDetachedPrimitiveTypeNetworkEntities.Add(detachedPrimitiveTypeNetworkEntity);
	}

	public void RemoveDetachedWeaponNetworkEntity(DetachedPrimitiveTypeNetworkEntity detachedPrimitiveTypeNetworkEntity)
	{
		m_AllDetachedPrimitiveTypeNetworkEntities.Remove(detachedPrimitiveTypeNetworkEntity);
	}
}
