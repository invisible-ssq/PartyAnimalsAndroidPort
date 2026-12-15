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

public sealed class ShortRangeWeaponAgentTrainer : BaseAgentTrainer, MainController.IIsOwnWeaponChangedCallback
{
	private const float kSelfDeadReward = -1f;

	private const float kEnemyDeadReward = 1f;

	private const float kMinDistance = 1f;

	private const float kSpawnWeaponHeight = 1f;

	public GameObject weaponPrefab;

	private bool isResettingState;

	private Weapon weapon;

	private Rigidbody[] m_AllWeaponRigidbodys;

	private readonly HitEnemyUtil m_HitEnemyUtil = new HitEnemyUtil();

	private readonly CharacterDeadUtil m_SelfDeadUtil = new CharacterDeadUtil();

	private readonly CharacterDeadUtil m_EnemyDeadUtil = new CharacterDeadUtil();

	public ShortRangeWeaponAgent shortRangeWeaponAgent { get; set; }

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.ShortRangeWeapon;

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
		mainController.physicCharacterController.Grab = actionBuffers.DiscreteActions[3] > 0;
		mainController.physicCharacterController.Punch = actionBuffers.DiscreteActions[4] > 0;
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
		if (!isResettingState)
		{
			shortRangeWeaponAgent.AddReward(-1f);
			EndEpisode(ResultType.Failed);
		}
	}

	private void OnEnemyDead(MainController maincontroller)
	{
		if (!isResettingState)
		{
			EndEpisode(ResultType.Succeed);
		}
	}

	private Weapon SpawnWeapon()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(weaponPrefab, Vector3.up, quaternion.identity);
		return gameObject.GetComponent<Weapon>();
	}

	private void OnHitSomeoneImpl(PhysicCharacterController attackerPcc, PhysicCharacterController victimPcc, AttackType attackType, float dizzydamage, float healthdamage)
	{
		if (attackType == AttackType.Weapon)
		{
			MainController component = victimPcc.GetComponent<MainController>();
			if (component == shortRangeWeaponAgent.mainControllerDes)
			{
				shortRangeWeaponAgent.AddReward(1f);
				EndEpisode(ResultType.Succeed);
			}
		}
	}

	public void EndEpisode(ResultType resultType)
	{
		Academy.Instance.StatsRecorder.Add("Result/Succeed", (resultType == ResultType.Succeed) ? 1 : 0);
		Academy.Instance.StatsRecorder.Add("Result/Failed", (resultType == ResultType.Failed) ? 1 : 0);
		shortRangeWeaponAgent.EndEpisode();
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
		if (!isResettingState && !(shortRangeWeaponAgent == null))
		{
			isResettingState = true;
			yield return new WaitForFixedUpdate();
			shortRangeWeaponAgent.mainControllerDes.ForceUngrabAll();
			shortRangeWeaponAgent.mainController.ForceUngrabAll();
			Rigidbody[] allWeaponRigidbodys = m_AllWeaponRigidbodys;
			foreach (Rigidbody rigidbody2 in allWeaponRigidbodys)
			{
				rigidbody2.isKinematic = true;
			}
			yield return new WaitForFixedUpdate();
			Vector2 offsetSelfToEnemyXZ = Vector2.zero;
			Vector2 offsetSelfToWeaponXZ = Vector2.zero;
			Vector2 offsetEnemyToWeaponXZ = Vector2.zero;
			ResetCharactersAndWeaponPos(shortRangeWeaponAgent.mainController, shortRangeWeaponAgent.mainControllerDes, ref offsetSelfToEnemyXZ, ref offsetSelfToWeaponXZ, ref offsetEnemyToWeaponXZ);
			shortRangeWeaponAgent.closeToWeaponUtil.Init(offsetSelfToWeaponXZ.magnitude);
			shortRangeWeaponAgent.closeToEnemyUtil.Deinit();
			yield return new WaitForFixedUpdate();
			Rigidbody[] allWeaponRigidbodys2 = m_AllWeaponRigidbodys;
			foreach (Rigidbody rigidbody in allWeaponRigidbodys2)
			{
				rigidbody.isKinematic = false;
			}
			shortRangeWeaponAgent.mainControllerDes.ComeBackToLife();
			shortRangeWeaponAgent.mainController.ComeBackToLife();
			isResettingState = false;
		}
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		StartCoroutine(OnEpisodeBeginAsync());
	}

	private void ManipulateCharacter(MainController mainController, ActionBuffers actionBuffers)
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
		shortRangeWeaponAgent = partyAnimalsAgent as ShortRangeWeaponAgent;
		shortRangeWeaponAgent.weapon = weapon;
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
		shortRangeWeaponAgent.mainController.AddIsOwnWeaponChangedCallback(this);
		m_HitEnemyUtil.selfMainController = shortRangeWeaponAgent.mainController;
		m_HitEnemyUtil.AddCallback();
		HitEnemyUtil hitEnemyUtil = m_HitEnemyUtil;
		hitEnemyUtil.onHitSomeoneDelegate = (HitEnemyUtil.OnHitSomeoneDelegate)Delegate.Combine(hitEnemyUtil.onHitSomeoneDelegate, new HitEnemyUtil.OnHitSomeoneDelegate(OnHitSomeoneImpl));
		m_SelfDeadUtil.selfMainController = shortRangeWeaponAgent.mainController;
		m_SelfDeadUtil.AddCallback();
		CharacterDeadUtil selfDeadUtil = m_SelfDeadUtil;
		selfDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(selfDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnSelfDead));
		m_EnemyDeadUtil.selfMainController = shortRangeWeaponAgent.mainControllerDes;
		m_EnemyDeadUtil.AddCallback();
		CharacterDeadUtil enemyDeadUtil = m_EnemyDeadUtil;
		enemyDeadUtil.onCharacterDeadDelegate = (CharacterDeadUtil.OnCharacterDeadDelegate)Delegate.Combine(enemyDeadUtil.onCharacterDeadDelegate, new CharacterDeadUtil.OnCharacterDeadDelegate(OnEnemyDead));
		shortRangeWeaponAgent.EndEpisode();
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		ManipulateCharacter(partyAnimalsAgent.mainController, actionBuffers);
	}

	void MainController.IIsOwnWeaponChangedCallback.OnIsOwnWeaponChanged(MainController mainController, bool isOwnWeapon)
	{
		if (isOwnWeapon && !shortRangeWeaponAgent.hasEquipedWeapon)
		{
			Vector3 vector = shortRangeWeaponAgent.mainControllerDes.rigidbodyHipTransform.position - shortRangeWeaponAgent.mainController.rigidbodyHipTransform.position;
			Vector2 vector2 = new Vector2(vector.x, vector.z);
			shortRangeWeaponAgent.closeToEnemyUtil.Init(vector2.magnitude);
			shortRangeWeaponAgent.hasEquipedWeapon = true;
		}
		shortRangeWeaponAgent.isEquipedWeapon = isOwnWeapon;
	}
}
