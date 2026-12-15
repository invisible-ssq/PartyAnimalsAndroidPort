using System.Collections.Generic;
using Character;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScrambleGameController : BaseGameController
{
	private bool m_GameIsOver;

	public ScrambleTurnInPoint turnInPoint1;

	public ScrambleTurnInPoint turnInPoint2;

	protected bool isScoreAdded;

	private List<ShoppingBag> m_ToRecycle = new List<ShoppingBag>();

	public float respawnCubesCd = 1f;

	private int m_MaxScore = 100;

	public float respawnTime = 10f;

	public new static ScrambleGameController singleton => SingletonMonoBehaviour<BaseGameController>.m_Singleton as ScrambleGameController;

	public float tickingInterval { get; private set; }

	public float m_tickTimer
	{
		get
		{
			if (tickingInterval + respawnCubesCd == 0f)
			{
				return 0f;
			}
			return Mathf.Min(tickingInterval, base.gameTimePassed % (tickingInterval + respawnCubesCd));
		}
	}

	public float m_waitTimer
	{
		get
		{
			if (tickingInterval + respawnCubesCd == 0f)
			{
				return 0f;
			}
			return Mathf.Max(0f, base.gameTimePassed % (tickingInterval + respawnCubesCd) - tickingInterval);
		}
	}

	protected override void Start()
	{
		base.Start();
		string text = SceneManager.GetActiveScene().name;
		tickingInterval = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("TickingInterval", 60f);
		string text2 = text + "_RespawnShoppingBagCd";
		if (SingletonMonoBehaviour<ConfigDataManager>.singleton.IsKeyContained(text2))
		{
			respawnCubesCd = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig(text2, 1f);
		}
		text2 = text + "_RespawnCharacterCd";
		if (SingletonMonoBehaviour<ConfigDataManager>.singleton.IsKeyContained(text2))
		{
			respawnTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig(text2, 10f);
		}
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

	protected virtual void FixedUpdate()
	{
		if (m_IsDisabled || base.isSleeping || (turnInPoint1 == null && turnInPoint2 == null) || m_tickTimer != tickingInterval)
		{
			return;
		}
		if (!isScoreAdded)
		{
			if (turnInPoint1 != null && turnInPoint1.cubes.Count > 0)
			{
				foreach (ShoppingBag cube in turnInPoint1.cubes)
				{
					MainController lastGrabedCharacter = cube.GetLastGrabedCharacter(1);
					if (lastGrabedCharacter != null)
					{
						lastGrabedCharacter.score += cube.point;
					}
					int teamScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1);
					int scoreOffset = Mathf.Min(cube.point, m_MaxScore - teamScore);
					SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(1, scoreOffset);
					m_ToRecycle.Add(cube);
				}
				if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) >= m_MaxScore)
				{
					TeamWin(1);
				}
			}
			if (turnInPoint2 != null && turnInPoint2.cubes.Count > 0)
			{
				foreach (ShoppingBag cube2 in turnInPoint2.cubes)
				{
					MainController lastGrabedCharacter2 = cube2.GetLastGrabedCharacter(2);
					if (lastGrabedCharacter2 != null)
					{
						lastGrabedCharacter2.score += cube2.point;
					}
					int teamScore2 = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2);
					int scoreOffset2 = Mathf.Min(cube2.point, m_MaxScore - teamScore2);
					SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(2, scoreOffset2);
					m_ToRecycle.Add(cube2);
				}
				if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2) >= m_MaxScore)
				{
					TeamWin(2);
				}
			}
			isScoreAdded = true;
		}
		if (Mathf.Abs(m_waitTimer - respawnCubesCd * 0.15f) < Time.deltaTime)
		{
			foreach (ShoppingBag item in m_ToRecycle)
			{
				Rigidbody[] componentsInChildren = item.GetComponentsInChildren<Rigidbody>();
				foreach (Rigidbody rigidbody in componentsInChildren)
				{
					rigidbody.isKinematic = true;
				}
				item.ResetShoppingBagPosTo(new Vector3(-50f, 0f, 0f));
			}
		}
		if (!(Mathf.Abs(m_waitTimer - respawnCubesCd) < Time.deltaTime))
		{
			return;
		}
		foreach (ShoppingBag item2 in m_ToRecycle)
		{
			Rigidbody[] componentsInChildren2 = item2.GetComponentsInChildren<Rigidbody>();
			foreach (Rigidbody rigidbody2 in componentsInChildren2)
			{
				rigidbody2.isKinematic = false;
			}
			item2.ResetShoppingBagPosTo(item2.respawnPosition);
		}
		isScoreAdded = false;
		m_ToRecycle.Clear();
	}

	public void TeamWin(int teamIndex)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && !base.isSleeping)
		{
			base.winnerTeamIndex = teamIndex;
			RestartGame();
		}
	}

	public override void OnAllAdditiveSceneLoaded()
	{
		base.OnAllAdditiveSceneLoaded();
		ScrambleTurnInPoint[] array = Object.FindObjectsOfType<ScrambleTurnInPoint>();
		foreach (ScrambleTurnInPoint scrambleTurnInPoint in array)
		{
			if (scrambleTurnInPoint.team == 1)
			{
				turnInPoint1 = scrambleTurnInPoint;
			}
			else if (scrambleTurnInPoint.team == 2)
			{
				turnInPoint2 = scrambleTurnInPoint;
			}
		}
	}
}
