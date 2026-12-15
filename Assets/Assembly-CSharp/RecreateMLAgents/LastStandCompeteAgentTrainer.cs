#define UNITY_ASSERTIONS
using System.Collections;
using Character;
using Unity.Barracuda;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Demonstrations;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Assertions;

namespace RecreateMLAgents;

public class LastStandCompeteAgentTrainer : BaseAgentTrainer, MainController.ICharacterHealthCallbacks, PhysicCharacterController.IHitSomeoneCallback
{
	private const float kMinDistance = 1f;

	private const float kHitReward = 0.02f;

	private const float kGrabWhenConsciousReward = -0.01f;

	private const float kGrabWhenUnconsciousReward = 0.01f;

	private const float kExpectedDecitionReward = 0.01f;

	public Transform desPosTrans;

	public GameObject headbuttAgentPrefab;

	public GameObject punchAgentPrefab;

	public GameObject kickAgentPrefab;

	public GameObject grabAgentPrefab;

	public GameObject gotoSafeZoneAgentPrefab;

	public NNModel headbuttModel;

	public NNModel punchModel;

	public NNModel kickModel;

	public NNModel grabModel;

	public NNModel gotoSafeZoneModel;

	public bool isTwoAi = true;

	private bool m_IsResettingState;

	private float m_HealthDamageA;

	private float m_HealthDamageB;

	public LastStandCompeteAgent lastStandCompeteAgentA { get; private set; }

	public LastStandCompeteAgent lastStandCompeteAgentB { get; private set; }

	protected override float m_RewardPerAction => 0f;

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.LastStandCompete;

	private MainController mainControllerA { get; set; }

	private MainController mainControllerB { get; set; }

	private LastStandCompeteAgent CreateItemAgents(int teamId, MainController self, MainController enemy)
	{
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainer.SpawnAgent(agentPrefab);
		partyAnimalsAgent.mainController = self;
		partyAnimalsAgent.mainControllerDes = enemy;
		partyAnimalsAgent.baseAgentTrainer = this;
		LastStandCompeteAgent lastStandCompeteAgent = partyAnimalsAgent as LastStandCompeteAgent;
		BehaviorParameters component = partyAnimalsAgent.GetComponent<BehaviorParameters>();
		component.TeamId = teamId;
		lastStandCompeteAgent.headbuttAgent = BaseAgentTrainer.SpawnAgent(headbuttAgentPrefab) as HeadbuttAgent;
		lastStandCompeteAgent.headbuttAgent.mainController = self;
		lastStandCompeteAgent.headbuttAgent.mainControllerDes = enemy;
		lastStandCompeteAgent.headbuttAgent.baseAgentTrainer = this;
		lastStandCompeteAgent.headbuttAgent.MaxStep = 0;
		BehaviorParameters component2 = lastStandCompeteAgent.headbuttAgent.GetComponent<BehaviorParameters>();
		component2.Model = headbuttModel;
		component2.BehaviorType = BehaviorType.InferenceOnly;
		lastStandCompeteAgent.punchAgent = BaseAgentTrainer.SpawnAgent(punchAgentPrefab) as PunchAgent;
		lastStandCompeteAgent.punchAgent.mainController = self;
		lastStandCompeteAgent.punchAgent.mainControllerDes = enemy;
		lastStandCompeteAgent.punchAgent.baseAgentTrainer = this;
		lastStandCompeteAgent.punchAgent.MaxStep = 0;
		BehaviorParameters component3 = lastStandCompeteAgent.punchAgent.GetComponent<BehaviorParameters>();
		component3.Model = punchModel;
		component3.BehaviorType = BehaviorType.InferenceOnly;
		lastStandCompeteAgent.kickAgent = BaseAgentTrainer.SpawnAgent(kickAgentPrefab) as KickAgent;
		lastStandCompeteAgent.kickAgent.mainController = self;
		lastStandCompeteAgent.kickAgent.mainControllerDes = enemy;
		lastStandCompeteAgent.kickAgent.baseAgentTrainer = this;
		lastStandCompeteAgent.kickAgent.MaxStep = 0;
		BehaviorParameters component4 = lastStandCompeteAgent.kickAgent.GetComponent<BehaviorParameters>();
		component4.Model = kickModel;
		component4.BehaviorType = BehaviorType.InferenceOnly;
		lastStandCompeteAgent.grabAgent = BaseAgentTrainer.SpawnAgent(grabAgentPrefab) as GrabAgent;
		lastStandCompeteAgent.grabAgent.mainController = self;
		lastStandCompeteAgent.grabAgent.mainControllerDes = enemy;
		lastStandCompeteAgent.grabAgent.baseAgentTrainer = this;
		lastStandCompeteAgent.grabAgent.MaxStep = 0;
		BehaviorParameters component5 = lastStandCompeteAgent.grabAgent.GetComponent<BehaviorParameters>();
		component5.Model = grabModel;
		component5.BehaviorType = BehaviorType.InferenceOnly;
		if (gotoSafeZoneAgentPrefab != null)
		{
			lastStandCompeteAgent.gotoSafeZoneAgent = BaseAgentTrainer.SpawnAgent(gotoSafeZoneAgentPrefab) as GotoPosAgent;
			lastStandCompeteAgent.gotoSafeZoneAgent.mainController = self;
			lastStandCompeteAgent.gotoSafeZoneAgent.baseAgentTrainer = this;
			lastStandCompeteAgent.gotoSafeZoneAgent.MaxStep = 0;
			BehaviorParameters component6 = lastStandCompeteAgent.gotoSafeZoneAgent.GetComponent<BehaviorParameters>();
			component6.Model = gotoSafeZoneModel;
			component6.BehaviorType = BehaviorType.InferenceOnly;
		}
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
		return lastStandCompeteAgent;
	}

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
			yield return new WaitForFixedUpdate();
			lastStandCompeteAgentA.actionType = LastStandTrainer.ActionType.Idle;
			if (lastStandCompeteAgentB != null)
			{
				lastStandCompeteAgentB.actionType = LastStandTrainer.ActionType.Idle;
			}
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

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		StartCoroutine(OnEpisodeBeginAsync());
	}

	private void AgentAWins()
	{
		float num = Mathf.Max(0f, 1f - m_HealthDamageB);
		lastStandCompeteAgentA.AddReward(num + lastStandCompeteAgentA.mainController.characterStates.Health);
		if (lastStandCompeteAgentB != null)
		{
			lastStandCompeteAgentB.AddReward(0f - num);
		}
		lastStandCompeteAgentA.EndEpisode();
		if (lastStandCompeteAgentB != null)
		{
			lastStandCompeteAgentB.EndEpisode();
		}
	}

	private void AgentBWins()
	{
		float num = Mathf.Max(0f, 1f - m_HealthDamageA);
		lastStandCompeteAgentA.AddReward(0f - num);
		if (lastStandCompeteAgentB != null)
		{
			lastStandCompeteAgentB.AddReward(num + lastStandCompeteAgentB.mainController.characterStates.Health);
		}
		lastStandCompeteAgentA.EndEpisode();
		if (lastStandCompeteAgentB != null)
		{
			lastStandCompeteAgentB.EndEpisode();
		}
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		mainControllerA = SpawnCharacter(0);
		mainControllerB = SpawnCharacter(1);
		mainControllerA.characterStates.HealthRecoverSpeed = 0f;
		mainControllerB.characterStates.HealthRecoverSpeed = 0f;
		Vector3 vector;
		do
		{
			BaseAgentTrainer.ResetMainController(mainControllerA, spawnCharacterHeight);
			BaseAgentTrainer.ResetMainController(mainControllerB, spawnCharacterHeight);
			vector = mainControllerB.rigidbodyHipTransform.position - mainControllerA.rigidbodyHipTransform.position;
		}
		while (!(new Vector2(vector.x, vector.z).magnitude > 1f));
		lastStandCompeteAgentA = CreateItemAgents(0, mainControllerA, mainControllerB);
		if (isTwoAi)
		{
			lastStandCompeteAgentB = CreateItemAgents(1, mainControllerB, mainControllerA);
		}
		lastStandCompeteAgentA.headbuttAgent.enabled = false;
		lastStandCompeteAgentA.punchAgent.enabled = false;
		lastStandCompeteAgentA.kickAgent.enabled = false;
		lastStandCompeteAgentA.grabAgent.enabled = false;
		if (lastStandCompeteAgentA.gotoSafeZoneAgent != null)
		{
			lastStandCompeteAgentA.gotoSafeZoneAgent.enabled = false;
		}
		if (lastStandCompeteAgentB != null)
		{
			lastStandCompeteAgentB.headbuttAgent.enabled = false;
			lastStandCompeteAgentB.punchAgent.enabled = false;
			lastStandCompeteAgentB.kickAgent.enabled = false;
			lastStandCompeteAgentB.grabAgent.enabled = false;
		}
		if (lastStandCompeteAgentA.gotoSafeZoneAgent != null && lastStandCompeteAgentB != null)
		{
			lastStandCompeteAgentB.gotoSafeZoneAgent.enabled = false;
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
		lastStandCompeteAgentA.EndEpisode();
		if (lastStandCompeteAgentB != null)
		{
			lastStandCompeteAgentB.EndEpisode();
		}
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		switch (agentType)
		{
		case PartyAnimalsAgent.AgentType.LastStandCompete:
		{
			partyAnimalsAgent.AddReward(-0.01f);
			float num = 0f;
			LastStandCompeteAgent lastStandCompeteAgent = partyAnimalsAgent as LastStandCompeteAgent;
			switch (actionBuffers.DiscreteActions[0])
			{
			case 1:
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.Headbutt;
				num = Vector3.Distance(mainControllerA.rigidbodyHipTransform.position, mainControllerB.rigidbodyHipTransform.position);
				lastStandCompeteAgent.headbuttAgent.closeToEnemyUtil.Init(num);
				break;
			case 2:
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.Punch;
				num = Vector3.Distance(mainControllerA.rigidbodyHipTransform.position, mainControllerB.rigidbodyHipTransform.position);
				lastStandCompeteAgent.punchAgent.closeToEnemyUtil.Init(num);
				break;
			case 3:
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.Kick;
				num = Vector3.Distance(mainControllerA.rigidbodyHipTransform.position, mainControllerB.rigidbodyHipTransform.position);
				lastStandCompeteAgent.kickAgent.closeToEnemyUtil.Init(num);
				break;
			case 4:
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.Grab;
				num = Vector3.Distance(mainControllerA.rigidbodyHipTransform.position, mainControllerB.rigidbodyHipTransform.position);
				lastStandCompeteAgent.grabAgent.closeToEnemyUtil.Init(num);
				lastStandCompeteAgent.grabAgent.enemyToDeadZoneUtil.Deinit();
				partyAnimalsAgent.AddReward(partyAnimalsAgent.mainControllerDes.characterStates.isConscious ? (-0.01f) : 0.01f);
				break;
			case 0:
			case 5:
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.GotoSafeZone;
				lastStandCompeteAgent.gotoSafeZoneAgent.desPos = desPosTrans.position;
				num = Vector3.Distance(lastStandCompeteAgent.mainController.rigidbodyHipTransform.position, desPosTrans.position);
				lastStandCompeteAgent.gotoSafeZoneAgent.closeToPosUtil.Init(num);
				if (lastStandCompeteAgent.selfDeadZoneResult.isInZone || lastStandCompeteAgent.selfDangerZoneResult.isInZone || lastStandCompeteAgent.enemyDeadZoneResult.isInZone || lastStandCompeteAgent.enemyDangerZoneResult.isInZone)
				{
					lastStandCompeteAgent.AddReward(0.01f);
				}
				else
				{
					lastStandCompeteAgent.AddReward(-0.01f);
				}
				break;
			}
			break;
		}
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
		case PartyAnimalsAgent.AgentType.GotoPos:
			GotoPosAgentTrainer.ManipulateCharacterImpl(partyAnimalsAgent.mainController, actionBuffers);
			break;
		case PartyAnimalsAgent.AgentType.KickCompete:
		case PartyAnimalsAgent.AgentType.ShortRangeWeapon:
		case PartyAnimalsAgent.AgentType.AwayFromPoison:
		case PartyAnimalsAgent.AgentType.LastStand:
			break;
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
			if (lastStandCompeteAgentB != null)
			{
				lastStandCompeteAgentB.AddReward(0.02f);
			}
			lastStandCompeteAgentA.AddReward(0f - healthDamage);
			if (lastStandCompeteAgentB != null)
			{
				lastStandCompeteAgentB.AddReward(healthDamage);
			}
		}
		else if (component == mainControllerB)
		{
			m_HealthDamageB += healthDamage;
			lastStandCompeteAgentA.AddReward(0.02f);
			lastStandCompeteAgentA.AddReward(healthDamage);
			if (lastStandCompeteAgentB != null)
			{
				lastStandCompeteAgentB.AddReward(0f - healthDamage);
			}
		}
	}
}
