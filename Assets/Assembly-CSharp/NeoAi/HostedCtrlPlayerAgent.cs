using System;
using BehaviorDesigner.Runtime;
using Character;
using Pathfinding;
using UnityEngine;

namespace NeoAi;

[RequireComponent(typeof(NeoPath))]
public class HostedCtrlPlayerAgent : ControlledPlayerAgent, IHostedCtrlPlayer, PhysicCharacterController.ILeftHandGrabSomeoneCallback, PhysicCharacterController.IOnLeftHandReleaseCallback, PhysicCharacterController.IRightHandGrabSomeoneCallback, PhysicCharacterController.IOnRightHandReleaseCallback
{
	protected enum GrabPos
	{
		LeftHand,
		RightHand
	}

	private PhysicCharacterController m_PhysicCharacterController;

	private NeoPath m_NavMeshPath = null;

	protected SphereCollider m_PhysicCtrlHeadCollider = null;

	protected CapsuleCollider m_PhysicCtrlHipCollider = null;

	private IPlayerContext m_LeftHandGrabTarget = null;

	private IPlayerContext m_RightHandGrabTarget = null;

	protected GameObject m_PreLeftHandGrabObj = null;

	protected GameObject m_PreRightHandGrabObj = null;

	public override PhysicCharacterController physicCharacterController
	{
		get
		{
			if (m_PhysicCharacterController == null && MainController != null)
			{
				m_PhysicCharacterController = MainController.GetComponent<PhysicCharacterController>();
			}
			return m_PhysicCharacterController;
		}
	}

	public new NeoPath NavMeshPath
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

	protected Vector3 HeadPosition
	{
		get
		{
			if (physicCharacterController == null)
			{
				return Vector3.zero;
			}
			if (m_PhysicCtrlHeadCollider == null && physicCharacterController.GreenHead != null)
			{
				m_PhysicCtrlHeadCollider = physicCharacterController.GreenHead.GetComponent<SphereCollider>();
			}
			if (m_PhysicCtrlHeadCollider == null)
			{
				return Vector3.zero;
			}
			return physicCharacterController.GreenHead.transform.localToWorldMatrix * new Vector4(m_PhysicCtrlHeadCollider.center.x, m_PhysicCtrlHeadCollider.center.y, m_PhysicCtrlHeadCollider.center.z + 0.15f, 1f);
		}
	}

	protected Vector3 LeftHipBonePosition
	{
		get
		{
			if (m_PhysicCtrlHipCollider == null && physicCharacterController != null && physicCharacterController.GreenHip != null)
			{
				m_PhysicCtrlHipCollider = physicCharacterController.GreenHip.GetComponent<CapsuleCollider>();
			}
			if (m_PhysicCharacterController == null)
			{
				return Vector3.zero;
			}
			return m_PhysicCharacterController.GreenHip.transform.localToWorldMatrix * new Vector4(m_PhysicCtrlHipCollider.center.x - 0.25f, m_PhysicCtrlHipCollider.center.y, m_PhysicCtrlHipCollider.center.z - 0.1f, 1f);
		}
	}

	protected Vector3 RightHipBonePosition
	{
		get
		{
			if (m_PhysicCtrlHipCollider == null)
			{
				m_PhysicCtrlHipCollider = physicCharacterController.GreenHip.GetComponent<CapsuleCollider>();
			}
			if (m_PhysicCharacterController == null)
			{
				return Vector3.zero;
			}
			return m_PhysicCharacterController.GreenHip.transform.localToWorldMatrix * new Vector4(m_PhysicCtrlHipCollider.center.x + 0.25f, m_PhysicCtrlHipCollider.center.y, m_PhysicCtrlHipCollider.center.z - 0.1f, 1f);
		}
	}

	protected Vector3 LeftUpperArmBonePosition => m_PhysicCharacterController.GreenUpperArmL.transform.position;

	protected Vector3 RightUpperArmBonePosition => m_PhysicCharacterController.GreenUpperArmR.transform.position;

	protected Vector3 Toward
	{
		get
		{
			if (physicCharacterController == null)
			{
				return Vector3.forward;
			}
			return physicCharacterController.FacingDirection.normalized;
		}
	}

	protected Vector3 FeetPosition
	{
		get
		{
			if (physicCharacterController == null)
			{
				return base.transform.position;
			}
			Vector3 position = physicCharacterController.GreenLegL2.transform.position;
			Vector3 position2 = physicCharacterController.GreenLegR2.transform.position;
			return (position + position2) * 0.5f;
		}
	}

	protected Vector3 Velocity
	{
		get
		{
			if (physicCharacterController == null)
			{
				return Vector3.zero;
			}
			return physicCharacterController.CharacterVelocity;
		}
	}

	public IPlayerContext leftHandGrabTarget => m_LeftHandGrabTarget;

	public IPlayerContext rightHandGrabTarget => m_RightHandGrabTarget;

	public GameObject LeftHandGrabObject => m_PhysicCharacterController.ObjectGrabbedByLeftHand;

	public GameObject RightHandGrabObject => m_PhysicCharacterController.ObjectGrabbedByRightHand;

	public override PhysicCharacterController.CharacterBasicState GetCharacterBasicState()
	{
		return physicCharacterController.CBasicState;
	}

	public override Vector3 GetHeadPosition()
	{
		return HeadPosition;
	}

	public override Vector3 GetLeftHipBonePosition()
	{
		return LeftHipBonePosition;
	}

	public override Vector3 GetRightHipBonePosition()
	{
		return RightHipBonePosition;
	}

	public override Vector3 GetLeftUpperArmBonePosition()
	{
		return LeftUpperArmBonePosition;
	}

	public override Vector3 GetRightUpperArmBonePosition()
	{
		return RightUpperArmBonePosition;
	}

	public override bool IsGrabbing(IPlayerContext target)
	{
		if (target == null)
		{
			return false;
		}
		return m_LeftHandGrabTarget == target && m_RightHandGrabTarget == target;
	}

	protected virtual void FixedUpdate()
	{
		if (!(physicCharacterController == null))
		{
			m_Desc.SyncTransform(FeetPosition, Toward, Velocity);
			m_Desc.SyncStates(GetHp() > 0f, physicCharacterController.IsAirBorne, physicCharacterController.IsPunching, physicCharacterController.IsGrabbed, physicCharacterController.IsGrabbing, physicCharacterController.IsHeadButting, physicCharacterController.IsKicking, CharacterStates.Power, CharacterStates.MaxPower, CharacterStates.Health, CharacterStates.MaxHealth);
			if (m_PreLeftHandGrabObj != LeftHandGrabObject)
			{
				OnHandGrabGameObjModified(LeftHandGrabObject, m_PreLeftHandGrabObj, GrabPos.LeftHand);
				m_PreLeftHandGrabObj = LeftHandGrabObject;
			}
			if (m_PreRightHandGrabObj != RightHandGrabObject)
			{
				OnHandGrabGameObjModified(RightHandGrabObject, m_PreRightHandGrabObj, GrabPos.RightHand);
				m_PreRightHandGrabObj = RightHandGrabObject;
			}
		}
	}

	protected virtual void OnNextFramePositionCalculated(bool positionDirty1, bool positionDirty2, Vector3 nextFramePosition)
	{
	}

	void IHostedCtrlPlayer.DoBehavior(float moveX, float moveY, bool jump, bool grab, bool punch, bool headPunch, bool kick, bool run)
	{
	}

	void IHostedCtrlPlayer.EnablePathFinding(bool flag = true, bool clearBehavior = true)
	{
	}

	public virtual void Target(IPlayerContext target)
	{
	}

	public virtual void Target(IWeaponContext target)
	{
	}

	public virtual void Target(Vector3 targetPos, bool keepTarget = false)
	{
	}

	public virtual IPlayerContext GetAttackTarget()
	{
		return null;
	}

	public virtual void SetSteeringScore(float score)
	{
		m_Desc.SteeringScore = score;
	}

	public override bool IsWeaponGrabbed()
	{
		return physicCharacterController.WeaponGrabbed;
	}

	protected override void HandleCounter_CalculateNavNode()
	{
		if (AstarPath.active == null)
		{
			return;
		}
		NNConstraint nNConstraint = m_NNConstraint;
		nNConstraint.Reset();
		GraphNode node = AstarPath.active.GetNearest(NavMeshPath.GetFeetPosition(), nNConstraint).node;
		m_NavNode = node as TriangleMeshNode;
		if (m_NavNode != null)
		{
			Vector3 feetPosition = NavMeshPath.GetFeetPosition();
			if (Mathf.Abs(m_NavNode.ClosestPointOnNode(feetPosition).y - feetPosition.y) > 10f)
			{
				m_NavNode = null;
			}
		}
		nNConstraint.tags = 64;
		nNConstraint.distanceXZ = true;
		node = AstarPath.active.GetNearest(NavMeshPath.GetFeetPosition(), nNConstraint).node;
		if (node != null && node is PointNode)
		{
			m_ClimbNode = node as PointNode;
		}
		else
		{
			m_ClimbNode = null;
		}
	}

	public override void HandleCurrentGameState(GameStateManager.GameState gameState)
	{
		NeoPath navMeshPath = NavMeshPath;
		if (navMeshPath == null)
		{
			throw new NullReferenceException("NeoPath Error In HostedAiPlayerAgent");
		}
		if (gameState > GameStateManager.GameState.WinnerGenerated)
		{
			navMeshPath.ClearNeoMapStrategy();
		}
	}

	public override void EnterScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterEnter)
	{
		base.EnterScene(mainController, sceneController, afterEnter);
		BehaviorDesigner.Runtime.BehaviorTree component = GetComponent<BehaviorDesigner.Runtime.BehaviorTree>();
		if (component != null)
		{
			component.enabled = true;
		}
		NeoPath navMeshPath = NavMeshPath;
		if (navMeshPath == null)
		{
			throw new NullReferenceException("NeoPath Error In HostedCtrlPlayerAgent");
		}
		navMeshPath.CreateNeoMapStrategy(AiSceneController.SceneEnum());
		physicCharacterController.AddLeftHandGrabSomeoneCallback(this);
		physicCharacterController.AddLeftHandReleaseCallback(this);
		physicCharacterController.AddRightHandGrabSomeoneCallback(this);
		physicCharacterController.AddRightHandReleaseCallback(this);
	}

	public override void ExitScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterExit)
	{
		base.ExitScene(mainController, sceneController, afterExit);
		physicCharacterController.RemoveLeftHandGrabSomeoneCallback(this);
		physicCharacterController.RemoveLeftHandReleaseCallback(this);
		physicCharacterController.RemoveRightHandGrabSomeoneCallback(this);
		physicCharacterController.RemoveRightHandReleaseCallback(this);
	}

	protected GameObject OtherHandGrabObject(GrabPos grab)
	{
		return grab switch
		{
			GrabPos.LeftHand => RightHandGrabObject, 
			GrabPos.RightHand => LeftHandGrabObject, 
			_ => null, 
		};
	}

	protected virtual void OnHandGrabGameObjModified(GameObject obj, GameObject pre, GrabPos pos)
	{
	}

	public void OnLeftHandGrabSomeone(PhysicCharacterController targetPhy)
	{
		MainController component = targetPhy.transform.GetComponent<MainController>();
		if (component != null && component.aiFacade.CtrlType != 0)
		{
			m_LeftHandGrabTarget = component.aiFacade.Agent;
		}
	}

	public void OnLeftHandRelease()
	{
		m_LeftHandGrabTarget = null;
	}

	public void OnRightHandGrabSomeone(PhysicCharacterController targetPhy)
	{
		MainController component = targetPhy.transform.GetComponent<MainController>();
		if (component != null && component.aiFacade.CtrlType != 0)
		{
			m_RightHandGrabTarget = component.aiFacade.Agent;
		}
	}

	public void OnRightHandRelease()
	{
		m_RightHandGrabTarget = null;
	}

	public override void OnCharacterGrabbedWeaponTypeChanged(WeaponType oriWeaponName, WeaponType newWeaponName)
	{
		if (physicCharacterController == null)
		{
			return;
		}
		if (m_GrabbedWeapon != null)
		{
			m_GrabbedWeapon.OnWeaponAbandoned(this);
		}
		m_GrabbedWeapon = null;
		if (!(physicCharacterController.grabbedWeaponGo == null) && newWeaponName != 0)
		{
			m_GrabbedWeapon = physicCharacterController.grabbedWeaponGo.GetComponent<WeaponAgent>();
			if (m_GrabbedWeapon != null)
			{
				m_GrabbedWeapon.OnWeaponEquipped(this);
			}
		}
	}
}
