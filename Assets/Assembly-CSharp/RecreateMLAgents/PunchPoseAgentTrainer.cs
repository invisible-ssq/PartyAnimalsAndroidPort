#define UNITY_ASSERTIONS
using Character;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Assertions;

namespace RecreateMLAgents;

public class PunchPoseAgentTrainer : BaseAgentTrainer, MainController.ICharacterHealthCallbacks
{
	public AudioSource audioSource;

	public bool randomInput;

	public Transform fistTrans;

	public Transform chestTrans;

	public Transform indicatorTrans;

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.PunchPose;

	private PunchPoseAgent punchPoseAgent { get; set; }

	private int lastRecognizePoseFrame { get; set; }

	private void EndEpisode(ResultType resultType)
	{
		Academy.Instance.StatsRecorder.Add("Result/Succeed", (resultType == ResultType.Succeed) ? 1 : 0);
		Academy.Instance.StatsRecorder.Add("Result/Failed", (resultType == ResultType.Failed) ? 1 : 0);
		punchPoseAgent.AddReward((resultType == ResultType.Succeed) ? 1f : (-1f));
		punchPoseAgent.EndEpisode();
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
		punchPoseAgent = partyAnimalsAgent as PunchPoseAgent;
		punchPoseAgent.observeMainController = mainController;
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
		punchPoseAgent.observeMainController.AddPlayerCallbacks(this);
		punchPoseAgent.EndEpisode();
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		bool flag = punchPoseAgent.successFrameSet.Contains(punchPoseAgent.currentFixedFrameIndex);
		if (flag)
		{
			punchPoseAgent.successFrameSet.Remove(punchPoseAgent.currentFixedFrameIndex);
		}
		if (actionBuffers.DiscreteActions[0] == 0)
		{
			EndEpisode(flag ? ResultType.Failed : ResultType.Succeed);
		}
		else if (actionBuffers.DiscreteActions[0] == 1)
		{
			lastRecognizePoseFrame = punchPoseAgent.currentFixedFrameIndex;
			if (!base.isTrainingMode)
			{
				audioSource.Play();
			}
			EndEpisode((!flag) ? ResultType.Failed : ResultType.Succeed);
		}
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
