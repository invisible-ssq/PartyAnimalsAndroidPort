using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements;

namespace NeoAi.BehaviorTree;

[TaskCategory("NeoAi")]
public class SteeringScoreAction : MoveContext
{
	public readonly float ssCalculateGap = 0.333f;

	protected List<iSteeringScorer> m_ssExecutors = new List<iSteeringScorer>();

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterSteeringScore(new EnemyDistanceScorer(base.curPlayerContext, base.curSceneContext));
		RegisterSteeringScore(new TeamMemberDistanceScorer(base.curPlayerContext, base.curSceneContext));
		RegisterSteeringScore(new UnderAttackScorer(base.curPlayerContext, base.curSceneContext));
		RegisterSteeringScore(new HpScorer(base.curPlayerContext));
		RegisterSteeringScore(new PowerScorer(base.curPlayerContext));
		RegisterSteeringScore(new WeaponScorer(base.curPlayerContext));
		base.curPlayerContext.AddAction(HandleCounter_SteeringScoreCal, ssCalculateGap);
	}

	protected void HandleCounter_SteeringScoreCal()
	{
		if (base.curPlayerContext.IsAlive())
		{
			float steeringScore = CalculateSteeringScore();
			base.curPlayerCtrl.SetSteeringScore(steeringScore);
		}
	}

	protected void RegisterSteeringScore(iSteeringScorer ss)
	{
		for (int i = 0; i < m_ssExecutors.Count; i++)
		{
			if (ss.GetType() == m_ssExecutors[i].GetType())
			{
				return;
			}
		}
		m_ssExecutors.Add(ss);
	}

	protected float CalculateSteeringScore()
	{
		float num = 0f;
		for (int i = 0; i < m_ssExecutors.Count; i++)
		{
			iSteeringScorer iSteeringScorer2 = m_ssExecutors[i];
			float num2 = iSteeringScorer2.CalculateSteeringScore();
			num += num2;
		}
		return num;
	}
}
