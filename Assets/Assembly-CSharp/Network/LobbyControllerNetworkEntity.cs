using UnityEngine;

namespace Network;

public class LobbyControllerNetworkEntity : BaseNetworkEntityWithoutState
{
	protected override void Awake()
	{
		base.Awake();
		if (BoltNetwork.isServer)
		{
			LobbyController component = GetComponent<LobbyController>();
			Object.Destroy(component);
			Object.Destroy(this);
		}
	}
}
