using System;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using UnityEngine;

namespace NeoAi.BehaviorTree.Composite;

[TaskCategory("NeoAi")]
[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
public class DeadZoneFleeSelector : FleeUtilitySelector
{
	public override BehaviorType Behavior => BehaviorType.DeadZoneFleeSelector;

	public override void OnAwake()
	{
		base.OnAwake();
		base.curPlayerContext.AddAction(HandleCounter_MoveIntoCornerDecay, 1f);
		RegisterCounter(HandleCounter_CheckReachSafeZone, 0.1f, Counter.CountDown.UpdateTime);
		base.curPlayerContext.AddAction(HandleCounter_DeadZoneDisDecay, 1f);
		base.curPlayerContext.AddAction(HandleCounter_DeadZoneDisBouns, fearBounsGapTotal);
		base.curSceneContext.RegisterEvent<IPlayerContext>(SceneEvent.eventDeadZoneFleeComplete, HandleEvent_DeadFleeComplete);
	}

	public override void InterruptTask(Task runTask)
	{
		base.InterruptTask(runTask);
	}

	public override float GetUtility()
	{
		return base.GetUtility();
	}

	public void HandleCounter_CheckReachSafeZone()
	{
		if ((base.curPlayerContext.GetNavPathContext().GetDestination() - base.curPlayerContext.GetPosition()).magnitude <= 2f)
		{
			deadApproachLevel.SetValueNonBox(0f);
		}
		if (m_UpdateingInSec > 3f && deadApproachLevel.Value >= deadApproachThreshold.Value)
		{
			deadApproachLevel.SetValueNonBox(0f);
		}
		if (m_UpdateingInSec > 3f && moveIntoCornerLevel.Value >= deadCornerThreshold.Value)
		{
			moveIntoCornerLevel.SetValueNonBox(0);
		}
	}

	protected virtual void HandleCounter_MoveIntoCornerDecay()
	{
		moveIntoCornerLevel.SetValueNonBox(Math.Max(moveIntoCornerLevel.Value - 1, 0));
	}

	protected void HandleCounter_DeadZoneDisBouns()
	{
		float num = UtilityMovement.Uti_DeadZone(base.curUntilityCounter, base.curPlayerContext);
		deadApproachLevel.SetValueNonBox(deadApproachLevel.Value + num);
	}

	protected void HandleCounter_DeadZoneDisDecay()
	{
		deadApproachLevel.SetValueNonBox(Mathf.Max(deadApproachLevel.Value - 1f, 0f));
	}

	protected override void HandleCounter_Utility()
	{
		m_ActionUtilityValue = UtilityFormula(isEnvirDangerous(), r_scaleDeadZone, UtilityMovement.Uti_ActiveDuration(base.curUntilityCounter, Behavior), r_scaleAcDur);
	}

	protected void HandleEvent_DeadFleeComplete(IPlayerContext owner)
	{
		HandleEvent_FleeComplete(owner);
		base.curSceneContext.SendEvent(SceneEvent.eventFleeComplete, base.curPlayerContext);
	}

	public static float UtilityFormula(bool inDeadZone, float scaleDeadZone, float normalizedAcDur, float scaleAcDur)
	{
		return (inDeadZone ? 1f : 0f) * scaleDeadZone + normalizedAcDur * scaleAcDur;
	}
}
