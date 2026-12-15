using System;
using System.Collections;
using Character;
using RecreateMLAgents;
using Unity.MLAgents.Actuators;
using UnityEngine;

public class KickAgentTrainer : ChaseDesAgentTrainer
{
	private const float kSelfDeadReward = -1f;

	private const float kEnemyDeadReward = 1f;

	private const float kRewardPerKick = -0.01f;

	private const float kRewardPerJump = -0.01f;

	private readonly HitEnemyUtil m_HitEnemyUtil = new HitEnemyUtil();

	private readonly CharacterDeadUtil m_SelfDeadUtil = new CharacterDeadUtil();

	private readonly CharacterDeadUtil m_EnemyDeadUtil = new CharacterDeadUtil();

	public KickAgent kickAgent { get; set; }

	public bool isResettingState { get; set; }

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.Kick;

	public new static void ManipulateCharacterImpl(MainController mainController, ActionBuffers actionBuffers)
	{
		mainController.physicCharacterController.Run = actionBuffers.DiscreteActions[2] > 0;
		mainController.physicCharacterController.Jump = actionBuffers.DiscreteActions[3] > 0;
		mainController.physicCharacterController.Kick = actionBuffers.DiscreteActions[4] > 0;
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
		if (!isResettingState && !(kickAgent == null))
		{
			isResettingState = true;
			Vector3 offset;
			do
			{
				BaseAgentTrainer.ResetMainController(kickAgent.mainController, spawnCharacterHeight);
				BaseAgentTrainer.ResetMainController(kickAgent.mainControllerDes, spawnCharacterHeight);
				offset = kickAgent.mainControllerDes.rigidbodyHipTransform.position - kickAgent.mainController.rigidbodyHipTransform.position;
			}
			while (!(offset.magnitude > 1f));
			kickAgent.closeToEnemyUtil.Init(offset.magnitude);
			yield return new WaitForFixedUpdate();
			kickAgent.mainControllerDes.ComeBackToLife();
			kickAgent.mainController.ComeBackToLife();
			yield return new WaitForFixedUpdate();
			isResettingState = false;
		}
	}

	private void OnSelfDead(MainController maincontroller)
	{
		if (!isResettingState)
		{
			kickAgent.AddReward(-1f);
			EndEpisode(ResultType.Failed);
		}
	}

	private void OnEnemyDead(MainController maincontroller)
	{
		if (!isResettingState)
		{
			kickAgent.AddReward(1f);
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
		kickAgent = m_ChaseDesAgent as KickAgent;
		kickAgent.EndEpisode();
	}

	protected override void ManipulateCharacter(MainController mainController, ActionBuffers actionBuffers)
	{
		base.ManipulateCharacter(mainController, actionBuffers);
		ManipulateCharacterImpl(mainController, actionBuffers);
	}

	private void OnHitSomeoneImpl(PhysicCharacterController attackerPcc, PhysicCharacterController victimPcc, AttackType attackType, float dizzyDamage, float healthDamage)
	{
		if (attackType == AttackType.FlyKick && !isResettingState)
		{
			MainController component = victimPcc.GetComponent<MainController>();
			if (component == kickAgent.mainControllerDes)
			{
				kickAgent.AddReward(1f);
				kickAgent.AddReward(healthDamage);
				kickAgent.AddReward(dizzyDamage * 0.25f);
				EndEpisode(ResultType.Succeed);
			}
		}
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		StartCoroutine(OnEpisodeBeginAsync());
	}

	protected override void AddRewardPerAction(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers)
	{
		base.AddRewardPerAction(partyAnimalsAgent, actionBuffers);
		if (actionBuffers.DiscreteActions[3] > 0)
		{
			partyAnimalsAgent.AddReward(-0.01f);
		}
		if (actionBuffers.DiscreteActions[4] > 0)
		{
			partyAnimalsAgent.AddReward(-0.01f);
		}
	}
}
