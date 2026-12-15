using System.Collections.Generic;
using UnityEngine;

namespace NeoAi.BehaviorTree;

public class UnderAttackScorer : DistanceScorer
{
	protected readonly float m_TowardsScale = 20f;

	public UnderAttackScorer(IPlayerContext hoster, ISceneContext checker)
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
			if (value != m_Hoster && value.IsAlive() && m_Checker.IsEnemy(value, m_Hoster))
			{
				float num2 = Mathf.Min(Vector3.Magnitude(value.GetPosition() - m_Hoster.GetPosition()) / m_MaxDistanceInfuluence, 1f);
				Vector3 normalized = new Vector3(value.GetForward().x, 0f, value.GetForward().z).normalized;
				Vector3 normalized2 = (m_Hoster.GetPosition() - value.GetPosition()).normalized;
				float num3 = (1f - num2) * Vector3.Dot(normalized, normalized2) * Vector3.Magnitude(value.GetVelocity());
				num -= num3 * m_TowardsScale;
			}
		}
		return num;
	}
}
