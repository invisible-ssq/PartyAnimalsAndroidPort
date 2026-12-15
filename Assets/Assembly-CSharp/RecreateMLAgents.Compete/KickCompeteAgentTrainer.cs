#define UNITY_ASSERTIONS
using System.Collections;
using Character;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Demonstrations;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Assertions;

namespace RecreateMLAgents.Compete;

public sealed class KickCompeteAgentTrainer : BaseAgentTrainer, PhysicCharacterController.IHitSomeoneCallback, MainController.ICharacterHealthCallbacks
{
	private const float kMinDistance = 1f;

	private float m_HealthDamageA;

	private float m_HealthDamageB;

	private MainController mainControllerA;

	private MainController mainControllerB;

	public KickCompeteAgent kickCompeteAgentA { get; private set; }

	public KickCompeteAgent kickCompeteAgentB { get; set; }

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.KickCompete;

	private static void ManipulateCharacterImpl(MainController mainController, ActionBuffers actionBuffers)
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
		mainController.physicCharacterController.Jump = actionBuffers.DiscreteActions[3] > 0;
		mainController.physicCharacterController.Kick = actionBuffers.DiscreteActions[4] > 0;
	}

	private void AgentAWins()
	{
		float num = Mathf.Max(0f, 1f - m_HealthDamageB);
		kickCompeteAgentA.AddReward(num + kickCompeteAgentA.mainController.characterStates.Health);
		kickCompeteAgentB.AddReward(0f - num);
		kickCompeteAgentA.EndEpisode();
		kickCompeteAgentB.EndEpisode();
	}

	private void AgentBWins()
	{
		float num = Mathf.Max(0f, 1f - m_HealthDamageA);
		kickCompeteAgentA.AddReward(0f - num);
		kickCompeteAgentB.AddReward(num + kickCompeteAgentB.mainController.characterStates.Health);
		kickCompeteAgentA.EndEpisode();
		kickCompeteAgentB.EndEpisode();
	}

	private KickCompeteAgent CreateKickCompeteAgent(MainController self, MainController enemy)
	{
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainer.SpawnAgent(agentPrefab);
		partyAnimalsAgent.mainController = self;
		partyAnimalsAgent.mainControllerDes = enemy;
		partyAnimalsAgent.baseAgentTrainer = this;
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
		return partyAnimalsAgent as KickCompeteAgent;
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		Vector3 vector;
		do
		{
			BaseAgentTrainer.ResetMainController(kickCompeteAgentA.mainController, spawnCharacterHeight);
			BaseAgentTrainer.ResetMainController(kickCompeteAgentB.mainController, spawnCharacterHeight);
			vector = kickCompeteAgentB.mainController.rigidbodyHipTransform.position - kickCompeteAgentA.mainController.rigidbodyHipTransform.position;
		}
		while (!(new Vector2(vector.x, vector.z).magnitude > 1f));
		kickCompeteAgentA.mainControllerDes.ComeBackToLife();
		kickCompeteAgentA.mainController.ComeBackToLife();
	}

	private void ManipulateCharacter(MainController mainController, ActionBuffers actionBuffers)
	{
		ManipulateCharacterImpl(mainController, actionBuffers);
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		mainControllerA = SpawnCharacter(0);
		mainControllerB = SpawnCharacter(1);
		mainControllerA.AddPlayerCallbacks(this);
		mainControllerB.AddPlayerCallbacks(this);
		mainControllerA.characterStates.HealthRecoverSpeed = 0f;
		mainControllerB.characterStates.HealthRecoverSpeed = 0f;
		float num = 0f;
		Vector3 vector;
		do
		{
			BaseAgentTrainer.ResetMainController(mainControllerA, spawnCharacterHeight);
			BaseAgentTrainer.ResetMainController(mainControllerB, spawnCharacterHeight);
			vector = mainControllerA.rigidbodyHipTransform.position - mainControllerB.rigidbodyHipTransform.position;
		}
		while (!(new Vector2(vector.x, vector.z).magnitude > 1f));
		kickCompeteAgentA = CreateKickCompeteAgent(mainControllerA, mainControllerB);
		kickCompeteAgentB = CreateKickCompeteAgent(mainControllerB, mainControllerA);
		AgentsCreateDone();
	}

	protected override void AgentsCreateDone()
	{
		base.AgentsCreateDone();
		kickCompeteAgentA.EndEpisode();
		kickCompeteAgentB.EndEpisode();
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		ManipulateCharacter(partyAnimalsAgent.mainController, actionBuffers);
	}

	void PhysicCharacterController.IHitSomeoneCallback.OnHitSomeone(PhysicCharacterController attackerPcc, PhysicCharacterController victimPcc, AttackType attackType, float dizzyDamage, float healthDamage)
	{
		MainController component = victimPcc.GetComponent<MainController>();
		if (component == mainControllerA)
		{
			m_HealthDamageA += healthDamage;
			kickCompeteAgentA.AddReward(0f - healthDamage);
			kickCompeteAgentB.AddReward(healthDamage);
		}
		else if (component == mainControllerB)
		{
			m_HealthDamageB += healthDamage;
			kickCompeteAgentA.AddReward(healthDamage);
			kickCompeteAgentB.AddReward(0f - healthDamage);
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		if (mainController == mainControllerA)
		{
			StartCoroutine(CheckWinnerAsync(mainControllerB));
		}
		else if (mainController == mainControllerB)
		{
			StartCoroutine(CheckWinnerAsync(mainControllerA));
		}
	}

	private void CharacterWin(Object mainController, bool isFlatten)
	{
		Debug.LogError("[KickCompeteAgentTrainer] CharacterWin");
		if (mainController == mainControllerA)
		{
			float num = Mathf.Max(0f, 1f - m_HealthDamageB);
			kickCompeteAgentA.AddReward(num);
			kickCompeteAgentA.AddReward(kickCompeteAgentA.mainController.characterStates.Health);
			kickCompeteAgentA.AddReward(kickCompeteAgentA.mainController.characterStates.Power * 0.5f);
			kickCompeteAgentB.AddReward(0f - num);
			if (isFlatten)
			{
				kickCompeteAgentA.AddReward(1f);
			}
		}
		else if (mainController == mainControllerB)
		{
			float num2 = Mathf.Max(0f, 1f - m_HealthDamageA);
			kickCompeteAgentA.AddReward(0f - num2);
			kickCompeteAgentB.AddReward(num2);
			kickCompeteAgentB.AddReward(kickCompeteAgentB.mainController.characterStates.Health);
			kickCompeteAgentB.AddReward(kickCompeteAgentB.mainController.characterStates.Power * 0.5f);
			if (isFlatten)
			{
				kickCompeteAgentB.AddReward(1f);
			}
		}
		kickCompeteAgentA.EndEpisode();
		kickCompeteAgentB.EndEpisode();
	}

	private IEnumerator CheckWinnerAsync(MainController mainController)
	{
		yield return new WaitForSeconds(1f);
		CharacterWin(mainController, !mainController.GetIsCharacterDead());
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
	}
}
