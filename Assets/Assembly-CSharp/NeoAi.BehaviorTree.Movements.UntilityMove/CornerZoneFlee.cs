using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class CornerZoneFlee : DeadZoneFlee
{
	public SharedInt deadCornerThreshold = 5;

	[SerializeField]
	private readonly float r_scaleCornerZone = 10f;

	[SerializeField]
	private readonly float r_scaleInertia = 5f;

	public override BehaviorType Behavior => BehaviorType.CornerZoneFlee;

	public override void OnAwake()
	{
		base.OnAwake();
		m_IsSteerDir = true;
	}

	public override TaskStatus OnUpdate()
	{
		if (Uti_ActiveDuration(BehaviorType.CornerZoneFlee) < 0.3f)
		{
			moveIntoCornerLevel.SetValue(0);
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
		bool flag = base.IsRunning && base.RunningInSec < 3f;
		return DeadZoneFlee.UtilityFormula(moveIntoCornerLevel.Value > deadCornerThreshold.Value, r_scaleCornerZone, Uti_ActiveDuration(BehaviorType.CornerZoneFlee), r_scaleInertia);
	}
}
