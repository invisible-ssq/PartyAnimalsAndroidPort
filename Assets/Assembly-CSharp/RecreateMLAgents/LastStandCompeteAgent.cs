using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace RecreateMLAgents;

public class LastStandCompeteAgent : PartyAnimalsAgent
{
	private float m_SelfPower;

	private float m_SelfHealth;

	private bool m_EnemyIsConscious;

	private LastStandCompeteAgentTrainer m_LastStandCompeteAgentTrainer;

	private LastStandTrainer.ActionType m_ActionType = LastStandTrainer.ActionType.Unknown;

	public HeadbuttAgent headbuttAgent { get; set; }

	public PunchAgent punchAgent { get; set; }

	public KickAgent kickAgent { get; set; }

	public GrabAgent grabAgent { get; set; }

	public GotoPosAgent gotoSafeZoneAgent { get; set; }

	public BaseAgentTrainer.ZoneResult selfDeadZoneResult { get; set; }

	public BaseAgentTrainer.ZoneResult selfDangerZoneResult { get; set; }

	public BaseAgentTrainer.ZoneResult enemyDeadZoneResult { get; set; }

	public BaseAgentTrainer.ZoneResult enemyDangerZoneResult { get; set; }

	public override AgentType agentType => AgentType.LastStandCompete;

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
				if (gotoSafeZoneAgent != null)
				{
					gotoSafeZoneAgent.enabled = m_ActionType == LastStandTrainer.ActionType.GotoSafeZone || m_ActionType == LastStandTrainer.ActionType.Idle;
				}
			}
		}
	}

	private void FixedUpdate()
	{
		if (!(base.mainController == null) && !(base.mainControllerDes == null))
		{
			m_SelfPower = base.mainController.characterStates.Power;
			m_SelfHealth = base.mainController.characterStates.Health;
			m_EnemyIsConscious = base.mainControllerDes.characterStates.isConscious;
			selfDeadZoneResult = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainController.rigidbodyHipTransform.position);
			selfDangerZoneResult = base.baseAgentTrainer.GetZoneResult("MiddleDangerZone", base.mainController.rigidbodyHipTransform.position);
			enemyDeadZoneResult = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainControllerDes.rigidbodyHipTransform.position);
			enemyDangerZoneResult = base.baseAgentTrainer.GetZoneResult("MiddleDangerZone", base.mainControllerDes.rigidbodyHipTransform.position);
		}
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		actionType = LastStandTrainer.ActionType.Idle;
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		sensor.AddObservation((m_SelfPower > 0.5f) ? 1 : 0);
		sensor.AddObservation((m_SelfHealth > 0.5f) ? 1 : 0);
		sensor.AddObservation(selfDeadZoneResult.isInZone || selfDangerZoneResult.isInZone);
		sensor.AddObservation(m_EnemyIsConscious);
		sensor.AddObservation(enemyDeadZoneResult.isInZone || enemyDangerZoneResult.isInZone);
		float num = enemyDeadZoneResult.offset.magnitude / 15f;
		float num2 = enemyDangerZoneResult.offset.magnitude / 15f;
		if (num < num2)
		{
			sensor.AddObservation((Mathf.Min(num, num2) < 1f) ? 1 : 0);
		}
	}

	public override void Heuristic(in ActionBuffers actionBuffers)
	{
		ActionSegment<int> discreteActions = actionBuffers.DiscreteActions;
		if (Input.GetKey(KeyCode.Keypad0))
		{
			discreteActions[0] = 0;
		}
		else if (Input.GetKey(KeyCode.Keypad1))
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
		else if (Input.GetKey(KeyCode.Keypad5))
		{
			discreteActions[0] = 5;
		}
	}
}
