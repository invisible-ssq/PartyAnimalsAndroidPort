using BehaviorDesigner.Runtime.Tasks;
using NeoAi.CaptureFlag;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
internal class DeliverBoySelector : CaptureFlagSelector
{
	public override BehaviorType Behavior => BehaviorType.DeliverBoySelector;

	public override float GetUtility()
	{
		return (base.curCfPlayerContext.GetProfession() == Profession.ThrowBoy || base.curCfPlayerContext.GetProfession() == Profession.DeliverBoy) ? 100f : 0f;
	}
}
