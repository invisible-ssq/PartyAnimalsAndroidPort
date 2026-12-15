using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using UnityEngine;

namespace NeoAi.BehaviorTree.Composite;

[TaskCategory("NeoAi")]
[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
public class GuardingSelector : AttackUtilitySelector
{
	public readonly float deterrentDisBonus = 2.5f;

	public readonly float r_scaleChaseInteria = 1f;

	public readonly float r_scaleStrikeBackMax = 1f;

	public readonly float r_scaleStrikeBackMin = 0.2f;

	protected float m_scaleStrikeBack = 0f;

	public override BehaviorType Behavior => BehaviorType.GuardingSelector;

	protected virtual float DeterrentRadius => Radius + deterrentDisBonus;

	public override void OnAwake()
	{
		base.OnAwake();
		base.curPlayerContext.AddAction(HandleCounter_StrikeBackCheck, 0.1f);
	}

	protected void HandleCounter_StrikeBackCheck()
	{
		if (base.curPlayerContext.IsUnderAttack() || base.curPlayerContext.GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Unconcious)
		{
			m_scaleStrikeBack = Mathf.Min(m_scaleStrikeBack + 0.1f, r_scaleStrikeBackMax);
		}
		else
		{
			m_scaleStrikeBack = Mathf.Max(m_scaleStrikeBack - 0.1f, r_scaleStrikeBackMin);
		}
	}

	protected override void HandleCounter_SearchBouns()
	{
		m_RadiusBouns = 0f;
	}

	protected override void HandleCounter_Utility()
	{
		float num = 0f;
		IPlayerContext attackTarget = base.curPlayerCtrl.GetAttackTarget();
		if (attackTarget != null && attackTarget.GetCharacterBasicState() != 0)
		{
			float magnitude = (attackTarget.GetPosition() - base.curPlayerContext.GetPosition()).magnitude;
			float num2 = Mathf.Min(magnitude - Radius, DeterrentRadius);
			num = UtilityFormula_Inertia(num2 / DeterrentRadius, r_scaleChaseInteria, UtilityMovement.Uti_ActiveDuration(base.curUntilityCounter, Behavior));
		}
		base.HandleCounter_Utility();
		m_ActionUtilityValue = m_ActionUtilityValue * m_scaleStrikeBack + num;
	}

	protected override IPlayerContext ChooseAttackTarget()
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, Radius * Radius);
		List<IPlayerContext>.Enumerator enumerator = list.GetEnumerator();
		float num = float.MaxValue;
		IPlayerContext result = null;
		while (enumerator.MoveNext())
		{
			IPlayerContext current = enumerator.Current;
			if (base.curPlayerContext != current && base.curPlayerContext.IsReachable(current, base.curSceneContext) && current.GetCharacterBasicState() != 0)
			{
				float magnitude = (current.GetPosition() - base.curPlayerContext.GetPosition()).magnitude;
				if (num > magnitude)
				{
					num = magnitude;
					result = current;
				}
			}
		}
		ListPool<IPlayerContext>.Release(list);
		return result;
	}

	public static float UtilityFormula_Inertia(float normalizedDis, float scaleDis, float normalizedDur)
	{
		float num = ((Random.Range(0f, 1f) > normalizedDis) ? scaleDis : 0f);
		return num * normalizedDur;
	}
}
