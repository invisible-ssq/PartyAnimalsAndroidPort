using UnityEngine;

namespace Network;

public class NetworkDefaultSceneLoader : MonoBehaviour, NetworkInfoManager.INetworkTypeChangedCallbacks
{
	private void Start()
	{
		if (BoltNetwork.isServer)
		{
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType != 0)
			{
				LoadSceneByNetworkType(SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType);
			}
			else
			{
				SingletonMonoBehaviour<NetworkInfoManager>.singleton.AddNetworkTypeChangeCallback(this);
			}
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.RemoveNetworkTypeChangeCallback(this);
		}
	}

	private void LoadSceneByNetworkType(NetworkInfoManager.NetworkType networkType)
	{
		switch (networkType)
		{
		case NetworkInfoManager.NetworkType.MatchMode:
			HelperUtil.BoltLoadScene("VoteScene");
			break;
		case NetworkInfoManager.NetworkType.RoomMode:
			SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = "RoomScene";
			ServerManager.singleton.DestroyDisconnectedGamers();
			HelperUtil.BoltLoadScene("RoomScene");
			break;
		}
	}

	void NetworkInfoManager.INetworkTypeChangedCallbacks.OnNetworkTypeChanged(NetworkInfoManager.NetworkType networkType)
	{
		LoadSceneByNetworkType(networkType);
	}
}
