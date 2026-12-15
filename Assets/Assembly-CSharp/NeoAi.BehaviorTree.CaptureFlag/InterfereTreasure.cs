using BehaviorDesigner.Runtime.Tasks;
using NeoAi.CaptureFlag;

namespace NeoAi.BehaviorTree.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
internal class InterfereTreasure : DeliverTreasure
{
	public float r_scaleAssessment = 2f;

	public override BehaviorType Behavior => BehaviorType.InterfereTreasure;

	public override void OnStart()
	{
		base.OnStart();
		m_Target = base.curCfPlayerContext.GetGrabbedTreasure();
		base.curCfPlayerCtrl.InterfereTarget(base.curCfSceneContext, m_Target);
		m_TreasureGrabbingError = 0;
		m_TreasureBothHandGrabbingCheck = 0;
	}

	public override void InterruptTask(Task runTask)
	{
		OnStart();
	}

	protected override bool HasArrived()
	{
		bool inside = false;
		float dis = float.MaxValue;
		base.curCfSceneContext.GetBoundBoxResults(Zone.MiningArea, base.curPlayerContext.GetPosition(), ref inside, ref dis);
		return inside || dis < 5f;
	}

	protected override float Utility()
	{
		ICfZoneAdministorContext zoneAdministorContext = base.curCfPlayerContext.GetEnemyCampContext().GetZoneAdministorContext();
		float num = Uti_AcDurationInterval(BehaviorType.InterfereTreasure);
		float num2 = Uti_DeDurationInterval(BehaviorType.InterfereTreasure);
		float num3 = Uti_ActiveDuration(BehaviorType.InterfereTreasure);
		if (num2 > 0.9f)
		{
			num2 *= 2f;
		}
		return num2 * num * (float)zoneAdministorContext.GetPossessedAssessment() * r_scaleAssessment + num3 * 5f;
	}
}
