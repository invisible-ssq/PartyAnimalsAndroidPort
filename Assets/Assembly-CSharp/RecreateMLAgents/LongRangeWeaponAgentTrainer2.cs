#define UNITY_ASSERTIONS
using System;
using System.Collections;
using Character;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Demonstrations;
using Unity.MLAgents.Policies;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Assertions;

namespace RecreateMLAgents;

public class LongRangeWeaponAgentTrainer2 : BaseAgentTrainer, MainController.IIsOwnWeaponChangedCallback
{
	public new enum ResultType
	{
		Succeed,
		FailedWeaponFall,
		FailedEnemyFall,
		FailedSelfFall
	}

	private const float kSelfDeadReward = -1f;

	private const float kEnemyDeadReward = 1f;

	private const float kMinDistance = 1f;

	private const float kSpawnWeaponHeight = 1f;

	public GameObject weaponPrefab;

	public bool m_IsResettingState;

	private Weapon weapon;

	private Rigidbody[] m_AllWeaponRigidbodys;

	private readonly HitEnemyUtil m_HitEnemyUtil = new HitEnemyUtil();

	private readonly CharacterDeadUtil m_SelfDeadUtil = new CharacterDeadUtil();

	private readonly CharacterDeadUtil m_EnemyDeadUtil = new CharacterDeadUtil();

	[HideInInspector]
	public LongRangeWeaponAgent2 agent;

	private bool punchToggle = false;

	private Vector2 shootDir;

	private const float perActionReward = -0.0001f;

	private bool riskOfFalling = false;

	private bool isRepeatingMove = false;

	private int repeatMoveCounter = 0;

	private int repeatRandTick = 0;

	private float repeatRandInterval = 0f;

	private float repeatTimeCache;

	private bool shootPhaseStarted = false;

	private float lastShootTime = 0f;

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.LongRangeWeapon;

	public float deductedPerActionReward { get; private set; } = 0f;


	protected override void Awake()
	{
		base.Awake();
		repeatTimeCache = Time.fixedTime;
		repeatRandTick = UnityEngine.Random.Range(3, 12);
		repeatRandInterval = UnityEngine.Random.Range(1.2f, 2.2f);
	}

	private void ManipulateCharacterImpl(MainController mainController, ActionBuffers actionBuffers)
	{
		mainController.physicCharacterController.Run = true;
		switch (agent.currPhase)
		{
		case 0:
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
			mainController.physicCharacterController.Grab = actionBuffers.DiscreteActions[2] > 0;
			mainController.physicCharacterController.Punch = actionBuffers.DiscreteActions[3] > 0;
			break;
		case 1:
		case 3:
			if (actionBuffers.DiscreteActions[0] == 2)
			{
				mainController.physicCharacterController.MoveX = 3f;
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
			mainController.physicCharacterController.Grab = false;
			mainController.physicCharacterController.Punch = actionBuffers.DiscreteActions[3] > 0;
			break;
		case 2:
			mainController.physicCharacterController.Grab = false;
			punchToggle = !punchToggle;
			mainController.physicCharacterController.Punch = punchToggle;
			if (agent.phase2DirChanged)
			{
				isRepeatingMove = true;
				shootDir = agent.phase2CurrDir;
				repeatTimeCache = Time.fixedTime;
			}
			else if (Time.fixedTime - repeatTimeCache >= repeatRandInterval)
			{
				isRepeatingMove = true;
				repeatTimeCache = Time.fixedTime;
				repeatRandInterval = UnityEngine.Random.Range(1.2f, 2.2f);
			}
			if (agent.selfToThrowPosOffset.magnitude < 2f)
			{
				riskOfFalling = true;
				if (Vector2.Dot(agent.selfToThrowPosOffset, agent.phase2CurrDir) > 0f)
				{
					riskOfFalling = false;
				}
			}
			else
			{
				riskOfFalling = false;
			}
			if (isRepeatingMove && !riskOfFalling)
			{
				mainController.physicCharacterController.MoveX = shootDir.x;
				mainController.physicCharacterController.MoveY = shootDir.y;
				repeatMoveCounter++;
				if (repeatMoveCounter >= repeatRandTick)
				{
					isRepeatingMove = false;
					repeatMoveCounter = 0;
					repeatRandTick = UnityEngine.Random.Range(3, 12);
				}
			}
			else
			{
				mainController.physicCharacterController.MoveX = 0f;
				mainController.physicCharacterController.MoveY = 0f;
			}
			break;
		}
	}

	private void FixedUpdate()
	{
		if (!m_IsResettingState && weapon != null && weapon.weaponController != null && weapon.weaponController.transform.position.y < -1f)
		{
			agent.AddReward(-1f);
			EndEpisode(ResultType.FailedWeaponFall);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_HitEnemyUtil.RemoveCallback();
		m_SelfDeadUtil.RemoveCallback();
		m_EnemyDeadUtil.RemoveCallback();
	}

	private void OnSelfDead(MainController maincontroller)
	{
		if (!m_IsResettingState)
		{
			agent.AddReward(-1f);
			EndEpisode(ResultType.FailedSelfFall);
		}
	}

	private void OnEnemyDead(MainController maincontroller)
	{
		if (!m_IsResettingState)
		{
			EndEpisode(ResultType.FailedEnemyFall);
		}
	}

	private Weapon SpawnWeapon()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(weaponPrefab, Vector3.up, quaternion.identity);
		return gameObject.GetComponent<Weapon>();
	}

	private void OnHitSomeoneImpl(PhysicCharacterController attackerPcc, PhysicCharacterController physicCharacterController, AttackType attackType, float dizzydamage, float healthdamage)
	{
		if (attackType == AttackType.Weapon)
		{
			MainController component = physicCharacterController.GetComponent<MainController>();
			if (component == agent.mainControllerDes)
			{
				agent.AddReward(1f);
				EndEpisode(ResultType.Succeed);
			}
		}
	}

	public void EndEpisode(ResultType resultType)
	{
		Academy.Instance.StatsRecorder.Add("Result/Succeed", (resultType == ResultType.Succeed) ? 1 : 0);
		if (resultType == ResultType.FailedEnemyFall || resultType == ResultType.FailedSelfFall || resultType == ResultType.FailedWeaponFall)
		{
			Academy.Instance.StatsRecorder.Add("Result/Failed", 1f);
			if (resultType == ResultType.FailedEnemyFall)
			{
				Academy.Instance.StatsRecorder.Add("Result/FailedEnemyFall", 1f);
				Academy.Instance.StatsRecorder.Add("Result/FailedSelfFall", 0f);
				Academy.Instance.StatsRecorder.Add("Result/FailedWeaponFall", 0f);
			}
			if (resultType == ResultType.FailedSelfFall)
			{
				Academy.Instance.StatsRecorder.Add("Result/FailedEnemyFall", 0f);
				Academy.Instance.StatsRecorder.Add("Result/FailedSelfFall", 1f);
				Academy.Instance.StatsRecorder.Add("Result/FailedWeaponFall", 0f);
			}
			if (resultType == ResultType.FailedWeaponFall)
			{
				Academy.Instance.StatsRecorder.Add("Result/FailedEnemyFall", 0f);
				Academy.Instance.StatsRecorder.Add("Result/FailedSelfFall", 0f);
				Academy.Instance.StatsRecorder.Add("Result/FailedWeaponFall", 1f);
			}
		}
		else
		{
			Academy.Instance.StatsRecorder.Add("Result/Failed", 0f);
			Academy.Instance.StatsRecorder.Add("Result/FailedEnemyFall", 0f);
			Academy.Instance.StatsRecorder.Add("Result/FailedSelfFall", 0f);
			Academy.Instance.StatsRecorder.Add("Result/FailedWeaponFall", 0f);
		}
		if (agent.currPhase > 0)
		{
			Academy.Instance.StatsRecorder.Add("Result/EndWithWeaponEquiped", 1f);
		}
		else
		{
			Academy.Instance.StatsRecorder.Add("Result/EndWithWeaponEquiped", 0f);
		}
		Debug.Log("AAAAA reward = " + agent.GetCumulativeReward());
		agent.EndEpisode();
	}

	private void ResetCharactersAndWeaponPos(MainController self, MainController enemy, ref Vector2 offsetSelfToEnemyXZ, ref Vector2 offsetSelfToWeaponXZ, ref Vector2 offsetEnemyToWeaponXZ)
	{
		offsetSelfToEnemyXZ = Vector2.zero;
		offsetSelfToWeaponXZ = Vector2.zero;
		offsetEnemyToWeaponXZ = Vector2.zero;
		do
		{
			BaseAgentTrainer.ResetMainController(enemy, spawnCharacterHeight);
			BaseAgentTrainer.ResetMainController(self, spawnCharacterHeight);
			float x = UnityEngine.Random.Range(-5f, 5f);
			float z = UnityEngine.Random.Range(-5f, 5f);
			Vector3 vector = new Vector3(x, 1f, z);
			weapon.transform.position = vector;
			Vector3 vector2 = enemy.rigidbodyHipTransform.position - self.rigidbodyHipTransform.position;
			offsetSelfToEnemyXZ = new Vector2(vector2.x, vector2.z);
			vector2 = enemy.rigidbodyHipTransform.position - vector;
			offsetEnemyToWeaponXZ = new Vector2(vector2.x, vector2.z);
			vector2 = self.rigidbodyHipTransform.position - vector;
			offsetSelfToWeaponXZ = new Vector2(vector2.x, vector2.z);
		}
		while (!(offsetSelfToEnemyXZ.magnitude > 1f) || !(offsetEnemyToWeaponXZ.magnitude > 1f) || !(offsetSelfToWeaponXZ.magnitude > 1f));
	}

	private IEnumerator OnEpisodeBeginAsync()
	{
		m_IsResettingState = true;
		yield return new WaitForFixedUpdate();
		agent.mainControllerDes.ForceUngrabAll();
		agent.mainController.ForceUngrabAll();
		Rigidbody[] allWeaponRigidbodys = m_AllWeaponRigidbodys;
		foreach (Rigidbody rigidbody2 in allWeaponRigidbodys)
		{
			rigidbody2.isKinematic = true;
		}
		yield return new WaitForFixedUpdate();
		Vector2 offsetSelfToEnemyXZ = Vector2.zero;
		Vector2 offsetSelfToWeaponXZ = Vector2.zero;
		Vector2 offsetEnemyToWeaponXZ = Vector2.zero;
		ResetCharactersAndWeaponPos(agent.mainController, agent.mainControllerDes, ref offsetSelfToEnemyXZ, ref offsetSelfToWeaponXZ, ref offsetEnemyToWeaponXZ);
		yield return new WaitForFixedUpdate();
		Rigidbody[] allWeaponRigidbodys2 = m_AllWeaponRigidbodys;
		foreach (Rigidbody rigidbody in allWeaponRigidbodys2)
		{
			rigidbody.isKinematic = false;
		}
		agent.mainControllerDes.ComeBackToLife();
		agent.mainController.ComeBackToLife();
		m_IsResettingState = false;
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		agent.mainController.physicCharacterController.Grab = false;
		deductedPerActionReward = 0f;
		isRepeatingMove = false;
		repeatMoveCounter = 0;
		repeatTimeCache = Time.fixedTime;
		repeatRandTick = UnityEngine.Random.Range(3, 12);
		repeatRandInterval = UnityEngine.Random.Range(1.2f, 2.2f);
		StartCoroutine(OnEpisodeBeginAsync());
	}

	protected virtual void ManipulateCharacter(MainController mainController, ActionBuffers actionBuffers)
	{
		ManipulateCharacterImpl(mainController, actionBuffers);
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		weapon = SpawnWeapon();
		m_AllWeaponRigidbodys = weapon.GetComponentsInChildren<Rigidbody>();
		MainController mainController = SpawnCharacter(0);
		MainController mainController2 = SpawnCharacter(1);
		mainController.characterStates.DizzyRocoverSpeed = 100f;
		mainController2.characterStates.DizzyRocoverSpeed = 100f;
		Vector2 offsetSelfToEnemyXZ = Vector2.zero;
		Vector2 offsetSelfToWeaponXZ = Vector2.zero;
		Vector2 offsetEnemyToWeaponXZ = Vector2.zero;
		ResetCharactersAndWeaponPos(mainController2, mainController, ref offsetSelfToEnemyXZ, ref offsetSelfToWeaponXZ, ref offsetEnemyToWeaponXZ);
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainer.SpawnAgent(agentPrefab);
		partyAnimalsAgent.mainControllerDes = mainController;
		partyAnimalsAgent.mainController = mainController2;
		partyAnimalsAgent.baseAgentTrainer = this;
		agent = partyAnimalsAgent as LongRangeWeaponAgent2;
		agent.weapon = weapon;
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
		agent.mainController.AddIsOwnWeaponChangedCallback(this);
		m_HitEnemyUtil.selfMainController = agent.mainController;
		m_HitEnemyUtil.AddCallback();
		HitEnemyUtil hitEnemyUtil = m_HitEnemyUtil;
		hitEnemyUtil.onHitSomeoneDelegate = (HitEnemyUtil.OnHitSomeoneDelegate)Delegate.Combine(hitEnemyUtil.onHitSomeoneDelegate, new HitEnemyUtil.OnHitSomeoneDelegate(OnHitSomeoneImpl));
		m_SelfDeadUtil.selfMainController = agent.mainController;
		m_SelfDeadUtil.AddCallback();
		CharacterDeadUtil selfDeadUtil = m_SelfDeadUtil;
		selfDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(selfDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnSelfDead));
		m_EnemyDeadUtil.selfMainController = agent.mainControllerDes;
		m_EnemyDeadUtil.AddCallback();
		CharacterDeadUtil enemyDeadUtil = m_EnemyDeadUtil;
		enemyDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(enemyDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnEnemyDead));
		agent.EndEpisode();
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		ManipulateCharacter(partyAnimalsAgent.mainController, actionBuffers);
	}

	void MainController.IIsOwnWeaponChangedCallback.OnIsOwnWeaponChanged(MainController mainController, bool isOwnWeapon)
	{
		if (isOwnWeapon)
		{
			agent.currPhase = agent.PhaseGuideAfterWeaponEquipped();
		}
		else
		{
			agent.currPhase = 0;
		}
	}

	protected override void AddRewardPerAction(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers)
	{
		agent.AddReward(-0.0001f);
		deductedPerActionReward += -0.0001f;
		if (agent.currPhase != 1 && agent.currPhase != 3)
		{
			return;
		}
		if (!shootPhaseStarted && actionBuffers.DiscreteActions[3] > 0)
		{
			shootPhaseStarted = true;
		}
		else if (shootPhaseStarted && actionBuffers.DiscreteActions[3] == 0)
		{
			shootPhaseStarted = false;
			if (Time.fixedTime - lastShootTime > 0.6f)
			{
				lastShootTime = Time.fixedTime;
				agent.AddReward(0.0008f);
				deductedPerActionReward += 0.0008f;
			}
		}
	}
}
