using System;
using System.Collections;
using BehaviorDesigner.Runtime;
using Character;
using Pathfinding;
using UnityEngine;

namespace NeoAi;

public class HostedAiPlayerAgent : AiPlayerAgent, IHostedCtrlPlayer, INavPathContext, PhysicCharacterController.ILeftHandGrabSomeoneCallback, PhysicCharacterController.IOnLeftHandReleaseCallback, PhysicCharacterController.IRightHandGrabSomeoneCallback, PhysicCharacterController.IOnRightHandReleaseCallback
{
	protected enum GrabPos
	{
		LeftHand,
		RightHand
	}

	protected Vector3 m_PreDest = Vector3.zero;

	protected float m_PreMoveX = 0f;

	protected float m_PreMoveY = 0f;

	protected bool m_PreJump = false;

	protected bool m_PreGrab = false;

	protected bool m_PrePunch = false;

	protected bool m_PreHeadPunch = false;

	protected bool m_PreKick = false;

	protected bool m_PreRun = false;

	private bool m_IsFreeze = false;

	private bool m_IsJumping = false;

	private bool m_IsPrepJump = false;

	private PointNode m_JumpStart = null;

	private PointNode m_JumpEnd = null;

	private Vector3 m_JumpDirection;

	private bool m_NeedKick = false;

	private bool m_IsClimbing;

	private Vector3 m_ClimbDirection;

	private float m_ClimbInertiaTime = 0f;

	private const float ClimbInertiaGap = 3f;

	private PointNode m_ClimbStart = null;

	private PointNode m_ClimbEnd = null;

	private Vector3 m_ClimbDst = Vector3.zero;

	private float m_ClimbHeightSafeLast = 0f;

	[SerializeField]
	protected Transform m_Destination = null;

	protected Vector3 m_DestinationPos = Vector3.positiveInfinity;

	protected IPlayerContext m_AttackTarget = null;

	protected IWeaponContext m_GrabWeaponTarget = null;

	protected IPlayerContext m_LeftHandGrabTarget = null;

	protected IPlayerContext m_RightHandGrabTarget = null;

	protected GameObject m_PreLeftHandGrabObj = null;

	protected GameObject m_PreRightHandGrabObj = null;

	private readonly NavPathDescriptor m_NavPathContext = new NavPathDescriptor();

	private PhysicCharacterController m_PhysicCharacterController = null;

	protected Seeker m_Seeker = null;

	protected SphereCollider m_PhysicCtrlHeadCollider = null;

	protected CapsuleCollider m_PhysicCtrlHipCollider = null;

	private Camera m_MainCamera;

	private Transform m_MainCameraTransform;

	public bool Freeze
	{
		get
		{
			return m_IsFreeze;
		}
		set
		{
			m_IsFreeze = value;
		}
	}

	public Transform destination
	{
		get
		{
			return m_Destination;
		}
		set
		{
			m_Destination = value;
			m_DestinationPos = Vector3.positiveInfinity;
		}
	}

	public Vector3 destinationPos
	{
		get
		{
			return m_DestinationPos;
		}
		set
		{
			m_DestinationPos = value;
			m_Destination = null;
		}
	}

	public IPlayerContext attackTarget => m_AttackTarget;

	public IWeaponContext grabWeaponTarget => m_GrabWeaponTarget;

	public IPlayerContext leftHandGrabTarget => m_LeftHandGrabTarget;

	public IPlayerContext rightHandGrabTarget => m_RightHandGrabTarget;

	public GameObject LeftHandGrabObject => (physicCharacterController != null) ? physicCharacterController.ObjectGrabbedByLeftHand : null;

	public GameObject RightHandGrabObject => (physicCharacterController != null) ? physicCharacterController.ObjectGrabbedByRightHand : null;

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

	protected Vector3 HeadPosition
	{
		get
		{
			if (m_PhysicCtrlHeadCollider == null)
			{
				m_PhysicCtrlHeadCollider = physicCharacterController.GreenHead.GetComponent<SphereCollider>();
			}
			if (m_PhysicCharacterController == null)
			{
				return Vector3.zero;
			}
			return m_PhysicCharacterController.GreenHead.transform.localToWorldMatrix * new Vector4(m_PhysicCtrlHeadCollider.center.x, m_PhysicCtrlHeadCollider.center.y, m_PhysicCtrlHeadCollider.center.z + 0.15f, 1f);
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

	protected GameObject OtherHandGrabObject(GrabPos grab)
	{
		return grab switch
		{
			GrabPos.LeftHand => RightHandGrabObject, 
			GrabPos.RightHand => LeftHandGrabObject, 
			_ => null, 
		};
	}

	Vector3 INavPathContext.GetDestination()
	{
		return m_NavPathContext.TargetPos;
	}

	Vector3 INavPathContext.GetNextFramePos()
	{
		return m_NavPathContext.NextFramePos;
	}

	Vector3 INavPathContext.GetMoveStickX()
	{
		return m_NavPathContext.MoveStickX;
	}

	Vector3 INavPathContext.GetMoveStickY()
	{
		return m_NavPathContext.MoveStickY;
	}

	public override PhysicCharacterController.CharacterBasicState GetCharacterBasicState()
	{
		return physicCharacterController.CBasicState;
	}

	public override bool IsClimbing()
	{
		return m_IsClimbing;
	}

	public bool IsClimbingInInteriaStatus()
	{
		return m_ClimbInertiaTime > 0f;
	}

	public override bool IsGrabbing(IPlayerContext target)
	{
		if (target == null)
		{
			return false;
		}
		return m_LeftHandGrabTarget == target && m_RightHandGrabTarget == target;
	}

	public override bool IsWillReachingClimbNode()
	{
		if (m_NavMeshPath == null)
		{
			return false;
		}
		PointNode firstClimbNode = null;
		return m_NavMeshPath.IsClimbNodeContained(out firstClimbNode) && ((Vector3)firstClimbNode.position - FeetPosition).sqrMagnitude < 5f;
	}

	public override IPlayerContext GetLeftHandGrabingPlayer()
	{
		return m_LeftHandGrabTarget;
	}

	public override IPlayerContext GetRightHandGrabingPlayer()
	{
		return m_RightHandGrabTarget;
	}

	public override bool IsUnbalance()
	{
		return !physicCharacterController.IsCharacterBalanced;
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

	protected new void Awake()
	{
		m_Seeker = GetComponent<Seeker>();
		if (m_Seeker != null)
		{
			Seeker seeker = m_Seeker;
			seeker.pathCallback = (OnPathDelegate)Delegate.Combine(seeker.pathCallback, new OnPathDelegate(OnPathCalculateComplete));
		}
	}

	protected virtual void FixedUpdate()
	{
		if (physicCharacterController == null)
		{
			return;
		}
		m_Desc.SyncTransform(FeetPosition, Toward, Velocity);
		m_Desc.SyncStates(GetHp() > 0f, physicCharacterController.IsAirBorne, physicCharacterController.IsPunching, physicCharacterController.IsGrabbed, physicCharacterController.IsGrabbing, physicCharacterController.IsHeadButting, physicCharacterController.IsKicking, CharacterStates.Power, CharacterStates.MaxPower, CharacterStates.Health, CharacterStates.MaxHealth);
		if (physicCharacterController.grabbedWeaponGo != m_GrabbedWeapon)
		{
			OnCharacterGrabbedWeaponTypeChanged(WeaponType.Hammer, WeaponType.Hammer);
		}
		if (base.NavMeshPath != null && destination != null)
		{
			base.NavMeshPath.destination = destination.position;
			m_NavPathContext.TargetPos = destination.position;
			m_PreDest = destination.position;
		}
		else if (base.NavMeshPath != null && destination == null && destinationPos != Vector3.positiveInfinity && (m_PreDest - destinationPos).magnitude > 0.01f)
		{
			base.NavMeshPath.destination = destinationPos;
			m_NavPathContext.TargetPos = destinationPos;
			m_PreDest = destinationPos;
		}
		if (m_MainCamera == null)
		{
			m_MainCamera = Camera.main;
			m_MainCameraTransform = m_MainCamera.transform;
		}
		if (m_MainCamera != null)
		{
			Vector3 normalized = Vector3.ProjectOnPlane(m_MainCameraTransform.right * -1f, Vector3.up).normalized;
			Vector3 normalized2 = Vector3.ProjectOnPlane(m_MainCameraTransform.forward * -1f, Vector3.up).normalized;
			m_NavPathContext.MoveStickX = normalized;
			m_NavPathContext.MoveStickY = normalized2;
		}
		if (m_ClimbEnd != null)
		{
			float num = GetPosition().y + 0.1f;
			float y = ((Vector3)m_ClimbEnd.position).y;
			if (m_IsClimbing && num > y)
			{
				m_ClimbHeightSafeLast += Time.fixedDeltaTime;
			}
			else if (m_ClimbHeightSafeLast > 0f)
			{
				m_ClimbHeightSafeLast -= Time.fixedDeltaTime;
			}
			if (m_ClimbHeightSafeLast > 2f)
			{
				m_IsClimbing = false;
			}
		}
		if (IsClimbing())
		{
			bool isGrabbing = GetDesc().isGrabbing;
			bool flag = IsWeaponGrabbed();
			bool flag2 = GetLeftHandGrabingPlayer() != null && GetRightHandGrabingPlayer() != null;
			if (isGrabbing && !flag && !flag2)
			{
				m_ClimbInertiaTime = 3f;
			}
		}
		if (m_ClimbInertiaTime > 0f)
		{
			m_ClimbInertiaTime -= Time.fixedDeltaTime;
		}
		if (m_IsPrepJump && (GetForward() - m_JumpDirection).magnitude < 0.5f)
		{
			m_IsJumping = !m_IsJumping;
			m_IsPrepJump = false;
		}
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

	public virtual void DoBehavior(float moveX, float moveY, bool jump, bool grab, bool punch, bool headPunch, bool kick, bool run)
	{
		if (physicCharacterController == null || !physicCharacterController.gameObject.activeInHierarchy)
		{
			return;
		}
		if (Freeze)
		{
			moveX = 0f;
			moveY = 0f;
			jump = false;
			grab = false;
			punch = false;
			headPunch = false;
			kick = false;
			run = false;
		}
		if (IsClimbing())
		{
			moveX = m_ClimbDirection.x;
			moveY = m_ClimbDirection.z;
			if (jump && grab && !IsClimbingInInteriaStatus() && !GetDesc().isGrabbing && m_PreJump)
			{
				jump = false;
			}
		}
		if (m_IsPrepJump || m_IsJumping)
		{
			moveX = m_JumpDirection.x;
			moveY = m_JumpDirection.z;
			kick |= m_NeedKick;
		}
		jump |= m_IsJumping;
		run |= m_IsPrepJump;
		physicCharacterController.MoveX = moveX;
		physicCharacterController.MoveY = moveY;
		physicCharacterController.Jump = jump;
		physicCharacterController.Grab = grab;
		physicCharacterController.Punch = punch;
		physicCharacterController.Headbutt = headPunch;
		physicCharacterController.Kick = kick;
		physicCharacterController.Run = run;
		if (!base.NavMeshPath.canSearch)
		{
			base.NavMeshPath.canSearch = true;
		}
		if (!base.NavMeshPath.canMove)
		{
			base.NavMeshPath.canMove = true;
		}
		m_PreMoveX = moveX;
		m_PreMoveY = moveY;
		m_PreJump = jump;
		m_PreGrab = grab;
		m_PrePunch = punch;
		m_PreHeadPunch = headPunch;
		m_PreKick = kick;
		m_PreRun = run;
	}

	public virtual void EnablePathFinding(bool flag, bool clearBehavior = true)
	{
		if (!(base.NavMeshPath == null))
		{
			base.NavMeshPath.canSearch = flag;
			base.NavMeshPath.canMove = flag;
			if (clearBehavior)
			{
				DoBehavior(0f, 0f, jump: false, grab: false, punch: false, headPunch: false, kick: false, run: false);
			}
		}
	}

	public virtual void Target(IPlayerContext target)
	{
		if (target != null && target.GetId() != GetId())
		{
			destination = target.GetSolidTransform();
		}
		m_AttackTarget = target;
		m_GrabWeaponTarget = null;
	}

	public virtual void Target(IWeaponContext target)
	{
		if (target != null)
		{
			destination = target.GetSolidTransform();
		}
		m_AttackTarget = null;
		m_GrabWeaponTarget = target;
	}

	public virtual void Target(Vector3 targetPos, bool keepTarget = false)
	{
		destinationPos = targetPos;
		if (!keepTarget)
		{
			m_AttackTarget = null;
			m_GrabWeaponTarget = null;
		}
	}

	public virtual IPlayerContext GetAttackTarget()
	{
		return m_AttackTarget;
	}

	public virtual void SetSteeringScore(float score)
	{
		m_Desc.SteeringScore = score;
	}

	public override bool IsWeaponGrabbed()
	{
		return physicCharacterController.WeaponGrabbed;
	}

	protected virtual void OnHandGrabGameObjModified(GameObject obj, GameObject pre, GrabPos pos)
	{
	}

	protected virtual void OnPathCalculateComplete(Path p)
	{
		if (p == null || p.path.Count == 0)
		{
			return;
		}
		PointNode pointNode = null;
		PointNode pointNode2 = null;
		int a = 3;
		for (int i = 0; i < Mathf.Min(a, p.path.Count - 1); i++)
		{
			pointNode = p.path[i] as PointNode;
			if (pointNode == null)
			{
				continue;
			}
			if (pointNode.jumpNode || pointNode.climbNode)
			{
				pointNode2 = p.path[i + 1] as PointNode;
			}
			if (pointNode.climbNode && pointNode2 != null)
			{
				float num = float.PositiveInfinity;
				bool flag = true;
				Vector3 vector = (Vector3)pointNode.position;
				if (flag)
				{
					vector.y = m_NavMeshPath.GetFeetPosition().y;
				}
				num = (vector - m_NavMeshPath.GetFeetPosition()).magnitude;
				float num2 = 0.6f;
				if (num > num2)
				{
					pointNode = null;
					pointNode2 = null;
				}
				break;
			}
			if (pointNode.jumpNode && pointNode2 != null)
			{
				break;
			}
		}
		bool flag2 = false;
		if (pointNode != null && pointNode.climbNode && pointNode2 != null)
		{
			m_ClimbStart = pointNode;
			m_ClimbEnd = pointNode2;
			m_ClimbDst = m_NavMeshPath.destination;
		}
		else if (m_ClimbEnd != null)
		{
			Vector3 vector2 = (Vector3)m_ClimbEnd.position;
			for (int j = 0; j < p.path.Count; j++)
			{
				if (p.path[j] is TriangleMeshNode triangleMeshNode)
				{
					triangleMeshNode.GetVertices(out var v, out var v2, out var v3);
					Vector3 a2 = (Vector3)v;
					Vector3 b = (Vector3)v2;
					Vector3 c = (Vector3)v3;
					PathUtilities.Triangle triangle = new PathUtilities.Triangle(a2, b, c);
					Vector3 vector3 = triangle.ClosestPointTo(vector2);
					if ((vector3 - vector2).magnitude < 3f)
					{
						flag2 = true;
						break;
					}
				}
			}
		}
		bool flag3 = (m_ClimbEnd != null && p.path.Contains(m_ClimbEnd)) || flag2;
		if (m_ClimbEnd != null && flag3)
		{
			m_ClimbDirection = (Vector3)m_ClimbEnd.position - (Vector3)m_ClimbStart.position;
			m_ClimbDirection.y = 0f;
			m_ClimbDirection = m_ClimbDirection.normalized;
			Vector3 forward = GetForward();
			forward.y = 0f;
			forward = forward.normalized;
			if (Vector3.Dot(forward, m_ClimbDirection) < 0.5f)
			{
				flag3 = false;
			}
		}
		if (m_IsClimbing != flag3)
		{
			m_IsClimbing = flag3;
			m_ClimbHeightSafeLast = 0f;
		}
		if (!m_IsClimbing)
		{
			m_ClimbStart = null;
			m_ClimbEnd = null;
			m_ClimbDst = Vector3.zero;
		}
		if (pointNode != null && pointNode.jumpNode && pointNode2 != null)
		{
			m_IsPrepJump = true;
			m_JumpStart = pointNode;
			m_JumpEnd = pointNode2;
			m_JumpDirection = ((Vector3)pointNode2.position - (Vector3)pointNode.position).normalized;
		}
		if ((m_IsPrepJump || m_IsJumping) && !p.path.Contains(m_JumpEnd))
		{
			m_JumpStart = null;
			m_JumpEnd = null;
			m_IsJumping = false;
			m_IsPrepJump = false;
			m_NeedKick = false;
		}
	}

	protected virtual void OnNextFramePositionCalculated(bool positionDirty1, bool positionDirty2, Vector3 nextFramePosition)
	{
		m_NavPathContext.NextFramePos = nextFramePosition;
	}

	protected override void HandleCounter_CalculateNavNode()
	{
		if (AstarPath.active == null)
		{
			return;
		}
		NNConstraint nNConstraint = m_NNConstraint;
		nNConstraint.Reset();
		GraphNode node = AstarPath.active.GetNearest(base.NavMeshPath.GetFeetPosition(), nNConstraint).node;
		m_NavNode = node as TriangleMeshNode;
		if (m_NavNode != null)
		{
			Vector3 feetPosition = base.NavMeshPath.GetFeetPosition();
			if (Mathf.Abs(m_NavNode.ClosestPointOnNode(feetPosition).y - feetPosition.y) > 10f)
			{
				m_NavNode = null;
			}
		}
		nNConstraint.tags = 64;
		nNConstraint.distanceXZ = true;
		node = AstarPath.active.GetNearest(base.NavMeshPath.GetFeetPosition(), nNConstraint).node;
		if (node != null && node is PointNode)
		{
			m_ClimbNode = node as PointNode;
		}
		else
		{
			m_ClimbNode = null;
		}
	}

	public override void EnterScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterEnter)
	{
		base.EnterScene(mainController, sceneController, afterEnter);
		NeoPath navMeshPath = base.NavMeshPath;
		if (navMeshPath == null)
		{
			throw new NullReferenceException("NeoPath Error In HostedAiPlayerAgent");
		}
		navMeshPath.onNextFramePositionCalculated = (Action<bool, bool, Vector3>)Delegate.Remove(navMeshPath.onNextFramePositionCalculated, new Action<bool, bool, Vector3>(OnNextFramePositionCalculated));
		navMeshPath.onNextFramePositionCalculated = (Action<bool, bool, Vector3>)Delegate.Combine(navMeshPath.onNextFramePositionCalculated, new Action<bool, bool, Vector3>(OnNextFramePositionCalculated));
		navMeshPath.CreateNeoMapStrategy(AiSceneController.SceneEnum());
		physicCharacterController.AddLeftHandGrabSomeoneCallback(this);
		physicCharacterController.AddLeftHandReleaseCallback(this);
		physicCharacterController.AddRightHandGrabSomeoneCallback(this);
		physicCharacterController.AddRightHandReleaseCallback(this);
	}

	public override void ExitScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterExit)
	{
		base.ExitScene(mainController, sceneController, afterExit);
		NeoPath navMeshPath = base.NavMeshPath;
		if (navMeshPath == null)
		{
			throw new NullReferenceException("NeoPath Error In HostedAiPlayerAgent");
		}
		navMeshPath.onNextFramePositionCalculated = (Action<bool, bool, Vector3>)Delegate.Remove(navMeshPath.onNextFramePositionCalculated, new Action<bool, bool, Vector3>(OnNextFramePositionCalculated));
		if (physicCharacterController != null)
		{
			physicCharacterController.RemoveLeftHandGrabSomeoneCallback(this);
			physicCharacterController.RemoveLeftHandReleaseCallback(this);
			physicCharacterController.RemoveRightHandGrabSomeoneCallback(this);
			physicCharacterController.RemoveRightHandReleaseCallback(this);
		}
	}

	public override INavPathContext GetNavPathContext()
	{
		return this;
	}

	public override void HandleCurrentGameState(GameStateManager.GameState gameState)
	{
		bool flag = true;
		NeoPath navMeshPath = base.NavMeshPath;
		if (navMeshPath == null)
		{
			throw new NullReferenceException("NeoPath Error In HostedAiPlayerAgent");
		}
		if (gameState > GameStateManager.GameState.WinnerGenerated)
		{
			navMeshPath.ClearNeoMapStrategy();
		}
		if (gameState != GameStateManager.GameState.Ongoing && gameState != GameStateManager.GameState.Ending)
		{
			flag = false;
		}
		GetComponent<BehaviorDesigner.Runtime.BehaviorTree>().enabled = flag;
		GetComponent<NeoPath>().enabled = flag;
		if (gameState == GameStateManager.GameState.Ending)
		{
			Freeze = false;
		}
		if (!flag)
		{
			DoBehavior(0f, 0f, jump: false, grab: false, punch: false, headPunch: false, kick: false, run: false);
		}
	}

	public override void HandleCurrentRoundState(GameStateManager.RoundState roundState)
	{
		bool flag = true;
		if (roundState != GameStateManager.RoundState.Fighting)
		{
			flag = false;
		}
		GetComponent<BehaviorDesigner.Runtime.BehaviorTree>().enabled = flag;
		GetComponent<NeoPath>().enabled = flag;
		float num = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("CharacterAiReadyDelay", 2f);
		if (num > 0f && flag && roundState == GameStateManager.RoundState.Fighting)
		{
			Freeze = true;
			StartCoroutine(HandleCurrentGameState_DelayActive(num));
		}
		if (!flag)
		{
			DoBehavior(0f, 0f, jump: false, grab: false, punch: false, headPunch: false, kick: false, run: false);
		}
	}

	private IEnumerator HandleCurrentGameState_DelayActive(float vInSec)
	{
		yield return new WaitForSeconds(vInSec);
		Freeze = false;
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
		if (physicCharacterController.grabbedWeaponGo == null || newWeaponName == WeaponType.Unknown)
		{
			return;
		}
		m_GrabbedWeapon = physicCharacterController.grabbedWeaponGo.GetComponent<WeaponAgent>();
		if (m_GrabbedWeapon != null)
		{
			m_GrabbedWeapon.OnWeaponEquipped(this);
			return;
		}
		Transform parent = physicCharacterController.grabbedWeaponGo.transform.parent;
		if (parent != null)
		{
			m_GrabbedWeapon = parent.GetComponent<WeaponAgent>();
			if (m_GrabbedWeapon != null)
			{
				m_GrabbedWeapon.OnWeaponEquipped(this);
			}
		}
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
}
