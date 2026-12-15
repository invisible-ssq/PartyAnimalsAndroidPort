using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class LastStandAgent : PartyAnimalsAgent
{
	private LastStandTrainer.ActionType m_ActionType = LastStandTrainer.ActionType.Unknown;

	public float selfPower { get; set; }

	public float selfHealth { get; set; }

	public bool enemyIsConscious { get; set; }

	public float enemyHealth { get; set; }

	public HeadbuttAgent headbuttAgent { get; set; }

	public PunchAgent punchAgent { get; set; }

	public KickAgent kickAgent { get; set; }

	public GrabAgent grabAgent { get; set; }

	public override AgentType agentType => AgentType.LastStand;

	public LastStandTrainer.ActionType actionType
	{
		get
		{
			return m_ActionType;
		}
		set
		{
			if (m_ActionType != value)
			{
				m_ActionType = value;
				if (headbuttAgent != null)
				{
					headbuttAgent.enabled = m_ActionType == LastStandTrainer.ActionType.Headbutt;
				}
				if (punchAgent != null)
				{
					punchAgent.enabled = m_ActionType == LastStandTrainer.ActionType.Punch;
				}
				if (kickAgent != null)
				{
					kickAgent.enabled = m_ActionType == LastStandTrainer.ActionType.Kick;
				}
				if (grabAgent != null)
				{
					grabAgent.enabled = m_ActionType == LastStandTrainer.ActionType.Grab;
				}
			}
		}
	}

	private void FixedUpdate()
	{
		if (!(base.mainController == null) && !(base.mainControllerDes == null))
		{
			selfPower = base.mainController.characterStates.Power;
			selfHealth = base.mainController.characterStates.Health;
			enemyIsConscious = base.mainControllerDes.characterStates.isConscious;
			enemyHealth = base.mainControllerDes.characterStates.Health;
		}
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		actionType = LastStandTrainer.ActionType.Idle;
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		base.CollectObservations(sensor);
		sensor.AddObservation(selfPower);
		sensor.AddObservation(selfHealth);
		sensor.AddObservation(enemyIsConscious);
		sensor.AddObservation(enemyHealth);
	}

	public override void Heuristic(in ActionBuffers actionBuffers)
	{
		ActionSegment<int> discreteActions = actionBuffers.DiscreteActions;
		if (Input.GetKey(KeyCode.Keypad1))
		{
			discreteActions[0] = 1;
		}
		else if (Input.GetKey(KeyCode.Keypad2))
		{
			discreteActions[0] = 2;
		}
		else if (Input.GetKey(KeyCode.Keypad3))
		{
			discreteActions[0] = 3;
		}
		else if (Input.GetKey(KeyCode.Keypad4))
		{
			discreteActions[0] = 4;
		}
	}
}
