using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using NeoAi.CaptureFlag;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
internal class CfAttackSelector : CaptureFlagSelector
{
	public readonly float utilityGapTotal = 0.2f;

	public readonly float r_scaleProtect = 4f;

	public readonly float r_scaleAttack = 4f;

	public override BehaviorType Behavior => BehaviorType.CfAttackSelector;

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterCounter(HandleCounter_ChooseTarget, 5f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_CheckTargetValid, 0.5f, Counter.CountDown.UpdateTime);
		base.curPlayerContext.AddAction(HandleCounter_Utility, utilityGapTotal);
	}

	protected void HandleCounter_ChooseTarget()
	{
		base.curCfPlayerCtrl.AttackTarget(ChooseAttackTarget(1f, 2.5f, 1f));
	}

	protected void HandleCounter_CheckTargetValid()
	{
		if (!CheckAttackTargetValid())
		{
			base.curCfPlayerCtrl.AttackTarget(ChooseAttackTarget(1f, 2.5f, 1f));
		}
		if (base.curPlayerCtrl.GetAttackTarget() == null)
		{
			m_ActionUtilityValue = 0f;
		}
	}

	protected void HandleCounter_Utility()
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		List<IPlayerContext> list2 = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, float.MaxValue);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			IPlayerContext playerContext = list.ElementAt(num);
			if (!base.curPlayerContext.IsReachable(playerContext, base.curSceneContext))
			{
				list.RemoveAt(num);
			}
			else if (playerContext.IsGrabbed())
			{
				IPlayerContext grabbingPlayer = base.curSceneContext.GetGrabbingPlayer(new AgentId(playerContext.GetId()));
				if (grabbingPlayer != null && !grabbingPlayer.IsEnemy(base.curPlayerContext))
				{
					list.RemoveAt(num);
				}
			}
		}
		if (list.Count == 0)
		{
			ListPool<IPlayerContext>.Release(list);
			ListPool<IPlayerContext>.Release(list2);
			m_ActionUtilityValue = 0f;
			return;
		}
		bool[] array = ArrayPool<bool>.ClaimWithExactLength(list.Count);
		float[] array2 = ArrayPool<float>.ClaimWithExactLength(list.Count);
		float[] array3 = ArrayPool<float>.ClaimWithExactLength(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			list2.Clear();
			float num2 = 0f;
			float num3 = UtilityMovement.Uti_Distance(base.curUntilityCounter, base.curPlayerContext, list[i]);
			if (num2 < num3)
			{
				num2 = num3;
			}
			if (base.curCfPlayerContext.GetEnemyCampContext() != null)
			{
				float num4 = UtilityMovement.Uti_Distance(base.curUntilityCounter, list[i].GetPosition(), base.curCfPlayerContext.GetEnemyCampContext().GetZoneAdministorContext().GetPosition());
				if (num2 < num4)
				{
					num2 = num4;
				}
			}
			float num5 = UtilityMovement.Uti_Distance(base.curUntilityCounter, list[i].GetPosition(), base.curCfSceneContext.GetCampContext(Zone.MiningArea).GetPosition());
			if (num2 < num5)
			{
				num2 = num5;
			}
			array[i] = base.curCfSceneContext.GetCfPlayer(list[i]).IsTreasureGrabbed();
			array3[i] = num2;
			array2[i] = 0f;
			list[i].GetAllEnemys(list2, 100f);
			for (int j = 0; j < list2.Count; j++)
			{
				IPlayerContext playerContext2 = list2[j];
				ICfPlayerContext cfPlayer = base.curCfSceneContext.GetCfPlayer(playerContext2);
				array2[i] += ((cfPlayer.GetProfession() == Profession.DeliverBoy) ? 1f : 0f) * UtilityMovement.Uti_Distance(base.curUntilityCounter, playerContext2, list[i]);
			}
		}
		m_ActionUtilityValue = UtilityFormula(array, array3, r_scaleProtect, array2, r_scaleAttack);
		ListPool<IPlayerContext>.Release(list);
		ListPool<IPlayerContext>.Release(list2);
		ArrayPool<bool>.Release(ref array);
		ArrayPool<float>.Release(ref array2);
		ArrayPool<float>.Release(ref array3);
	}

	protected ICfPlayerContext ChooseAttackTarget(float disScale, float treasureScale, float dangerScale)
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		List<IPlayerContext> list2 = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, float.MaxValue);
		List<IPlayerContext>.Enumerator enumerator = list.GetEnumerator();
		float num = float.MaxValue;
		ICfPlayerContext result = null;
		while (enumerator.MoveNext())
		{
			list2.Clear();
			IPlayerContext current = enumerator.Current;
			ICfPlayerContext cfPlayer = base.curCfSceneContext.GetCfPlayer(enumerator.Current);
			if (base.curPlayerContext.IsReachable(current, base.curSceneContext))
			{
				float num2 = 0f;
				current.GetAllEnemys(list2, 100f);
				for (int i = 0; i < list2.Count; i++)
				{
					IPlayerContext player = list2[i];
					ICfPlayerContext cfPlayer2 = base.curCfSceneContext.GetCfPlayer(player);
					num2 += (cfPlayer2.IsTreasureGrabbed() ? 1f : 0f) * dangerScale;
				}
				float num3 = (current.GetPosition() - base.curPlayerContext.GetPosition()).magnitude * disScale + (cfPlayer.IsTreasureGrabbed() ? treasureScale : 0f) + num2;
				if (current.GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Unconcious)
				{
					num3 *= 0.2f;
				}
				if (num > num3)
				{
					num = num3;
					result = cfPlayer;
				}
			}
		}
		ListPool<IPlayerContext>.Release(list);
		ListPool<IPlayerContext>.Release(list2);
		return result;
	}

	protected bool CheckAttackTargetValid()
	{
		IPlayerContext attackTarget = base.curPlayerCtrl.GetAttackTarget();
		if (attackTarget == null)
		{
			return false;
		}
		if (!base.curPlayerContext.IsReachable(attackTarget, base.curSceneContext))
		{
			return false;
		}
		if (attackTarget.GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Unconcious)
		{
			return false;
		}
		return true;
	}

	public static float UtilityFormula(bool[] treasureGrabbingFlags, float[] normalizedDiss, float scaleProtect, float[] dangerousWeight, float scaleAttack)
	{
		float num = 0f;
		for (int i = 0; i < treasureGrabbingFlags.Length; i++)
		{
			num += (treasureGrabbingFlags[i] ? 1f : 0f) * scaleProtect;
			num += normalizedDiss[i] * scaleProtect * 0.5f;
		}
		float num2 = 0f;
		for (int j = 0; j < dangerousWeight.Length; j++)
		{
			num2 += dangerousWeight[j] * scaleAttack;
		}
		return num + num2;
	}
}
