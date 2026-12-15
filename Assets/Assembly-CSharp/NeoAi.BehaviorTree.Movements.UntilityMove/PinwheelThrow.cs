using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class PinwheelThrow : DirectThrow
{
	protected bool m_PinWheeling = false;

	protected float m_PinWheelingBeginStamp = 0f;

	protected Vector3 m_PreHostToward = Vector3.zero;

	public new static readonly float r_ScaleDisDir = 8f;

	public new static readonly float r_ScaleAcDur = 10f;

	public override BehaviorType Behavior => BehaviorType.PinwheelThrow;

	protected float PinWheelingDur => base.RunningInSec - m_PinWheelingBeginStamp;

	public override void OnStart()
	{
		m_PinWheeling = false;
		m_PinWheelingBeginStamp = float.MaxValue;
		base.OnStart();
	}

	public override void OnInterrupt(Task runTask)
	{
		m_PinWheeling = false;
		m_PinWheelingBeginStamp = float.MaxValue;
		base.OnInterrupt(runTask);
	}

	protected override void DoThrow()
	{
		Vector3 vector = base.curPlayerContext.GetDirectToDeadZone();
		if (!throwValid_Dis() && !base.curSceneContext.IsPathPossible(base.curPlayerContext.GetPosition() + vector * 1f))
		{
			Vector3 vector2 = vector;
			Vector3 vector3 = vector;
			for (int i = 0; i < 5; i++)
			{
				vector2 = Matrix4x4.Rotate(Quaternion.Euler(0f, 10f, 0f)) * vector2;
				if (base.curSceneContext.IsPathPossible(base.curPlayerContext.GetPosition() + vector2 * 1f))
				{
					vector = vector2;
					break;
				}
				vector3 = Matrix4x4.Rotate(Quaternion.Euler(0f, -10f, 0f)) * vector3;
				if (base.curSceneContext.IsPathPossible(base.curPlayerContext.GetPosition() + vector3 * 1f))
				{
					vector = vector3;
					break;
				}
			}
		}
		if (base.curPlayerContext.GetDistanceToDeadZone() < 1.2f || m_PinWheeling)
		{
			if (!m_PinWheeling)
			{
				m_PinWheelingBeginStamp = base.RunningInSec;
			}
			m_PinWheeling = true;
			Vector3 vector4 = m_Target.GetSolidTransform().position - base.curPlayerContext.GetPosition();
			Vector3 normalized = new Vector3(vector4.x, 0f, vector4.z).normalized;
			vector = normalized * -1f;
		}
		Vector3 normalized2 = new Vector3(vector.x, 0f, vector.z).normalized;
		float x = normalized2.x;
		float z = normalized2.z;
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(x, z, jump: false, grab: true, punch: false, headPunch: false, kick: false, run: true);
		}
	}

	protected override void OnUpdateGrabbing()
	{
		base.OnUpdateGrabbing();
		if (base.curPlayerContext.GetDistanceToDeadZone() < 0.5f)
		{
			base.curSceneContext.SendEvent(SceneEvent.eventThrowComplete, base.curPlayerContext);
		}
	}

	protected override bool throwValid()
	{
		if (base.curPlayerContext.IsDeadZone() || base.curPlayerContext.GetDistanceToDeadZone() < 0.3f)
		{
			return true;
		}
		Vector3 vector = m_Target.GetSolidTransform().position - base.curPlayerContext.GetSolidTransform().position;
		Vector3 normalized = new Vector3(vector.x, 0f, vector.z).normalized;
		float num = Vector3.Dot(normalized, base.curPlayerContext.GetDirectToDeadZone());
		float num2 = Vector3.Dot(m_PreHostToward, base.curPlayerContext.GetDirectToDeadZone());
		bool flag = false;
		if (num > 0.6f && num - num2 > 0f && num - num2 < 0.2f)
		{
			flag = true;
		}
		m_PreHostToward = normalized;
		return flag && PinWheelingDur > 1.2f;
	}

	protected override float Utility()
	{
		if (base.IsRunning)
		{
			return 20f;
		}
		if (base.curPlayerContext.IsWeaponGrabbed())
		{
			return 0f;
		}
		m_Target = base.curPlayerCtrl.GetAttackTarget();
		if (m_Target == null)
		{
			return 0f;
		}
		return DirectThrow.UtilityFormula(Uti_PinwheelThrowDisUti(m_Target), r_ScaleDisDir, Uti_ActiveDuration(BehaviorType.PinwheelThrow), r_ScaleAcDur);
	}
}
