using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace RecreateMLAgents;

public class AwayFromPoisonAgent : PartyAnimalsAgent
{
	public Vector2 poisonCenter { get; set; } = Vector2.zero;


	public float poisonRadius { get; set; } = 20f;


	public override AgentType agentType => AgentType.AwayFromPoison;

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(new Vector3(poisonCenter.x, 0f, poisonCenter.y), 2f);
		Gizmos.color = new Color(1f, 1f, 0f, 0.5f);
		Gizmos.DrawSphere(new Vector3(poisonCenter.x, 0f, poisonCenter.y), poisonRadius);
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
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		Vector2 zero = Vector2.zero;
		zero.x = base.mainController.rigidbodyHipTransform.position.x;
		zero.y = base.mainController.rigidbodyHipTransform.position.z;
		sensor.AddObservation(zero);
		sensor.AddObservation(poisonCenter);
	}
}
