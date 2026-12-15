using BehaviorDesigner.Runtime.Tasks;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

[TaskCategory("Tactical")]
[TaskDescription("Moves to the closest target and starts attacking as soon as the agent is within distance")]
[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-tactical-pack/")]
[TaskIcon("Assets/Behavior Designer Tactical/Editor/Icons/{SkinColor}AttackIcon.png")]
public class Attack : NavMeshTacticalGroup
{
	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Running || !started)
		{
			return taskStatus;
		}
		if (MoveToAttackPosition())
		{
			tacticalAgent.TryAttack();
		}
		return TaskStatus.Running;
	}
}
