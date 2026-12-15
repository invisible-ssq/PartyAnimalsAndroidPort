#define UNITY_ASSERTIONS
using System;
using Character;
using RecreateMLAgents;
using Unity.Barracuda;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Demonstrations;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Assertions;

public class LastStandTrainer : BaseAgentTrainer
{
	public enum ActionType
	{
		Unknown,
		Idle,
		Headbutt,
		Punch,
		Kick,
		Grab,
		GotoSafeZone
	}

	private const float kMinDistance = 1f;

	private const float kHitReward = 0.05f;

	private const float kGrabWhenConsciousReward = -0.01f;

	private const float kGrabWhenUnconsciousReward = 0.01f;

	public GameObject headbuttAgentPrefab;

	public GameObject punchAgentPrefab;

	public GameObject kickAgentPrefab;

	public GameObject grabAgentPrefab;

	public NNModel headbuttModel;

	public NNModel punchModel;

	public NNModel kickModel;

	public NNModel grabModel;

	private readonly HitEnemyUtil m_HitEnemyUtil = new HitEnemyUtil();

	private readonly CharacterDeadUtil m_SelfDeadUtil = new CharacterDeadUtil();

	private readonly CharacterDeadUtil m_EnemyDeadUtil = new CharacterDeadUtil();

	private HeadbuttAgent m_HeadbuttAgent;

	private PunchAgent m_PunchAgent;

	private KickAgent m_KickAgent;

	private GrabAgent m_GrabAgent;

	public LastStandAgent lastStandAgent { get; private set; }

	protected override float m_RewardPerAction => 0f;

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.LastStand;

	private MainController self { get; set; }

	public MainController enemy { get; private set; }

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_HitEnemyUtil.RemoveCallback();
		m_SelfDeadUtil.RemoveCallback();
		m_EnemyDeadUtil.RemoveCallback();
	}

	private void EndEpisode(ResultType resultType)
	{
		Academy.Instance.StatsRecorder.Add("Result/Succeed", (resultType == ResultType.Succeed) ? 1 : 0);
		Academy.Instance.StatsRecorder.Add("Result/Failed", (resultType == ResultType.Failed) ? 1 : 0);
		lastStandAgent.EndEpisode();
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		Vector3 vector;
		do
		{
			BaseAgentTrainer.ResetMainController(lastStandAgent.mainControllerDes, spawnCharacterHeight);
			BaseAgentTrainer.ResetMainController(lastStandAgent.mainController, spawnCharacterHeight);
			vector = lastStandAgent.mainControllerDes.rigidbodyHipTransform.position - lastStandAgent.mainController.rigidbodyHipTransform.position;
		}
		while (!(new Vector2(vector.x, vector.z).magnitude > 1f));
		lastStandAgent.mainControllerDes.characterStates.HealthRecoverSpeed = 0f;
		lastStandAgent.mainControllerDes.ComeBackToLife();
		lastStandAgent.mainController.ComeBackToLife();
	}

	private void OnHitSomeoneImpl(PhysicCharacterController attackerPcc, PhysicCharacterController victimPcc, AttackType attackType, float dizzyDamage, float healthDamage)
	{
		lastStandAgent.AddReward(0.05f);
		lastStandAgent.AddReward(healthDamage);
		lastStandAgent.AddReward(dizzyDamage * 0.25f);
	}

	private void OnSelfDead(MainController maincontroller)
	{
		Academy.Instance.StatsRecorder.Add("Result/SelfDead", 1f);
		Academy.Instance.StatsRecorder.Add("Result/EnemyDead", 0f);
		lastStandAgent.AddReward(-1f);
		EndEpisode(ResultType.Failed);
	}

	private void OnEnemyDead(MainController maincontroller)
	{
		Academy.Instance.StatsRecorder.Add("Result/SelfDead", 0f);
		Academy.Instance.StatsRecorder.Add("Result/EnemyDead", 1f);
		lastStandAgent.AddReward(1f);
		EndEpisode(ResultType.Succeed);
	}

	private PartyAnimalsAgent CreateItemAgent(GameObject prefab, MainController self, MainController enemy, NNModel model)
	{
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainer.SpawnAgent(prefab);
		partyAnimalsAgent.mainControllerDes = enemy;
		partyAnimalsAgent.mainController = self;
		partyAnimalsAgent.baseAgentTrainer = this;
		partyAnimalsAgent.MaxStep = 0;
		BehaviorParameters component = partyAnimalsAgent.GetComponent<BehaviorParameters>();
		component.Model = model;
		component.BehaviorType = BehaviorType.InferenceOnly;
		return partyAnimalsAgent;
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		enemy = SpawnCharacter(0);
		self = SpawnCharacter(1);
		enemy.characterStates.HealthRecoverSpeed = 0f;
		Vector3 vector;
		do
		{
			BaseAgentTrainer.ResetMainController(enemy, spawnCharacterHeight);
			BaseAgentTrainer.ResetMainController(self, spawnCharacterHeight);
			vector = enemy.rigidbodyHipTransform.position - self.rigidbodyHipTransform.position;
		}
		while (!(new Vector2(vector.x, vector.z).magnitude > 1f));
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainer.SpawnAgent(agentPrefab);
		partyAnimalsAgent.mainController = self;
		partyAnimalsAgent.mainControllerDes = enemy;
		partyAnimalsAgent.baseAgentTrainer = this;
		lastStandAgent = partyAnimalsAgent as LastStandAgent;
		lastStandAgent.headbuttAgent = CreateItemAgent(headbuttAgentPrefab, self, enemy, headbuttModel) as HeadbuttAgent;
		lastStandAgent.punchAgent = CreateItemAgent(punchAgentPrefab, self, enemy, punchModel) as PunchAgent;
		lastStandAgent.kickAgent = CreateItemAgent(kickAgentPrefab, self, enemy, kickModel) as KickAgent;
		lastStandAgent.grabAgent = CreateItemAgent(grabAgentPrefab, self, enemy, grabModel) as GrabAgent;
		lastStandAgent.headbuttAgent.enabled = false;
		lastStandAgent.punchAgent.enabled = false;
		lastStandAgent.kickAgent.enabled = false;
		lastStandAgent.grabAgent.enabled = false;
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
		m_HitEnemyUtil.selfMainController = lastStandAgent.mainController;
		m_HitEnemyUtil.AddCallback();
		HitEnemyUtil hitEnemyUtil = m_HitEnemyUtil;
		hitEnemyUtil.onHitSomeoneDelegate = (HitEnemyUtil.OnHitSomeoneDelegate)Delegate.Combine(hitEnemyUtil.onHitSomeoneDelegate, new HitEnemyUtil.OnHitSomeoneDelegate(OnHitSomeoneImpl));
		m_SelfDeadUtil.selfMainController = lastStandAgent.mainController;
		m_SelfDeadUtil.AddCallback();
		CharacterDeadUtil selfDeadUtil = m_SelfDeadUtil;
		selfDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(selfDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnSelfDead));
		m_EnemyDeadUtil.selfMainController = lastStandAgent.mainControllerDes;
		m_EnemyDeadUtil.AddCallback();
		CharacterDeadUtil enemyDeadUtil = m_EnemyDeadUtil;
		enemyDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(enemyDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnEnemyDead));
		lastStandAgent.actionType = ActionType.Idle;
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		if (agentType == PartyAnimalsAgent.AgentType.Grab)
		{
			partyAnimalsAgent.AddReward(partyAnimalsAgent.mainControllerDes.characterStates.isConscious ? (-0.01f) : 0.01f);
		}
		switch (agentType)
		{
		case PartyAnimalsAgent.AgentType.LastStand:
			partyAnimalsAgent.AddReward(-0.02f);
			switch (actionBuffers.DiscreteActions[0])
			{
			case 0:
				break;
			case 1:
				lastStandAgent.actionType = ActionType.Headbutt;
				break;
			case 2:
				lastStandAgent.actionType = ActionType.Punch;
				break;
			case 3:
				lastStandAgent.actionType = ActionType.Kick;
				break;
			case 4:
				lastStandAgent.actionType = ActionType.Grab;
				break;
			}
			break;
		case PartyAnimalsAgent.AgentType.Headbutt:
			ChaseDesAgentTrainer.ManipulateCharacterImpl(partyAnimalsAgent.mainController, actionBuffers);
			HeadbuttAgentTrainer.ManipulateCharacterImpl(partyAnimalsAgent.mainController, actionBuffers);
			break;
		case PartyAnimalsAgent.AgentType.Punch:
			ChaseDesAgentTrainer.ManipulateCharacterImpl(partyAnimalsAgent.mainController, actionBuffers);
			PunchAgentTrainer.ManipulateCharacterImpl(partyAnimalsAgent.mainController, actionBuffers);
			break;
		case PartyAnimalsAgent.AgentType.Kick:
			ChaseDesAgentTrainer.ManipulateCharacterImpl(partyAnimalsAgent.mainController, actionBuffers);
			KickAgentTrainer.ManipulateCharacterImpl(partyAnimalsAgent.mainController, actionBuffers);
			break;
		case PartyAnimalsAgent.AgentType.Grab:
			ChaseDesAgentTrainer.ManipulateCharacterImpl(partyAnimalsAgent.mainController, actionBuffers);
			GrabAgentTrainer.ManipulateCharacterImpl(partyAnimalsAgent.mainController, actionBuffers);
			break;
		case PartyAnimalsAgent.AgentType.KickCompete:
		case PartyAnimalsAgent.AgentType.ShortRangeWeapon:
		case PartyAnimalsAgent.AgentType.GotoPos:
		case PartyAnimalsAgent.AgentType.AwayFromPoison:
			break;
		}
	}
}
