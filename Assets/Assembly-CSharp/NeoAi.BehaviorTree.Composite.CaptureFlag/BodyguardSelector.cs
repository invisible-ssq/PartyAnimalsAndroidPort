using BehaviorDesigner.Runtime.Tasks;
using NeoAi.CaptureFlag;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
internal class BodyguardSelector : CaptureFlagSelector
{
	public override BehaviorType Behavior => BehaviorType.BodyguardSelector;

	public override float GetUtility()
	{
		return (base.curCfPlayerContext.GetProfession() == Profession.None) ? 100f : 0f;
	}
}
