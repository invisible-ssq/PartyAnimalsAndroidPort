using System;
using BehaviorDesigner.Runtime;
using Character;
using Pathfinding;
using UnityEngine;

namespace NeoAi;

public class AiPlayerAgent : PlayerAgent, MainController.IHealthForDisplayChangedCallbacks, MainController.ICharacterHealthCallbacks, MainController.ICharacterStateChangeCallbacks
{
	protected NeoPath m_NavMeshPath = null;

	protected float m_UnderAttackRecover = 1f;

	protected readonly float s_AgentMaxHeatlh = 200f;

	protected WeaponAgent m_GrabbedWeapon = null;

	public IPlayerContext Context => this;

	public override Disposition Disposition
	{
		get
		{
			return m_Disposition;
		}
		set
		{
			if (value.IsAi())
			{
				m_Disposition = value;
			}
		}
	}

	public NeoPath NavMeshPath
	{
		get
		{
			if (m_NavMeshPath == null)
			{
				m_NavMeshPath = GetComponent<NeoPath>();
			}
			return m_NavMeshPath;
		}
	}

	protected AiPlayerAgent()
	{
		m_Desc = new AiPlayerDescriptor();
	}

	protected override void Update()
	{
		base.Update();
		if (m_UnderAttackRecover > 0f)
		{
			m_UnderAttackRecover -= Time.deltaTime;
			if (m_UnderAttackRecover < 0f)
			{
				m_Desc.UnderAttack = false;
			}
		}
	}

	public override Vector3 GetForward()
	{
		return m_Desc.Forward;
	}

	public override Vector3 GetPosition()
	{
		return m_Desc.Position;
	}

	public override float GetStopDistanceToTarget()
	{
		return m_Desc.StopDistanceToTarget;
	}

	public override float GetSteeringScore()
	{
		return m_Desc.SteeringScore;
	}

	public override float GetHp()
	{
		return m_Desc.Hp;
	}

	public override float GetHpMax()
	{
		return m_Desc.HpMax;
	}

	public override float GetPower()
	{
		return m_Desc.Power;
	}

	public override float GetPowerMax()
	{
		return m_Desc.HpMax;
	}

	public override float GetActionRadius()
	{
		return m_Desc.ActionRadius;
	}

	public override Vector3 GetVelocity()
	{
		return m_Desc.Velocity;
	}

	public override bool IsAlive()
	{
		return m_Desc.isAlive;
	}

	public override bool IsGrabbed()
	{
		return m_Desc.isGrabbed;
	}

	public override bool IsGrabbing(IPlayerContext target)
	{
		return (target as PlayerAgent).GetDesc().isGrabbed;
	}

	public override bool IsJump()
	{
		return m_Desc.isJump;
	}

	public override bool IsKick()
	{
		return m_Desc.isKick;
	}

	public override bool IsPunch()
	{
		return m_Desc.isPunch;
	}

	public override bool IsHeadbutt()
	{
		return m_Desc.isHeadbutt;
	}

	public override bool IsWeaponGrabbed()
	{
		return false;
	}

	public override bool IsWillReachingClimbNode()
	{
		return false;
	}

	public override INavPathContext GetNavPathContext()
	{
		return null;
	}

	public override bool IsAi()
	{
		return true;
	}

	public override int GetId()
	{
		return m_Desc.Id;
	}

	public override int GetTeamId()
	{
		return m_Desc.TeamId;
	}

	public override float AttackPriortyValue(IPlayerContext target)
	{
		return 0f;
	}

	public override bool IsEnemy(IPlayerContext target)
	{
		return m_Desc.TeamId != target.GetTeamId();
	}

	public override bool IsActionInGroup()
	{
		return m_Desc.ActionGroup.Count > 1;
	}

	public override Transform GetSolidTransform()
	{
		return MainController.rigidbodyHipTransform;
	}

	public override Vector3 GetHeadPosition()
	{
		return Vector3.zero;
	}

	public override Vector3 GetLeftHipBonePosition()
	{
		return Vector3.zero;
	}

	public override Vector3 GetRightHipBonePosition()
	{
		return Vector3.zero;
	}

	public override Vector3 GetLeftUpperArmBonePosition()
	{
		return Vector3.zero;
	}

	public override Vector3 GetRightUpperArmBonePosition()
	{
		return Vector3.zero;
	}

	public override IWeaponContext GetWeapon()
	{
		return m_GrabbedWeapon;
	}

	public override bool IsClimbing()
	{
		return false;
	}

	public override bool IsUnbalance()
	{
		return false;
	}

	public override bool IsUnderAttack()
	{
		return m_Desc.UnderAttack;
	}

	public override void EnterScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterEnter)
	{
		base.EnterScene(mainController, sceneController, afterEnter);
		MainController = mainController;
		mainController.AddHealthForDisplayChangedCallbacks(this);
		mainController.AddPlayerCallbacks(this);
		mainController.AddCharacterStatChangeCallback(this);
		afterEnter?.Invoke(GetDesc());
	}

	public override void ExitScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterExit)
	{
		base.ExitScene(mainController, sceneController, afterExit);
		mainController.RemoveHealthForDisplayChangedCallback(this);
		mainController.RemovePlayerCallback(this);
		mainController.RemoveCharacterStatChangeCallback(this);
		afterExit?.Invoke(GetDesc());
	}

	void MainController.IHealthForDisplayChangedCallbacks.OnHealthForDisplayChanged(int healthForDisplay)
	{
		if (m_Desc.Hp * s_AgentMaxHeatlh < (float)healthForDisplay)
		{
			m_UnderAttackRecover = 1f;
			m_Desc.UnderAttack = true;
		}
		m_Desc.Hp = (float)healthForDisplay * 1f / s_AgentMaxHeatlh;
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		m_Desc.isAlive = false;
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
		m_Desc.isAlive = true;
	}

	public override void HandleCurrentGameState(GameStateManager.GameState gameState)
	{
		GetComponent<BehaviorDesigner.Runtime.BehaviorTree>().enabled = false;
	}

	public virtual void OnCharacterNameChanged(MainController mainController)
	{
	}

	public virtual void OnCharacterColorChanged(int oriColorIndex, int newColorIndex)
	{
	}

	public virtual void OnCharacterGrabbedWeaponTypeChanged(WeaponType oriWeaponName, WeaponType newWeaponName)
	{
	}
}
