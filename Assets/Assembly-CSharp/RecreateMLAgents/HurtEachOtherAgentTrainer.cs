#define UNITY_ASSERTIONS
using System.Collections;
using Character;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Assertions;

namespace RecreateMLAgents;

public class HurtEachOtherAgentTrainer : BaseAgentTrainer, MainController.ICharacterHealthCallbacks, PhysicCharacterController.IHitSomeoneCallback
{
	public bool isTwoAi = true;

	private const float kMinDistance = 1f;

	private const float kHitReward = 0.02f;

	private bool m_IsResettingState;

	private float m_HealthDamageA;

	private float m_HealthDamageB;

	private MainController mainControllerA { get; set; }

	private MainController mainControllerB { get; set; }

	public HurtEachOtherAgent hurtEachOtherAgentA { get; private set; }

	public HurtEachOtherAgent hurtEachOtherAgentB { get; private set; }

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.HurtEachOther;

	private IEnumerator OnEpisodeBeginAsync()
	{
		if (!m_IsResettingState)
		{
			m_IsResettingState = true;
			yield return new WaitForFixedUpdate();
			mainControllerA.ForceUngrabAll();
			mainControllerB.ForceUngrabAll();
			yield return new WaitForFixedUpdate();
			float distance;
			do
			{
				BaseAgentTrainer.ResetMainController(mainControllerA, spawnCharacterHeight);
				BaseAgentTrainer.ResetMainController(mainControllerB, spawnCharacterHeight);
				distance = (mainControllerB.rigidbodyHipTransform.position - mainControllerA.rigidbodyHipTransform.position).magnitude;
			}
			while (!(distance > 1f));
			hurtEachOtherAgentA.closeToEnemyUtil.Init(distance);
			if (hurtEachOtherAgentB != null)
			{
				hurtEachOtherAgentB.closeToEnemyUtil.Init(distance);
			}
			yield return new WaitForFixedUpdate();
			mainControllerA.characterStates.MaxHealth = 0.5f;
			mainControllerB.characterStates.MaxHealth = 0.5f;
			mainControllerA.characterStates.HealthRecoverSpeed = 0f;
			mainControllerB.characterStates.HealthRecoverSpeed = 0f;
			mainControllerA.ComeBackToLife();
			mainControllerB.ComeBackToLife();
			m_HealthDamageA = 0f;
			m_HealthDamageB = 0f;
			m_IsResettingState = false;
		}
	}

	private HurtEachOtherAgent CreateAgents(int teamIndex, MainController self, MainController enemy)
	{
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainer.SpawnAgent(agentPrefab);
		partyAnimalsAgent.mainController = self;
		partyAnimalsAgent.mainControllerDes = enemy;
		partyAnimalsAgent.baseAgentTrainer = this;
		HurtEachOtherAgent result = partyAnimalsAgent as HurtEachOtherAgent;
		BehaviorParameters component = partyAnimalsAgent.GetComponent<BehaviorParameters>();
		component.TeamId = teamIndex;
		return result;
	}

	private void AgentAWins()
	{
		float num = Mathf.Max(0f, 1f - m_HealthDamageB);
		hurtEachOtherAgentA.AddReward(num + hurtEachOtherAgentA.mainController.characterStates.Health);
		hurtEachOtherAgentA.AddReward(0f - num);
		hurtEachOtherAgentA.EndEpisode();
		if (hurtEachOtherAgentB != null)
		{
			hurtEachOtherAgentB.EndEpisode();
		}
	}

	private void AgentBWins()
	{
		float num = Mathf.Max(0f, 1f - m_HealthDamageA);
		hurtEachOtherAgentA.AddReward(0f - num);
		if (hurtEachOtherAgentB != null)
		{
			hurtEachOtherAgentB.AddReward(num + hurtEachOtherAgentB.mainController.characterStates.Health);
		}
		hurtEachOtherAgentA.EndEpisode();
		if (hurtEachOtherAgentB != null)
		{
			hurtEachOtherAgentB.EndEpisode();
		}
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		StartCoroutine(OnEpisodeBeginAsync());
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		if (actionBuffers.DiscreteActions[0] == 2)
		{
			partyAnimalsAgent.mainController.physicCharacterController.MoveX = 1f;
		}
		else if (actionBuffers.DiscreteActions[0] == 1)
		{
			partyAnimalsAgent.mainController.physicCharacterController.MoveX = -1f;
		}
		else
		{
			partyAnimalsAgent.mainController.physicCharacterController.MoveX = 0f;
		}
		if (actionBuffers.DiscreteActions[1] == 2)
		{
			partyAnimalsAgent.mainController.physicCharacterController.MoveY = 1f;
		}
		else if (actionBuffers.DiscreteActions[1] == 1)
		{
			partyAnimalsAgent.mainController.physicCharacterController.MoveY = -1f;
		}
		else
		{
			partyAnimalsAgent.mainController.physicCharacterController.MoveY = 0f;
		}
		int num = 2;
		partyAnimalsAgent.mainController.physicCharacterController.Jump = actionBuffers.DiscreteActions[num++] > 0;
		partyAnimalsAgent.mainController.physicCharacterController.Punch = actionBuffers.DiscreteActions[num++] > 0;
		partyAnimalsAgent.mainController.physicCharacterController.Grab = actionBuffers.DiscreteActions[num++] > 0;
		partyAnimalsAgent.mainController.physicCharacterController.Headbutt = actionBuffers.DiscreteActions[num++] > 0;
		partyAnimalsAgent.mainController.physicCharacterController.Kick = actionBuffers.DiscreteActions[num++] > 0;
		partyAnimalsAgent.mainController.physicCharacterController.Run = actionBuffers.DiscreteActions[num++] > 0;
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		mainControllerA = SpawnCharacter(0);
		mainControllerB = SpawnCharacter(1);
		Vector3 vector;
		do
		{
			BaseAgentTrainer.ResetMainController(mainControllerA, spawnCharacterHeight);
			BaseAgentTrainer.ResetMainController(mainControllerB, spawnCharacterHeight);
			vector = mainControllerB.rigidbodyHipTransform.position - mainControllerA.rigidbodyHipTransform.position;
		}
		while (!(new Vector2(vector.x, vector.z).magnitude > 1f));
		hurtEachOtherAgentA = CreateAgents(0, mainControllerA, mainControllerB);
		if (isTwoAi)
		{
			hurtEachOtherAgentB = CreateAgents(1, mainControllerB, mainControllerA);
		}
		BehaviorParameters component = hurtEachOtherAgentA.GetComponent<BehaviorParameters>();
		BehaviorParameters behaviorParameters = null;
		if (hurtEachOtherAgentB != null)
		{
			behaviorParameters = hurtEachOtherAgentB.GetComponent<BehaviorParameters>();
		}
		switch (trainMode)
		{
		case TrainMode.Heuristic:
			component.Model = null;
			component.BehaviorType = BehaviorType.HeuristicOnly;
			if (behaviorParameters != null)
			{
				behaviorParameters.Model = null;
				behaviorParameters.BehaviorType = BehaviorType.HeuristicOnly;
			}
			break;
		case TrainMode.Default:
			if (base.isTrainingMode)
			{
				component.Model = null;
				component.BehaviorType = BehaviorType.Default;
				if (behaviorParameters != null)
				{
					behaviorParameters.Model = null;
					behaviorParameters.BehaviorType = BehaviorType.Default;
				}
				break;
			}
			Assert.IsTrue(resultModel != null);
			component.Model = resultModel;
			component.BehaviorType = BehaviorType.InferenceOnly;
			if (behaviorParameters != null)
			{
				behaviorParameters.Model = resultModel;
				behaviorParameters.BehaviorType = BehaviorType.InferenceOnly;
			}
			break;
		}
		AgentsCreateDone();
	}

	protected override void AgentsCreateDone()
	{
		base.AgentsCreateDone();
		mainControllerA.AddPlayerCallbacks(this);
		mainControllerB.AddPlayerCallbacks(this);
		mainControllerA.physicCharacterController.AddHitSomeoneCallBack(this);
		mainControllerB.physicCharacterController.AddHitSomeoneCallBack(this);
		hurtEachOtherAgentA.EndEpisode();
		if (hurtEachOtherAgentB != null)
		{
			hurtEachOtherAgentB.EndEpisode();
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		if (mainController == mainControllerA)
		{
			AgentBWins();
		}
		else if (mainController == mainControllerB)
		{
			AgentAWins();
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
	}

	void PhysicCharacterController.IHitSomeoneCallback.OnHitSomeone(PhysicCharacterController attackerPcc, PhysicCharacterController physicCharacterController, AttackType attackType, float dizzyDamage, float healthDamage)
	{
		MainController component = physicCharacterController.GetComponent<MainController>();
		if (component == mainControllerA)
		{
			m_HealthDamageA += healthDamage;
			hurtEachOtherAgentA.AddReward(0f - healthDamage);
			if (hurtEachOtherAgentB != null)
			{
				hurtEachOtherAgentB.AddReward(0.02f);
				hurtEachOtherAgentB.AddReward(healthDamage);
			}
		}
		else if (component == mainControllerB)
		{
			m_HealthDamageB += healthDamage;
			hurtEachOtherAgentA.AddReward(0.02f);
			hurtEachOtherAgentA.AddReward(healthDamage);
			if (hurtEachOtherAgentB != null)
			{
				hurtEachOtherAgentB.AddReward(0f - healthDamage);
			}
		}
	}
}
