using Unity.MLAgents.Actuators;

public class PunchAgent : ChaseDesAgent
{
	public override AgentType agentType => AgentType.Punch;

	public override void Heuristic(in ActionBuffers actionBuffers)
	{
		base.Heuristic(in actionBuffers);
		ActionSegment<int> discreteActions = actionBuffers.DiscreteActions;
		discreteActions[2] = (base.mainController.inputData.run ? 1 : 0);
		discreteActions[3] = (base.mainController.inputData.punch ? 1 : 0);
	}
}
