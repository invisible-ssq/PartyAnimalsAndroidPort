using Network;
using UnityEngine;

public class OtherGamerInfoManagerNetworkEntity : MonoBehaviour, IEventHandler<ClientEventId>, ClientManager.IDisconnectedCallbacks
{
	private void Start()
	{
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	private void OnDestroy()
	{
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId eventId, EventParamTemplate eventTemplate)
	{
		if (eventId == ClientEventId.ReadyToStartGame)
		{
			SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.BackUpAiPortraitsInfo();
		}
	}

	void ClientManager.IDisconnectedCallbacks.OnDisconnected(StatusCode statusCode)
	{
		if (statusCode != StatusCode.MigrateServer_Server)
		{
			SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.ClearBackUpAiPortraitInfo();
		}
	}
}
