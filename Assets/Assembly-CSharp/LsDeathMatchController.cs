using Character;

public class LsDeathMatchController : LSGameControllerRoot
{
	private int m_ReviveSeconds;

	public new static LsDeathMatchController singleton => SingletonMonoBehaviour<BaseGameController>.m_Singleton as LsDeathMatchController;

	protected override string m_GameTimeConfigKey => "DeathMatchMaxGameTime";

	protected override void Awake()
	{
		base.Awake();
		m_ReviveSeconds = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("ReviveSecondsForLastStand", 5);
	}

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
			AddJob(m_ReviveSeconds, delegate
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
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count == 0)
		{
			RestartGame();
		}
		m_DeadPlayerListInLastFrame.Clear();
	}

	protected override void OnCharacterAddedImpl(MainController mainController)
	{
		base.OnCharacterAddedImpl(mainController);
		mainController.AddKillNumberChangedCallback(this);
		mainController.AddDeathNumberChangedCallback(this);
	}

	protected override void OnCharacterKillNumberChangedImpl(MainController mainController, int offset)
	{
		base.OnCharacterKillNumberChangedImpl(mainController, offset);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.DeathMatchSolo || SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.DeathMatchTeamMode)
		{
			mainController.score += offset;
			int num = SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(mainController.teamIndex, offset);
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.DeathMatchTeamMode && num >= 100)
			{
				EndGame();
			}
		}
	}

	protected override void GameTimeCountingDownFinished()
	{
		base.GameTimeCountingDownFinished();
		EndGame();
	}

	private void EndGame()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Team && SingletonMonoBehaviour<TeamScoreManager>.singleton.sortedScoreData[0].score == SingletonMonoBehaviour<TeamScoreManager>.singleton.sortedScoreData[1].score)
		{
			base.winnerTeamIndex = 0;
		}
		else
		{
			base.winnerTeamIndex = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamIndexWithMaxScore();
		}
		RestartGame();
	}
}
