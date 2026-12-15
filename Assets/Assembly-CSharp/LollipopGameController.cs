using System.Collections.Generic;
using Character;
using UnityEngine;

public class LollipopGameController : CaptureFlagGameController
{
	private const int kMaxScore = 100;

	private float m_TotalTimeElapsedInReplay = 0f;

	private ScrambleTurnInPoint m_TurnInPoint1;

	private ScrambleTurnInPoint m_TurnInPoint2;

	private bool m_IsScoreAdded;

	private Dictionary<ShoppingBag, RecycleData> m_ToRecycle = new Dictionary<ShoppingBag, RecycleData>();

	private HashSet<ShoppingBag> m_MarkToRemove = new HashSet<ShoppingBag>();

	private const float kScoreBagStayTimeBeforeToRecyclePoint = 1f;

	public new static LollipopGameController singleton => SingletonMonoBehaviour<BaseGameController>.m_Singleton as LollipopGameController;

	private static float respawnScoreBagTypeATime
	{
		get
		{
			LollipopFactoryConfig lollipopFactoryConfig = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig as LollipopFactoryConfig;
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				switch (SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count)
				{
				case 2:
					return lollipopFactoryConfig.typeACd2;
				case 3:
					return lollipopFactoryConfig.typeACd3;
				case 4:
					return lollipopFactoryConfig.typeACd4;
				case 5:
					return lollipopFactoryConfig.typeACd5;
				case 6:
					return lollipopFactoryConfig.typeACd6;
				case 7:
					return lollipopFactoryConfig.typeACd7;
				case 8:
					return lollipopFactoryConfig.typeACd8;
				}
			}
			return 0f;
		}
	}

	private static float respawnScoreBagTypeBTime
	{
		get
		{
			LollipopFactoryConfig lollipopFactoryConfig = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig as LollipopFactoryConfig;
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				switch (SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count)
				{
				case 2:
					return lollipopFactoryConfig.typeBCd2;
				case 3:
					return lollipopFactoryConfig.typeBCd3;
				case 4:
					return lollipopFactoryConfig.typeBCd4;
				case 5:
					return lollipopFactoryConfig.typeBCd5;
				case 6:
					return lollipopFactoryConfig.typeBCd6;
				case 7:
					return lollipopFactoryConfig.typeBCd7;
				case 8:
					return lollipopFactoryConfig.typeBCd8;
				}
			}
			return 0f;
		}
	}

	protected override string m_GameTimeConfigKey => "LollipopGameDuration";

	protected override void Start()
	{
		base.Start();
		LollipopFactoryConfig lollipopFactoryConfig = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig as LollipopFactoryConfig;
		m_CharacterRespawnInterval = lollipopFactoryConfig.characterRespawnInterval;
	}

	protected void FixedUpdate()
	{
		if (base.isSleeping)
		{
			m_TotalTimeElapsedInReplay += Time.fixedDeltaTime;
		}
		if (m_IsDisabled || base.isSleeping)
		{
			return;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
		{
			if (m_TurnInPoint1 != null && m_TurnInPoint1.cubes.Count > 0)
			{
				ApplyScoreBag(1, m_TurnInPoint1.cubes);
			}
			if (m_TurnInPoint2 != null && m_TurnInPoint2.cubes.Count > 0)
			{
				ApplyScoreBag(2, m_TurnInPoint2.cubes);
			}
		}
		foreach (KeyValuePair<ShoppingBag, RecycleData> item in m_ToRecycle)
		{
			RecycleData value = item.Value;
			float num = Time.realtimeSinceStartup - m_TotalTimeElapsedInReplay - value.markToRecycleTime;
			float num2 = 0f;
			ScoreBag component = item.Key.gameObject.GetComponent<ScoreBag>();
			if (component.bagType == ScoreBag.BagType.TypeA)
			{
				num2 = respawnScoreBagTypeATime;
			}
			else if (component.bagType == ScoreBag.BagType.TypeB)
			{
				num2 = respawnScoreBagTypeBTime;
			}
			if (num >= num2 + 1f)
			{
				Rigidbody[] componentsInChildren = value.recycleTrans.GetComponentsInChildren<Rigidbody>();
				foreach (Rigidbody rigidbody in componentsInChildren)
				{
					rigidbody.isKinematic = false;
				}
				ShoppingBag component2 = value.recycleTrans.GetComponent<ShoppingBag>();
				component2.ResetShoppingBagPosTo(component2.respawnPosition);
				component2.PlayAppearEffect();
				m_MarkToRemove.Add(item.Key);
				component.isInvalid = false;
			}
			else if (num >= 1f)
			{
				Rigidbody[] componentsInChildren2 = value.recycleTrans.GetComponentsInChildren<Rigidbody>();
				foreach (Rigidbody rigidbody2 in componentsInChildren2)
				{
					rigidbody2.isKinematic = true;
				}
				ShoppingBag component3 = value.recycleTrans.GetComponent<ShoppingBag>();
				component3.PlayDissolveEffect();
				component.isInvalid = true;
			}
		}
		foreach (ShoppingBag item2 in m_MarkToRemove)
		{
			m_ToRecycle.Remove(item2);
		}
		m_MarkToRemove.Clear();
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

	public override void OnAllAdditiveSceneLoaded()
	{
		base.OnAllAdditiveSceneLoaded();
		ScrambleTurnInPoint[] array = Object.FindObjectsOfType<ScrambleTurnInPoint>();
		foreach (ScrambleTurnInPoint scrambleTurnInPoint in array)
		{
			if (scrambleTurnInPoint.team == 1)
			{
				m_TurnInPoint1 = scrambleTurnInPoint;
			}
			else if (scrambleTurnInPoint.team == 2)
			{
				m_TurnInPoint2 = scrambleTurnInPoint;
			}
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

	private void ApplyScoreBag(int teamIndex, IEnumerable<ShoppingBag> scoreBagList)
	{
		foreach (ShoppingBag scoreBag in scoreBagList)
		{
			if (!m_ToRecycle.ContainsKey(scoreBag) && !scoreBag.waitingToRecycle)
			{
				MainController lastGrabedCharacter = scoreBag.GetLastGrabedCharacter(teamIndex);
				if (lastGrabedCharacter != null)
				{
					lastGrabedCharacter.score += scoreBag.point;
				}
				int teamScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(teamIndex);
				int scoreOffset = Mathf.Min(scoreBag.point, 100 - teamScore);
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(teamIndex, scoreOffset);
				RecycleData value = new RecycleData
				{
					markToRecycleTime = Time.realtimeSinceStartup - m_TotalTimeElapsedInReplay,
					recycleTrans = scoreBag.transform
				};
				m_ToRecycle.Add(scoreBag, value);
			}
		}
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(teamIndex) >= 100)
		{
			TeamWin(teamIndex);
		}
	}
}
