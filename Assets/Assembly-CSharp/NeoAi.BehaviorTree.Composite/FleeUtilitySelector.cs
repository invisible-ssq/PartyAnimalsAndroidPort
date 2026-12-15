using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using UnityEngine;

namespace NeoAi.BehaviorTree.Composite;

[TaskCategory("NeoAi")]
[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
public class FleeUtilitySelector : NeoUtilitySelector
{
	protected bool m_ResetFlag = false;

	public SharedInt moveIntoCornerLevel;

	public SharedFloat deadApproachLevel = 0f;

	public SharedInt deadCornerThreshold = 5;

	public SharedFloat deadApproachThreshold = 15f;

	public readonly float utilityGapTotal = 0.05f;

	public readonly float fearBounsGapTotal = 0.25f;

	public readonly float radius = 30f;

	public readonly float r_scaleHost = 2.5f;

	public readonly float r_scaleEnemyTowards = 12f;

	public readonly float r_scaleDeadZone = 15f;

	public readonly float r_scaleBeGrabbed = 10f;

	public readonly float r_scaleAcDur = 10f;

	[Range(0f, 1f)]
	public readonly float r_cowardlyLevel = 0f;

	public override BehaviorType Behavior => BehaviorType.FleeSelector;

	public override void OnAwake()
	{
		base.OnAwake();
		base.curPlayerContext.AddAction(HandleCounter_Utility, utilityGapTotal);
		base.curSceneContext.RegisterEvent<IPlayerContext>(SceneEvent.eventFleeComplete, HandleEvent_FleeComplete);
	}

	public override void InterruptTask(Task runTask)
	{
		base.InterruptTask(runTask);
	}

	public override float GetUtility()
	{
		return base.GetUtility();
	}

	protected virtual void HandleCounter_Utility()
	{
		if (m_ResetFlag)
		{
			m_ResetFlag = false;
			m_ActionUtilityValue = 0f;
			return;
		}
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, radius * radius);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			IPlayerContext playerContext = list[num];
			if (!base.curPlayerContext.IsReachable(playerContext, base.curSceneContext) || playerContext.GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Unconcious)
			{
				list.RemoveAt(num);
			}
		}
		float[] array = ArrayPool<float>.ClaimWithExactLength(list.Count);
		float[] array2 = ArrayPool<float>.ClaimWithExactLength(list.Count);
		float[] array3 = ArrayPool<float>.ClaimWithExactLength(list.Count);
		float[] array4 = ArrayPool<float>.ClaimWithExactLength(list.Count);
		bool[] array5 = ArrayPool<bool>.ClaimWithExactLength(list.Count);
		bool[] array6 = ArrayPool<bool>.ClaimWithExactLength(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = UtilityMovement.Uti_Hp(base.curUntilityCounter, list[i]);
			array2[i] = UtilityMovement.Uti_Distance(base.curUntilityCounter, base.curPlayerContext, list[i]);
			array3[i] = UtilityMovement.Uti_Towards(base.curUntilityCounter, base.curPlayerContext, list[i]);
			array4[i] = UtilityMovement.Uti_Velocity(base.curUntilityCounter, list[i]);
			array5[i] = list[i].IsKick() || list[i].IsPunch() || list[i].IsHeadbutt();
			array6[i] = list[i].IsJump();
		}
		ListPool<IPlayerContext>.Release(list);
		m_ActionUtilityValue = UtilityFormula(UtilityMovement.Uti_Hp(base.curUntilityCounter, base.curPlayerContext), isEnvirDangerous(), base.curPlayerContext.IsGrabbed(), r_scaleHost, r_scaleDeadZone, r_scaleBeGrabbed, array, array2, array3, array4, array5, array6, r_scaleEnemyTowards, UtilityMovement.Uti_ActiveDuration(base.curUntilityCounter, Behavior), r_scaleAcDur, UtilityMovement.Uti_DeDurationInterval(base.curUntilityCounter, Behavior), r_cowardlyLevel);
		ArrayPool<float>.Release(ref array);
		ArrayPool<float>.Release(ref array2);
		ArrayPool<float>.Release(ref array3);
		ArrayPool<float>.Release(ref array4);
		ArrayPool<bool>.Release(ref array5);
		ArrayPool<bool>.Release(ref array6);
	}

	protected bool isEnvirDangerous()
	{
		return base.curPlayerContext.IsDeadZone() || moveIntoCornerLevel.Value > deadCornerThreshold.Value || deadApproachLevel.Value > deadApproachThreshold.Value;
	}

	protected void HandleEvent_FleeComplete(IPlayerContext owner)
	{
		if (base.curPlayerContext == owner)
		{
			m_ResetFlag = true;
		}
	}

	public static float UtilityFormula(float normalizedHp, bool inDeadZone, bool beGrabbed, float scaleHost, float scaleDeadZone, float scaleBeGrabbed, float[] normalizedEnemyHps, float[] normalizedEnemyDiss, float[] normalizedEnemyTowards, float[] normalizedEnemyVelocitys, bool[] scaleEnemiesPunching, bool[] scaleEnemiesJumping, float scaleEnemyToward, float normalizedAcDur, float scaleAcDur, float normalizedDeInv, float cowardLevel)
	{
		for (int i = 0; i < normalizedEnemyHps.Length; i++)
		{
			float num = normalizedEnemyDiss[i] * normalizedEnemyVelocitys[i] * normalizedEnemyTowards[i] * scaleEnemyToward * (scaleEnemiesPunching[i] ? 1.2f : 1f) * (scaleEnemiesJumping[i] ? 1.2f : 1f);
			float num2 = num;
			normalizedEnemyHps[i] = num2;
		}
		float num3 = 0f;
		QuickSort<float>.sort(normalizedEnemyHps);
		for (int num4 = normalizedEnemyHps.Length - 1; num4 > Math.Max(-1, normalizedEnemyHps.Length - 1 - 3); num4--)
		{
			num3 += normalizedEnemyHps[num4];
		}
		return normalizedHp * scaleHost * normalizedDeInv + (inDeadZone ? 1f : 0f) * scaleDeadZone + (beGrabbed ? 1f : 0f) * scaleBeGrabbed + (normalizedHp * Mathf.Lerp(0f, 1f, cowardLevel) + 1f) * num3 * normalizedDeInv + normalizedAcDur * normalizedDeInv;
	}
}
