using System.Collections.Generic;
using Character;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace RecreateMLAgents;

public class PunchPoseAgent : PartyAnimalsAgent
{
	private const int kObserveFrameCount = 6;

	private const int kSuccessFrameCount = 6;

	private readonly LinkedList<Vector3> m_OffsetListR = new LinkedList<Vector3>();

	private PunchPoseAgentTrainer m_PunchPoseAgentTrainer;

	private Rigidbody m_FistRigidbody;

	public readonly HashSet<int> successFrameSet = new HashSet<int>();

	public override AgentType agentType => AgentType.PunchPose;

	public int currentFixedFrameIndex { get; private set; }

	public MainController observeMainController { get; set; }

	private int lastCallbackFrame { get; set; }

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < 6; i++)
		{
			m_OffsetListR.AddLast(Vector3.zero);
		}
	}

	private void FixedUpdate()
	{
		currentFixedFrameIndex++;
		if (m_PunchPoseAgentTrainer == null)
		{
			m_PunchPoseAgentTrainer = base.baseAgentTrainer as PunchPoseAgentTrainer;
		}
		if (m_PunchPoseAgentTrainer != null && m_PunchPoseAgentTrainer.randomInput)
		{
			observeMainController.physicCharacterController.MoveX = Random.Range(-1, 2);
			observeMainController.physicCharacterController.MoveY = Random.Range(-1, 2);
			observeMainController.physicCharacterController.Punch = Random.Range(0, 2) == 1;
			observeMainController.physicCharacterController.Run = Random.Range(0, 2) == 1;
		}
		if (m_OffsetListR.Count == 6)
		{
			m_OffsetListR.RemoveFirst();
		}
		Vector3 position = observeMainController.rigidbodyFistRTransform.position;
		Vector3 value = observeMainController.rigidbodyChestTransform.InverseTransformPoint(position);
		m_OffsetListR.AddLast(value);
	}

	public void OnPunchBegin(bool isLeftHand)
	{
		if (!isLeftHand)
		{
			lastCallbackFrame = currentFixedFrameIndex;
			for (int i = 0; i < 6; i++)
			{
				successFrameSet.Add(currentFixedFrameIndex + i + 6);
			}
		}
	}

	public override void Heuristic(in ActionBuffers actionBuffers)
	{
		ActionSegment<int> discreteActions = actionBuffers.DiscreteActions;
		discreteActions[0] = Random.Range(0, 2);
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		base.CollectObservations(sensor);
		foreach (Vector3 item in m_OffsetListR)
		{
			sensor.AddObservation(item);
		}
	}
}
