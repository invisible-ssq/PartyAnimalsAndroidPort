using Network;

public class BoneTransformUpdaterSyncModeSetter : StaticGameInfo.IApplicationTypeChangedCallback, ClientManager.IConnectionStatesCallback, ClientManager.IDisconnectedCallbacks
{
	public BoneTransformUpdaterSyncModeSetter()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddApplicationTypeChangedCallback(this);
	}

	private void TrySetSyncMode()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType == StaticGameInfo.ApplicationType.Server)
		{
			BoneTransUpdaterContainer.syncMode = BoneTransUpdaterContainer.SyncMode.Server;
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType == StaticGameInfo.ApplicationType.Client)
		{
			BoneTransUpdaterContainer.syncMode = (SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected ? BoneTransUpdaterContainer.SyncMode.Client : BoneTransUpdaterContainer.SyncMode.LocalGame);
			ClientManager.singleton.AddConnectionStatesCallback(this);
			ClientManager.singleton.AddDisconnectedCallback(this);
		}
	}

	void StaticGameInfo.IApplicationTypeChangedCallback.OnApplicationTypeChanged(StaticGameInfo.ApplicationType applicationType)
	{
		TrySetSyncMode();
	}

	void ClientManager.IConnectionStatesCallback.OnConnectSucceeded()
	{
		TrySetSyncMode();
	}

	void ClientManager.IConnectionStatesCallback.OnConnectFailed()
	{
	}

	void ClientManager.IDisconnectedCallbacks.OnDisconnected(StatusCode statusCode)
	{
		TrySetSyncMode();
	}
}
