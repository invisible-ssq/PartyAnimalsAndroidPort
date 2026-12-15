#define UNITY_ASSERTIONS
using System.Collections;
using System.Collections.Generic;
using Character;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Demonstrations;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Assertions;

namespace RecreateMLAgents;

public sealed class GotoPosAgentTrainer : BaseAgentTrainer, MainController.ICharacterHealthCallbacks
{
	public Transform initPosTranRoot;

	public Transform desPosTranRoot;

	private List<Transform> m_AllInitPosTrans = new List<Transform>();

	public List<Transform> allDesPosTrans = new List<Transform>();

	private bool m_IsResettingState;

	public int currentDesIndex { get; set; }

	public float currentStepTime { get; set; }

	private Transform desPosTrans { get; set; }

	public GotoPosAgent gotoPosAgent { get; private set; }

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.GotoPos;

	protected override float m_RewardPerAction => -0.0001f;

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < initPosTranRoot.childCount; i++)
		{
			Transform child = initPosTranRoot.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				m_AllInitPosTrans.Add(child);
			}
		}
		for (int j = 0; j < desPosTranRoot.childCount; j++)
		{
			Transform child2 = desPosTranRoot.GetChild(j);
			if (child2.gameObject.activeSelf)
			{
				allDesPosTrans.Add(desPosTranRoot.GetChild(j));
			}
		}
	}

	public static void ManipulateCharacterImpl(MainController mainController, ActionBuffers actionBuffers)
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
		mainController.physicCharacterController.Jump = mainController.physicCharacterController.Grab || actionBuffers.DiscreteActions[4] > 0;
	}

	private void FixedUpdate()
	{
		if (gotoPosAgent == null)
		{
			return;
		}
		if (desPosTrans != null)
		{
			float num = Vector3.Distance(gotoPosAgent.mainController.rigidbodyHipTransform.position, desPosTrans.position);
			if (num < 1f)
			{
				currentStepTime = 0f;
				currentDesIndex++;
				Academy.Instance.StatsRecorder.Add("Result/Succeed", currentDesIndex);
				if (currentDesIndex >= allDesPosTrans.Count)
				{
					gotoPosAgent.EndEpisode();
				}
				else
				{
					desPosTrans = allDesPosTrans[currentDesIndex];
					gotoPosAgent.desPos = desPosTrans.position;
					for (int i = 0; i < allDesPosTrans.Count; i++)
					{
						Transform transform = allDesPosTrans[i];
						transform.gameObject.SetActive(i == currentDesIndex);
					}
					float distance = Vector3.Distance(gotoPosAgent.mainController.rigidbodyHipTransform.position, desPosTrans.position);
					gotoPosAgent.closeToPosUtil.Init(distance);
				}
			}
		}
		currentStepTime += Time.fixedDeltaTime;
		if (currentStepTime >= 180f)
		{
			gotoPosAgent.EndEpisode();
		}
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		StartCoroutine(OnEpisodeBeginAsync());
	}

	private IEnumerator OnEpisodeBeginAsync()
	{
		if (!m_IsResettingState)
		{
			m_IsResettingState = true;
			Transform initTrans = m_AllInitPosTrans[0];
			gotoPosAgent.mainController.ResetPosition(initTrans.position);
			gotoPosAgent.mainController.ResetCharacterPose(Vector3.forward, Vector3.up);
			currentStepTime = 0f;
			currentDesIndex = 0;
			desPosTrans = allDesPosTrans[currentDesIndex];
			gotoPosAgent.desPos = desPosTrans.position;
			for (int index = 0; index < allDesPosTrans.Count; index++)
			{
				Transform trans = allDesPosTrans[index];
				trans.gameObject.SetActive(index == currentDesIndex);
			}
			float distance = Vector3.Distance(gotoPosAgent.mainController.rigidbodyHipTransform.position, desPosTrans.position);
			gotoPosAgent.closeToPosUtil.Init(distance);
			yield return new WaitForFixedUpdate();
			gotoPosAgent.mainController.ComeBackToLife();
			m_IsResettingState = false;
		}
	}

	private void ManipulateCharacter(MainController mainController, ActionBuffers actionBuffers)
	{
		ManipulateCharacterImpl(mainController, actionBuffers);
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		MainController mainController = SpawnCharacter(0);
		int index = Random.Range(0, m_AllInitPosTrans.Count);
		Transform transform = m_AllInitPosTrans[index];
		mainController.ResetPosition(transform.position);
		mainController.ResetCharacterPose(Vector3.forward, Vector3.up);
		mainController.AddPlayerCallbacks(this);
		PartyAnimalsAgent partyAnimalsAgent = BaseAgentTrainer.SpawnAgent(agentPrefab);
		partyAnimalsAgent.mainController = mainController;
		partyAnimalsAgent.baseAgentTrainer = this;
		gotoPosAgent = partyAnimalsAgent as GotoPosAgent;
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
		gotoPosAgent.EndEpisode();
	}

	public override void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		base.OnActionReceived(partyAnimalsAgent, actionBuffers, agentType);
		ManipulateCharacter(partyAnimalsAgent.mainController, actionBuffers);
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		gotoPosAgent.EndEpisode();
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
	}
}
