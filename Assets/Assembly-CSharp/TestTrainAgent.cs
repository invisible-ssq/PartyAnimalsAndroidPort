using Character;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class TestTrainAgent : Agent, PhysicCharacterController.IHitSomeoneCallback, PhysicCharacterController.IKillSomeoneCallback
{
	private struct ObservationData
	{
		public Vector3 characterPosOffset;

		public float distanceToCenter;
	}

	[Header("Agent")]
	public float cumulativeReward;

	public int hitSomeOneCount;

	public int killSomeOneCount;

	private ObservationData m_ObservationData = default(ObservationData);

	private MainController m_SelfMainController;

	public MainController selfMainController
	{
		get
		{
			return m_SelfMainController;
		}
		set
		{
			if (m_SelfMainController != value)
			{
				m_SelfMainController = value;
				if (m_SelfMainController != null)
				{
					m_SelfMainController.physicCharacterController.AddHitSomeoneCallBack(this);
					m_SelfMainController.physicCharacterController.AddKillSomeoneCallback(this);
				}
			}
		}
	}

	public MainController otherMainController { get; set; }

	private void Update()
	{
		cumulativeReward = GetCumulativeReward();
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		hitSomeOneCount = 0;
		killSomeOneCount = 0;
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		base.CollectObservations(sensor);
		m_ObservationData.characterPosOffset = otherMainController.rigidbodyHipTransform.position - selfMainController.rigidbodyHipTransform.position;
		m_ObservationData.distanceToCenter = selfMainController.rigidbodyHipTransform.position.magnitude;
		sensor.AddObservation(m_ObservationData.characterPosOffset);
		sensor.AddObservation(m_ObservationData.distanceToCenter);
	}

	public override void Heuristic(in ActionBuffers actionBuffers)
	{
		ActionSegment<int> discreteActions = actionBuffers.DiscreteActions;
		if (selfMainController.inputData.moveX > 0.5f)
		{
			discreteActions[0] = 2;
		}
		else if (selfMainController.inputData.moveX < -0.5f)
		{
			discreteActions[0] = 1;
		}
		else
		{
			discreteActions[0] = 0;
		}
		if (selfMainController.inputData.moveY > 0.5f)
		{
			discreteActions[1] = 2;
		}
		else if (selfMainController.inputData.moveY < -0.5f)
		{
			discreteActions[1] = 1;
		}
		else
		{
			discreteActions[1] = 0;
		}
		int num = 2;
		discreteActions[num++] = (selfMainController.inputData.jump ? 1 : 0);
		discreteActions[num++] = (selfMainController.inputData.punch ? 1 : 0);
		discreteActions[num++] = (selfMainController.inputData.grab ? 1 : 0);
		discreteActions[num++] = (selfMainController.inputData.headbutt ? 1 : 0);
		discreteActions[num++] = (selfMainController.inputData.kick ? 1 : 0);
		discreteActions[num++] = (selfMainController.inputData.run ? 1 : 0);
	}

	public override void OnActionReceived(ActionBuffers actionBuffers)
	{
		if (actionBuffers.DiscreteActions[0] == 2)
		{
			selfMainController.physicCharacterController.MoveX = 1f;
		}
		else if (actionBuffers.DiscreteActions[0] == 1)
		{
			selfMainController.physicCharacterController.MoveX = -1f;
		}
		else
		{
			selfMainController.physicCharacterController.MoveX = 0f;
		}
		if (actionBuffers.DiscreteActions[1] == 2)
		{
			selfMainController.physicCharacterController.MoveY = 1f;
		}
		else if (actionBuffers.DiscreteActions[1] == 1)
		{
			selfMainController.physicCharacterController.MoveY = -1f;
		}
		else
		{
			selfMainController.physicCharacterController.MoveY = 0f;
		}
		if (m_ObservationData.characterPosOffset.magnitude >= 2.5f)
		{
			selfMainController.physicCharacterController.Jump = false;
			selfMainController.physicCharacterController.Punch = false;
			selfMainController.physicCharacterController.Grab = false;
			selfMainController.physicCharacterController.Headbutt = false;
			selfMainController.physicCharacterController.Kick = false;
			if (actionBuffers.DiscreteActions[2] > 0)
			{
				AddReward(-0.0001f);
			}
			if (actionBuffers.DiscreteActions[3] > 0)
			{
				AddReward(-0.0001f);
			}
			if (actionBuffers.DiscreteActions[4] > 0)
			{
				AddReward(-0.0001f);
			}
			if (actionBuffers.DiscreteActions[5] > 0)
			{
				AddReward(-0.0001f);
			}
			if (actionBuffers.DiscreteActions[6] > 0)
			{
				AddReward(-0.0001f);
			}
		}
		else
		{
			selfMainController.physicCharacterController.Jump = actionBuffers.DiscreteActions[2] > 0;
			selfMainController.physicCharacterController.Punch = actionBuffers.DiscreteActions[3] > 0;
			selfMainController.physicCharacterController.Grab = actionBuffers.DiscreteActions[4] > 0;
			selfMainController.physicCharacterController.Headbutt = actionBuffers.DiscreteActions[5] > 0;
			selfMainController.physicCharacterController.Kick = actionBuffers.DiscreteActions[6] > 0;
		}
		selfMainController.physicCharacterController.Run = actionBuffers.DiscreteActions[7] > 0;
	}

	void PhysicCharacterController.IHitSomeoneCallback.OnHitSomeone(PhysicCharacterController attackerPcc, PhysicCharacterController victimPcc, AttackType attackType, float dizzyDamage, float healthDamage)
	{
		hitSomeOneCount++;
		AddReward(0.05f);
	}

	void PhysicCharacterController.IKillSomeoneCallback.OnKillSomeone(PhysicCharacterController physicCharacterController)
	{
		killSomeOneCount++;
	}
}
