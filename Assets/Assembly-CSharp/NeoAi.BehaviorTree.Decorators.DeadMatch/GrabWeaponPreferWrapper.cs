using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.Decorators.DeadMatch;

[TaskCategory("NeoAi/DeadMatch")]
public class GrabWeaponPreferWrapper : DeadMatchPreferWrapper
{
	public override float GetUtility()
	{
		m_ActionUtilityValue = base.curDispositionContext.GetGrabWeaponPrefer() * children[0].GetUtility();
		return m_ActionUtilityValue;
	}
}
