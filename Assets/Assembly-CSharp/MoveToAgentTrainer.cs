#define UNITY_ASSERTIONS
using System.Collections;
using Character;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Demonstrations;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Assertions;

public class MoveToAgentTrainer : BaseAgentTrainer, MainController.ICharacterHealthCallbacks
{
	private new enum ResultType
	{
		Succeed,
		Failed
	}

	private const float kDesPosRadius = 2f;

	private const float kRewardPerAction = 0.01f;

	private PartyAnimalsAgent m_PartyAnimalsAgent;

	private MoveToAgent m_MoveToAgent;

	private float m_TotalDistance = float.MaxValue;

	private float m_LastDistance = float.MaxValue;

	private MainController mainControllerAgent { get; set; }

	private MainController mainControllerDes { get; set; }

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.MoveTo;

	private void FixedUpdate()
	{
		if (mainControllerAgent == null || mainControllerDes == null)
		{
			return;
		}
		Vector3 vector = mainControllerDes.rigidbodyHipTransform.position - mainControllerAgent.rigidbodyHipTransform.position;
		m_MoveToAgent.observationData.offset = new Vector2(vector.x, vector.z);
		if (m_IsEpisodeRunning)
		{
			float magnitude = vector.magnitude;
			float num = magnitude - m_LastDistance;
			if (m_TotalDistance != float.MaxValue)
			{
				m_MoveToAgent.AddReward((0f - num) / m_TotalDistance);
			}
			m_LastDistance = magnitude;
			if (magnitude <= 2f)
			{
				m_MoveToAgent.AddReward(1f);
				StartCoroutine(Restart(ResultType.Succeed));
			}
		}
	}

	private IEnumerator Restart(ResultType resultType)
	{
		do
		{
			BaseAgentTrainer.ResetMainController(mainControllerAgent, spawnCharacterHeight);
			BaseAgentTrainer.ResetMainController(mainControllerDes, spawnCharacterHeight);
			Vector3 offset = mainControllerDes.rigidbodyHipTransform.position - mainControllerAgent.rigidbodyHipTransform.position;
			m_TotalDistance = new Vector2(offset.x, offset.z).magnitude;
			m_LastDistance = m_TotalDistance;
		}
		while (!(m_TotalDistance > 2f));
		yield return new WaitForSeconds(1f);
		Academy.Instance.StatsRecorder.Add("Result/Succeed", (resultType == ResultType.Succeed) ? 1 : 0);
		Academy.Instance.StatsRecorder.Add("Result/Failed", (resultType == ResultType.Failed) ? 1 : 0);
		mainControllerAgent.ComeBackToLife();
		mainControllerDes.ComeBackToLife();
		m_MoveToAgent.EndEpisode();
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		mainControllerDes = SpawnCharacter(0);
		mainControllerAgent = SpawnCharacter(1);
		m_PartyAnimalsAgent = BaseAgentTrainer.SpawnAgent(agentPrefab);
		m_PartyAnimalsAgent.mainController = mainControllerAgent;
		m_PartyAnimalsAgent.baseAgentTrainer = this;
		m_MoveToAgent = m_PartyAnimalsAgent as MoveToAgent;
		BehaviorParameters component = m_PartyAnimalsAgent.GetComponent<BehaviorParameters>();
		switch (trainMode)
		{
		case TrainMode.Heuristic:
			component.Model = null;
			component.BehaviorType = BehaviorType.HeuristicOnly;
			break;
		case TrainMode.Demonstration:
		{
			component.Model = null;
			component.BehaviorType = BehaviorType.HeuristicOnly;
			DemonstrationRecorder demonstrationRecorder = m_PartyAnimalsAgent.gameObject.AddComponent<DemonstrationRecorder>();
			demonstrationRecorder.Record = true;
			break;
		}
		case TrainMode.Default:
			if (base.isTrainingMode)
			{
				component.Model = null;
				component.BehaviorType = BehaviorType.Default;
			}
			else
			{
				Assert.IsTrue(resultModel != null);
				component.Model = resultModel;
				component.BehaviorType = BehaviorType.InferenceOnly;
			}
			break;
		}
		AgentsCreateDone();
	}

	protected override void AgentsCreateDone()
	{
		base.AgentsCreateDone();
		if (mainControllerAgent != null)
		{
			mainControllerAgent.AddPlayerCallbacks(this);
		}
		if (mainControllerDes != null)
		{
			mainControllerDes.AddPlayerCallbacks(this);
		}
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		partyAnimalsAgent.AddReward(-0.01f);
		ManipulateCharacter(actionBuffers, partyAnimalsAgent.mainController);
	}

	public static void ManipulateCharacter(ActionBuffers actionBuffers, MainController mainController)
	{
		if (actionBuffers.DiscreteActions[0] == 2)
		{
			mainController.physicCharacterController.MoveX = 1f;
		}
		else if (actionBuffers.DiscreteActions[0] == 1)
		{
			mainController.physicCharacterController.MoveX = -1f;
		}
		else
		{
			mainController.physicCharacterController.MoveX = 0f;
		}
		if (actionBuffers.DiscreteActions[1] == 2)
		{
			mainController.physicCharacterController.MoveY = 1f;
		}
		else if (actionBuffers.DiscreteActions[1] == 1)
		{
			mainController.physicCharacterController.MoveY = -1f;
		}
		else
		{
			mainController.physicCharacterController.MoveY = 0f;
		}
		mainController.physicCharacterController.Run = actionBuffers.DiscreteActions[2] > 0;
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		if (m_IsEpisodeRunning)
		{
			if (mainController == mainControllerAgent)
			{
				m_MoveToAgent.AddReward(-1f);
				StartCoroutine(Restart(ResultType.Failed));
			}
			else if (!(mainController == mainControllerDes))
			{
			}
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
	}
}
