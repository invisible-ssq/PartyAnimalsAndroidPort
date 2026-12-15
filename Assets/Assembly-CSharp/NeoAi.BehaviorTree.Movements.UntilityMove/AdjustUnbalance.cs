using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class AdjustUnbalance : UtilityMovement
{
	[SerializeField]
	protected int m_AdjustUnbalanceGap = 20;

	protected int m_AdjustUnbalanceInertia = 0;

	public static readonly float r_ScaleUnbalance = 25f;

	public override BehaviorType Behavior => BehaviorType.AdjustUnbalance;

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterCounter(HandleCounter_DeclineInertia, r_utilityGapTotal, Counter.CountDown.UpdateTime);
	}

	public override void OnInterrupt(Task runTask)
	{
		base.OnInterrupt(runTask);
		m_AdjustUnbalanceInertia = 0;
	}

	protected void HandleCounter_DeclineInertia()
	{
		if (!base.curPlayerContext.IsUnbalance())
		{
			m_AdjustUnbalanceInertia /= 2;
		}
	}

	protected override float Utility()
	{
		if (base.curPlayerContext.IsUnbalance() && !base.curPlayerContext.IsGrabbed())
		{
			m_AdjustUnbalanceInertia++;
		}
		return UtilityFormula(m_AdjustUnbalanceInertia > m_AdjustUnbalanceGap, Uti_AcDurationInterval(BehaviorType.AdjustUnbalance));
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		base.curPlayerCtrl.DoBehavior(0f, 0f, jump: false, grab: false, punch: false, headPunch: false, kick: false, run: false);
	}

	public static float UtilityFormula(bool unbalance, float normalizedAcInvl)
	{
		return (unbalance ? 1f : 0f) * r_ScaleUnbalance * normalizedAcInvl;
	}
}
