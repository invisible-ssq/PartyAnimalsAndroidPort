namespace Network;

public class GameStateManagerNetworkEntity : BaseNetworkEntity<IGamePhaseState>
{
	private void Update()
	{
		if (!(SingletonMonoBehaviour<GameStateManager>.singleton == null) && m_IsAttached)
		{
			if (BoltNetwork.isServer)
			{
				base.state.GameState = (int)SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState;
				base.state.RoundState = (int)SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState;
				base.state.currentRoundIndex = SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundIndex;
			}
			else if (BoltNetwork.isClient)
			{
				SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = (GameStateManager.GameState)base.state.GameState;
				SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState = (GameStateManager.RoundState)base.state.RoundState;
				SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundIndex = base.state.currentRoundIndex;
			}
		}
	}

	public override void Attached()
	{
		base.Attached();
		if (BoltNetwork.isServer)
		{
			base.entity.TakeControl();
		}
	}
}
