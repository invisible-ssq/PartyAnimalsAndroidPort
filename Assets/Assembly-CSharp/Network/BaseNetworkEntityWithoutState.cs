using UnityEngine;

namespace Network;

public class BaseNetworkEntityWithoutState : MonoBehaviour
{
	protected virtual void Awake()
	{
		if (BoltNetwork.isRunning)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType == StaticGameInfo.ApplicationType.Client && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
			{
				Object.Destroy(this);
			}
		}
		else
		{
			Object.Destroy(this);
		}
	}
}
