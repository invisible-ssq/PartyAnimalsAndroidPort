using Unity.MLAgents.Actuators;

public class HeadbuttAgent : ChaseDesAgent
{
	private const float kTooCloseToDeadZoneReward = -1f;

	private const float kDeadZoneWarningReward = -0.001f;

	private const float kDeathDistanceToDeadZone = 0.2f;

	private const float kWarningDistanceToDeadZone = 0.5f;

	private HeadbuttAgentTrainer m_HeadbuttAgentTrainer;

	public BaseAgentTrainer.ZoneResult selfDeadZoneResult { get; set; }

	public override AgentType agentType => AgentType.Headbutt;

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.mainController == null || base.mainControllerDes == null)
		{
			return;
		}
		if (m_HeadbuttAgentTrainer == null)
		{
			m_HeadbuttAgentTrainer = base.baseAgentTrainer as HeadbuttAgentTrainer;
		}
		if (!(base.mainController != null))
		{
			return;
		}
		selfDeadZoneResult = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainController.rigidbodyHipTransform.position);
		if (selfDeadZoneResult.isInZone || selfDeadZoneResult.offset.magnitude <= 0.2f)
		{
			AddReward(-1f);
			if (m_HeadbuttAgentTrainer != null && m_HeadbuttAgentTrainer != null && !m_HeadbuttAgentTrainer.isResettingState)
			{
				m_HeadbuttAgentTrainer.EndEpisode(BaseAgentTrainer.ResultType.Failed);
			}
		}
		else if (selfDeadZoneResult.offset.magnitude <= 0.5f)
		{
			AddReward(-0.001f);
		}
	}

	public override void Heuristic(in ActionBuffers actionBuffers)
	{
		base.Heuristic(in actionBuffers);
		ActionSegment<int> discreteActions = actionBuffers.DiscreteActions;
		discreteActions[2] = (base.mainController.inputData.run ? 1 : 0);
		discreteActions[3] = (base.mainController.inputData.headbutt ? 1 : 0);
	}
}
