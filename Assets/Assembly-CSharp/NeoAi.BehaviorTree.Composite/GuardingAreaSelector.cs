using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using UnityEngine;

namespace NeoAi.BehaviorTree.Composite;

[TaskCategory("NeoAi")]
[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
public class GuardingAreaSelector : GuardingSelector
{
	protected Vector3 m_GuardingCenter = Vector3.zero;

	protected List<IPlayerContext> m_Enmeys = new List<IPlayerContext>();

	public override BehaviorType Behavior => BehaviorType.GuardingAreaSelector;

	public Vector3 GuardingCenter
	{
		get
		{
			return m_GuardingCenter;
		}
		set
		{
			m_GuardingCenter = value;
		}
	}

	protected override void HandleCounter_Utility()
	{
		m_Enmeys.Clear();
		foreach (KeyValuePair<AgentId, IPlayerContext> player in base.curSceneContext.GetPlayers())
		{
			IPlayerContext value = player.Value;
			if (base.curSceneContext.IsEnemy(value, base.curPlayerContext) && !((value.GetPosition() - GuardingCenter).magnitude > Radius) && (base.curPlayerCtrl.GetAttackTarget() == null || base.curPlayerCtrl.GetAttackTarget().GetId() != value.GetId()))
			{
				m_Enmeys.Add(value);
			}
		}
		float[] array = ArrayPool<float>.ClaimWithExactLength(m_Enmeys.Count);
		float[] array2 = ArrayPool<float>.ClaimWithExactLength(m_Enmeys.Count);
		PhysicCharacterController.CharacterBasicState[] array3 = ArrayPool<PhysicCharacterController.CharacterBasicState>.ClaimWithExactLength(m_Enmeys.Count);
		for (int i = 0; i < m_Enmeys.Count; i++)
		{
			array3[i] = m_Enmeys[i].GetCharacterBasicState();
			array[i] = UtilityMovement.Uti_Hp(base.curUntilityCounter, m_Enmeys[i]);
			array2[i] = UtilityMovement.Uti_Distance(base.curUntilityCounter, base.curPlayerContext, m_Enmeys[i]);
		}
		m_ActionUtilityValue = AttackUtilitySelector.UtilityFormula(UtilityMovement.Uti_Hp(base.curUntilityCounter, base.curPlayerContext), UtilityMovement.Uti_Power(base.curUntilityCounter, base.curPlayerContext), r_scaleHost, (base.curPlayerContext.GetWeapon() != null) ? 1f : 0f, r_scaleWeapon, array3, array, array2, r_scaleEnemy, UtilityMovement.Uti_DeactiveDuration(base.curUntilityCounter, Behavior, UtilityMovement.DurationUti.GapRuning), r_scaleDeDur, UtilityMovement.Uti_ActiveDuration(base.curUntilityCounter, Behavior), r_scaleAcDur);
		ArrayPool<float>.Release(ref array);
		ArrayPool<float>.Release(ref array2);
		ArrayPool<PhysicCharacterController.CharacterBasicState>.Release(ref array3);
		float num = 0f;
		IPlayerContext attackTarget = base.curPlayerCtrl.GetAttackTarget();
		if (attackTarget != null && attackTarget.GetCharacterBasicState() != 0)
		{
			float magnitude = (attackTarget.GetPosition() - base.curPlayerContext.GetPosition()).magnitude;
			float num2 = Mathf.Max(magnitude - Radius, 0f);
			num = GuardingSelector.UtilityFormula_Inertia(num2 / DeterrentRadius, r_scaleChaseInteria, UtilityMovement.Uti_ActiveDuration(base.curUntilityCounter, Behavior));
		}
		m_ActionUtilityValue += num;
	}
}
