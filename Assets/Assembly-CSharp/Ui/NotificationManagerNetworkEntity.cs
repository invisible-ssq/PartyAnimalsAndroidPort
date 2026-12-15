using Network;

namespace Ui;

public class NotificationManagerNetworkEntity : BaseNetworkEntityWithoutState
{
	protected override void Awake()
	{
		if (BoltNetwork.isServer)
		{
			SingletonMonoBehaviour<NotificationManager>.singleton.isDisabled = true;
		}
	}
}
