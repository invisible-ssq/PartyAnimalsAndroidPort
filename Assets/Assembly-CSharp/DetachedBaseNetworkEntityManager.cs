using System.Collections.Generic;
using Recreate.Scripts.Network.Entities;

public class DetachedBaseNetworkEntityManager : AutoCreateSingleton<DetachedBaseNetworkEntityManager>
{
	private HashSet<DetachedBaseNetworkEntity> m_AllDetachedBaseNetworkEntity = new HashSet<DetachedBaseNetworkEntity>();

	public void Update()
	{
		if (!(SingletonMonoBehaviour<StaticGameInfo>.singleton != null) || !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		foreach (DetachedBaseNetworkEntity item in m_AllDetachedBaseNetworkEntity)
		{
			item.UpdateClientLogic();
		}
	}

	public void AddDetachedBaseNetworkEntity(DetachedBaseNetworkEntity detachedBaseNetworkEntity)
	{
		m_AllDetachedBaseNetworkEntity.Add(detachedBaseNetworkEntity);
	}

	public void RemoveDetachedBaseNetworkEntity(DetachedBaseNetworkEntity detachedBaseNetworkEntity)
	{
		m_AllDetachedBaseNetworkEntity.Remove(detachedBaseNetworkEntity);
	}
}
