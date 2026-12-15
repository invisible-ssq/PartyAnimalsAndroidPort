using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class DangerZoneFlee : DeadZoneFlee
{
	public SharedFloat deadApproachLevel = 0f;

	public SharedFloat deadApproachThreshold = 15f;

	[SerializeField]
	private readonly float r_scaleDangerZone = 10f;

	[SerializeField]
	private readonly float r_scaleInertia = 5f;

	public override BehaviorType Behavior => BehaviorType.DangerZoneFlee;

	public override void OnAwake()
	{
		base.OnAwake();
		m_IsSteerDir = true;
	}

	public override TaskStatus OnUpdate()
	{
		if (Uti_ActiveDuration(BehaviorType.DangerZoneFlee) < 0.3f)
		{
			deadApproachLevel.SetValue(0f);
			base.curSceneContext.SendEvent(SceneEvent.eventDeadZoneFleeComplete, base.curPlayerContext);
		}
		return base.OnUpdate();
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, base.curPlayerContext.IsClimbing() || jumpByHeight, base.curPlayerContext.IsClimbing(), punch: false, headPunch: false, kick: false, base.RunningInSec < 1.5f);
		}
	}

	protected override float Utility()
	{
		return DeadZoneFlee.UtilityFormula(deadApproachLevel.Value > deadApproachThreshold.Value, r_scaleDangerZone, Uti_ActiveDuration(BehaviorType.DangerZoneFlee), r_scaleInertia);
	}
}
