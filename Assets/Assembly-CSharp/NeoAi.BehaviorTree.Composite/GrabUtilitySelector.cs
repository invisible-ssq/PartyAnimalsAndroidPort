using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using UnityEngine;

namespace NeoAi.BehaviorTree.Composite;

[TaskCategory("NeoAi")]
[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
public class GrabUtilitySelector : NeoUtilitySelector
{
	public readonly float utilityGapTotal = 0.05f;

	public readonly float radius = 30f;

	protected readonly int m_ErrorGrabThreshold = 8;

	protected int m_ErrorGrabValue = 0;

	protected IPlayerContext m_Target = null;

	protected bool m_ResetFlag = false;

	public readonly float r_ScaleDisDir = 8f;

	public readonly float r_ScaleAcDur = 7f;

	public readonly float r_ScaleDeDur = 3f;

	public override BehaviorType Behavior => BehaviorType.GrabSelector;

	public override void OnAwake()
	{
		base.OnAwake();
		base.curPlayerContext.AddAction(HandleCounter_Utility, utilityGapTotal);
		RegisterCounter(HandleCounter_ErrorGrabCheck, 0.15f, Counter.CountDown.UpdateTime);
		base.curPlayerContext.AddAction(HandleCounter_ErrorGrabDecay, 0.5f);
		RegisterCounter(HandleCounter_InertiaGrabCheck, 2f, Counter.CountDown.UpdateTime);
		base.curSceneContext.RegisterEvent<IPlayerContext>(SceneEvent.eventThrowComplete, HandleEvent_ThrowComplete);
		base.curSceneContext.RegisterEvent<IPlayerContext>(SceneEvent.eventThrowObstruct, HandleEvent_ThrowObstruct);
	}

	public override void OnStart()
	{
		m_Target = ChooseTarget();
		base.curPlayerCtrl.Target(m_Target);
		base.OnStart();
	}

	public override void InterruptTask(Task runTask)
	{
		m_Target = ChooseTarget();
		base.curPlayerCtrl.Target(m_Target);
		base.InterruptTask(runTask);
	}

	public override void OnInterrupt(Task runTask)
	{
		m_Target = null;
		base.OnInterrupt(runTask);
	}

	public override TaskStatus OnUpdate()
	{
		return base.OnUpdate();
	}

	protected IPlayerContext ChooseTarget()
	{
		IPlayerContext playerContext = null;
		float num = float.MinValue;
		Dictionary<AgentId, IPlayerContext> players = base.curSceneContext.GetPlayers();
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		foreach (KeyValuePair<AgentId, IPlayerContext> item in players)
		{
			IPlayerContext value = item.Value;
			if (!base.curSceneContext.IsEnemy(value, base.curPlayerContext) || value.GetCharacterBasicState() != 0 || !base.curPlayerContext.IsReachable(value, base.curSceneContext) || value.IsGrabbed() || (value.IsDangerZone() && value.GetMatchScore() <= base.curPlayerContext.GetMatchScore()))
			{
				continue;
			}
			list.Clear();
			value.GetAllEnemys(list, 25f);
			if (list.Count < 3)
			{
				float num2 = value.GetDistanceToDeadZone() + (base.curPlayerContext.GetPosition() - value.GetPosition()).magnitude;
				if (playerContext == null || num2 < num)
				{
					playerContext = value;
					num2 = num;
				}
			}
		}
		ListPool<IPlayerContext>.Release(list);
		return playerContext;
	}

	protected virtual void HandleCounter_ErrorGrabCheck()
	{
		if (base.curPlayerContext.GetLeftHandGrabingPlayer() != null && base.curPlayerContext.GetLeftHandGrabingPlayer() != m_Target)
		{
			m_ErrorGrabValue++;
		}
		if (base.curPlayerContext.GetRightHandGrabingPlayer() != null && base.curPlayerContext.GetRightHandGrabingPlayer() != m_Target)
		{
			m_ErrorGrabValue++;
		}
		if (m_Target != null && m_Target.IsGrabbed())
		{
			IPlayerContext grabbingPlayer = base.curSceneContext.GetGrabbingPlayer(new AgentId(m_Target.GetId()));
			if (grabbingPlayer != null && grabbingPlayer != base.curPlayerContext)
			{
				m_ErrorGrabValue += m_ErrorGrabThreshold;
			}
			if (grabbingPlayer == null)
			{
				m_ErrorGrabValue++;
			}
		}
	}

	protected virtual void HandleCounter_ErrorGrabDecay()
	{
		m_ErrorGrabValue = Mathf.Max(m_ErrorGrabValue - 1, 0);
	}

	protected void HandleCounter_InertiaGrabCheck()
	{
		if (m_Target != null && m_Target.GetCharacterBasicState() != 0)
		{
			m_ResetFlag = true;
		}
	}

	protected virtual void HandleCounter_Utility()
	{
		if (base.curPlayerContext.IsWeaponGrabbed())
		{
			m_ActionUtilityValue = 0f;
			return;
		}
		if (m_ErrorGrabValue >= m_ErrorGrabThreshold)
		{
			m_ActionUtilityValue = 0f;
			return;
		}
		if (m_ResetFlag)
		{
			m_ResetFlag = false;
			m_ActionUtilityValue = 0f;
			return;
		}
		IPlayerContext playerContext = null;
		if (base.IsRunning && m_Target != null)
		{
			playerContext = m_Target;
			if (!IsValidForGrab(playerContext))
			{
				m_ActionUtilityValue = 0f;
				return;
			}
		}
		else
		{
			List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
			list.Clear();
			base.curPlayerContext.GetAllEnemys(list, radius * radius);
			for (int i = 0; i < list.Count; i++)
			{
				IPlayerContext playerContext2 = list.ElementAt(i);
				if (IsValidForGrab(playerContext2) && (playerContext == null || playerContext2.GetDistanceToDeadZone() < playerContext.GetDistanceToDeadZone()))
				{
					playerContext = playerContext2;
				}
			}
			ListPool<IPlayerContext>.Release(ref list);
		}
		if (playerContext == null)
		{
			m_ActionUtilityValue = 0f;
		}
		else
		{
			m_ActionUtilityValue = UtilityFormula(UtilityMovement.Uti_SolidPower(base.curUntilityCounter, base.curPlayerContext), UtilityMovement.Uti_Distance(base.curUntilityCounter, base.curPlayerContext, playerContext), UtilityMovement.Uti_DeadZoneDistance(base.curUntilityCounter, playerContext), r_ScaleDisDir, UtilityMovement.Uti_DeactiveDuration(base.curUntilityCounter, Behavior, UtilityMovement.DurationUti.GapRuning), r_ScaleDeDur, UtilityMovement.Uti_ActiveDuration(base.curUntilityCounter, BehaviorType.GrabSelector), r_ScaleAcDur);
		}
	}

	protected void HandleEvent_ThrowComplete(IPlayerContext owner)
	{
		if (base.curPlayerContext == owner)
		{
			m_ResetFlag = true;
		}
	}

	protected void HandleEvent_ThrowObstruct(IPlayerContext owner)
	{
		if (base.curPlayerContext == owner)
		{
			m_ResetFlag = true;
		}
	}

	protected bool IsValidForGrab(IPlayerContext context)
	{
		if (context.GetCharacterBasicState() != 0)
		{
			return false;
		}
		if (!base.curPlayerContext.IsReachable(context, base.curSceneContext))
		{
			return false;
		}
		IPlayerContext grabbingPlayer = base.curSceneContext.GetGrabbingPlayer(new AgentId(context.GetId()));
		if (grabbingPlayer != null && grabbingPlayer.GetId() != base.curPlayerContext.GetId() && Random.Range(0f, 100f) > 95f)
		{
			return false;
		}
		if (context.IsDangerZone() && context.GetMatchScore() <= base.curPlayerContext.GetMatchScore())
		{
			return false;
		}
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		list.Clear();
		base.curSceneContext.GetAttackingMembers(context, list);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			IPlayerContext playerContext = list[i];
			if (playerContext.IsBehaviorUsing(BehaviorType.GrabSelector))
			{
				num++;
			}
		}
		ListPool<IPlayerContext>.Release(list);
		return true;
	}

	public static float UtilityFormula(float normalizedPower, float normalizedBetweenDis, float normalizedDeadZoneDis, float scaleDis, float normalizedDeDur, float scaleDeDur, float normalizedDur, float scaleAcDur)
	{
		return Mathf.Clamp01(normalizedPower + 0.25f) * normalizedBetweenDis * normalizedDeadZoneDis * scaleDis + Mathf.Clamp01(normalizedPower + 0.5f) * normalizedDur * scaleAcDur + normalizedDeDur * scaleDeDur;
	}
}
