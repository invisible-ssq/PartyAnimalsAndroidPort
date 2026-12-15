using System.Collections;
using Character;

public class IchibanVarGameController : BaseGameController, MainController.IDeathNumberChangedCallback
{
	protected bool m_GameShouldEnd = false;

	public float tickingInterval = 1f;

	public int tickingScore = 1;

	public float scoreToWin = 100f;

	public float respawnTime = 15f;

	private IEnumerator m_RestartGame;

	private int m_TeamIndexWithHightestScore;

	public new static IchibanVarGameController singleton => SingletonMonoBehaviour<BaseGameController>.m_Singleton as IchibanVarGameController;

	protected override void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.DeathMatchSolo)
		{
			scoreToWin = 20f;
		}
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		base.gameTimeDefault = 900f;
	}

	protected override void OnCharacterAddedImpl(MainController mainController)
	{
		base.OnCharacterAddedImpl(mainController);
		mainController.AddDeathNumberChangedCallback(this);
	}

	protected override void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient || base.isSleeping)
		{
			return;
		}
		base.Update();
		if (m_DeadPlayerListInLastFrame.Count > 0)
		{
			foreach (MainController mainController in m_DeadPlayerListInLastFrame)
			{
				AddJob(respawnTime, delegate
				{
					AllocatePlayersPosition(mainController);
					mainController.ComeBackToLife();
				});
			}
			m_DeadPlayerListInLastFrame.Clear();
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && base.gameTimePassed >= base.gameTimeDefault)
		{
			ForceEndGame();
		}
	}

	protected override void GameTimeCountingDownFinished()
	{
		base.GameTimeCountingDownFinished();
		base.winnerTeamIndex = m_TeamIndexWithHightestScore;
		RestartGame();
	}

	void MainController.IDeathNumberChangedCallback.OnDeathNumberChanged(MainController mainController, int oriDeathNumber, int newDeathNumber)
	{
		if (base.winnerTeamIndex == 0 && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			int num = newDeathNumber - oriDeathNumber;
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(mainController.teamIndex, -1 * num);
		}
	}
}
