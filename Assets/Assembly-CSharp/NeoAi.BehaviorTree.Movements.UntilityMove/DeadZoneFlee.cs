using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Pathfinding;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class DeadZoneFlee : UtilityMovement
{
	protected bool m_preUpdateGrabing = false;

	[SerializeField]
	private readonly float r_scaleDeadZone = 20f;

	[SerializeField]
	private readonly float r_scaleInertia = 5f;

	public override BehaviorType Behavior => BehaviorType.DeadZoneFlee;

	public override void OnAwake()
	{
		base.OnAwake();
		m_IsSteerDir = false;
	}

	public override void OnStart()
	{
		base.curPlayerCtrl.Target(ChooseTarget());
		base.OnStart();
	}

	public override void InterruptTask(Task runTask)
	{
		base.curPlayerCtrl.Target(ChooseTarget());
		base.InterruptTask(runTask);
	}

	public override TaskStatus OnUpdate()
	{
		if (HasArrived())
		{
			base.curSceneContext.SendEvent(SceneEvent.eventDeadZoneFleeComplete, base.curPlayerContext);
		}
		return base.OnUpdate();
	}

	protected virtual Vector3 ChooseTarget()
	{
		return base.curSceneContext.GetSafeZone(base.curPlayerContext, delegate(SafeZoneHint x)
		{
			float num = 50f / Mathf.Max(1f, (base.curPlayerContext.GetPosition() - x.Position).sqrMagnitude);
			float num2 = 0f;
			List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
			base.curPlayerContext.GetAllEnemys(list, 400f);
			for (int i = 0; i < list.Count; i++)
			{
				IPlayerContext playerContext = list[i];
				num2 += (playerContext.GetPosition() - x.Position).sqrMagnitude / 20f;
			}
			ListPool<IPlayerContext>.Release(list);
			return num * Random.Range(0.75f, 1.25f) + num2;
		});
	}

	protected override Vector3 NextFramePos()
	{
		if (base.RunningInSec < 0.2f)
		{
			return base.curPlayerContext.GetPosition();
		}
		return base.NextFramePos();
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		bool flag = base.curPlayerContext.IsClimbing();
		if (NeedDiscardWeapon())
		{
			flag = !m_preUpdateGrabing;
		}
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, base.curPlayerContext.IsClimbing() || jumpByHeight, flag, punch: false, headPunch: false, kick: false, run: false);
		}
		m_preUpdateGrabing = flag;
	}

	protected bool NeedDiscardWeapon()
	{
		return base.curPlayerContext.GetWeapon() != null && base.curPlayerContext.IsWeaponGrabbed() && base.curPlayerContext.IsWillReachingClimbNode();
	}

	protected override float Utility()
	{
		bool flag = base.IsRunning && base.curPlayerContext.GetDistanceToDeadZone() < 2.5f;
		return UtilityFormula(base.curPlayerContext.IsDeadZone() || flag, r_scaleDeadZone, Uti_ActiveDuration(BehaviorType.DeadZoneFlee), r_scaleInertia);
	}

	public static float UtilityFormula(bool isDeadZone, float scaleInDeadZone, float normalizedAcDur, float scaleAcDur)
	{
		return (isDeadZone ? 1f : 0f) * scaleInDeadZone + normalizedAcDur * scaleAcDur;
	}
}
