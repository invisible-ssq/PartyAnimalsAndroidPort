using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace RecreateMLAgents.Compete;

public class KickCompeteAgent : PartyAnimalsAgent
{
	private BaseAgentTrainer.ZoneResult deadZoneResult;

	public override AgentType agentType => AgentType.KickCompete;

	private void FixedUpdate()
	{
		if (!(base.mainController == null) && !(base.mainControllerDes == null))
		{
			deadZoneResult = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainController.rigidbodyHipTransform.position);
		}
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
		discreteActions[3] = (base.mainController.inputData.jump ? 1 : 0);
		discreteActions[4] = (base.mainController.inputData.kick ? 1 : 0);
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		sensor.AddObservation(base.mainControllerDes.rigidbodyHeadTransform.position - base.mainController.rigidbodyHipTransform.position);
		Vector2 zero = Vector2.zero;
		zero.x = deadZoneResult.offset.x;
		zero.y = deadZoneResult.offset.z;
		sensor.AddObservation(zero);
	}
}
