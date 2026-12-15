using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace RecreateMLAgents;

public class ShortRangeWeaponAgent : PartyAnimalsAgent
{
	private const float kDeadZoneWarningReward = -0.001f;

	public readonly CloseToPosUtil closeToWeaponUtil = new CloseToPosUtil();

	public readonly CloseToPosUtil closeToEnemyUtil = new CloseToPosUtil();

	public override AgentType agentType => AgentType.ShortRangeWeapon;

	public bool isEquipedWeapon { get; set; }

	private Vector2 selfToDeadZoneNormalizedDir { get; set; }

	public float selfToDeadZoneDistance { get; set; }

	public Weapon weapon { get; set; }

	public bool hasEquipedWeapon { get; set; }

	private void FixedUpdate()
	{
		BaseAgentTrainer.ZoneResult zoneResult = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainController.rigidbodyHipTransform.position);
		Vector2 vector = (zoneResult.isInZone ? Vector2.zero : new Vector2(zoneResult.offset.x, zoneResult.offset.z));
		selfToDeadZoneNormalizedDir = vector.normalized;
		selfToDeadZoneDistance = vector.magnitude;
		if (isEquipedWeapon)
		{
			closeToEnemyUtil.desPos = base.mainControllerDes.rigidbodyHipTransform.position;
			closeToEnemyUtil.selfPos = base.mainController.rigidbodyHipTransform.position;
			float num = closeToEnemyUtil.Tick();
			if (closeToEnemyUtil.inited)
			{
				AddReward(num / closeToEnemyUtil.totalDistance);
			}
		}
		else
		{
			closeToWeaponUtil.desPos = weapon.transform.position;
			closeToWeaponUtil.selfPos = base.mainController.rigidbodyHipTransform.position;
			float num2 = closeToWeaponUtil.Tick();
			if (closeToEnemyUtil.inited)
			{
				AddReward(num2 / closeToWeaponUtil.totalDistance);
			}
		}
		if (selfToDeadZoneDistance < 1f)
		{
			AddReward(-0.001f);
		}
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		isEquipedWeapon = false;
		hasEquipedWeapon = false;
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
		if (isEquipedWeapon)
		{
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(new Vector2(closeToEnemyUtil.currentNormalizedDir.x, closeToEnemyUtil.currentNormalizedDir.z).normalized);
		}
		else
		{
			sensor.AddObservation(new Vector2(closeToWeaponUtil.currentNormalizedDir.x, closeToWeaponUtil.currentNormalizedDir.z).normalized);
			sensor.AddObservation(Vector2.zero);
		}
		sensor.AddObservation(selfToDeadZoneNormalizedDir);
		sensor.AddObservation((selfToDeadZoneDistance < 1f) ? 1 : 0);
	}
}
