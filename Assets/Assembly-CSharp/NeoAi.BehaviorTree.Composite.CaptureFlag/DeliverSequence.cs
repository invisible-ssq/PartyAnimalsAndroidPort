using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
public class DeliverSequence : CaptureFlagSequence
{
	public override bool CanExecute()
	{
		return currentChildIndex < children.Count && executionStatus != TaskStatus.Failure;
	}

	public override void OnChildExecuted(TaskStatus childStatus)
	{
		currentChildIndex++;
		executionStatus = childStatus;
		if (currentChildIndex >= base.Children.Count)
		{
			currentChildIndex = 0;
		}
	}
}
