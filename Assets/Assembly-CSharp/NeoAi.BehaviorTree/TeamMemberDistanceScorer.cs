using System.Collections.Generic;
using UnityEngine;

namespace NeoAi.BehaviorTree;

public class TeamMemberDistanceScorer : DistanceScorer
{
	public TeamMemberDistanceScorer(IPlayerContext hoster, ISceneContext checker)
		: base(hoster, checker)
	{
	}

	public override float CalculateSteeringScore()
	{
		float num = 0f;
		Dictionary<AgentId, IPlayerContext> players = m_Checker.GetPlayers();
		foreach (KeyValuePair<AgentId, IPlayerContext> item in players)
		{
			IPlayerContext value = item.Value;
			if (value != m_Hoster && value.IsAlive() && !m_Checker.IsEnemy(value, m_Hoster))
			{
				float num2 = Mathf.Min(Vector3.Magnitude(value.GetPosition() - m_Hoster.GetPosition()) / m_MaxDistanceInfuluence, 1f);
				num += (1f - num2) * m_Scaler;
			}
		}
		return num;
	}
}
