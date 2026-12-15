using System;
using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using UnityEngine;

namespace NeoAi.BehaviorTree.Composite;

[TaskCategory("NeoAi")]
[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
public class AttackUtilitySelector : NeoUtilitySelector
{
	public readonly float chooseTargetGapTotal = 1f;

	public readonly float checkTargetGapTotal = 0.01666f;

	public readonly float utilityGapTotal = 0.2f;

	public readonly float searchDisBounsGapTotal = 0.5f;

	public readonly float radius = 15f;

	protected float m_RadiusBouns = 0f;

	protected const int s_SurroundEnemyThreshold = 6;

	protected int m_SurroundEnemyCheck = 0;

	public readonly float r_scaleHost = 4f;

	public readonly float r_scaleEnemy = 4f;

	public readonly float r_scaleDeDur = 8f;

	public readonly float r_scaleAcDur = 7f;

	public readonly float r_scaleWeapon = 3f;

	protected virtual float Radius => radius + m_RadiusBouns;

	public override BehaviorType Behavior => BehaviorType.AttackSelector;

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterCounter(HandleCounter_ChooseTarget, chooseTargetGapTotal, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_CheckTarget, checkTargetGapTotal, Counter.CountDown.UpdateTime);
		base.curPlayerContext.AddAction(HandleCounter_Utility, utilityGapTotal);
		base.curPlayerContext.AddAction(HandleCounter_SearchBouns, searchDisBounsGapTotal);
	}

	public override void OnStart()
	{
		HandleCounter_ChooseTarget();
		base.OnStart();
	}

	public override void InterruptTask(Task runTask)
	{
		HandleCounter_ChooseTarget();
		base.InterruptTask(runTask);
	}

	public override void OnInterrupt(Task runTask)
	{
		base.OnInterrupt(runTask);
	}

	protected void HandleCounter_SurroundEnmeyCheck()
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, 16f);
		if (list.Count >= 3)
		{
			m_SurroundEnemyCheck++;
		}
		else if (m_SurroundEnemyCheck > 0)
		{
			m_SurroundEnemyCheck--;
		}
		ListPool<IPlayerContext>.Release(list);
	}

	protected virtual void HandleCounter_SearchBouns()
	{
		if (base.IsRunning && m_UpdateingInSec > 5f)
		{
			m_RadiusBouns = Mathf.Clamp01(m_RadiusBouns - 0.5f);
		}
		if (!base.IsRunning && m_UnUpdateingInSec > 5f)
		{
			m_RadiusBouns = Mathf.Clamp01(m_RadiusBouns + 0.5f);
		}
	}

	protected void HandleCounter_ChooseTarget()
	{
		base.curPlayerCtrl.Target(ChooseAttackTarget());
	}

	protected void HandleCounter_CheckTarget()
	{
		if (base.curPlayerCtrl.GetAttackTarget() == null)
		{
			m_ActionUtilityValue = 0f;
		}
		else if (!base.curPlayerContext.IsReachable(base.curPlayerCtrl.GetAttackTarget(), base.curSceneContext))
		{
			m_ActionUtilityValue = 0f;
		}
	}

	protected virtual void HandleCounter_Utility()
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		List<IPlayerContext> list2 = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, Radius * Radius);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			IPlayerContext playerContext = list.ElementAt(num);
			if (!base.curPlayerContext.IsReachable(playerContext, base.curSceneContext))
			{
				list.RemoveAt(num);
				continue;
			}
			if (playerContext.IsDangerZone() && playerContext.GetMatchScore() <= base.curPlayerContext.GetMatchScore())
			{
				list.RemoveAt(num);
				continue;
			}
			if (playerContext.IsGrabbed())
			{
				IPlayerContext grabbingPlayer = base.curSceneContext.GetGrabbingPlayer(new AgentId(playerContext.GetId()));
				if (grabbingPlayer != null && !grabbingPlayer.IsEnemy(base.curPlayerContext))
				{
					list.RemoveAt(num);
					continue;
				}
			}
			list2.Clear();
			playerContext.GetAllEnemys(list2, 64f);
			if (list2.Count >= 3 && list.Count > 1)
			{
				list.RemoveAt(num);
			}
		}
		ListPool<IPlayerContext>.Release(list2);
		if (list.Count == 0 || m_SurroundEnemyCheck > 6)
		{
			ListPool<IPlayerContext>.Release(list);
			m_ActionUtilityValue = 0f;
			return;
		}
		float[] array = ArrayPool<float>.ClaimWithExactLength(list.Count);
		float[] array2 = ArrayPool<float>.ClaimWithExactLength(list.Count);
		PhysicCharacterController.CharacterBasicState[] array3 = ArrayPool<PhysicCharacterController.CharacterBasicState>.ClaimWithExactLength(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			array3[i] = list[i].GetCharacterBasicState();
			array[i] = UtilityMovement.Uti_Hp(base.curUntilityCounter, list[i]);
			array2[i] = UtilityMovement.Uti_Distance(base.curUntilityCounter, base.curPlayerContext, list[i]);
		}
		m_ActionUtilityValue = UtilityFormula(UtilityMovement.Uti_Hp(base.curUntilityCounter, base.curPlayerContext), UtilityMovement.Uti_Power(base.curUntilityCounter, base.curPlayerContext), r_scaleHost, (base.curPlayerContext.GetWeapon() != null) ? 1f : 0f, r_scaleWeapon, array3, array, array2, r_scaleEnemy, UtilityMovement.Uti_DeactiveDuration(base.curUntilityCounter, Behavior, UtilityMovement.DurationUti.GapRuning), r_scaleDeDur, UtilityMovement.Uti_ActiveDuration(base.curUntilityCounter, Behavior), r_scaleAcDur);
		ListPool<IPlayerContext>.Release(list);
		ArrayPool<float>.Release(ref array);
		ArrayPool<float>.Release(ref array2);
		ArrayPool<PhysicCharacterController.CharacterBasicState>.Release(ref array3);
	}

	protected virtual IPlayerContext ChooseAttackTarget()
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		List<IPlayerContext> list2 = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, Radius * Radius);
		List<IPlayerContext>.Enumerator enumerator = list.GetEnumerator();
		float num = float.MaxValue;
		IPlayerContext result = null;
		while (enumerator.MoveNext())
		{
			IPlayerContext current = enumerator.Current;
			if (base.curPlayerContext != current && base.curPlayerContext.IsReachable(current, base.curSceneContext))
			{
				list2.Clear();
				current.GetAllEnemys(list2, 16f);
				float num2 = (current.GetPosition() - base.curPlayerContext.GetPosition()).magnitude - UtilityMovement.Uti_Afk(current.GetNormalizedUtilityContext()) * 5f + UtilityMovement.Uti_MatchScore(base.curPlayerContext.GetNormalizedUtilityContext(), base.curPlayerContext, current) * (current.IsDangerZone() ? 20f : 0.5f) + ((current.GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Unconcious) ? 10f : 0f) + (float)list2.Count * 2f;
				if (num > num2)
				{
					num = num2;
					result = current;
				}
			}
		}
		ListPool<IPlayerContext>.Release(list);
		ListPool<IPlayerContext>.Release(list2);
		return result;
	}

	public static float UtilityFormula(float normalizedHp, float normalizedPower, float scaleHost, float normalizedWeapon, float scaleWeapon, PhysicCharacterController.CharacterBasicState[] enemyStates, float[] normalizedEnemyHps, float[] normalizedEnemyDiss, float scaleEnemy, float normalizedDeDur, float scaleDeDur, float normalizedDur, float scaleAcDur)
	{
		if (enemyStates.Length != normalizedEnemyHps.Length)
		{
			throw new Exception("AttackUtilitySelector UtilityFormula Param Error");
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < normalizedEnemyHps.Length; i++)
		{
			if (normalizedEnemyDiss[i] > 0.9f)
			{
				if (enemyStates[i] == PhysicCharacterController.CharacterBasicState.Unconcious)
				{
					num2++;
				}
				else
				{
					num++;
				}
			}
		}
		for (int j = 0; j < normalizedEnemyHps.Length; j++)
		{
			float num3 = ((enemyStates[j] == PhysicCharacterController.CharacterBasicState.Unconcious) ? (Mathf.Clamp(num, 0.5f, 3f) * scaleEnemy) : scaleEnemy);
			float num4 = normalizedEnemyHps[j] + num3 * normalizedEnemyDiss[j];
			normalizedEnemyHps[j] = num4;
		}
		float num5 = 0f;
		QuickSort<float>.sort(normalizedEnemyHps);
		for (int num6 = normalizedEnemyHps.Length - 1; num6 > Math.Max(-1, normalizedEnemyHps.Length - 1 - 3); num6--)
		{
			num5 += normalizedEnemyHps[num6];
		}
		return (1f - normalizedHp) * (1f - normalizedPower) * scaleHost + (1f - normalizedPower) * num5 + normalizedWeapon * scaleWeapon + normalizedDeDur * scaleDeDur + normalizedDur * scaleAcDur + 1f;
	}
}
