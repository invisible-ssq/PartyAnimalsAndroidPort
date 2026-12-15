using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
internal class ThrowBoySelector : CaptureFlagSelector
{
	public override BehaviorType Behavior => BehaviorType.ThrowBoySelector;

	public override float GetUtility()
	{
		return 0f;
	}
}
