using System.Collections.Generic;
using UnityEngine;

namespace NeoAi.BehaviorTree;

public class DistanceScorer : iSteeringScorer
{
	protected readonly float m_Scaler = 10f;

	protected readonly float m_MaxDistanceInfuluence = 18f;

	protected IPlayerContext m_Hoster;

	protected ISceneContext m_Checker;

	public DistanceScorer(IPlayerContext hoster, ISceneContext checker)
	{
		m_Hoster = hoster;
		m_Checker = checker;
	}

	public virtual float CalculateSteeringScore()
	{
		float num = 0f;
		Dictionary<AgentId, IPlayerContext> players = m_Checker.GetPlayers();
		foreach (KeyValuePair<AgentId, IPlayerContext> item in players)
		{
			IPlayerContext value = item.Value;
			if (m_Hoster != value)
			{
				float num2 = Mathf.Max(Vector3.Magnitude(value.GetPosition() - m_Hoster.GetPosition()) / m_MaxDistanceInfuluence, 1f);
				num += num2 * m_Scaler;
			}
		}
		return num;
	}

	public bool IsValid()
	{
		return m_Hoster.IsAlive();
	}
}
