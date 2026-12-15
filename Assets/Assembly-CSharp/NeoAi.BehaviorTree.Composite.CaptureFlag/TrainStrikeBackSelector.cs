using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

[TaskCategory("NeoAi/SteamTrain")]
internal class TrainStrikeBackSelector : CfStrikeBackSelector
{
	private bool m_IsInDangerZone;

	public override void OnAwake()
	{
		base.OnAwake();
		base.curPlayerContext.AddAction(HandleCounter_DangerZoneCheck, 1f);
	}

	public override float GetUtility()
	{
		return (base.GetUtility() + (float)((base.curCfSceneContext.GetEnemyHatchGrabberForMe(base.curPlayerContext) != null) ? 50 : 0)) * (m_IsInDangerZone ? 0.2f : 1f);
	}

	protected void HandleCounter_DangerZoneCheck()
	{
		m_IsInDangerZone = base.curPlayerContext.IsDangerZone(base.curSceneContext, NavMeshTag.LowDangerZone);
	}
}
