using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace RecreateMLAgents;

public class LongRangeWeaponAgent2 : PartyAnimalsAgent
{
	public readonly DistanceDeltaUtil distToWeaponUtil = new DistanceDeltaUtil();

	public readonly DistanceDeltaUtil distToEnemyUtil = new DistanceDeltaUtil();

	public readonly AngleDeltaUtil angleToEnemyUtil = new AngleDeltaUtil();

	public readonly EightDirUtil eightDirUtil = new EightDirUtil();

	public int currPhase = 0;

	private int prevPhase = -1;

	private int prevPhaseCache;

	private bool phaseChanged = false;

	private float phase0BaseReward = 0f;

	private float phase0RewardCoef = 0.4f;

	private float phase1BaseReward = 0.5f;

	private float phase1RewardCoef = 0.4f;

	private float phase1CloseLowerBound = 2.5f;

	private float phase1CloseUpperBound = 5f;

	private float phase1FarLowerBound = 5.5f;

	private float phase1FarUpperBound = 8f;

	private float phase1DistRequired = 0f;

	private float phase2BaseReward = 1f;

	private float phase2RewardCoef = 0.9f;

	private Vector3 phase2FacingV3;

	private Vector2 phase2Facing;

	private float phase2Dot;

	public bool phase2DirChanged = false;

	public Vector2 phase2PrevDir = Vector2.zero;

	public Vector2 phase2CurrDir = Vector2.zero;

	private LongRangeWeaponAgentTrainer2 agentTrainer;

	public override AgentType agentType => AgentType.LongRangeWeapon;

	public Vector2 selfToThrowPosOffset { get; private set; }

	public Weapon weapon { get; set; }

	private void Start()
	{
		agentTrainer = base.baseAgentTrainer as LongRangeWeaponAgentTrainer2;
	}

	private void TickAll()
	{
		TickDistToWeaponUtil();
		TickDistToEnemyUtil();
	}

	private void TickDistToWeaponUtil()
	{
		distToWeaponUtil.Tick(base.mainController.rigidbodyHipTransform.position, weapon.transform.position);
	}

	private void TickDistToEnemyUtil()
	{
		distToEnemyUtil.Tick(base.mainController.rigidbodyHipTransform.position, base.mainControllerDes.rigidbodyHipTransform.position);
	}

	private void TickAngleToEnemyUtil()
	{
		angleToEnemyUtil.Tick(base.mainController.rigidbodyHipTransform.rotation, base.mainController.rigidbodyHipTransform.position, base.mainControllerDes.rigidbodyHipTransform.position);
	}

	public int PhaseGuideAfterWeaponEquipped()
	{
		if (distToEnemyUtil.currDist <= phase1CloseLowerBound)
		{
			return 1;
		}
		if (distToEnemyUtil.currDist >= phase1FarUpperBound)
		{
			return 3;
		}
		return 2;
	}

	private void PhaseManager()
	{
		if (prevPhase != currPhase)
		{
			phaseChanged = true;
		}
		else
		{
			phaseChanged = false;
		}
		prevPhaseCache = prevPhase;
		prevPhase = currPhase;
		switch (currPhase)
		{
		case 0:
			Phase0(phaseChanged, prevPhaseCache);
			break;
		case 1:
			Phase1(phaseChanged, prevPhaseCache);
			break;
		case 2:
			Phase2(phaseChanged, prevPhaseCache);
			break;
		case 3:
			Phase3(phaseChanged, prevPhaseCache);
			break;
		}
	}

	private void Phase0(bool onEnter, int previousPhase)
	{
		if (onEnter)
		{
			Debug.Log("AAAAA Enter Phase 0");
			if (previousPhase > 0)
			{
				AddReward(0f - GetCumulativeReward() + phase0BaseReward + agentTrainer.deductedPerActionReward);
				Debug.Log("AAAAA Reset to Phase 0 Reward");
			}
			distToWeaponUtil.Reset();
			TickDistToWeaponUtil();
		}
		AddReward(distToWeaponUtil.delta / distToWeaponUtil.initDist * phase0RewardCoef);
	}

	private void Phase1(bool onEnter, int previousPhase)
	{
		if (onEnter)
		{
			Debug.Log("AAAAA Enter Phase 1");
			AddReward(0f - GetCumulativeReward() + phase1BaseReward + agentTrainer.deductedPerActionReward);
			distToEnemyUtil.Reset();
			TickDistToEnemyUtil();
			phase1DistRequired = phase1CloseUpperBound - distToEnemyUtil.currDist;
		}
		if (distToEnemyUtil.currDist > phase1CloseUpperBound)
		{
			currPhase = 2;
		}
		else
		{
			AddReward((0f - distToEnemyUtil.delta) / phase1DistRequired * phase1RewardCoef);
		}
	}

	private void Phase3(bool onEnter, int previousPhase)
	{
		if (onEnter)
		{
			Debug.Log("AAAAA Enter Phase 3 (Phase 1_Alt)");
			AddReward(0f - GetCumulativeReward() + phase1BaseReward + agentTrainer.deductedPerActionReward);
			distToEnemyUtil.Reset();
			TickDistToEnemyUtil();
			phase1DistRequired = distToEnemyUtil.currDist - phase1FarLowerBound;
		}
		if (distToEnemyUtil.currDist < phase1FarLowerBound)
		{
			currPhase = 2;
		}
		else
		{
			AddReward(distToEnemyUtil.delta / phase1DistRequired * phase1RewardCoef);
		}
	}

	private void Phase2(bool onEnter, int previousPhase)
	{
		if (onEnter)
		{
			Debug.Log("AAAAA Enter Phase 2");
			AddReward(0f - GetCumulativeReward() + phase2BaseReward + agentTrainer.deductedPerActionReward);
		}
		if (distToEnemyUtil.currDist <= phase1CloseLowerBound)
		{
			currPhase = 1;
			return;
		}
		if (distToEnemyUtil.currDist >= phase1FarUpperBound)
		{
			currPhase = 3;
			return;
		}
		phase2CurrDir = eightDirUtil.GetClosestDir(distToEnemyUtil.dirVec.normalized);
		if (phase2PrevDir != phase2CurrDir)
		{
			phase2DirChanged = true;
		}
		else
		{
			phase2DirChanged = false;
		}
		phase2PrevDir = phase2CurrDir;
	}

	private void FixedUpdate()
	{
		if (!agentTrainer.m_IsResettingState)
		{
			BaseAgentTrainer.ZoneResult zoneResult = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainController.rigidbodyHipTransform.position);
			selfToThrowPosOffset = (zoneResult.isInZone ? Vector2.zero : new Vector2(zoneResult.offset.x, zoneResult.offset.z));
			TickAll();
			PhaseManager();
		}
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		currPhase = 0;
		prevPhase = -1;
		phaseChanged = false;
		distToWeaponUtil.Reset();
		distToEnemyUtil.Reset();
	}

	public override void Heuristic(in ActionBuffers actionBuffers)
	{
		ActionSegment<int> discreteActions = actionBuffers.DiscreteActions;
		if (base.mainController.inputData.moveX > 0.5f)
		{
			discreteActions[0] = 2;
		}
		else if (base.mainController.inputData.moveX < -0.5f)
		{
			discreteActions[0] = 1;
		}
		else
		{
			discreteActions[0] = 0;
		}
		if (base.mainController.inputData.moveY > 0.5f)
		{
			discreteActions[1] = 2;
		}
		else if (base.mainController.inputData.moveY < -0.5f)
		{
			discreteActions[1] = 1;
		}
		else
		{
			discreteActions[1] = 0;
		}
		discreteActions[2] = (base.mainController.inputData.grab ? 1 : 0);
		discreteActions[3] = (base.mainController.inputData.punch ? 1 : 0);
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		base.CollectObservations(sensor);
		sensor.AddObservation(currPhase);
		switch (currPhase)
		{
		default:
			sensor.AddObservation(distToWeaponUtil.dirVec.normalized);
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(Vector2.zero);
			break;
		case 1:
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(distToEnemyUtil.dirVec.normalized * -1f);
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(Vector2.zero);
			break;
		case 2:
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(phase2CurrDir);
			break;
		case 3:
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(distToEnemyUtil.dirVec.normalized);
			sensor.AddObservation(Vector2.zero);
			break;
		}
		if (selfToThrowPosOffset.magnitude < 2f)
		{
			sensor.AddObservation(selfToThrowPosOffset.normalized);
		}
		else
		{
			sensor.AddObservation(Vector2.zero);
		}
	}

	public override void OnActionReceived(ActionBuffers actionBuffers)
	{
		base.baseAgentTrainer.OnActionReceived(this, actionBuffers, agentType);
	}
}
