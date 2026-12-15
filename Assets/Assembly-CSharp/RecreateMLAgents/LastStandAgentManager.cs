using System.Collections.Generic;
using System.Linq;
using AssetBundles;
using Character;
using Unity.Barracuda;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RecreateMLAgents;

public class LastStandAgentManager : BaseAgentTrainerLocalGame, MainController.ICharacterHealthCallbacks, PhysicCharacterController.IHitSomeoneCallback
{
	private List<LastStandCompeteAgent> m_LastStandAgentList = new List<LastStandCompeteAgent>();

	private Dictionary<MainController, ZoneResult> m_AllCharactersInDeadZone = new Dictionary<MainController, ZoneResult>();

	private Dictionary<MainController, ZoneResult> m_AllCharactersInDangerZone = new Dictionary<MainController, ZoneResult>();

	private List<MainController> m_AllCharactersInSafeZone = new List<MainController>();

	private GameObject[] m_AllSafeZones;

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.Unknown;

	private void Update()
	{
		m_AllCharactersInDeadZone.Clear();
		m_AllCharactersInDangerZone.Clear();
		m_AllCharactersInSafeZone.Clear();
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			ZoneResult zoneResult = GetZoneResult("DeadZone", mainController.rigidbodyHipTransform.position);
			ZoneResult zoneResult2 = GetZoneResult("MiddleDangerZone", mainController.rigidbodyHipTransform.position);
			if (zoneResult.isInZone)
			{
				m_AllCharactersInDeadZone.Add(mainController, zoneResult);
			}
			else if (zoneResult2.isInZone)
			{
				m_AllCharactersInDangerZone.Add(mainController, zoneResult2);
			}
			else
			{
				m_AllCharactersInSafeZone.Add(mainController);
			}
		}
		for (int j = 0; j < m_LastStandAgentList.Count; j++)
		{
			LastStandCompeteAgent lastStandCompeteAgent = m_LastStandAgentList[j];
			MainController mainControllerDes = lastStandCompeteAgent.mainControllerDes;
			if (!(mainControllerDes == null) && !m_AllCharactersInDeadZone.ContainsKey(mainControllerDes) && !m_AllCharactersInDangerZone.ContainsKey(mainControllerDes))
			{
				continue;
			}
			lastStandCompeteAgent.mainControllerDes = null;
			if (m_AllCharactersInSafeZone.Count > 0)
			{
				for (int k = 0; k < m_AllCharactersInSafeZone.Count; k++)
				{
					MainController mainController2 = m_AllCharactersInSafeZone[k];
					if (mainController2 != lastStandCompeteAgent.mainController)
					{
						lastStandCompeteAgent.mainControllerDes = mainController2;
					}
				}
			}
			lastStandCompeteAgent.headbuttAgent.mainControllerDes = lastStandCompeteAgent.mainControllerDes;
			lastStandCompeteAgent.punchAgent.mainControllerDes = lastStandCompeteAgent.mainControllerDes;
			lastStandCompeteAgent.kickAgent.mainControllerDes = lastStandCompeteAgent.mainControllerDes;
			lastStandCompeteAgent.grabAgent.mainControllerDes = lastStandCompeteAgent.mainControllerDes;
		}
		if (m_AllSafeZones == null || m_AllSafeZones.Length == 0)
		{
			m_AllSafeZones = GameObject.FindGameObjectsWithTag("SafeZone");
		}
	}

	private void OnGUI()
	{
		GUILayout.BeginVertical();
		GUI.color = Color.red;
		foreach (LastStandCompeteAgent lastStandAgent in m_LastStandAgentList)
		{
			string playerName = lastStandAgent.mainController.playerName;
			playerName += "---";
			playerName += lastStandAgent.actionType.ToString().PadRight(7, '-');
			if (lastStandAgent.mainControllerDes == null)
			{
				playerName += "---";
				playerName += "null";
			}
			else
			{
				playerName += "---";
				playerName += lastStandAgent.mainControllerDes.playerName;
			}
			playerName += "---";
			playerName += m_AllCharactersInDeadZone.ContainsKey(lastStandAgent.mainController);
			playerName += "---";
			playerName += m_AllCharactersInDangerZone.ContainsKey(lastStandAgent.mainController);
			GUILayout.Label(playerName);
		}
		GUILayout.EndVertical();
	}

	private PartyAnimalsAgent CreateItemAgent(string currentSceneName, string agentName, MainController self, MainController enemy)
	{
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainerLocalGame.SpawnAgent(agentName);
		partyAnimalsAgent.mainController = self;
		partyAnimalsAgent.mainControllerDes = enemy;
		partyAnimalsAgent.baseAgentTrainer = this;
		partyAnimalsAgent.MaxStep = 0;
		BehaviorParameters component = partyAnimalsAgent.GetComponent<BehaviorParameters>();
		component.Model = AssetBundleManager.LoadAssetFromFile<NNModel>("nnmodel", $"{currentSceneName}{partyAnimalsAgent.agentType}");
		component.BehaviorType = BehaviorType.InferenceOnly;
		return partyAnimalsAgent;
	}

	protected override void CreateAgents()
	{
		base.CreateAgents();
		string text = SceneManager.GetActiveScene().name;
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			if (mainController.clientId == "AiClientId")
			{
				mainController.physicCharacterController.AddHitSomeoneCallBack(this);
				PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainerLocalGame.SpawnAgent("LastStandCompeteAgent");
				partyAnimalsAgent.mainController = mainController;
				List<MainController> list = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Where((MainController controller) => controller != mainController).ToList();
				int index = Random.Range(0, list.Count);
				partyAnimalsAgent.mainControllerDes = list[index];
				partyAnimalsAgent.baseAgentTrainer = this;
				BehaviorParameters component = partyAnimalsAgent.GetComponent<BehaviorParameters>();
				component.Model = AssetBundleManager.LoadAssetFromFile<NNModel>("nnmodel", $"{text}{partyAnimalsAgent.agentType}");
				component.BehaviorType = BehaviorType.InferenceOnly;
				LastStandCompeteAgent lastStandCompeteAgent = partyAnimalsAgent as LastStandCompeteAgent;
				m_LastStandAgentList.Add(lastStandCompeteAgent);
				lastStandCompeteAgent.headbuttAgent = CreateItemAgent(text, "HeadbuttAgent", partyAnimalsAgent.mainController, partyAnimalsAgent.mainControllerDes) as HeadbuttAgent;
				lastStandCompeteAgent.punchAgent = CreateItemAgent(text, "PunchAgent", partyAnimalsAgent.mainController, partyAnimalsAgent.mainControllerDes) as PunchAgent;
				lastStandCompeteAgent.kickAgent = CreateItemAgent(text, "KickAgent", partyAnimalsAgent.mainController, partyAnimalsAgent.mainControllerDes) as KickAgent;
				lastStandCompeteAgent.grabAgent = CreateItemAgent(text, "GrabAgent", partyAnimalsAgent.mainController, partyAnimalsAgent.mainControllerDes) as GrabAgent;
				lastStandCompeteAgent.gotoSafeZoneAgent = CreateItemAgent(text, "GotoPosAgent", partyAnimalsAgent.mainController, partyAnimalsAgent.mainControllerDes) as GotoPosAgent;
				lastStandCompeteAgent.headbuttAgent.enabled = false;
				lastStandCompeteAgent.punchAgent.enabled = false;
				lastStandCompeteAgent.kickAgent.enabled = false;
				lastStandCompeteAgent.grabAgent.enabled = false;
				lastStandCompeteAgent.gotoSafeZoneAgent.enabled = false;
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.Punch;
				partyAnimalsAgent.mainControllerDes.AddPlayerCallbacks(this);
			}
		}
	}

	protected override void OnRoundBegin()
	{
		base.OnRoundBegin();
		foreach (LastStandCompeteAgent lastStandAgent in m_LastStandAgentList)
		{
			List<MainController> list = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Where((MainController controller) => controller != lastStandAgent.mainController).ToList();
			int index = Random.Range(0, list.Count);
			lastStandAgent.mainControllerDes = list[index];
			lastStandAgent.headbuttAgent.mainControllerDes = lastStandAgent.mainControllerDes;
			lastStandAgent.punchAgent.mainControllerDes = lastStandAgent.mainControllerDes;
			lastStandAgent.kickAgent.mainControllerDes = lastStandAgent.mainControllerDes;
			lastStandAgent.grabAgent.mainControllerDes = lastStandAgent.mainControllerDes;
		}
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		switch (agentType)
		{
		case PartyAnimalsAgent.AgentType.LastStandCompete:
		{
			LastStandCompeteAgent lastStandCompeteAgent = partyAnimalsAgent as LastStandCompeteAgent;
			float num = 0f;
			if (partyAnimalsAgent.mainControllerDes == null)
			{
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.GotoSafeZone;
				break;
			}
			num = Vector3.Distance(partyAnimalsAgent.mainController.rigidbodyHipTransform.position, partyAnimalsAgent.mainControllerDes.rigidbodyHipTransform.position);
			partyAnimalsAgent.AddReward(-0.1f);
			if (partyAnimalsAgent.mainControllerDes != null && !partyAnimalsAgent.mainControllerDes.characterStates.isConscious)
			{
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.Grab;
				break;
			}
			switch (actionBuffers.DiscreteActions[0])
			{
			case 1:
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.Headbutt;
				lastStandCompeteAgent.headbuttAgent.closeToEnemyUtil.Init(num);
				break;
			case 2:
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.Punch;
				lastStandCompeteAgent.punchAgent.closeToEnemyUtil.Init(num);
				break;
			case 3:
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.Kick;
				lastStandCompeteAgent.kickAgent.closeToEnemyUtil.Init(num);
				break;
			case 4:
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.Grab;
				lastStandCompeteAgent.grabAgent.closeToEnemyUtil.Init(num);
				lastStandCompeteAgent.grabAgent.enemyToDeadZoneUtil.Deinit();
				break;
			case 0:
			case 5:
				lastStandCompeteAgent.actionType = LastStandTrainer.ActionType.GotoSafeZone;
				if (m_AllSafeZones != null && m_AllSafeZones.Length != 0)
				{
					int num2 = Random.Range(0, m_AllSafeZones.Length);
					GameObject gameObject = m_AllSafeZones[num2];
					Vector3 position = gameObject.transform.position;
					lastStandCompeteAgent.gotoSafeZoneAgent.desPos = position;
					num = Vector3.Distance(lastStandCompeteAgent.gotoSafeZoneAgent.mainController.rigidbodyHipTransform.position, position);
					lastStandCompeteAgent.gotoSafeZoneAgent.closeToPosUtil.Init(num);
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
		foreach (LastStandCompeteAgent lastStandAgent in m_LastStandAgentList)
		{
			if (lastStandAgent.mainControllerDes == mainController)
			{
				List<MainController> list = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Where((MainController controller) => !controller.GetIsCharacterDead() && controller != lastStandAgent.mainController).ToList();
				if (list.Count > 0)
				{
					lastStandAgent.mainControllerDes = list[Random.Range(0, list.Count)];
					lastStandAgent.headbuttAgent.mainControllerDes = lastStandAgent.mainControllerDes;
					lastStandAgent.punchAgent.mainControllerDes = lastStandAgent.mainControllerDes;
					lastStandAgent.kickAgent.mainControllerDes = lastStandAgent.mainControllerDes;
					lastStandAgent.grabAgent.mainControllerDes = lastStandAgent.mainControllerDes;
				}
				else
				{
					lastStandAgent.headbuttAgent.mainControllerDes = null;
					lastStandAgent.punchAgent.mainControllerDes = null;
					lastStandAgent.kickAgent.mainControllerDes = null;
					lastStandAgent.grabAgent.mainControllerDes = null;
				}
			}
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
	}

	void PhysicCharacterController.IHitSomeoneCallback.OnHitSomeone(PhysicCharacterController attackerPcc, PhysicCharacterController victimPcc, AttackType attackType, float dizzyDamage, float healthDamage)
	{
		for (int i = 0; i < m_LastStandAgentList.Count; i++)
		{
			LastStandCompeteAgent lastStandCompeteAgent = m_LastStandAgentList[i];
			if (lastStandCompeteAgent.mainController.physicCharacterController == victimPcc && (lastStandCompeteAgent.mainControllerDes == null || lastStandCompeteAgent.mainControllerDes.physicCharacterController != attackerPcc))
			{
				lastStandCompeteAgent.mainControllerDes = attackerPcc.GetComponent<MainController>();
			}
		}
	}
}
