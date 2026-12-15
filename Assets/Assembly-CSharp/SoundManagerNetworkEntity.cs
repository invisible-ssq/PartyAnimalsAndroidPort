using Network;

public class SoundManagerNetworkEntity : BaseNetworkEntityWithoutState
{
	protected override void Awake()
	{
		if (BoltNetwork.isServer)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.isDisabled = true;
		}
	}
}
