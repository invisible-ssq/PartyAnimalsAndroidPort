using BehaviorDesigner.Runtime.Tasks;
using NeoAi.CaptureFlag;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
internal class AttackerSelector : CaptureFlagSelector
{
	public override BehaviorType Behavior => BehaviorType.AttackerSelector;

	public override float GetUtility()
	{
		return (base.curCfPlayerContext.GetProfession() == Profession.Attacker) ? 100f : 0f;
	}
}
