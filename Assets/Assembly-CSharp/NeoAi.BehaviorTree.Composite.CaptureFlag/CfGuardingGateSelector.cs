using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using NeoAi.CaptureFlag;
using UnityEngine;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
internal class CfGuardingGateSelector : GuardingAreaSelector
{
	private ICfPlayerContext m_ICfPlayerContext = null;

	private ICfBaseCampContext m_ICfBaseCampContext = null;

	protected ICfPlayerContext curCfPlayerContext
	{
		get
		{
			if (m_ICfPlayerContext == null && PlayerInterfacesWrapper.Value != null)
			{
				m_ICfPlayerContext = PlayerInterfacesWrapper.Value.GetComponent<CaptureFlagPlayerAiWrapper>().CfContext;
			}
			return m_ICfPlayerContext;
		}
	}

	protected ICfBaseCampContext curCfBaseCampContext
	{
		get
		{
			if (m_ICfBaseCampContext == null)
			{
				m_ICfBaseCampContext = curCfPlayerContext.GetMyCampContext();
			}
			return m_ICfBaseCampContext;
		}
	}

	protected override float Radius => curCfBaseCampContext.GetZoneAdministorContext().InfulenceRange();

	public override void OnAwake()
	{
		base.OnAwake();
		m_GuardingCenter = curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext().GetPosition();
	}

	protected override void HandleCounter_Utility()
	{
		m_Enmeys.Clear();
		List<IPlayerContext> enemiesNearBy = curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext().GetEnemiesNearBy();
		foreach (IPlayerContext item in enemiesNearBy)
		{
			m_Enmeys.Add(item);
		}
		float[] array = ArrayPool<float>.ClaimWithExactLength(m_Enmeys.Count);
		float[] array2 = ArrayPool<float>.ClaimWithExactLength(m_Enmeys.Count);
		PhysicCharacterController.CharacterBasicState[] array3 = ArrayPool<PhysicCharacterController.CharacterBasicState>.ClaimWithExactLength(m_Enmeys.Count);
		for (int i = 0; i < m_Enmeys.Count; i++)
		{
			array3[i] = m_Enmeys[i].GetCharacterBasicState();
			array[i] = 3f;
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

	protected override IPlayerContext ChooseAttackTarget()
	{
		IPlayerContext result = null;
		float num = float.MinValue;
		for (int i = 0; i < m_Enmeys.Count; i++)
		{
			IPlayerContext playerContext = m_Enmeys[i];
			float num2 = UtilityMovement.Uti_Distance(base.curUntilityCounter, base.curPlayerContext, playerContext) + UtilityMovement.Uti_Hp(base.curUntilityCounter, playerContext);
			if (num2 > num)
			{
				num = num2;
				result = playerContext;
			}
		}
		return result;
	}
}
