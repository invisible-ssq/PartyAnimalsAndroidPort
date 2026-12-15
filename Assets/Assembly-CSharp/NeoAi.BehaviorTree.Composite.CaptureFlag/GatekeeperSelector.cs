using BehaviorDesigner.Runtime.Tasks;
using NeoAi.CaptureFlag;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
internal class GatekeeperSelector : CaptureFlagSelector
{
	public override BehaviorType Behavior => BehaviorType.GatekeeperSelector;

	public override float GetUtility()
	{
		return (base.curCfPlayerContext.GetProfession() == Profession.Gatekeeper) ? 100f : 0f;
	}
}
