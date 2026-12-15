using System.Collections.Generic;
using Character;
using Replay;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LsRoundBasedController : LSGameControllerRoot
{
	private int m_MaxGameRounds;

	private MainController m_WinnerMainController;

	public PoisonSpawner poisonSpawner { get; set; }

	public new static LsRoundBasedController singleton => SingletonMonoBehaviour<BaseGameController>.m_Singleton as LsRoundBasedController;

	protected override string m_GameTimeConfigKey => "RoundBaseRoundTime";

	protected override void Awake()
	{
		base.Awake();
		m_MaxGameRounds = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("MaxGameRounds", 3);
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			switch (SceneManager.GetActiveScene().name)
			{
			case "Ichiban":
			{
				GameObject gameObject3 = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransform("Poison", "PoisonSpawner", Vector3.zero, Quaternion.identity);
				break;
			}
			case "RedOctober":
			{
				GameObject gameObject2 = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransform("OceanHeightController", "OceanHeightController", Vector3.zero, Quaternion.identity);
				gameObject2 = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransform("RedOctLosingPowerFastArea", "RedOctLosingPowerFastArea", Vector3.zero, Quaternion.identity);
				break;
			}
			case "BrokenArrow":
			{
				GameObject gameObject = new GameObject("FrozenController", typeof(FrozenController));
				break;
			}
			}
		}
	}

	protected override void Update()
	{
		base.Update();
		if (m_IsDisabled || base.isSleeping)
		{
			return;
		}
		if (m_AboutToDestroyMainControllerSet.Count > 0)
		{
			foreach (MainController mainController in m_AboutToDestroyMainControllerSet)
			{
				AddJob(m_DeadPlayerDisappearTime, delegate
				{
					MakeDeadPlayerDisappear(mainController);
					AddJob(2f, delegate
					{
						mainController.gamerInfo.isMarkToDestroy = true;
					});
				});
			}
			m_AboutToDestroyMainControllerSet.Clear();
		}
		if ((SingletonMonoBehaviour<StaticGameInfo>.singleton.trainAgentType != 0 && SingletonMonoBehaviour<StaticGameInfo>.singleton.trainAgentType != StaticGameInfo.TrainAgentType.InferenceOnly) || m_DeadPlayerListInLastFrame.Count <= 0)
		{
			return;
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count == 0)
		{
			RestartGame();
		}
		else if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			List<MainController> alivePlayerList = GetAlivePlayerList();
			if (alivePlayerList.Count == 0)
			{
				m_WinnerMainController = m_DeadPlayerListInLastFrame[m_DeadPlayerListInLastFrame.Count - 1];
			}
			else
			{
				bool flag = true;
				string teamName = alivePlayerList[0].teamName;
				for (int i = 1; i < alivePlayerList.Count; i++)
				{
					if (alivePlayerList[i].teamName != teamName)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					m_WinnerMainController = alivePlayerList[0];
				}
			}
			if (m_WinnerMainController != null)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(m_WinnerMainController.teamIndex, 1);
				SingletonMonoBehaviour<TeamScoreManager>.singleton.ResortAllScore();
				SingletonMonoBehaviour<GameStateManager>.singleton.EndRound();
				AddJob(2.5f, delegate
				{
					m_WinnerMainController.score++;
				});
				IsThereAWinner();
			}
		}
		m_DeadPlayerListInLastFrame.Clear();
	}

	protected override void GameTimeCountingDownFinished()
	{
		base.GameTimeCountingDownFinished();
		SingletonMonoBehaviour<GameStateManager>.singleton.EndRound();
		IsThereAWinner();
	}

	protected override void OnTelesportCharactersImpl()
	{
		base.OnTelesportCharactersImpl();
		PrepareForNewRound();
	}

	private void IsThereAWinner()
	{
		ScoreData scoreData = new ScoreData();
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null && SingletonMonoBehaviour<TeamScoreManager>.singleton.sortedScoreData.Count > 0)
		{
			scoreData = SingletonMonoBehaviour<TeamScoreManager>.singleton.sortedScoreData[0];
		}
		if (scoreData.score < m_MaxGameRounds)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.InvokeRoundBeginCdCallbacks();
			AddJob(base.m_RoundBeginCdTime, delegate
			{
				PrepareForNewRound();
				SingletonMonoBehaviour<GameStateManager>.singleton.StartRound();
				m_CountingForEnableManipulateCharacter = true;
				m_CurrentTimeForEnableManipulateCharacter = 0f;
				m_DisableManipulateCharacterDuration = 2.55f;
				base.isWaitForGoToManipulateCharacter = true;
			});
		}
		else
		{
			base.winnerTeamIndex = scoreData.teamIndex;
			RestartGame();
		}
	}

	protected virtual void PrepareForNewRound()
	{
		DestroryDebuffBox(isFakeDestroy: false);
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			if (mainController.isInGame)
			{
				mainController.maxPowerMultiByDrinkDuration = 0f;
				if (!mainController.isAboutToDestroy)
				{
					mainController.isPlaying = true;
					AllocatePlayersPosition(mainController);
					mainController.ForceUngrabAll();
					mainController.ComeBackToLife();
				}
			}
		}
		m_WinnerMainController = null;
		SingletonMonoBehaviour<ReplayManager>.singleton.MarkReplayStartPoint(1);
		AddBuffToPlayer();
	}

	protected override void OnCharacterJoined(MainController mainController)
	{
	}
}
