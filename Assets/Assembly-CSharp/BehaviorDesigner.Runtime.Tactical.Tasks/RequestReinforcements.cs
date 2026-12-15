using BehaviorDesigner.Runtime.Tasks;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

[TaskCategory("Tactical")]
[TaskDescription("Requests reinforcements")]
[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-tactical-pack/")]
[TaskIcon("Assets/Behavior Designer Tactical/Editor/Icons/{SkinColor}RequestReinforcementsIcon.png")]
public class RequestReinforcements : Action
{
	public override TaskStatus OnUpdate()
	{
		base.Owner.SendEvent("RequestReinforcements", gameObject);
		return TaskStatus.Success;
	}
}
