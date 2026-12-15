#define UNITY_ASSERTIONS
using System;
using Character;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Demonstrations;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Assertions;

namespace RecreateMLAgents;

public sealed class AwayFromPoisonAgentTrainer : BaseAgentTrainer
{
	private const float kAliveReward = 0.001f;

	private const float kPoisonDamageSpeed = 0.3f;

	private const float kPoisonShrinkDuration = 30f;

	private Vector2[] m_OptionalCenterArray = new Vector2[7]
	{
		Vector2.zero,
		new Vector2(21f, 14f),
		new Vector2(-21f, 14f),
		new Vector2(12f, 7f),
		new Vector2(-12f, 7f),
		new Vector2(5.5f, 8f),
		new Vector2(-5.5f, 8f)
	};

	private float m_PoisonElapsedTime = 0f;

	private readonly CharacterDeadUtil m_SelfDeadUtil = new CharacterDeadUtil();

	public AwayFromPoisonAgent awayFromPoisonAgent { get; private set; }

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.AwayFromPoison;

	protected override float m_RewardPerAction => 0f;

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
	}

	private void Update()
	{
		if (!(awayFromPoisonAgent == null))
		{
			m_PoisonElapsedTime += Time.deltaTime;
			if (m_PoisonElapsedTime <= 30f)
			{
				awayFromPoisonAgent.poisonRadius = (1f - m_PoisonElapsedTime / 30f) * 60f;
			}
			else
			{
				awayFromPoisonAgent.poisonRadius = 0f;
			}
			Vector2 zero = Vector2.zero;
			zero.x = awayFromPoisonAgent.mainController.rigidbodyHipTransform.position.x;
			zero.y = awayFromPoisonAgent.mainController.rigidbodyHipTransform.position.z;
			float magnitude = (zero - awayFromPoisonAgent.poisonCenter).magnitude;
			if (magnitude > awayFromPoisonAgent.poisonRadius)
			{
				awayFromPoisonAgent.mainController.ChangeHealthBy((0f - Time.deltaTime) * 0.3f);
			}
			if (!awayFromPoisonAgent.mainController.GetIsCharacterDead())
			{
				awayFromPoisonAgent.AddReward(0.001f);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_SelfDeadUtil.RemoveCallback();
	}

	private void OnSelfDead(MainController maincontroller)
	{
		awayFromPoisonAgent.EndEpisode();
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		m_PoisonElapsedTime = 0f;
		BaseAgentTrainer.ResetMainController(awayFromPoisonAgent.mainController, spawnCharacterHeight);
		Vector2 poisonCenter = m_OptionalCenterArray[UnityEngine.Random.Range(0, m_OptionalCenterArray.Length)];
		awayFromPoisonAgent.poisonCenter = poisonCenter;
		awayFromPoisonAgent.poisonRadius = 60f;
		awayFromPoisonAgent.mainController.ComeBackToLife();
	}

	private void ManipulateCharacter(MainController mainController, ActionBuffers actionBuffers)
	{
		ManipulateCharacterImpl(mainController, actionBuffers);
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		MainController mainController = SpawnCharacter(0);
		BaseAgentTrainer.ResetMainController(mainController, spawnCharacterHeight);
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainer.SpawnAgent(agentPrefab);
		partyAnimalsAgent.mainController = mainController;
		partyAnimalsAgent.baseAgentTrainer = this;
		awayFromPoisonAgent = partyAnimalsAgent as AwayFromPoisonAgent;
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
		m_SelfDeadUtil.selfMainController = awayFromPoisonAgent.mainController;
		m_SelfDeadUtil.AddCallback();
		CharacterDeadUtil selfDeadUtil = m_SelfDeadUtil;
		selfDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(selfDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnSelfDead));
		awayFromPoisonAgent.EndEpisode();
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		ManipulateCharacter(partyAnimalsAgent.mainController, actionBuffers);
	}
}
