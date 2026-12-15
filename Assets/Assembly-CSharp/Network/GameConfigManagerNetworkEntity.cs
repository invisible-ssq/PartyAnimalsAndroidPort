using Bolt;

namespace Network;

public class GameConfigManagerNetworkEntity : BaseNetworkEntity<IGameConfigState>
{
	public override void Attached()
	{
		base.Attached();
		IGameConfigState gameConfigState = base.state;
		if (BoltNetwork.isServer)
		{
			base.entity.TakeControl();
			base.state.modeForCtf = SingletonMonoBehaviour<GameConfigManager>.singleton.modeForCtf;
		}
		else if (BoltNetwork.isClient)
		{
			base.state.AddCallback("modeForCtf", OnModeForCtfChanged);
		}
	}

	private void OnModeForCtfChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGameConfigState gameConfigState = (IGameConfigState)state;
		SingletonMonoBehaviour<GameConfigManager>.singleton.modeForCtf = gameConfigState.modeForCtf;
	}
}
