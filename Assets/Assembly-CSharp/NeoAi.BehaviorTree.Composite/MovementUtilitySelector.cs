using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.Composite;

[TaskCategory("NeoAi")]
[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
public class MovementUtilitySelector : NeoUtilitySelector
{
	public readonly float movementGapTotal = 2f;

	public readonly float utilityGapTotal = 2f;

	public override void OnAwake()
	{
		base.OnAwake();
	}
}
