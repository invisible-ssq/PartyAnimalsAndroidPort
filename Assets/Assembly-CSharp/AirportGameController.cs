using System.Collections.Generic;
using Character;
using UnityEngine;

public class AirportGameController : CaptureFlagGameController
{
	private const int kMaxScore = 100;

	private ScrambleTurnInPoint m_TurnInPoint1;

	private ScrambleTurnInPoint m_TurnInPoint2;

	private Dictionary<ShoppingBag, RecycleData> m_ToRecycle = new Dictionary<ShoppingBag, RecycleData>();

	private HashSet<ShoppingBag> m_MarkToRemove = new HashSet<ShoppingBag>();

	private const float kScoreBagStayTimeBeforeToRecyclePoint = 0.15f;

	private const float kScoreBagRespawnTime = 1f;

	protected void FixedUpdate()
	{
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
			float num = Time.realtimeSinceStartup - value.markToRecycleTime;
			ScoreBag component = item.Key.gameObject.GetComponent<ScoreBag>();
			if (num >= 1.15f)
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
			else if (num >= 0.15f)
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
					markToRecycleTime = Time.realtimeSinceStartup,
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
