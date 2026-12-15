using System.Collections.Generic;
using Character;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class HeavyPunchPoseAgent : PartyAnimalsAgent
{
	private const int kObserveFrameCount = 10;

	private const int kSuccessFrameCount = 10;

	private LinkedList<Vector3> m_OffsetList = new LinkedList<Vector3>();

	private HeavyPunchPoseTrainer m_HeavyPunchPoseTrainer;

	public readonly HashSet<int> successFrameSet = new HashSet<int>();

	public override AgentType agentType => AgentType.HeavyPunchPose;

	public int currentFixedFrameIndex { get; private set; }

	public MainController observeMainController { get; set; }

	public int lastCallbackFrame { get; private set; }

	private void FixedUpdate()
	{
		currentFixedFrameIndex++;
		if (m_HeavyPunchPoseTrainer == null)
		{
			m_HeavyPunchPoseTrainer = base.baseAgentTrainer as HeavyPunchPoseTrainer;
		}
		if (m_HeavyPunchPoseTrainer != null && m_HeavyPunchPoseTrainer.randomInput)
		{
			observeMainController.physicCharacterController.MoveX = Random.Range(-1, 2);
			observeMainController.physicCharacterController.MoveY = Random.Range(-1, 2);
			observeMainController.physicCharacterController.Punch = Random.Range(0, 2) == 1;
			observeMainController.physicCharacterController.Run = Random.Range(0, 2) == 1;
		}
		if (m_OffsetList.Count == 10)
		{
			m_OffsetList.RemoveFirst();
		}
		Vector3 position = observeMainController.rigidbodyFistRTransform.position;
		Vector3 position2 = observeMainController.rigidbodyHipTransform.position;
		Vector3 value = position - position2;
		m_OffsetList.AddLast(value);
	}

	public void OnPowerPunchBegin()
	{
		lastCallbackFrame = currentFixedFrameIndex;
		for (int i = 0; i < 10; i++)
		{
			successFrameSet.Add(currentFixedFrameIndex + i + 10);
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
		foreach (Vector3 offset in m_OffsetList)
		{
			sensor.AddObservation(offset);
		}
	}
}
