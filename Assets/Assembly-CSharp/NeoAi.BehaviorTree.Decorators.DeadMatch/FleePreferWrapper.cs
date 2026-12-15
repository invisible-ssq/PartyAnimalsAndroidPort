using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.Decorators.DeadMatch;

[TaskCategory("NeoAi/DeadMatch")]
public class FleePreferWrapper : DeadMatchPreferWrapper
{
	public override float GetUtility()
	{
		m_ActionUtilityValue = base.curDispositionContext.GetFleePrefer() * children[0].GetUtility();
		return m_ActionUtilityValue;
	}
}
