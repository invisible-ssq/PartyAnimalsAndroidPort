#define UNITY_ASSERTIONS
using Character;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Assertions;

public class HeavyPunchPoseTrainer : BaseAgentTrainer, PhysicCharacterController.IPowerPunchBeginCallback, MainController.ICharacterHealthCallbacks
{
	public AudioSource audioSource;

	public bool randomInput;

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.HeavyPunchPose;

	public HeavyPunchPoseAgent heavyPunchPoseAgent { get; private set; }

	public int lastRecognizePoseFrame { get; private set; }

	protected void EndEpisode(ResultType resultType)
	{
		Academy.Instance.StatsRecorder.Add("Result/Succeed", (resultType == ResultType.Succeed) ? 1 : 0);
		Academy.Instance.StatsRecorder.Add("Result/Failed", (resultType == ResultType.Failed) ? 1 : 0);
		heavyPunchPoseAgent.AddReward((resultType == ResultType.Succeed) ? 1f : (-1f));
		heavyPunchPoseAgent.EndEpisode();
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		MainController mainController = SpawnCharacter(0);
		mainController.characterStates.DizzyRocoverSpeed = 100f;
		BaseAgentTrainer.ResetMainController(mainController, spawnCharacterHeight);
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainer.SpawnAgent(agentPrefab);
		partyAnimalsAgent.baseAgentTrainer = this;
		PhysicCharacterController component = mainController.GetComponent<PhysicCharacterController>();
		component.AddPowerPunchBeginCallback(this);
		heavyPunchPoseAgent = partyAnimalsAgent as HeavyPunchPoseAgent;
		heavyPunchPoseAgent.observeMainController = mainController;
		BehaviorParameters component2 = partyAnimalsAgent.GetComponent<BehaviorParameters>();
		if (base.isTrainingMode)
		{
			component2.Model = null;
			component2.BehaviorType = BehaviorType.Default;
		}
		else
		{
			Assert.IsTrue(resultModel != null);
			component2.Model = resultModel;
			component2.BehaviorType = BehaviorType.InferenceOnly;
		}
		AgentsCreateDone();
	}

	protected override void AgentsCreateDone()
	{
		base.AgentsCreateDone();
		heavyPunchPoseAgent.observeMainController.AddPlayerCallbacks(this);
		heavyPunchPoseAgent.EndEpisode();
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		bool flag = heavyPunchPoseAgent.successFrameSet.Contains(heavyPunchPoseAgent.currentFixedFrameIndex);
		if (flag)
		{
			heavyPunchPoseAgent.successFrameSet.Remove(heavyPunchPoseAgent.currentFixedFrameIndex);
		}
		if (actionBuffers.DiscreteActions[0] == 0)
		{
			EndEpisode(flag ? ResultType.Failed : ResultType.Succeed);
		}
		else if (actionBuffers.DiscreteActions[0] == 1)
		{
			lastRecognizePoseFrame = heavyPunchPoseAgent.currentFixedFrameIndex;
			if (!base.isTrainingMode)
			{
				audioSource.Play();
			}
			EndEpisode((!flag) ? ResultType.Failed : ResultType.Succeed);
		}
	}

	void PhysicCharacterController.IPowerPunchBeginCallback.OnPowerPunchBegin()
	{
		heavyPunchPoseAgent.OnPowerPunchBegin();
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		BaseAgentTrainer.ResetMainController(mainController, spawnCharacterHeight);
		mainController.ComeBackToLife();
		EndEpisode(ResultType.Failed);
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
	}
}
