using System;
using System.Collections.Generic;
using Character;
using ConfigData;
using NeoAi.BehaviorTree.Movements;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using Pathfinding;
using UnityEngine;

namespace NeoAi;

public class DeadMatchHostedAiAgent : HostedAiPlayerAgent, IDeadMatchDispositionContext
{
	private class BehaviorUtiElement : IComparable
	{
		public int BehaviorIndex { get; set; }

		public float Utility { get; set; }

		public BehaviorUtiElement(int behaviorIndex, float utility)
		{
			BehaviorIndex = behaviorIndex;
			Utility = utility;
		}

		public int CompareTo(object obj)
		{
			if (!(obj is BehaviorUtiElement behaviorUtiElement))
			{
				return 0;
			}
			return (Utility > behaviorUtiElement.Utility) ? 1 : (-1);
		}
	}

	protected AiDeathMatchDispositionConfig m_DispositionConfig = null;

	private Heap<BehaviorUtiElement> m_TopNHeap = new Heap<BehaviorUtiElement>(20);

	private Dictionary<(Difficulty, BehaviorType), Delegate> m_DifficultTable;

	public override void EnterScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterEnter)
	{
		base.EnterScene(mainController, sceneController, afterEnter);
		m_DispositionConfig = UtilityAiConfig.GetAiDmdConfig(sceneController.SelectableScene, sceneController.SelcetableSceneGameMode, GetDisposition());
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.Punch, HandleDifficultyLow_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.Punch, HandleDifficultyMiddle_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.Punch, HandleDifficultyHard_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.HeadPunch, HandleDifficultyLow_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.HeadPunch, HandleDifficultyMiddle_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.HeadPunch, HandleDifficultyHard_Punch);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.JumpKick, HandleDifficultyLow_FlyingKick);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.JumpKick, HandleDifficultyMiddle_FlyingKick);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.JumpKick, HandleDifficultyHard_FlyingKick);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.Evade, HandleDifficultyLow_Evade);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.Evade, HandleDifficultyMiddle_Evade);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.Evade, HandleDifficultyHard_Evade);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.DirectThrow, HandleDifficultyLow_Throw);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.DirectThrow, HandleDifficultyMiddle_Throw);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.DirectThrow, HandleDifficultyHard_Throw);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Easy, BehaviorType.PinwheelThrow, HandleDifficultyLow_Throw);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Normal, BehaviorType.PinwheelThrow, HandleDifficultyMiddle_Throw);
		RegisterDifficultyHandler<UtilityMovement, float[]>(Difficulty.Hard, BehaviorType.PinwheelThrow, HandleDifficultyHard_Throw);
	}

	public float GetAttackPrefer()
	{
		return m_DispositionConfig.attackPreferScale;
	}

	public float GetDeadZoneFleePrefer()
	{
		return m_DispositionConfig.deadZonePreferScale;
	}

	public float GetFleePrefer()
	{
		return m_DispositionConfig.fleePreferScale;
	}

	public float GetGrabWeaponPrefer()
	{
		return m_DispositionConfig.grabWeaponPreferScale;
	}

	public float GetThrowPrefer()
	{
		return m_DispositionConfig.throwPreferScale;
	}

	public override void OnOverrideBehaviorUtility(float[] utilitys)
	{
		int num = utilitys.Length;
		int num2 = 0;
		float num3 = 1f;
		switch (Difficulty)
		{
		case Difficulty.None:
		case Difficulty.Easy:
			num2 = Mathf.CeilToInt((float)num / 2f);
			num3 = 0.5f;
			break;
		case Difficulty.Normal:
			num2 = Mathf.CeilToInt((float)num / 3f);
			num3 = 0.75f;
			break;
		case Difficulty.Hard:
		case Difficulty.UltraHard:
			num2 = 0;
			num3 = 1f;
			break;
		}
		if (num2 == 0)
		{
			return;
		}
		m_TopNHeap.Clear();
		for (int i = 0; i < utilitys.Length; i++)
		{
			if (m_TopNHeap.Count < num2)
			{
				m_TopNHeap.Insert(new BehaviorUtiElement(i, utilitys[i]));
			}
			else if (m_TopNHeap.Peek().Utility < utilitys[i])
			{
				m_TopNHeap.Remove();
				m_TopNHeap.Insert(new BehaviorUtiElement(i, utilitys[i]));
			}
		}
		float num4 = Mathf.Abs(0.9f - num3) / (float)m_TopNHeap.Count;
		num3 = 0.9f;
		while (!m_TopNHeap.IsEmpty)
		{
			BehaviorUtiElement behaviorUtiElement = m_TopNHeap.Peek();
			m_TopNHeap.Remove();
			num3 -= num4;
			utilitys[behaviorUtiElement.BehaviorIndex] = utilitys[behaviorUtiElement.BehaviorIndex] * num3;
		}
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

	protected void HandleDifficultyLow_Punch(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 4 && task is Punch task2)
		{
			float moveX = paramArray[0];
			float moveY = paramArray[1];
			bool jumpByHeight = paramArray[2] > 0f;
			bool beahvior = paramArray[3] > 0f;
			HandleDifficultyLow_PunchImpl(task2, ref moveX, ref moveY, ref jumpByHeight, ref beahvior);
			paramArray[0] = moveX;
			paramArray[1] = moveY;
			paramArray[2] = (jumpByHeight ? 1f : 0f);
			paramArray[3] = (beahvior ? 1f : 0f);
		}
	}

	protected void HandleDifficultyLow_PunchImpl(Punch task, ref float moveX, ref float moveY, ref bool jumpByHeight, ref bool beahvior)
	{
		float num = Vector3.Dot(GetForward(), (GetAttackTarget().GetPosition() - GetPosition()).normalized);
		float magnitude = (GetPosition() - GetNavPathContext().GetDestination()).magnitude;
		if (magnitude < 1.5f && num > 0f && task.ChaseLoopForbidInSec < 0f)
		{
			task.ChaseLoopForbidInSec = ((UnityEngine.Random.Range(0f, 10f) > 8f) ? 0.2f : 0f);
		}
		if (magnitude > 3f)
		{
			task.ChaseLoopForbidInSec = -1f;
		}
		if (task.ChaseLoopForbidInSec > 0f)
		{
			moveX = 0f;
			moveY = 0f;
		}
		beahvior = beahvior && UnityEngine.Random.Range(0f, 10f) < 3f;
	}

	protected void HandleDifficultyMiddle_Punch(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 4 && task is Punch task2)
		{
			float moveX = paramArray[0];
			float moveY = paramArray[1];
			bool jumpByHeight = paramArray[2] > 0f;
			bool beahvior = paramArray[3] > 0f;
			HandleDifficultyMiddle_PunchImpl(task2, ref moveX, ref moveY, ref jumpByHeight, ref beahvior);
			paramArray[0] = moveX;
			paramArray[1] = moveY;
			paramArray[2] = (jumpByHeight ? 1f : 0f);
			paramArray[3] = (beahvior ? 1f : 0f);
		}
	}

	protected void HandleDifficultyMiddle_PunchImpl(Punch task, ref float moveX, ref float moveY, ref bool jumpByHeight, ref bool beahvior)
	{
		float num = Vector3.Dot(GetForward(), (GetAttackTarget().GetPosition() - GetPosition()).normalized);
		if (task.InitCloseToEnemy && task.VeryCloseToEnemy() && num > -0.25f)
		{
			task.ChaseLoopForbidInSec = 0.5f;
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
		beahvior = beahvior && UnityEngine.Random.Range(0f, 10f) < 5f;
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
		if (task.IsDangerZone())
		{
			jumpByHeight = false;
		}
	}

	protected void HandleDifficultyLow_FlyingKick(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 5 && task is FlyingKickRoot task2)
		{
			float moveX = paramArray[0];
			float moveY = paramArray[1];
			bool jumpByHeight = paramArray[2] > 0f;
			bool run = paramArray[3] > 0f;
			bool abort = paramArray[4] > 0f;
			HandleDifficultyLow_FlyingKickImpl(task2, ref moveX, ref moveY, ref jumpByHeight, ref run, ref abort);
			paramArray[0] = moveX;
			paramArray[1] = moveY;
			paramArray[2] = (jumpByHeight ? 1f : 0f);
			paramArray[3] = (run ? 1f : 0f);
			paramArray[4] = (abort ? 1f : 0f);
		}
	}

	protected void HandleDifficultyLow_FlyingKickImpl(FlyingKickRoot task, ref float moveX, ref float moveY, ref bool jumpByHeight, ref bool run, ref bool abort)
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
		if (num > 0.75f && GetDistanceToDeadZone() < 3.5f)
		{
			abort = true;
			return;
		}
		float magnitude = (GetAttackTarget().GetPosition() - GetPosition()).magnitude;
		float num2 = task.r_StartKickBaseDis * 1.75f + task.DistortionDistance;
		float num3 = Vector3.Dot(GetForward(), (GetAttackTarget().GetPosition() - GetPosition()).normalized);
		float num4 = 0.5f + task.DistortionTowards;
		if (magnitude < num2 && num3 > num4)
		{
			task.curStep = FlyingKickRoot.Step.Jump;
		}
		run = magnitude < 5f;
	}

	protected void HandleDifficultyMiddle_FlyingKick(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 5 && task is FlyingKickRoot task2)
		{
			float moveX = paramArray[0];
			float moveY = paramArray[1];
			bool jumpByHeight = paramArray[2] > 0f;
			bool run = paramArray[3] > 0f;
			bool abort = paramArray[4] > 0f;
			HandleDifficultyMiddle_FlyingKickImpl(task2, ref moveX, ref moveY, ref jumpByHeight, ref run, ref abort);
			paramArray[0] = moveX;
			paramArray[1] = moveY;
			paramArray[2] = (jumpByHeight ? 1f : 0f);
			paramArray[3] = (run ? 1f : 0f);
			paramArray[4] = (abort ? 1f : 0f);
		}
	}

	protected void HandleDifficultyMiddle_FlyingKickImpl(FlyingKickRoot task, ref float moveX, ref float moveY, ref bool jumpByHeight, ref bool run, ref bool abort)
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
		if (num > 0.5f && GetDistanceToDeadZone() < 5f)
		{
			abort = true;
			return;
		}
		float magnitude = (GetAttackTarget().GetPosition() - GetPosition()).magnitude;
		float num2 = task.r_StartKickBaseDis * 1.5f + task.DistortionDistance;
		float num3 = Vector3.Dot(GetForward(), (GetAttackTarget().GetPosition() - GetPosition()).normalized);
		float num4 = 0.5f + task.DistortionTowards;
		if (magnitude < num2 && num3 > num4)
		{
			task.curStep = FlyingKickRoot.Step.Jump;
		}
		run = magnitude < 6.5f;
		moveX += ((UnityEngine.Random.Range(0f, 10f) < 5f) ? (moveX * 0.2f) : 0f);
		moveY += ((UnityEngine.Random.Range(0f, 10f) < 5f) ? (moveY * 0.2f) : 0f);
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
		float num4 = 0.8f + task.DistortionTowards + ((GetAttackTarget().GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Unconcious) ? (-0.4f) : 0f);
		if (magnitude < 2f)
		{
			num4 -= 0.4f;
		}
		if (magnitude < 1f)
		{
			num4 -= 0.4f;
		}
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

	protected void HandleDifficultyLow_Evade(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 5 && task is Evade task2)
		{
			float moveX = paramArray[0];
			float moveY = paramArray[1];
			bool quickRoll = paramArray[2] > 0f;
			bool quickRun = paramArray[3] > 0f;
			float forecastDeltaStep = paramArray[4];
			HandleDifficultyLow_EvadeImpl(task2, ref moveX, ref moveY, ref quickRoll, ref quickRun, ref forecastDeltaStep);
			paramArray[0] = moveX;
			paramArray[1] = moveY;
			paramArray[2] = (quickRoll ? 1f : 0f);
			paramArray[3] = (quickRun ? 1f : 0f);
			paramArray[4] = forecastDeltaStep;
		}
	}

	protected void HandleDifficultyLow_EvadeImpl(Evade task, ref float moveX, ref float moveY, ref bool quickRoll, ref bool quickRun, ref float forecastDeltaStep)
	{
		bool flag = task.RunningInSec > 0.25f && task.IsQuickRollAvailable();
		quickRoll = false;
		if (flag && task.EvageTarget != null)
		{
			quickRoll = (GetPosition() - task.EvageTarget.GetPosition()).sqrMagnitude < 16f;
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
		forecastDeltaStep = 2f;
	}

	protected void HandleDifficultyMiddle_Evade(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 5 && task is Evade task2)
		{
			float moveX = paramArray[0];
			float moveY = paramArray[1];
			bool quickRoll = paramArray[2] > 0f;
			bool quickRun = paramArray[3] > 0f;
			float forecastDeltaStep = paramArray[4];
			HandleDifficultyMiddle_EvadeImpl(task2, ref moveX, ref moveY, ref quickRoll, ref quickRun, ref forecastDeltaStep);
			paramArray[0] = moveX;
			paramArray[1] = moveY;
			paramArray[2] = (quickRoll ? 1f : 0f);
			paramArray[3] = (quickRun ? 1f : 0f);
			paramArray[4] = forecastDeltaStep;
		}
	}

	protected void HandleDifficultyMiddle_EvadeImpl(Evade task, ref float moveX, ref float moveY, ref bool quickRoll, ref bool quickRun, ref float forecastDeltaStep)
	{
		bool flag = task.RunningInSec > 0.35f && task.IsQuickRollAvailable();
		quickRoll = false;
		if (flag && task.EvageTarget != null)
		{
			quickRoll = (GetPosition() - task.EvageTarget.GetPosition()).sqrMagnitude < 25f;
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
		forecastDeltaStep = 5f;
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

	protected void HandleDifficultyLow_Throw(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 4 && task is DirectThrow task2)
		{
			bool isThrowAvailable = false;
			Vector3 grabDst = Vector3.zero;
			if (GetAttackTarget() != null)
			{
				Vector3[] grabVolunteers = new Vector3[1] { GetAttackTarget().GetHeadPosition() };
				HandleDifficulty_ThrowImpl(task2, grabVolunteers, ref isThrowAvailable, ref grabDst);
			}
			paramArray[0] = (isThrowAvailable ? 1f : 0f) * ((UnityEngine.Random.Range(0f, 10f) < 6f) ? 1f : 0f);
			paramArray[1] = grabDst.x;
			paramArray[2] = grabDst.y;
			paramArray[3] = grabDst.z;
		}
	}

	protected void HandleDifficultyMiddle_Throw(UtilityMovement task, float[] paramArray)
	{
		if (paramArray.Length >= 4 && task is DirectThrow task2)
		{
			bool isThrowAvailable = false;
			Vector3 grabDst = Vector3.zero;
			if (GetAttackTarget() != null)
			{
				Vector3[] grabVolunteers = new Vector3[3]
				{
					GetAttackTarget().GetHeadPosition(),
					GetAttackTarget().GetLeftHipBonePosition(),
					GetAttackTarget().GetRightHipBonePosition()
				};
				HandleDifficulty_ThrowImpl(task2, grabVolunteers, ref isThrowAvailable, ref grabDst);
			}
			paramArray[0] = (isThrowAvailable ? 1f : 0f) * ((UnityEngine.Random.Range(0f, 10f) < 8.5f) ? 1f : 0f);
			paramArray[1] = grabDst.x;
			paramArray[2] = grabDst.y;
			paramArray[3] = grabDst.z;
		}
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
