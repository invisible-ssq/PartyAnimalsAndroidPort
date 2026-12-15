using UnityEngine;

namespace NeoAi.BehaviorTree;

public class ScoreUntility : Untility<int>
{
	protected readonly int m_ScoreUpperLimit = 10;

	public ScoreUntility(AnimationCurve curve, int ScoreUpperLimit = 10)
		: base(curve)
	{
		m_ScoreUpperLimit = ScoreUpperLimit;
	}

	public override float NormalizeKey(int v1, int v2)
	{
		int num = Mathf.Max(v2 - v1, 0);
		return Mathf.Clamp01((float)num * 1f / (float)m_ScoreUpperLimit);
	}
}
