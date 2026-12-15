using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.Decorators;

[TaskCategory("NeoAi")]
public class NeoRoot : NeoDecorator
{
	public override bool CanExecute()
	{
		return true;
	}

	public override void OnLateUpdate()
	{
	}

	public override void OnFixedUpdate()
	{
	}
}
