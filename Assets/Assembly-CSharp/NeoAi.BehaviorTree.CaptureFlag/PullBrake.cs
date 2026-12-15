using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.CaptureFlag;

[TaskCategory("NeoAi/SteamTrain")]
public class PullBrake : PullOpenHatch
{
	public override TaskStatus OnUpdate()
	{
		if (m_RunningTimeInSec >= 0f)
		{
			m_RunningTimeInSec -= BehaviorManager.instance.deltaTime;
		}
		UpdateCounters();
		if (HasArrived())
		{
			m_ChangingTowards = true;
			m_ChangingTowardsInSec = base.RunningInSec;
		}
		if (m_ChangingTowards)
		{
			DoTowards();
		}
		else
		{
			DoSeek();
		}
		if (base.curCfPlayerContext.IsOpenHatchGrabbed())
		{
			DoPullHatch();
		}
		return TaskStatus.Running;
	}

	protected override float Utility()
	{
		bool flag = base.curCfSceneContext.GetHatchGrabberForMe(base.curPlayerContext) != base.curPlayerContext;
		bool flag2 = base.curCfPlayerContext.GetEnemyCampContext().GetZoneAdministorContext().GetTeammatesNearBy()
			.Count > 2;
		if (flag)
		{
			return 0f;
		}
		if (HasArrived() && flag2)
		{
			return 0f;
		}
		return 20f;
	}
}
