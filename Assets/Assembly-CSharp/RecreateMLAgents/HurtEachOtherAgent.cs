using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace RecreateMLAgents;

public class HurtEachOtherAgent : PartyAnimalsAgent
{
	private bool m_EnemyIsConscious;

	public readonly CloseToPosUtil closeToEnemyUtil = new CloseToPosUtil();

	public override AgentType agentType => AgentType.HurtEachOther;

	public bool isEasyToAttack { get; set; }

	public bool isEnemyAirBorne { get; set; }

	public BaseAgentTrainer.ZoneResult selfDeadZoneResult { get; set; }

	public BaseAgentTrainer.ZoneResult enemyDeadZoneResult { get; set; }

	private void FixedUpdate()
	{
		if (!(base.mainController == null) && !(base.mainControllerDes == null))
		{
			m_EnemyIsConscious = base.mainControllerDes.characterStates.isConscious;
			selfDeadZoneResult = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainController.rigidbodyHipTransform.position);
			enemyDeadZoneResult = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainControllerDes.rigidbodyHipTransform.position);
			closeToEnemyUtil.desPos = base.mainControllerDes.rigidbodyHipTransform.position;
			closeToEnemyUtil.selfPos = base.mainController.rigidbodyHipTransform.position;
			float num = closeToEnemyUtil.Tick();
			if (closeToEnemyUtil.inited)
			{
				AddReward(num / closeToEnemyUtil.totalDistance);
			}
		}
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		base.CollectObservations(sensor);
		sensor.AddObservation(closeToEnemyUtil.currentNormalizedDir);
		Vector2 vector = new Vector2(selfDeadZoneResult.offset.x, selfDeadZoneResult.offset.z);
		sensor.AddObservation(vector.normalized);
		sensor.AddObservation(vector.magnitude);
		Vector3 velocity = base.mainController.hipRigidbody.velocity;
		float value = Vector3.Dot(velocity, vector.normalized);
		value = Mathf.Clamp(value, -5f, 5f);
		value = (value + 5f) / 10f;
		sensor.AddObservation(value);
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
		int num = 2;
		discreteActions[num++] = (base.mainController.inputData.jump ? 1 : 0);
		discreteActions[num++] = (base.mainController.inputData.punch ? 1 : 0);
		discreteActions[num++] = (base.mainController.inputData.grab ? 1 : 0);
		discreteActions[num++] = (base.mainController.inputData.headbutt ? 1 : 0);
		discreteActions[num++] = (base.mainController.inputData.kick ? 1 : 0);
		discreteActions[num++] = (base.mainController.inputData.run ? 1 : 0);
	}
}
