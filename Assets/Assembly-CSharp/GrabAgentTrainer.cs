using System;
using System.Collections;
using Character;
using RecreateMLAgents;
using Unity.MLAgents.Actuators;
using UnityEngine;

public class GrabAgentTrainer : ChaseDesAgentTrainer
{
	private const float kSelfDeadReward = -1f;

	private const float kEnemyDeadReward = 1f;

	private const int kSelfTooCloseToDeadZoneReward = -1;

	public Transform indicatorTrans;

	private bool m_IsResettingState;

	private readonly CharacterDeadUtil m_SelfDeadUtil = new CharacterDeadUtil();

	private readonly CharacterDeadUtil m_EnemyDeadUtil = new CharacterDeadUtil();

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.Grab;

	public GrabAgent grabAgent { get; private set; }

	public new static void ManipulateCharacterImpl(MainController mainController, ActionBuffers actionBuffers)
	{
		mainController.physicCharacterController.Run = actionBuffers.DiscreteActions[2] > 0;
		mainController.physicCharacterController.Grab = actionBuffers.DiscreteActions[3] > 0;
		mainController.physicCharacterController.Punch = mainController.physicCharacterController.Grab && actionBuffers.DiscreteActions[4] > 0;
	}

	private void FixedUpdate()
	{
		if (!(grabAgent == null))
		{
			if (grabAgent.mainControllerDes != null && grabAgent.mainControllerDes.characterStates.isConscious)
			{
				grabAgent.mainControllerDes.ChangeDizzyBy(-4f);
			}
			indicatorTrans.transform.position = grabAgent.throwDesPosition;
		}
	}

	private IEnumerator OnEpisodeBeginAsync()
	{
		if (!m_IsResettingState && !(grabAgent == null))
		{
			m_IsResettingState = true;
			Vector3 offset;
			do
			{
				BaseAgentTrainer.ResetMainController(grabAgent.mainController, spawnCharacterHeight);
				BaseAgentTrainer.ResetMainController(grabAgent.mainControllerDes, spawnCharacterHeight);
				offset = grabAgent.mainControllerDes.rigidbodyHipTransform.position - grabAgent.mainController.rigidbodyHipTransform.position;
			}
			while (!(offset.magnitude > 1f));
			grabAgent.closeToEnemyUtil.Init(offset.magnitude);
			grabAgent.enemyToDeadZoneUtil.Deinit();
			yield return new WaitForFixedUpdate();
			grabAgent.mainControllerDes.ComeBackToLife();
			grabAgent.mainController.ComeBackToLife();
			yield return new WaitForFixedUpdate();
			m_IsResettingState = false;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_SelfDeadUtil.RemoveCallback();
		m_EnemyDeadUtil.RemoveCallback();
	}

	private void OnSelfDead(MainController maincontroller)
	{
		if (!m_IsResettingState)
		{
			grabAgent.AddReward(-1f);
			EndEpisode(ResultType.Failed);
		}
	}

	private void OnEnemyDead(MainController maincontroller)
	{
		if (!m_IsResettingState)
		{
			if (grabAgent.selfToDeadZoneOffsetXZ.magnitude < 0.2f)
			{
				grabAgent.AddReward(-1f);
			}
			else if (grabAgent.selfToDeadZoneOffsetXZ.magnitude > 0.5f)
			{
				grabAgent.AddReward(0.2f);
			}
			grabAgent.AddReward(1f);
			EndEpisode(ResultType.Succeed);
		}
	}

	protected override void AgentsCreateDone()
	{
		base.AgentsCreateDone();
		m_SelfDeadUtil.selfMainController = m_ChaseDesAgent.mainController;
		m_SelfDeadUtil.AddCallback();
		CharacterDeadUtil selfDeadUtil = m_SelfDeadUtil;
		selfDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(selfDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnSelfDead));
		m_EnemyDeadUtil.selfMainController = m_ChaseDesAgent.mainControllerDes;
		m_EnemyDeadUtil.AddCallback();
		CharacterDeadUtil enemyDeadUtil = m_EnemyDeadUtil;
		enemyDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(enemyDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnEnemyDead));
		grabAgent = m_ChaseDesAgent as GrabAgent;
		grabAgent.EndEpisode();
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		StartCoroutine(OnEpisodeBeginAsync());
	}

	protected override void ManipulateCharacter(MainController mainController, ActionBuffers actionBuffers)
	{
		base.ManipulateCharacter(mainController, actionBuffers);
		ManipulateCharacterImpl(mainController, actionBuffers);
	}
}
