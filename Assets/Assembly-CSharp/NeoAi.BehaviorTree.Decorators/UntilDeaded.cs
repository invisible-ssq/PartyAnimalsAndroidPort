using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.Decorators;

[TaskCategory("NeoAi")]
[TaskIcon("{SkinColor}UntilSuccessIcon.png")]
public class UntilDeaded : NeoDecorator
{
	public override bool CanExecute()
	{
		if (base.curPlayerContext == null)
		{
			return false;
		}
		return base.curPlayerContext.IsAlive();
	}
}
