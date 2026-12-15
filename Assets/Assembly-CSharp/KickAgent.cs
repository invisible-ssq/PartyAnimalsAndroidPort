using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class KickAgent : ChaseDesAgent
{
	public override AgentType agentType => AgentType.Kick;

	public float velocityToEnemyDir { get; set; }

	public override void Heuristic(in ActionBuffers actionBuffers)
	{
		base.Heuristic(in actionBuffers);
		ActionSegment<int> discreteActions = actionBuffers.DiscreteActions;
		discreteActions[2] = (base.mainController.inputData.run ? 1 : 0);
		discreteActions[3] = (base.mainController.inputData.jump ? 1 : 0);
		discreteActions[4] = (base.mainController.inputData.kick ? 1 : 0);
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		base.CollectObservations(sensor);
		sensor.AddObservation(closeToEnemyUtil.currentDistance);
		Vector3 velocity = base.mainController.hipRigidbody.velocity;
		velocityToEnemyDir = Vector3.Dot(velocity, closeToEnemyUtil.currentNormalizedDir);
		velocityToEnemyDir = Mathf.Clamp01((velocityToEnemyDir + 5f) / 10f);
		sensor.AddObservation(velocityToEnemyDir);
	}
}
