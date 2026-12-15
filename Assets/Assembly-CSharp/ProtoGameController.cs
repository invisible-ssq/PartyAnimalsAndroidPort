using Character;

public class ProtoGameController : BaseGameController
{
	private bool m_GameIsOver;

	public int scoreToWin;

	public float respawnTime = 10f;

	public bool characterInvincible;

	public new static ProtoGameController singleton => SingletonMonoBehaviour<BaseGameController>.m_Singleton as ProtoGameController;

	protected override void Update()
	{
		base.Update();
		if (m_IsDisabled || base.isSleeping || m_DeadPlayerListInLastFrame.Count <= 0)
		{
			return;
		}
		foreach (MainController mainController in m_DeadPlayerListInLastFrame)
		{
			AddJob(m_DeadPlayerDisappearTime, delegate
			{
				MakeDeadPlayerDisappear(mainController);
			});
			AddJob(respawnTime, delegate
			{
				if (mainController.isAboutToDestroy)
				{
					mainController.gamerInfo.isMarkToDestroy = true;
				}
				else
				{
					ReviveCharacter(mainController);
				}
			});
		}
		m_DeadPlayerListInLastFrame.Clear();
	}

	protected override void GameTimeCountingDownFinished()
	{
		base.GameTimeCountingDownFinished();
		TeamWin(SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamIndexWithMaxScore());
	}

	public void TeamWin(int teamIndex)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && !base.isSleeping)
		{
			base.winnerTeamIndex = teamIndex;
			RestartGame();
		}
	}

	public void AddScoreToPlayer(MainController mainController, int score)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			mainController.score += score;
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(mainController.teamIndex, score);
			if (mainController.score >= scoreToWin)
			{
				TeamWin(mainController.teamIndex);
			}
		}
	}

	public void AddScoreToTeam(int teamIndex, int score)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(teamIndex, score);
			if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(teamIndex) >= scoreToWin)
			{
				TeamWin(teamIndex);
			}
		}
	}

	protected override void OnCharacterAddedImpl(MainController mainController)
	{
		base.OnCharacterAddedImpl(mainController);
		mainController.SetInvincible(InvincibleState.ForceInvincible, characterInvincible);
	}
}
