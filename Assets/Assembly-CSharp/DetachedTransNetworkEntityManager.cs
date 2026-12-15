using System.Collections.Generic;
using Recreate.Scripts.Network.Entities;

public class DetachedTransNetworkEntityManager : AutoCreateSingleton<DetachedTransNetworkEntityManager>
{
	private HashSet<DetachedTransNetworkEntity> m_AllDetachedTransNetworkEntities = new HashSet<DetachedTransNetworkEntity>();

	public void FixedUpdateServerLogic()
	{
		foreach (DetachedTransNetworkEntity allDetachedTransNetworkEntity in m_AllDetachedTransNetworkEntities)
		{
			allDetachedTransNetworkEntity.FixedUpdateServerLogic();
		}
	}

	public void FixedUpdateClientLogic()
	{
		foreach (DetachedTransNetworkEntity allDetachedTransNetworkEntity in m_AllDetachedTransNetworkEntities)
		{
			allDetachedTransNetworkEntity.FixedUpdateClientLogic();
		}
	}

	public void AddTransNetworkEntityEntity(DetachedTransNetworkEntity detachedTransNetworkEntity)
	{
		m_AllDetachedTransNetworkEntities.Add(detachedTransNetworkEntity);
	}

	public void RemoveTransNetworkEntity(DetachedTransNetworkEntity detachedTransNetworkEntity)
	{
		m_AllDetachedTransNetworkEntities.Remove(detachedTransNetworkEntity);
	}
}
