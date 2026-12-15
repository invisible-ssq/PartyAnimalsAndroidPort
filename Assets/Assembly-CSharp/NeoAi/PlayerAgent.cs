using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using Character;
using NeoAi.BehaviorTree;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using Pathfinding;
using UnityEngine;

namespace NeoAi;

public abstract class PlayerAgent : Agent, IDifficultyContext, IPlayerContext, IPlayerDescrtiptor<PlayerDescriptor>, IBehaviorGroup, INormalizedUtility, MainController.IKillNumberChangedCallbacks, GameStateManager.IGamePhaseChangeCallBacks
{
	private class ActionGap
	{
		public Action action;

		public float currentActionTime;

		public float actionTimeGap;
	}

	protected PlayerDescriptor m_Desc = null;

	private MainController m_MainController;

	private CharacterStates m_CharacterStates;

	protected Disposition m_Disposition = Disposition.None;

	protected Difficulty m_Difficulty = Difficulty.None;

	protected Dictionary<BehaviorType, float> m_BehaviorUtilities = new Dictionary<BehaviorType, float>();

	private Dictionary<IPlayerContext, PlayerContextWithDistance> m_AllEnemies = new Dictionary<IPlayerContext, PlayerContextWithDistance>();

	protected const float s_NavNodeCounterGap = 1f;

	protected float m_NavNodeCounterGap = 1f;

	protected TriangleMeshNode m_NavNode = null;

	protected PointNode m_ClimbNode = null;

	protected float m_DeadZoneDis = 0f;

	protected Vector3 m_DeadZoneDir = Vector3.zero;

	private bool m_IsInDeadZone = false;

	private bool m_IsInBarrierZone = false;

	private float m_BarrierIntensity = 0f;

	private bool m_IsInMiddleDangerZone = false;

	private List<ActionGap> m_ActionList = new List<ActionGap>();

	protected List<IPlayerContext> m_BehaviorGroup = new List<IPlayerContext>();

	protected float m_AfkTimeInSec = 0f;

	protected float m_AfkDisThreshold = 1f;

	protected Vector3 m_PreFramePos = Vector3.zero;

	protected const float s_AfkCounterGap = 0.5f;

	protected float m_AfkCounterGap = 0.5f;

	private const float kEnemyDistanceGap = 0.5f;

	private float m_EnemyDistanceGap = 0.5f;

	public AnimationCurve AfkCurve;

	protected AfkUntility m_AfkUnti;

	public AnimationCurve ScoreCurve;

	protected ScoreUntility m_ScoreUnti;

	public AnimationCurve DistanceCurve;

	protected DistanceUntility m_DistanceUnti;

	public AnimationCurve VelocityCurve;

	protected VelocityUntility m_VelocityUnti;

	public AnimationCurve HpCurve;

	protected HpUntilty m_HpUnti;

	public AnimationCurve PowerCurve;

	protected PowerUntility m_PowerUnti;

	public AnimationCurve TowardsCurve;

	protected TowardsUntility m_TowardsUnti;

	public AnimationCurve DeadCornerCurve;

	protected DeadCornerUntility m_DeadCornerUnti;

	public AnimationCurve SafeZoneCurve;

	protected SafeZoneUntility m_SafeZoneUnti;

	public AnimationCurve BehaviorDurationCurve;

	protected Dictionary<BehaviorType, BehaviorDurationUntility> m_BehaviorDurations = new Dictionary<BehaviorType, BehaviorDurationUntility>(new BehaviorTypeComparer());

	public AnimationCurve JumpKickDurCurve;

	protected JumpKickDisUtility m_JumpKickDisUti;

	public AnimationCurve DirectThrowDisCurve;

	protected RawDisUtility m_DirectThrowDisUti;

	public AnimationCurve PinwheelThowDisCurve;

	protected RawDisUtility m_PinwheelDisUti;

	protected List<string> m_OrderBehaviors = new List<string>();

	protected NNConstraint m_NNConstraint = NNConstraint.Default;

	public virtual MainController MainController
	{
		get
		{
			return m_MainController;
		}
		set
		{
			m_MainController = value;
			switch (Difficulty)
			{
			case Difficulty.Easy:
				m_MainController.SetDizzyRecoverSpeed(0.5f);
				break;
			case Difficulty.Normal:
				break;
			case Difficulty.Hard:
				m_MainController.SetDizzyRecoverSpeed(2f);
				break;
			}
		}
	}

	public virtual PhysicCharacterController physicCharacterController => null;

	public virtual CharacterStates CharacterStates
	{
		get
		{
			if (m_CharacterStates == null && MainController != null)
			{
				m_CharacterStates = MainController.GetComponent<CharacterStates>();
			}
			return m_CharacterStates;
		}
	}

	public virtual Disposition Disposition
	{
		get
		{
			return m_Disposition;
		}
		set
		{
			m_Disposition = value;
		}
	}

	public virtual Difficulty Difficulty
	{
		get
		{
			return m_Difficulty;
		}
		set
		{
			m_Difficulty = value;
		}
	}

	public TriangleMeshNode NavNode => m_NavNode;

	public PointNode ClimbNode => m_ClimbNode;

	public GraphNode GraphNode => (m_ClimbNode != null) ? ((GraphNode)m_ClimbNode) : ((GraphNode)m_NavNode);

	private bool isInDeadZone
	{
		get
		{
			return m_IsInDeadZone;
		}
		set
		{
			if (m_IsInDeadZone != value)
			{
				m_IsInDeadZone = value;
			}
		}
	}

	private bool isInBarrierZone
	{
		get
		{
			return m_IsInBarrierZone;
		}
		set
		{
			if (m_IsInBarrierZone != value)
			{
				m_IsInBarrierZone = value;
			}
		}
	}

	private bool isInMiddleDangerZone
	{
		get
		{
			return m_IsInMiddleDangerZone;
		}
		set
		{
			if (m_IsInMiddleDangerZone != value)
			{
				m_IsInMiddleDangerZone = value;
			}
		}
	}

	public AfkUntility AfkUnti => m_AfkUnti;

	public ScoreUntility ScoreUnti => m_ScoreUnti;

	public DistanceUntility DistanceUnti => m_DistanceUnti;

	public VelocityUntility VelocityUnti => m_VelocityUnti;

	public HpUntilty HpUnti => m_HpUnti;

	public PowerUntility PowerUnti => m_PowerUnti;

	public TowardsUntility TowardsUnti => m_TowardsUnti;

	public DeadCornerUntility DeadCornerUnti => m_DeadCornerUnti;

	public SafeZoneUntility SafeZoneUnti => m_SafeZoneUnti;

	public JumpKickDisUtility JumpKickDisUti => m_JumpKickDisUti;

	public RawDisUtility DirectThrowDisUti => m_DirectThrowDisUti;

	public RawDisUtility PinwheelDisUti => m_PinwheelDisUti;

	protected virtual void Start()
	{
		InitUtilities();
	}

	protected virtual void Update()
	{
		for (int i = 0; i < m_ActionList.Count; i++)
		{
			ActionGap actionGap = m_ActionList[i];
			actionGap.currentActionTime -= Time.deltaTime;
			if (actionGap.currentActionTime <= 0f)
			{
				actionGap.action();
				actionGap.currentActionTime = actionGap.actionTimeGap;
			}
		}
		if (m_NavNodeCounterGap > 0f)
		{
			m_NavNodeCounterGap -= Time.deltaTime;
			if (m_NavNodeCounterGap < 0f)
			{
				m_NavNodeCounterGap = 1f;
				HandleCounter_CalculateNavNode();
				return;
			}
		}
		if (m_AfkCounterGap > 0f)
		{
			m_AfkCounterGap -= Time.deltaTime;
			if (m_AfkCounterGap < 0f)
			{
				m_AfkCounterGap = 0.5f;
				HandleCounter_CalculateAfk();
				return;
			}
		}
		if (m_EnemyDistanceGap > 0f)
		{
			m_EnemyDistanceGap -= Time.deltaTime;
			if (m_EnemyDistanceGap < 0f)
			{
				m_EnemyDistanceGap = 0.5f;
				CalculateEnemyDistance();
			}
		}
	}

	private void CalculateEnemyDistance()
	{
		Vector3 position = GetPosition();
		foreach (KeyValuePair<IPlayerContext, PlayerContextWithDistance> allEnemy in m_AllEnemies)
		{
			Vector3 position2 = allEnemy.Key.GetPosition();
			Vector3 vector = position - position2;
			allEnemy.Value.distance = vector.sqrMagnitude;
		}
	}

	public virtual void OnOverrideBehaviorUtility(float[] utilitys)
	{
	}

	public virtual void OnOverrideDifficultyExecute(object task, float[] paramArray)
	{
	}

	public abstract Vector3 GetForward();

	public abstract Vector3 GetPosition();

	public abstract Vector3 GetVelocity();

	public virtual Vector3 GetDirectToDeadZone()
	{
		return m_DeadZoneDir;
	}

	public virtual float GetDistanceToDeadZone()
	{
		return m_DeadZoneDis;
	}

	public abstract float GetStopDistanceToTarget();

	public abstract float GetSteeringScore();

	public abstract float GetHp();

	public abstract float GetHpMax();

	public abstract float GetPower();

	public abstract float GetPowerMax();

	public abstract float GetActionRadius();

	public abstract bool IsAlive();

	public abstract bool IsGrabbed();

	public abstract bool IsGrabbing(IPlayerContext target);

	public abstract bool IsJump();

	public abstract bool IsKick();

	public abstract bool IsPunch();

	public abstract bool IsHeadbutt();

	public virtual bool IsAi()
	{
		return false;
	}

	public abstract bool IsEnemy(IPlayerContext target);

	public abstract bool IsActionInGroup();

	public abstract bool IsWeaponGrabbed();

	public abstract bool IsWillReachingClimbNode();

	public abstract bool IsClimbing();

	public abstract bool IsUnbalance();

	public abstract bool IsUnderAttack();

	public abstract int GetId();

	public abstract int GetTeamId();

	public virtual int GetMatchScore()
	{
		return m_Desc.KillNum;
	}

	public abstract float AttackPriortyValue(IPlayerContext target);

	public abstract Transform GetSolidTransform();

	Dictionary<IPlayerContext, PlayerContextWithDistance> IPlayerContext.GetAllEnemys()
	{
		return m_AllEnemies;
	}

	public void GetAllEnemys(List<IPlayerContext> result, float radius)
	{
		foreach (KeyValuePair<IPlayerContext, PlayerContextWithDistance> allEnemy in m_AllEnemies)
		{
			if (radius > allEnemy.Value.distance)
			{
				result.Add(allEnemy.Key);
			}
		}
	}

	void IPlayerContext.AddEnemy(IPlayerContext playerContext)
	{
		if (!m_AllEnemies.ContainsKey(playerContext))
		{
			Vector3 position = GetPosition();
			Vector3 position2 = playerContext.GetPosition();
			Vector3 vector = position - position2;
			PlayerContextWithDistance value = new PlayerContextWithDistance
			{
				playerContext = playerContext,
				distance = vector.sqrMagnitude
			};
			m_AllEnemies.Add(playerContext, value);
		}
	}

	void IPlayerContext.RemoveEnemy(IPlayerContext playerContext)
	{
		if (playerContext != null)
		{
			m_AllEnemies.Remove(playerContext);
		}
	}

	public abstract Vector3 GetHeadPosition();

	public abstract Vector3 GetLeftHipBonePosition();

	public abstract Vector3 GetRightHipBonePosition();

	public abstract Vector3 GetLeftUpperArmBonePosition();

	public abstract Vector3 GetRightUpperArmBonePosition();

	public virtual IPlayerContext GetLeftHandGrabingPlayer()
	{
		return null;
	}

	public virtual IPlayerContext GetRightHandGrabingPlayer()
	{
		return null;
	}

	public abstract IWeaponContext GetWeapon();

	public IDifficultyContext GetDifficultyContext()
	{
		return this;
	}

	public abstract INavPathContext GetNavPathContext();

	public INormalizedUtility GetNormalizedUtilityContext()
	{
		return this;
	}

	public virtual bool IsDeadZone()
	{
		return isInDeadZone;
	}

	public bool IsDangerZone()
	{
		return isInMiddleDangerZone;
	}

	public virtual bool IsDangerZone(ISceneContext scene, NavMeshTag dangerTag)
	{
		if (m_NavNode != null && (ulong)m_NavNode.Tag == (ulong)dangerTag)
		{
			return true;
		}
		AiSceneController aiSceneController = scene as AiSceneController;
		if (aiSceneController != null && aiSceneController.IsSceneDangerZone(this, dangerTag))
		{
			return true;
		}
		return false;
	}

	public virtual bool IsBarrierZone()
	{
		return isInBarrierZone;
	}

	void IPlayerContext.CalcaulteDeadZoneInfo(ISceneContext sceneContext)
	{
		if (sceneContext != null)
		{
			isInDeadZone = UtilityMovement.GetDeadZoneInfo(sceneContext, GetPosition(), ref m_DeadZoneDis, ref m_DeadZoneDir);
		}
	}

	void IPlayerContext.CalcaulteBarrierZoneInfo(ISceneContext sceneContext)
	{
		if (sceneContext != null)
		{
			isInBarrierZone = UtilityMovement.GetBarrierZoneInfo(sceneContext, GetPosition(), GetForward(), ref m_BarrierIntensity);
		}
	}

	void IPlayerContext.CalcaulteDangerZoneInfo(ISceneContext sceneContext)
	{
		if (sceneContext != null)
		{
			if (m_NavNode != null && m_NavNode.Tag == 8)
			{
				isInMiddleDangerZone = true;
			}
			else
			{
				isInMiddleDangerZone = UtilityMovement.GetDangerZoneInfo(sceneContext, GetPosition());
			}
		}
	}

	public float GetBehaviorUtility(BehaviorType behaivor)
	{
		if (m_BehaviorUtilities.ContainsKey(behaivor))
		{
			return m_BehaviorUtilities[behaivor];
		}
		return 0f;
	}

	public bool IsBehaviorUsing(BehaviorType behavior)
	{
		if (!m_BehaviorDurations.ContainsKey(behavior))
		{
			return false;
		}
		return m_BehaviorDurations[behavior].isUpdating;
	}

	public virtual PhysicCharacterController.CharacterBasicState GetCharacterBasicState()
	{
		return PhysicCharacterController.CharacterBasicState.Normal;
	}

	public virtual Disposition GetDisposition()
	{
		return Disposition;
	}

	public bool IsReachable(IPlayerContext target, ISceneContext scene)
	{
		if (NavNode == null && ClimbNode == null)
		{
			return false;
		}
		PlayerAgent playerAgent = target as PlayerAgent;
		if (target == null || target.IsDeadZone() || target.IsBarrierZone())
		{
			return false;
		}
		AiSceneController aiSceneController = scene as AiSceneController;
		if (aiSceneController != null && !aiSceneController.IsSceneReachable(this, playerAgent))
		{
			return false;
		}
		if (GraphNode != null && playerAgent.GraphNode != null)
		{
			return PathUtilities.IsPathPossible(GraphNode, playerAgent.GraphNode);
		}
		return false;
	}

	public bool IsReachable(IWeaponContext target, ISceneContext scene)
	{
		WeaponAgent weaponAgent = target as WeaponAgent;
		if (weaponAgent == null || weaponAgent.NavNode == null)
		{
			return false;
		}
		if (target == null)
		{
			return false;
		}
		if (m_NavNode == null)
		{
			return false;
		}
		AiSceneController aiSceneController = scene as AiSceneController;
		if (aiSceneController == null || aiSceneController.IsSceneBarrierZone(weaponAgent.GetPosition()) || !aiSceneController.IsSceneReachable(this, weaponAgent))
		{
			return false;
		}
		return PathUtilities.IsPathPossible(m_NavNode, weaponAgent.NavNode);
	}

	public virtual void AddToGroup(IPlayerContext context)
	{
		lock (m_BehaviorGroup)
		{
			bool flag = false;
			for (int i = 0; i < m_Desc.ActionGroup.Count; i++)
			{
				if (m_BehaviorGroup[i].GetId() == context.GetId())
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				m_BehaviorGroup.Add(context);
			}
		}
	}

	public virtual void LeaveGroup(IPlayerContext context)
	{
		lock (m_BehaviorGroup)
		{
			for (int i = 0; i < m_BehaviorGroup.Count; i++)
			{
				if (m_BehaviorGroup[i].GetId() == context.GetId())
				{
					m_BehaviorGroup.RemoveAt(i);
					break;
				}
			}
		}
	}

	public virtual void InitUtilities()
	{
		m_AfkUnti = new AfkUntility(AfkCurve);
		m_ScoreUnti = new ScoreUntility(ScoreCurve);
		m_DistanceUnti = new DistanceUntility(DistanceCurve);
		m_VelocityUnti = new VelocityUntility(VelocityCurve);
		m_HpUnti = new HpUntilty(HpCurve);
		m_PowerUnti = new PowerUntility(PowerCurve);
		m_TowardsUnti = new TowardsUntility(TowardsCurve);
		m_DeadCornerUnti = new DeadCornerUntility(DeadCornerCurve);
		m_SafeZoneUnti = new SafeZoneUntility(SafeZoneCurve);
		m_JumpKickDisUti = new JumpKickDisUtility(JumpKickDurCurve);
		m_DirectThrowDisUti = new RawDisUtility(DirectThrowDisCurve);
		m_PinwheelDisUti = new RawDisUtility(PinwheelThowDisCurve);
		m_BehaviorDurations.Add(BehaviorType.AttackSelector, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 12f, 2f, 5f));
		m_BehaviorDurations.Add(BehaviorType.GuardingSelector, new BehaviorActivationUntility(BehaviorDurationCurve, 5f, 10f, 1f, 3f));
		m_BehaviorDurations.Add(BehaviorType.GuardingAreaSelector, new BehaviorActivationUntility(BehaviorDurationCurve, 4f, 10f, 1f, 3f));
		m_BehaviorDurations.Add(BehaviorType.JumpKick, new BehaviorActivationUntility(BehaviorDurationCurve, 3f, 7f, 5f, 7f));
		m_BehaviorDurations.Add(BehaviorType.Punch, new BehaviorActivationUntility(BehaviorDurationCurve, 2.5f, 4f));
		m_BehaviorDurations.Add(BehaviorType.FleeSelector, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 6f, 2.5f, 4f));
		m_BehaviorDurations.Add(BehaviorType.Evade, new BehaviorActivationUntility(BehaviorDurationCurve, 1.5f, 2f, 4f, 5f));
		m_BehaviorDurations.Add(BehaviorType.CastOffGrab, new BehaviorActivationUntility(BehaviorDurationCurve, 3f, 8f));
		m_BehaviorDurations.Add(BehaviorType.Flee, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 4f));
		m_BehaviorDurations.Add(BehaviorType.DeadZoneFleeSelector, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 5f));
		m_BehaviorDurations.Add(BehaviorType.DeadZoneFlee, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 6f, 2f, 3.5f));
		m_BehaviorDurations.Add(BehaviorType.DangerZoneFlee, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 6f, 2f, 3.5f));
		m_BehaviorDurations.Add(BehaviorType.CornerZoneFlee, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 4f, 2f, 4f));
		m_BehaviorDurations.Add(BehaviorType.Rush, new BehaviorActivationUntility(BehaviorDurationCurve, 3f, 10f));
		m_BehaviorDurations.Add(BehaviorType.GrabSelector, new BehaviorActivationUntility(BehaviorDurationCurve, 7f, 10f, 1f, 2f));
		m_BehaviorDurations.Add(BehaviorType.DirectThrow, new BehaviorActivationUntility(BehaviorDurationCurve, 8.5f, 10f));
		m_BehaviorDurations.Add(BehaviorType.PinwheelThrow, new BehaviorActivationUntility(BehaviorDurationCurve, 8.5f, 10f));
		m_BehaviorDurations.Add(BehaviorType.GrabWeapon, new BehaviorActivationUntility(BehaviorDurationCurve, 6f, 10f));
		m_BehaviorDurations.Add(BehaviorType.AdjustUnbalance, new BehaviorActivationUntility(BehaviorDurationCurve, 1f, 2.5f));
		m_BehaviorDurations.Add(BehaviorType.FollowBarrierInShock, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 5f));
		m_BehaviorDurations.Add(BehaviorType.SwimFlee, new BehaviorActivationUntility(BehaviorDurationCurve, 2f, 6f, 2f, 3.5f));
	}

	public float AfkUtility()
	{
		if (AfkUnti == null)
		{
			return 0f;
		}
		return AfkUnti.Evaluate(m_AfkTimeInSec);
	}

	public float ScoreUtility(int v1, int v2)
	{
		if (ScoreUnti == null)
		{
			return 0f;
		}
		return ScoreUnti.Evaluate(v1, v2);
	}

	public float DistanceUtility(float v)
	{
		if (DistanceUnti == null)
		{
			return 0f;
		}
		return DistanceUnti.Evaluate(v);
	}

	public float VelocityUtility(Vector3 v)
	{
		if (VelocityUnti == null)
		{
			return 0f;
		}
		return VelocityUnti.Evaluate(v);
	}

	public float HpUtility(float v)
	{
		if (HpUnti == null)
		{
			return 0f;
		}
		return HpUnti.Evaluate(v);
	}

	public float PowerUtility(float v)
	{
		if (PowerUnti == null)
		{
			return 0f;
		}
		return PowerUnti.Evaluate(v);
	}

	public float TowardsUtility(Vector3 v1, Vector3 v2)
	{
		if (TowardsUnti == null)
		{
			return 0f;
		}
		return TowardsUnti.Evaluate(v1, v2);
	}

	public float DeadCornerUtility(int v)
	{
		if (DeadCornerUnti == null)
		{
			return 0f;
		}
		return DeadCornerUnti.Evaluate(v);
	}

	public float SafeZoneUtility(Vector3 v, IEnumerable<Bounds> boundBoxs, ref Bounds box)
	{
		if (SafeZoneUnti == null)
		{
			return 0f;
		}
		return SafeZoneUnti.Evaluate(v, boundBoxs, ref box);
	}

	public float SafeZoneUtility(float v)
	{
		if (SafeZoneUnti == null)
		{
			return 0f;
		}
		return SafeZoneUnti.Evaluate(v);
	}

	public float DurationUtility(BehaviorType behavior, ref bool isUsing, float offset = 0f, BehaviorActivationUntility.Activation activation = BehaviorActivationUntility.Activation.Active)
	{
		if (!m_BehaviorDurations.ContainsKey(behavior))
		{
			return 0f;
		}
		BehaviorDurationUntility behaviorDurationUntility = m_BehaviorDurations[behavior];
		isUsing = behaviorDurationUntility.isUpdating;
		return behaviorDurationUntility.Evaluate(behaviorDurationUntility.duration + offset, (float)activation);
	}

	public float JumpKickDisUtility(float v)
	{
		if (m_JumpKickDisUti == null)
		{
			return 0f;
		}
		return m_JumpKickDisUti.Evaluate(v);
	}

	public float DirectThrowDisUtility(float v)
	{
		if (m_DirectThrowDisUti == null)
		{
			return 0f;
		}
		return m_DirectThrowDisUti.Evaluate(v);
	}

	public float PinwheelThrowDisUtility(float v)
	{
		if (m_PinwheelDisUti == null)
		{
			return 0f;
		}
		return m_PinwheelDisUti.Evaluate(v);
	}

	public void CacheBehaviorUtility(BehaviorType behaivor, float value)
	{
		lock (m_BehaviorUtilities)
		{
			if (m_BehaviorUtilities.ContainsKey(behaivor))
			{
				m_BehaviorUtilities[behaivor] = value;
			}
			else
			{
				m_BehaviorUtilities.Add(behaivor, value);
			}
		}
	}

	public void CacheDurationUtility(BehaviorType behavior, bool isUsing, float duration)
	{
		if (m_BehaviorDurations.ContainsKey(behavior))
		{
			BehaviorDurationUntility behaviorDurationUntility = m_BehaviorDurations[behavior];
			behaviorDurationUntility.isUpdating = isUsing;
			behaviorDurationUntility.duration = duration;
		}
	}

	public void CacheBehaviorExecute(string behavior, float preBehaviorDur = 0f)
	{
		if (!(GetHp() <= 0f) && m_OrderBehaviors.Count > 15)
		{
			m_OrderBehaviors.RemoveAt(0);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		HandleCurrentRoundState(roundState);
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		HandleCurrentGameState(gameState);
	}

	public virtual void HandleCurrentGameState(GameStateManager.GameState gameState)
	{
		bool flag = true;
		if (gameState != GameStateManager.GameState.Ongoing)
		{
			flag = false;
		}
		GetComponent<BehaviorDesigner.Runtime.BehaviorTree>().enabled = flag;
	}

	public virtual void HandleCurrentRoundState(GameStateManager.RoundState roundState)
	{
		bool flag = true;
		if (roundState != GameStateManager.RoundState.Fighting)
		{
			flag = false;
		}
		GetComponent<BehaviorDesigner.Runtime.BehaviorTree>().enabled = flag;
	}

	void MainController.IKillNumberChangedCallbacks.OnKillNumberChanged(MainController mainController, int oriKillNumber, int newKillNumber)
	{
		m_Desc.KillNum = mainController.killNumber;
		m_Desc.KillIndex = mainController.killerIndex;
	}

	protected virtual void HandleCounter_CalculateNavNode()
	{
		if (!(AstarPath.active == null))
		{
			NNConstraint nNConstraint = m_NNConstraint;
			nNConstraint.Reset();
			GraphNode node = AstarPath.active.GetNearest(GetPosition(), nNConstraint).node;
			m_NavNode = node as TriangleMeshNode;
			nNConstraint.tags = 64;
			nNConstraint.distanceXZ = true;
			node = AstarPath.active.GetNearest(GetPosition(), nNConstraint).node;
			if (node != null && node is PointNode)
			{
				m_ClimbNode = node as PointNode;
			}
			else
			{
				m_ClimbNode = null;
			}
		}
	}

	protected void HandleCounter_CalculateAfk()
	{
		if ((m_PreFramePos - GetPosition()).magnitude < m_AfkDisThreshold)
		{
			m_AfkTimeInSec += 0.5f;
		}
		else
		{
			m_AfkTimeInSec = 0f;
		}
		m_PreFramePos = GetPosition();
	}

	public virtual void EnterScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterEnter)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
			mainController.AddKillNumberChangedCallback(this);
			HandleCurrentGameState(SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState);
		}
	}

	public virtual void ExitScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterExit)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
			mainController.RemoveKillNumberChangedCallback(this);
		}
	}

	public virtual PlayerDescriptor GetDesc()
	{
		return m_Desc;
	}

	protected void OnDrawGizmos()
	{
		if (m_DeadZoneDis > 0f)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawLine(GetPosition(), GetPosition() + m_DeadZoneDir * 2f);
		}
	}

	public void AddAction(Action action, float timeGap)
	{
		ActionGap item = new ActionGap
		{
			action = action,
			actionTimeGap = timeGap
		};
		m_ActionList.Add(item);
	}
}
