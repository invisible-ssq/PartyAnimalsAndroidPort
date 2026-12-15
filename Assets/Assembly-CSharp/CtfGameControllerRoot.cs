using System.Collections;
using Character;
using UnityEngine;

public class CtfGameControllerRoot : BaseGameController, TeamScoreManager.ITeamScoreChangedCallbacks
{
	public enum Team
	{
		Unknown,
		Team1,
		Team2
	}

	public GameObject duckPrefab;

	public int numRounds = 2;

	protected bool m_GameShouldEnd = false;

	protected Team m_TeamTurnedInFlagLastFrame = Team.Unknown;

	protected int m_FlagTurnedInForT1;

	protected int m_FlagTurnedInForT2;

	public GameObject Team1_ResPos;

	public GameObject Team2_ResPos;

	public new static CtfGameControllerRoot singleton => SingletonMonoBehaviour<BaseGameController>.m_Singleton as CtfGameControllerRoot;

	protected override void Awake()
	{
		base.Awake();
		numRounds = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("CtfRoundsNum", 2);
	}

	protected override void Start()
	{
		base.Start();
		SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScoreChangedCallbacks(this);
	}

	protected override void OnDestroy()
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Clear();
		}
		base.OnDestroy();
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.RemoveTeamScoreChangedCallbacks(this);
		}
	}

	public override Vector3 AllocatePlayersPosition(MainController mainController)
	{
		Vector3 vector = Vector3.zero;
		if (mainController != null)
		{
			vector = GetRespawnPosition(mainController);
			vector.y = mainController.transform.position.y;
			mainController.ResetPosition(vector);
		}
		return vector;
	}

	protected override void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient || base.isSleeping)
		{
			return;
		}
		base.Update();
		if (m_DeadPlayerListInLastFrame.Count <= 0)
		{
			return;
		}
		foreach (MainController mainController in m_DeadPlayerListInLastFrame)
		{
			AddJob(10f, delegate
			{
				mainController.ResetPosition(GetRespawnPosition(mainController));
				mainController.ComeBackToLife();
			});
		}
		m_DeadPlayerListInLastFrame.Clear();
	}

	public void FlagTurnedIn(int team)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && !base.isSleeping)
		{
			m_TeamTurnedInFlagLastFrame = (Team)team;
		}
	}

	public virtual IEnumerator StartNewRound()
	{
		yield return null;
	}

	protected Vector3 GetRespawnPosition(MainController controller)
	{
		return Vector3.zero;
	}

	protected virtual void OnCharacterScoreChangedImpl(int newScore)
	{
		if (newScore < GetScoreToWin())
		{
			return;
		}
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(mainController.teamIndex) == newScore)
			{
				base.winnerTeamIndex = mainController.teamIndex;
				break;
			}
		}
	}

	protected virtual int GetScoreToWin()
	{
		return 1;
	}

	void TeamScoreManager.ITeamScoreChangedCallbacks.OnTeamScoreChangedCallback(int teamIndex, int score)
	{
		OnCharacterScoreChangedImpl(score);
	}
}
