using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
internal class HoldingAreaSeek : CaptureFlagMovement
{
	public float r_scaleDistance = 1f;

	public override BehaviorType Behavior => BehaviorType.HoldingAreaSeek;

	protected float Radius => base.curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext().InfulenceRange() / 2f;

	public override void OnStart()
	{
		base.curPlayerCtrl.Target(base.curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext().GetPosition());
		base.OnStart();
	}

	public override void InterruptTask(Task runTask)
	{
		OnStart();
	}

	protected override bool HasArrived()
	{
		if ((base.curPlayerContext.GetPosition() - base.curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext().GetPosition()).magnitude < 5f)
		{
			return true;
		}
		return false;
	}

	protected override float Utility()
	{
		float f = 1f - Uti_Distance(Mathf.Max((base.curPlayerContext.GetPosition() - base.curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext().GetPosition()).magnitude - Radius, 0f));
		return UtilityFormula(Mathf.Pow(f, 0.5f), r_scaleDistance);
	}

	public static float UtilityFormula(float normalizedDis, float scaleDis)
	{
		return normalizedDis * scaleDis + 1f;
	}
}
