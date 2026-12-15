using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace RecreateMLAgents;

public class LongRangeWeaponAgent : PartyAnimalsAgent
{
	public readonly CloseToPosUtil closeToWeaponUtil = new CloseToPosUtil();

	public readonly CloseToPosUtil closeToEnemyUtil = new CloseToPosUtil();

	public readonly AngleDeltaUtil angleDeltaSelfEnemyUtil = new AngleDeltaUtil();

	[HideInInspector]
	public float runAwayPhaseLowerBound = 3.5f;

	[HideInInspector]
	public float runAwayPhaseUpperBound = 5f;

	public float runAwayDistanceRequired;

	public float aimShootPhaseCumulativeReward = 0f;

	public float aimShootPhaseTickReward = 0f;

	public override AgentType agentType => AgentType.LongRangeWeapon;

	public bool isEquipedWeapon { get; set; }

	public bool isRunAwayPhase { get; set; }

	public bool isAimShootPhase { get; set; }

	public Vector2 selfToThrowPosOffset { get; private set; }

	public Weapon weapon { get; set; }

	public bool hasEquipedWeapon { get; set; }

	private void FixedUpdate()
	{
		BaseAgentTrainer.ZoneResult zoneResult = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainController.rigidbodyHipTransform.position);
		selfToThrowPosOffset = (zoneResult.isInZone ? Vector2.zero : new Vector2(zoneResult.offset.x, zoneResult.offset.z));
		if (isEquipedWeapon)
		{
			closeToEnemyUtil.desPos = base.mainControllerDes.rigidbodyHipTransform.position;
			closeToEnemyUtil.selfPos = base.mainController.rigidbodyHipTransform.position;
			float num = closeToEnemyUtil.Tick();
			if (closeToEnemyUtil.currentDistance < runAwayPhaseLowerBound)
			{
				if (!isRunAwayPhase && !isAimShootPhase)
				{
					isAimShootPhase = true;
				}
				if (!isRunAwayPhase && isAimShootPhase)
				{
					runAwayDistanceRequired = runAwayPhaseUpperBound - closeToEnemyUtil.currentDistance;
					AddReward(-1f);
					AddReward(0f - aimShootPhaseCumulativeReward);
					aimShootPhaseCumulativeReward = 0f;
				}
				isRunAwayPhase = true;
				isAimShootPhase = false;
			}
			else if (closeToEnemyUtil.currentDistance > runAwayPhaseUpperBound)
			{
				if (!isRunAwayPhase && !isAimShootPhase)
				{
					isRunAwayPhase = true;
				}
				if (isRunAwayPhase && !isAimShootPhase)
				{
					angleDeltaSelfEnemyUtil.Reset();
					aimShootPhaseCumulativeReward = 0f;
				}
				isRunAwayPhase = false;
				isAimShootPhase = true;
			}
			if (isRunAwayPhase)
			{
				AddReward((0f - num) / runAwayDistanceRequired);
			}
			if (!isAimShootPhase)
			{
			}
		}
		else
		{
			closeToWeaponUtil.desPos = weapon.transform.position;
			closeToWeaponUtil.selfPos = base.mainController.rigidbodyHipTransform.position;
			float num2 = closeToWeaponUtil.Tick();
			AddReward(num2 / closeToWeaponUtil.totalDistance);
		}
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		isEquipedWeapon = false;
		isRunAwayPhase = false;
		isAimShootPhase = false;
		hasEquipedWeapon = false;
		closeToWeaponUtil.Deinit();
		closeToEnemyUtil.Deinit();
		angleDeltaSelfEnemyUtil.Reset();
		aimShootPhaseCumulativeReward = 0f;
		aimShootPhaseTickReward = 0f;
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
		discreteActions[2] = (base.mainController.inputData.run ? 1 : 0);
		discreteActions[3] = (base.mainController.inputData.grab ? 1 : 0);
		discreteActions[4] = (base.mainController.inputData.punch ? 1 : 0);
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		base.CollectObservations(sensor);
		sensor.AddObservation(isEquipedWeapon);
		sensor.AddObservation(isRunAwayPhase);
		sensor.AddObservation(isAimShootPhase);
		if (isEquipedWeapon)
		{
			sensor.AddObservation(Vector2.zero);
			if (isRunAwayPhase)
			{
				sensor.AddObservation(Vector2.zero);
				sensor.AddObservation(Vector2.zero);
				sensor.AddObservation(new Vector2(closeToEnemyUtil.currentNormalizedDir.x, closeToEnemyUtil.currentNormalizedDir.z).normalized * -1f);
			}
			else if (isAimShootPhase)
			{
				sensor.AddObservation(new Vector2(closeToEnemyUtil.currentNormalizedDir.x, closeToEnemyUtil.currentNormalizedDir.z).normalized);
				Vector3 vector = base.mainController.rigidbodyHipTransform.rotation * Vector3.up * -1f;
				sensor.AddObservation(new Vector2(vector.x, vector.z).normalized);
				sensor.AddObservation(Vector2.zero);
			}
		}
		else
		{
			sensor.AddObservation(new Vector2(closeToWeaponUtil.currentNormalizedDir.x, closeToWeaponUtil.currentNormalizedDir.z).normalized);
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(Vector2.zero);
		}
		sensor.AddObservation(selfToThrowPosOffset / 10f);
	}
}
