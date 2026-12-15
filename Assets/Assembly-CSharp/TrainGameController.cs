public class TrainGameController : CaptureFlagGameController
{
	protected override string m_GameTimeConfigKey => "SteamTrainGameDuration";

	protected override void Start()
	{
		base.Start();
		SteamTrainConfig steamTrainConfig = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig as SteamTrainConfig;
		m_CharacterRespawnInterval = steamTrainConfig.characterRespawnInterval;
	}

	protected override void GameTimeCountingDownFinished()
	{
		base.GameTimeCountingDownFinished();
		int teamScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1);
		int teamScore2 = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2);
		if (teamScore > teamScore2)
		{
			TeamWin(1);
		}
		else if (teamScore == teamScore2)
		{
			TeamWin(0);
		}
		else
		{
			TeamWin(2);
		}
	}

	private void TeamWin(int teamIndex)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && !base.isSleeping)
		{
			base.winnerTeamIndex = teamIndex;
			RestartGame();
		}
	}
}
