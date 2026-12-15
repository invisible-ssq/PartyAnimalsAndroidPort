using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.CaptureFlag;

[TaskCategory("NeoAi/SteamTrain")]
internal class TrainHoldingAreaSeek : HoldingAreaSeek
{
	protected override bool HasArrived()
	{
		if ((base.curPlayerContext.GetPosition() - base.curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext().GetPosition()).magnitude < 10f)
		{
			return true;
		}
		return false;
	}
}
