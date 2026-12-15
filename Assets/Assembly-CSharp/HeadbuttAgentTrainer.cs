using System;
using System.Collections;
using Character;
using RecreateMLAgents;
using Unity.MLAgents.Actuators;
using UnityEngine;

public class HeadbuttAgentTrainer : ChaseDesAgentTrainer
{
	private const float kTooCloseToEnemyDistance = 0.2f;

	private const float kSelfDeadReward = -1f;

	private const float kEnemyDeadReward = 1f;

	private const float kTooCloseToEnemyRunReward = -0.001f;

	private readonly HitEnemyUtil m_HitEnemyUtil = new HitEnemyUtil();

	private readonly CharacterDeadUtil m_SelfDeadUtil = new CharacterDeadUtil();

	private readonly CharacterDeadUtil m_EnemyDeadUtil = new CharacterDeadUtil();

	protected override float m_RewardPerAction => -0.001f;

	public bool isResettingState { get; set; }

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.Headbutt;

	public HeadbuttAgent headbuttAgent { get; set; }

	public new static void ManipulateCharacterImpl(MainController mainController, ActionBuffers actionBuffers)
	{
		mainController.physicCharacterController.Headbutt = actionBuffers.DiscreteActions[3] > 0;
		if (mainController.physicCharacterController.Headbutt)
		{
			mainController.physicCharacterController.Run = false;
		}
		else
		{
			mainController.physicCharacterController.Run = actionBuffers.DiscreteActions[2] > 0;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_HitEnemyUtil.RemoveCallback();
		m_SelfDeadUtil.RemoveCallback();
		m_EnemyDeadUtil.RemoveCallback();
	}

	private IEnumerator OnEpisodeBeginAsync()
	{
		if (!isResettingState && !(headbuttAgent == null))
		{
			isResettingState = true;
			Vector3 offset;
			do
			{
				BaseAgentTrainer.ResetMainController(headbuttAgent.mainController, spawnCharacterHeight);
				BaseAgentTrainer.ResetMainController(headbuttAgent.mainControllerDes, spawnCharacterHeight);
				offset = headbuttAgent.mainControllerDes.rigidbodyHipTransform.position - headbuttAgent.mainController.rigidbodyHipTransform.position;
			}
			while (!(offset.magnitude > 1f));
			headbuttAgent.closeToEnemyUtil.Init(offset.magnitude);
			yield return new WaitForFixedUpdate();
			headbuttAgent.mainControllerDes.ComeBackToLife();
			headbuttAgent.mainController.ComeBackToLife();
			yield return new WaitForFixedUpdate();
			isResettingState = false;
		}
	}

	private void OnHitSomeoneImpl(PhysicCharacterController attackerPcc, PhysicCharacterController victimPcc, AttackType attackType, float dizzyDamage, float healthDamage)
	{
		if (attackType == AttackType.HeadButt && !isResettingState)
		{
			MainController component = victimPcc.GetComponent<MainController>();
			if (component == headbuttAgent.mainControllerDes)
			{
				headbuttAgent.AddReward(1f);
				headbuttAgent.AddReward(healthDamage);
				headbuttAgent.AddReward(dizzyDamage * 0.25f);
				EndEpisode(ResultType.Succeed);
			}
		}
	}

	private void OnSelfDead(MainController maincontroller)
	{
		if (!isResettingState)
		{
			headbuttAgent.AddReward(-1f);
			EndEpisode(ResultType.Failed);
		}
	}

	private void OnEnemyDead(MainController maincontroller)
	{
		if (!isResettingState)
		{
			headbuttAgent.AddReward(1f);
			EndEpisode(ResultType.Succeed);
		}
	}

	protected override void AgentsCreateDone()
	{
		base.AgentsCreateDone();
		m_HitEnemyUtil.selfMainController = m_ChaseDesAgent.mainController;
		m_HitEnemyUtil.AddCallback();
		HitEnemyUtil hitEnemyUtil = m_HitEnemyUtil;
		hitEnemyUtil.onHitSomeoneDelegate = (HitEnemyUtil.OnHitSomeoneDelegate)Delegate.Combine(hitEnemyUtil.onHitSomeoneDelegate, new HitEnemyUtil.OnHitSomeoneDelegate(OnHitSomeoneImpl));
		m_SelfDeadUtil.selfMainController = m_ChaseDesAgent.mainController;
		m_SelfDeadUtil.AddCallback();
		CharacterDeadUtil selfDeadUtil = m_SelfDeadUtil;
		selfDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(selfDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnSelfDead));
		m_EnemyDeadUtil.selfMainController = m_ChaseDesAgent.mainControllerDes;
		m_EnemyDeadUtil.AddCallback();
		CharacterDeadUtil enemyDeadUtil = m_EnemyDeadUtil;
		enemyDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(enemyDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnEnemyDead));
		headbuttAgent = m_ChaseDesAgent as HeadbuttAgent;
		headbuttAgent.EndEpisode();
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		if (headbuttAgent.closeToEnemyUtil.currentDistance <= 0.2f && partyAnimalsAgent.mainController.physicCharacterController.Run)
		{
			partyAnimalsAgent.AddReward(-0.001f);
		}
	}

	protected override void ManipulateCharacter(MainController mainController, ActionBuffers actionBuffers)
	{
		base.ManipulateCharacter(mainController, actionBuffers);
		ManipulateCharacterImpl(mainController, actionBuffers);
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		StartCoroutine(OnEpisodeBeginAsync());
	}
}
