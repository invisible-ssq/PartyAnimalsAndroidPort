using System;
using System.Collections.Generic;
using Character;
using NeoAi.BehaviorTree;
using NeoAi.BehaviorTree.Movements;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public class CfHostedAiAgent : HostedAiPlayerAgent, ICfPlayerContext, ICfHostedCtrlPlayer
{
	protected CfBaseCampAgent m_CampAgent = null;

	protected CfBaseCampAgent m_EnemyCampAgent = null;

	protected CfOpenHatchAgent m_OpenHatchAgent = null;

	protected CfSceneController m_CfSceneController = null;

	private Profession m_Profession;

	private ICfPlayerContext m_GuardingTarget = null;

	private ICfTreasureContext m_InterferingTarget = null;

	private ICfTreasureContext m_GrabTreasureTarget = null;

	private Vector4 m_GuardingPosition = Vector4.one;

	private float m_GuardingRadius;

	private float m_TrailRadius;

	public Zone curTargetZone;

	protected const float s_ChangeCacheProfessionCounterGap = 1f;

	protected float m_ChangeCacheProfessionCounterGap = 1f;

	protected Profession m_CacheProfession;

	private Dictionary<(Difficulty, BehaviorType), Delegate> m_DifficultTable;

	public Profession Profession => m_Profession;

	public ICfPlayerContext GuardTarget => m_GuardingTarget;

	public ICfTreasureContext InterferingTarget => m_InterferingTarget;

	public ICfTreasureContext GrabTreasureTarget => m_GrabTreasureTarget;

	public Vector3 GuardingPosition => m_GuardingPosition;

	public float GuardingRadius => m_GuardingRadius;

	public float GuardingTrail => m_TrailRadius;

	protected void ClearTargetStates()
	{
		m_GuardingTarget = null;
		m_GrabTreasureTarget = null;
		m_AttackTarget = null;
		m_InterferingTarget = null;
		m_GuardingPosition = Vector4.zero;
		m_GuardingRadius = 0f;
	}

	protected override void OnHandGrabGameObjModified(GameObject cur, GameObject pre, GrabPos pos)
	{
		OnHandGrabGameObjModified_Treasure(cur, pre, pos);
	}

	protected void OnHandGrabGameObjModified_Treasure(GameObject cur, GameObject pre, GrabPos pos)
	{
		CfTreasureAgent cfTreasureAgent = null;
		if (pre != null)
		{
			CfTreasureAgent component = pre.GetComponent<CfTreasureAgent>();
			if (component != null)
			{
				GameObject gameObject = OtherHandGrabObject(pos);
				cfTreasureAgent = ((gameObject != null) ? gameObject.GetComponent<CfTreasureAgent>() : null);
				if (cfTreasureAgent == null || cfTreasureAgent != component)
				{
					component.OnTreasureAbandoned(this);
				}
			}
		}
		if (cur != null)
		{
			CfTreasureAgent component2 = cur.GetComponent<CfTreasureAgent>();
			if (component2 != null && cfTreasureAgent != component2)
			{
				component2.OnTreasureEquipped(this);
			}
		}
		if (IsTreasureGrabbed())
		{
			m_Seeker.traversableTags &= -65;
		}
		else
		{
			m_Seeker.traversableTags |= 0x40;
		}
	}

	public override void EnablePathFinding(bool flag, bool clearBehavior = true)
	{
		if (!(base.NavMeshPath == null))
		{
			base.NavMeshPath.canSearch = flag;
			base.NavMeshPath.canMove = flag;
			if (clearBehavior)
			{
				DoBehavior(0f, 0f, jump: false, m_PreGrab, punch: false, headPunch: false, kick: false, run: false);
			}
		}
	}

	protected bool IsChangeProfessionValid()
	{
		if (IsTreasureGrabbed())
		{
			return false;
		}
		return true;
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if (m_ChangeCacheProfessionCounterGap > 0f)
		{
			m_ChangeCacheProfessionCounterGap -= Time.deltaTime;
			if (m_ChangeCacheProfessionCounterGap < 0f)
			{
				m_ChangeCacheProfessionCounterGap = 1f;
				HandleCounter_ChangeCacheProfession();
			}
		}
	}

	public override void InitUtilities()
	{
		base.InitUtilities();
		m_BehaviorDurations.Add(BehaviorType.InterfereTreasure, new BehaviorActivationUntility(BehaviorDurationCurve, 10f, 12f, 5f));
		m_BehaviorDurations.Add(BehaviorType.GrabTreasure, new BehaviorActivationUntility(BehaviorDurationCurve, 5f, 10f, 5f));
		m_BehaviorDurations.Add(BehaviorType.ThrowTreasure, new BehaviorActivationUntility(BehaviorDurationCurve, 10f, 15f, 1f, 1f));
		m_BehaviorDurations.Add(BehaviorType.DeliverTreasure, new BehaviorActivationUntility(BehaviorDurationCurve, 10f, 15f, 1f, 1f));
		m_BehaviorDurations.Add(BehaviorType.HoldingAreaSeek, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 10f, 1f, 2f));
		m_BehaviorDurations.Add(BehaviorType.DeliverBoySelector, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 6f));
		m_BehaviorDurations.Add(BehaviorType.GatekeeperSelector, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 6f));
		m_BehaviorDurations.Add(BehaviorType.AttackerSelector, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 6f));
		m_BehaviorDurations.Add(BehaviorType.ThrowBoySelector, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 6f));
		m_BehaviorDurations.Add(BehaviorType.BodyguardSelector, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 6f));
		m_BehaviorDurations.Add(BehaviorType.CfAttackSelector, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 12f, 1f, 2f));
		m_DistanceUnti = new DistanceUntility(DistanceCurve, 25f);
	}

	protected void HandleCounter_ChangeCacheProfession()
	{
		if (m_CacheProfession != 0)
		{
			SetProfession(m_CacheProfession);
		}
	}

	public ICfBaseCampContext GetMyCampContext()
	{
		if (m_CampAgent == null)
		{
			Zone campZoneByTeamId = CfSceneController.GetCampZoneByTeamId(GetTeamId());
			m_CampAgent = m_CfSceneController.GetCampContext(campZoneByTeamId) as CfBaseCampAgent;
		}
		return m_CampAgent;
	}

	public ICfBaseCampContext GetEnemyCampContext()
	{
		if (m_EnemyCampAgent == null)
		{
			Zone campZoneByTeamId = CfSceneController.GetCampZoneByTeamId(GetTeamId());
			m_EnemyCampAgent = m_CfSceneController.GetCampContext(CfSceneController.GetOtherCampZoneByMyZone(campZoneByTeamId)) as CfBaseCampAgent;
		}
		return m_EnemyCampAgent;
	}

	public Zone[] GetMyTransportingZones()
	{
		return m_CfSceneController.GetTransAreaContexts(GetMyCampContext().GetZoneAdministorContext().GetZone());
	}

	public ICfOpenHatchContext GetMyOpenHatchContext()
	{
		if (m_OpenHatchAgent == null)
		{
			m_OpenHatchAgent = m_CfSceneController.GetOpenHatchByTeamId(GetTeamId()) as CfOpenHatchAgent;
		}
		return m_OpenHatchAgent;
	}

	public Zone GetCurrentDestZone()
	{
		return curTargetZone;
	}

	public IPlayerContext GetNativeContext()
	{
		return this;
	}

	public INormalizedUtility GetNativeUti()
	{
		return this;
	}

	public ICfTreasureContext GetGrabbedTreasure()
	{
		CfTreasureAgent cfTreasureAgent = null;
		CfTreasureAgent cfTreasureAgent2 = null;
		if (base.LeftHandGrabObject != null)
		{
			cfTreasureAgent = base.LeftHandGrabObject.GetComponent<CfTreasureAgent>();
		}
		if (cfTreasureAgent != null)
		{
			return cfTreasureAgent;
		}
		if (base.RightHandGrabObject != null)
		{
			cfTreasureAgent2 = base.RightHandGrabObject.GetComponent<CfTreasureAgent>();
		}
		if (cfTreasureAgent2 != null)
		{
			return cfTreasureAgent2;
		}
		return null;
	}

	public Profession GetProfession()
	{
		return Profession;
	}

	public bool IsAttacking(ICfPlayerContext target)
	{
		if ((base.attackTarget == null || target == null) && base.attackTarget.GetId() == target.GetNativeContext().GetId())
		{
			return true;
		}
		return false;
	}

	public bool IsGrabbing(ICfTreasureContext target)
	{
		return target?.IsGrabbedBy(this) ?? false;
	}

	public bool IsGrabbingBothHands(ICfTreasureContext target)
	{
		return IsTreasureGrabbed() && !IsGrabbingDifferentObj();
	}

	public bool IsGuarding(ICfPlayerContext target)
	{
		if (GuardTarget == null)
		{
			return false;
		}
		return GuardTarget.GetNativeContext().GetId() == target.GetNativeContext().GetId();
	}

	public bool IsGrabbingDifferentObj()
	{
		return base.LeftHandGrabObject != base.RightHandGrabObject;
	}

	public bool IsGrabbingObjs()
	{
		return base.LeftHandGrabObject != null || base.RightHandGrabObject != null;
	}

	public bool IsGuarding(Vector3 target)
	{
		return m_GuardingPosition.w > 0f && (GuardingPosition - target).magnitude <= GuardingRadius;
	}

	public bool IsOpenHatchGrabbed()
	{
		bool flag = false;
		bool flag2 = false;
		if (base.LeftHandGrabObject != null)
		{
			flag = base.LeftHandGrabObject.transform.tag == "OpenHatch";
		}
		if (base.RightHandGrabObject != null)
		{
			flag2 = base.RightHandGrabObject.transform.tag == "OpenHatch";
		}
		return flag || flag2;
	}

	public bool IsTreasureGrabbed()
	{
		ShoppingBagChild shoppingBagChild = null;
		ShoppingBagChild shoppingBagChild2 = null;
		if (base.LeftHandGrabObject != null)
		{
			shoppingBagChild = base.LeftHandGrabObject.GetComponent<ShoppingBagChild>();
		}
		if (base.RightHandGrabObject != null)
		{
			shoppingBagChild2 = base.RightHandGrabObject.GetComponent<ShoppingBagChild>();
		}
		return shoppingBagChild != null || shoppingBagChild2 != null;
	}

	public bool IsTwoTreasureGrabbed()
	{
		ShoppingBagChild shoppingBagChild = null;
		ShoppingBagChild shoppingBagChild2 = null;
		if (base.LeftHandGrabObject != null)
		{
			shoppingBagChild = base.LeftHandGrabObject.GetComponent<ShoppingBagChild>();
		}
		if (base.RightHandGrabObject != null)
		{
			shoppingBagChild2 = base.RightHandGrabObject.GetComponent<ShoppingBagChild>();
		}
		return shoppingBagChild != null && shoppingBagChild2 != null;
	}

	public void SetProfession(Profession pro)
	{
		if (!IsChangeProfessionValid())
		{
			m_CacheProfession = pro;
			return;
		}
		m_Profession = pro;
		m_CacheProfession = Profession.None;
	}

	public void AttackTarget(ICfPlayerContext target)
	{
		ClearTargetStates();
		IPlayerContext target2 = null;
		if (target != null)
		{
			target2 = target.GetNativeContext();
		}
		Target(target2);
	}

	public void ThrowingTarget(ICfTreasureContext target)
	{
		ClearTargetStates();
		if (target != null)
		{
			base.destinationPos = GetMyCampContext().GetZoneAdministorContext().GetPosition();
		}
		m_GrabTreasureTarget = target;
	}

	public void TransportingTarget(ICfTreasureContext target)
	{
		ClearTargetStates();
		BoundBoxCheckResult coreRe = null;
		BoundBoxCheckResult coreRange = null;
		ICfZoneAdministorContext context = null;
		m_CfSceneController.GetNearestTransportingResult(GetMyCampContext().GetZoneAdministorContext().GetZone(), GetPosition(), ref coreRe, ref coreRange, ref context);
		ICfZoneAdministorContext zoneAdministorContext = GetMyCampContext().GetZoneAdministorContext();
		Vector3 vector;
		if (context == null)
		{
			vector = zoneAdministorContext.GetPosition();
			curTargetZone = zoneAdministorContext.GetZone();
		}
		else
		{
			Vector3 position = context.GetPosition();
			Vector3 position2 = zoneAdministorContext.GetPosition();
			vector = ((Vector3.Distance(GetPosition(), position) < Vector3.Distance(GetPosition(), position2)) ? position : position2);
			curTargetZone = ((vector == position) ? context.GetZone() : zoneAdministorContext.GetZone());
		}
		if (target != null)
		{
			base.destinationPos = vector;
		}
		m_GrabTreasureTarget = target;
	}

	public void GuardingTarget(ICfPlayerContext target)
	{
		ClearTargetStates();
		if (target != null && target.GetNativeContext().GetId() != GetId())
		{
			base.destination = target.GetNativeContext().GetSolidTransform();
		}
		m_GuardingTarget = target;
	}

	public void GuardingTarget(Vector3 pos, float guardRadius, float trailRadius)
	{
		ClearTargetStates();
		base.destinationPos = pos;
		m_GuardingPosition = pos;
		m_GuardingRadius = guardRadius;
		m_TrailRadius = trailRadius;
	}

	public void InterfereTarget(ICfSceneContext scene, ICfTreasureContext target)
	{
		ClearTargetStates();
		if (target != null)
		{
			base.destinationPos = scene.GetCampContext(Zone.MiningArea).GetPosition();
		}
		m_InterferingTarget = target;
	}

	public override void EnterScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterEnter)
	{
		base.EnterScene(mainController, sceneController, afterEnter);
		m_CfSceneController = sceneController as CfSceneController;
		if (m_CfSceneController == null)
		{
			throw new Exception("CfSceneController type error");
		}
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.Punch, HandleDifficultyHard_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.Punch, HandleDifficultyHard_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.Punch, HandleDifficultyHard_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.HeadPunch, HandleDifficultyHard_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.HeadPunch, HandleDifficultyHard_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.HeadPunch, HandleDifficultyHard_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.JumpKick, HandleDifficultyHard_FlyingKick);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.JumpKick, HandleDifficultyHard_FlyingKick);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.JumpKick, HandleDifficultyHard_FlyingKick);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.Evade, HandleDifficultyHard_Evade);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.Evade, HandleDifficultyHard_Evade);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.Evade, HandleDifficultyHard_Evade);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.DirectThrow, HandleDifficultyHard_Throw);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.DirectThrow, HandleDifficultyHard_Throw);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.DirectThrow, HandleDifficultyHard_Throw);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.PinwheelThrow, HandleDifficultyHard_Throw);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.PinwheelThrow, HandleDifficultyHard_Throw);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.PinwheelThrow, HandleDifficultyHard_Throw);
	}

	private void RegisterDifficultyHandler(Difficulty difficulty, BehaviorType behavior, Delegate handler)
	{
		if (m_DifficultTable == null)
		{
			m_DifficultTable = new Dictionary<(Difficulty, BehaviorType), Delegate>();
		}
		(Difficulty, BehaviorType) key = (difficulty, behavior);
		if (m_DifficultTable.TryGetValue(key, out var _))
		{
			m_DifficultTable[key] = handler;
		}
		else
		{
			m_DifficultTable.Add(key, handler);
		}
	}

	private void RegisterDifficultyHandler<T>(Difficulty difficulty, BehaviorType behavior, Action<T> handler)
	{
		RegisterDifficultyHandler(difficulty, behavior, (Delegate)handler);
	}

	private void RegisterDifficultyHandler<T, U>(Difficulty difficulty, BehaviorType behavior, Action<T, U> handler)
	{
		RegisterDifficultyHandler(difficulty, behavior, (Delegate)handler);
	}

	private Delegate GetDelegate(Difficulty difficulty, BehaviorType behavior, Type type)
	{
		if (m_DifficultTable != null && m_DifficultTable.TryGetValue((difficulty, behavior), out var value) && value.GetType() == type)
		{
			return value;
		}
		return null;
	}

	private void DifficultyHandler(Difficulty difficulty, BehaviorType behavior, UtilityMovement task, float[] paramArray)
	{
		if (GetDelegate(difficulty, behavior, typeof(Action<UtilityMovement, float[]>)) is Action<UtilityMovement, float[]> action)
		{
			action(task, paramArray);
		}
	}

	public override void OnOverrideDifficultyExecute(object task, float[] paramArray)
	{
		if (task is UtilityMovement utilityMovement)
		{
			DifficultyHandler(Difficulty, utilityMovement.Behavior, utilityMovement, paramArray);
		}
	}

	protected void HandleDifficultyHard_Punch(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 4 && task is Punch task2)
		{
			float moveX = paramArray[0];
			float moveY = paramArray[1];
			bool jumpByHeight = paramArray[2] > 0f;
			bool beahvior = paramArray[3] > 0f;
			HandleDifficultyHard_PunchImpl(task2, ref moveX, ref moveY, ref jumpByHeight, ref beahvior);
			paramArray[0] = moveX;
			paramArray[1] = moveY;
			paramArray[2] = (jumpByHeight ? 1f : 0f);
			paramArray[3] = (beahvior ? 1f : 0f);
		}
	}

	protected void HandleDifficultyHard_PunchImpl(Punch task, ref float moveX, ref float moveY, ref bool jumpByHeight, ref bool beahvior)
	{
		float num = Vector3.Dot(GetForward(), (GetAttackTarget().GetPosition() - GetPosition()).normalized);
		if (task.InitCloseToEnemy && task.VeryCloseToEnemy() && GetWeapon() == null && num > 0.5f)
		{
			task.ChaseLoopForbidInSec = 0.25f;
		}
		if (task.InitCloseToEnemy && !task.VeryCloseToEnemy())
		{
			task.ChaseLoopForbidInSec = -1f;
		}
		if (task.ChaseLoopForbidInSec > 0f)
		{
			moveX = 0f;
			moveY = 0f;
		}
	}

	protected void HandleDifficultyHard_FlyingKick(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 5 && task is FlyingKickRoot task2)
		{
			float moveX = paramArray[0];
			float moveY = paramArray[1];
			bool jumpByHeight = paramArray[2] > 0f;
			bool run = paramArray[3] > 0f;
			bool abort = paramArray[4] > 0f;
			HandleDifficultyHard_FlyingKickImpl(task2, ref moveX, ref moveY, ref jumpByHeight, ref run, ref abort);
			paramArray[0] = moveX;
			paramArray[1] = moveY;
			paramArray[2] = (jumpByHeight ? 1f : 0f);
			paramArray[3] = (run ? 1f : 0f);
			paramArray[4] = (abort ? 1f : 0f);
		}
	}

	protected void HandleDifficultyHard_FlyingKickImpl(FlyingKickRoot task, ref float moveX, ref float moveY, ref bool jumpByHeight, ref bool run, ref bool abort)
	{
		if (task.curStep != FlyingKickRoot.Step.Seek)
		{
			abort = true;
			return;
		}
		if (GetAttackTarget() == null)
		{
			throw new Exception("Attack target = null, while flying kick run");
		}
		if (IsClimbing())
		{
			abort = true;
			return;
		}
		float num = Vector3.Dot(GetForward(), GetDirectToDeadZone());
		if (num > 0.25f && GetDistanceToDeadZone() < 6.5f)
		{
			abort = true;
			return;
		}
		float magnitude = (GetAttackTarget().GetPosition() - GetPosition()).magnitude;
		float num2 = task.r_StartKickBaseDis + task.DistortionDistance;
		float num3 = Vector3.Dot(GetForward(), (GetAttackTarget().GetPosition() - GetPosition()).normalized);
		float num4 = 0.8f + task.DistortionTowards + ((GetAttackTarget().GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Unconcious) ? (-0.25f) : 0f);
		if (magnitude < num2 && num3 > num4 && GetVelocity().magnitude > 3f)
		{
			task.curStep = FlyingKickRoot.Step.Jump;
		}
		else if (magnitude < 1f && task.RunningInSec > 3.5f)
		{
			task.curStep = FlyingKickRoot.Step.Jump;
		}
		run = magnitude < 8f;
	}

	protected void HandleDifficultyHard_Evade(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 5 && task is Evade task2)
		{
			float moveX = paramArray[0];
			float moveY = paramArray[1];
			bool quickRoll = paramArray[2] > 0f;
			bool quickRun = paramArray[3] > 0f;
			float forecastDeltaStep = paramArray[4];
			HandleDifficultyHard_EvadeImpl(task2, ref moveX, ref moveY, ref quickRoll, ref quickRun, ref forecastDeltaStep);
			paramArray[0] = moveX;
			paramArray[1] = moveY;
			paramArray[2] = (quickRoll ? 1f : 0f);
			paramArray[3] = (quickRun ? 1f : 0f);
			paramArray[4] = forecastDeltaStep;
		}
	}

	protected void HandleDifficultyHard_EvadeImpl(Evade task, ref float moveX, ref float moveY, ref bool quickRoll, ref bool quickRun, ref float forecastDeltaStep)
	{
		bool flag = task.RunningInSec > 0.5f && task.IsQuickRollAvailable();
		quickRoll = false;
		if (flag && task.EvageTarget != null)
		{
			quickRoll = (GetPosition() - task.EvageTarget.GetPosition()).sqrMagnitude < 36f;
		}
		if (quickRoll)
		{
			task.QuickRollExecuted();
		}
		quickRun = true;
		if (task.RunningInSec > 2f)
		{
			quickRun = false;
		}
		forecastDeltaStep = 7f;
	}

	protected void HandleDifficultyHard_Throw(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 4 && task is DirectThrow task2)
		{
			bool isThrowAvailable = false;
			Vector3 grabDst = Vector3.zero;
			if (GetAttackTarget() != null)
			{
				Vector3[] grabVolunteers = new Vector3[5]
				{
					GetAttackTarget().GetHeadPosition(),
					GetAttackTarget().GetLeftHipBonePosition(),
					GetAttackTarget().GetRightHipBonePosition(),
					GetAttackTarget().GetLeftUpperArmBonePosition(),
					GetAttackTarget().GetRightUpperArmBonePosition()
				};
				HandleDifficulty_ThrowImpl(task2, grabVolunteers, ref isThrowAvailable, ref grabDst);
			}
			paramArray[0] = (isThrowAvailable ? 1f : 0f);
			paramArray[1] = grabDst.x;
			paramArray[2] = grabDst.y;
			paramArray[3] = grabDst.z;
		}
	}

	protected void HandleDifficulty_ThrowImpl(DirectThrow task, Vector3[] grabVolunteers, ref bool isThrowAvailable, ref Vector3 grabDst)
	{
		float num = -1f;
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < grabVolunteers.Length; i++)
		{
			float dis = 1000f;
			Vector3 dir = Vector3.zero;
			bool flag = task.IntoDeadZone(grabVolunteers[i], ref dis, ref dir);
			if (num < dis && !flag)
			{
				vector = grabVolunteers[i];
				num = dis;
			}
		}
		isThrowAvailable = num > 0f;
		grabDst = vector;
	}
}
