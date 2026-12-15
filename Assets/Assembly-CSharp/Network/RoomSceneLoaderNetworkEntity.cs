using UnityEngine;

namespace Network;

public class RoomSceneLoaderNetworkEntity : BaseNetworkEntityWithoutState
{
	protected override void Awake()
	{
		base.Awake();
		if (BoltNetwork.isRunning)
		{
			RoomSceneLoader component = base.gameObject.GetComponent<RoomSceneLoader>();
			component.updateAccountState = false;
		}
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<WaitingSceneManager>.singleton != null)
		{
			SingletonMonoBehaviour<WaitingSceneManager>.singleton.gameObject.AddComponent<WaitingSceneManagerNetworkEntity>();
		}
		else
		{
			Debug.Log("[RoomSceneLoaderNetworkEntity] Start WaitingSceneManager is null");
		}
		if (BoltNetwork.isServer)
		{
			BoltNetwork.Instantiate(BoltPrefabs.RoomInfoManagerNetworkEntity);
		}
	}
}
