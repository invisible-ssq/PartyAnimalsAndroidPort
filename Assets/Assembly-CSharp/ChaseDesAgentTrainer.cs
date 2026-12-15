#define UNITY_ASSERTIONS
using Character;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Demonstrations;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Assertions;

public abstract class ChaseDesAgentTrainer : BaseAgentTrainer
{
	protected const float kMinDistance = 1f;

	protected ChaseDesAgent m_ChaseDesAgent;

	public static void ManipulateCharacterImpl(MainController mainController, ActionBuffers actionBuffers)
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
	}

	public void EndEpisode(ResultType resultType)
	{
		Academy.Instance.StatsRecorder.Add("Result/Succeed", (resultType == ResultType.Succeed) ? 1 : 0);
		Academy.Instance.StatsRecorder.Add("Result/Failed", (resultType == ResultType.Failed) ? 1 : 0);
		m_ChaseDesAgent.EndEpisode();
	}

	protected virtual void ManipulateCharacter(MainController mainController, ActionBuffers actionBuffers)
	{
		ManipulateCharacterImpl(mainController, actionBuffers);
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		MainController mainController = SpawnCharacter(0);
		MainController mainController2 = SpawnCharacter(1);
		mainController2.characterStates.DizzyRocoverSpeed = 100f;
		float num = 0f;
		Vector2 vector2;
		do
		{
			BaseAgentTrainer.ResetMainController(mainController, spawnCharacterHeight);
			BaseAgentTrainer.ResetMainController(mainController2, spawnCharacterHeight);
			Vector3 vector = mainController.rigidbodyHipTransform.position - mainController2.rigidbodyHipTransform.position;
			vector2 = new Vector2(vector.x, vector.z);
		}
		while (!(vector2.magnitude > 1f));
		num = vector2.magnitude;
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainer.SpawnAgent(agentPrefab);
		partyAnimalsAgent.mainControllerDes = mainController;
		partyAnimalsAgent.mainController = mainController2;
		partyAnimalsAgent.baseAgentTrainer = this;
		m_ChaseDesAgent = partyAnimalsAgent as ChaseDesAgent;
		m_ChaseDesAgent.closeToEnemyUtil.totalDistance = num;
		m_ChaseDesAgent.closeToEnemyUtil.lastDistance = num;
		BehaviorParameters component = partyAnimalsAgent.GetComponent<BehaviorParameters>();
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
			DemonstrationRecorder demonstrationRecorder = partyAnimalsAgent.gameObject.AddComponent<DemonstrationRecorder>();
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
		m_ChaseDesAgent.EndEpisode();
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		ManipulateCharacter(partyAnimalsAgent.mainController, actionBuffers);
	}
}
