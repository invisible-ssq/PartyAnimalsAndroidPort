using System.Collections.Generic;

public class BaseRecycleMonitorNetworkEntityManager : AutoCreateSingleton<BaseRecycleMonitorNetworkEntityManager>
{
	private HashSet<BaseRecycleMonitorNetworkEntity> m_AllBaseRecycleMonitorNetworkEntities = new HashSet<BaseRecycleMonitorNetworkEntity>();

	public void Update()
	{
		if (!(SingletonMonoBehaviour<StaticGameInfo>.singleton != null) || !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		foreach (BaseRecycleMonitorNetworkEntity allBaseRecycleMonitorNetworkEntity in m_AllBaseRecycleMonitorNetworkEntities)
		{
			allBaseRecycleMonitorNetworkEntity.UpdateClientLogic();
		}
	}

	public void AddBaseRecycleMonitorNetworkEntity(BaseRecycleMonitorNetworkEntity baseRecycleMonitorNetworkEntity)
	{
		m_AllBaseRecycleMonitorNetworkEntities.Add(baseRecycleMonitorNetworkEntity);
	}

	public void RemoveBaseRecycleMonitorNetworkEntity(BaseRecycleMonitorNetworkEntity baseRecycleMonitorNetworkEntity)
	{
		m_AllBaseRecycleMonitorNetworkEntities.Remove(baseRecycleMonitorNetworkEntity);
	}
}
