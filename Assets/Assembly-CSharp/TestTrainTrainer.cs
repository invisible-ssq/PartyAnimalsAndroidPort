using System.Collections;
using Character;
using Unity.MLAgents;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TestTrainTrainer : BaseAgentTrainer, MainController.ICharacterHealthCallbacks
{
	private new enum ResultType
	{
		Draw,
		Team0Win,
		Team1Win
	}

	private const float kDeadReward = 1f;

	public const float kHitReward = 0.05f;

	public const float kFleeReward = 0.0001f;

	public const float kUselessActionReward = 0.0001f;

	private const float kMaxTime = 180f;

	public const float kValidDistance = 3f;

	public const float kAttackDistance = 2.5f;

	public int episodeCount;

	public int timeoutEpisodeCount;

	public int characterAgent0WinEpisodeCount;

	public int characterAgent1WinEpisodeCount;

	private PartyAnimalsAgent m_PartyAnimalsAgent0;

	private PartyAnimalsAgent m_PartyAnimalsAgent1;

	private TestTrainAgent m_TestTrainAgent0;

	private TestTrainAgent m_TestTrainAgent1;

	private float m_CurrentTime;

	private MainController mainController0 { get; set; }

	private MainController mainController1 { get; set; }

	public new static TestTrainTrainer singleton => SingletonMonoBehaviour<BaseAgentTrainer>.m_Singleton as TestTrainTrainer;

	public override PartyAnimalsAgent.AgentType agentType => PartyAnimalsAgent.AgentType.Unknown;

	private void Update()
	{
		if (mainController0 == null || mainController1 == null)
		{
			return;
		}
		m_CurrentTime += Time.deltaTime;
		if (m_CurrentTime >= 180f)
		{
			m_CurrentTime = 0f;
			timeoutEpisodeCount++;
			bool flag = mainController0.healthForDisplay < mainController1.healthForDisplay;
			if (m_TestTrainAgent0 != null)
			{
				m_TestTrainAgent0.AddReward(flag ? (-0.25f) : 0.75f);
			}
			if (m_TestTrainAgent1 != null)
			{
				m_TestTrainAgent1.AddReward(flag ? 0.75f : (-0.25f));
			}
			StartCoroutine(Restart(ResultType.Draw));
		}
		if (!m_IsEpisodeRunning)
		{
			return;
		}
		if (mainController0 != null && !mainController0.GetIsCharacterDead() && mainController0.skinHipPos.y < -10f)
		{
			if (m_TestTrainAgent0 != null)
			{
				m_TestTrainAgent0.AddReward(-1f);
			}
			mainController0.InstantKill();
		}
		if (mainController1 != null && !mainController1.GetIsCharacterDead() && mainController1.skinHipPos.y < -10f)
		{
			if (m_TestTrainAgent1 != null)
			{
				m_TestTrainAgent1.AddReward(-1f);
			}
			mainController1.InstantKill();
		}
	}

	[ContextMenu("PrepareToTrain")]
	public void PrepareToTrain()
	{
		string text = SceneManager.GetActiveScene().name;
		string text2 = text + "-ArtLight";
		string text3 = text + "-Art";
		string text4 = text + "-Audio";
		string text5 = text + "-Ai";
	}

	private void EndEpisode()
	{
		episodeCount++;
		if (m_TestTrainAgent0 != null)
		{
			m_TestTrainAgent0.EndEpisode();
		}
		if (m_TestTrainAgent1 != null)
		{
			m_TestTrainAgent1.EndEpisode();
		}
	}

	private IEnumerator Restart(ResultType resultType)
	{
		if (m_IsEpisodeRunning)
		{
			m_IsEpisodeRunning = false;
			BaseAgentTrainer.ResetMainController(mainController0, spawnCharacterHeight);
			BaseAgentTrainer.ResetMainController(mainController1, spawnCharacterHeight);
			yield return new WaitForSeconds(1f);
			m_IsEpisodeRunning = true;
			Academy.Instance.StatsRecorder.Add("Result/Draw", (resultType == ResultType.Draw) ? 1 : 0);
			Academy.Instance.StatsRecorder.Add("Result/Team0Win", (resultType == ResultType.Team0Win) ? 1 : 0);
			Academy.Instance.StatsRecorder.Add("Result/Team1Win", (resultType == ResultType.Team1Win) ? 1 : 0);
			mainController0.ComeBackToLife();
			mainController1.ComeBackToLife();
			int hitSomeOneCountTotal = 0;
			if (m_TestTrainAgent0 != null)
			{
				hitSomeOneCountTotal += m_TestTrainAgent0.hitSomeOneCount;
			}
			if (m_TestTrainAgent1 != null)
			{
				hitSomeOneCountTotal += m_TestTrainAgent1.hitSomeOneCount;
			}
			int killSomeOneCountTotal = 0;
			if (m_TestTrainAgent0 != null)
			{
				killSomeOneCountTotal += m_TestTrainAgent0.killSomeOneCount;
			}
			if (m_TestTrainAgent1 != null)
			{
				killSomeOneCountTotal += m_TestTrainAgent1.killSomeOneCount;
			}
			float healthAlive = 0f;
			switch (resultType)
			{
			case ResultType.Draw:
				healthAlive = (float)(mainController0.healthForDisplay + mainController1.healthForDisplay) / (mainController0.GetMaxHealth() + mainController1.GetMaxHealth()) / 200f;
				break;
			case ResultType.Team0Win:
				healthAlive = (float)(mainController1.healthForDisplay / 200) / mainController1.GetMaxHealth();
				break;
			case ResultType.Team1Win:
				healthAlive = (float)(mainController0.healthForDisplay / 200) / mainController0.GetMaxHealth();
				break;
			}
			Academy.Instance.StatsRecorder.Add("Goal/hitSomeOneCountTotal", hitSomeOneCountTotal);
			Academy.Instance.StatsRecorder.Add("Goal/killSomeOneCountTotal", killSomeOneCountTotal);
			Academy.Instance.StatsRecorder.Add("Goal/healthAlive", healthAlive);
			EndEpisode();
		}
	}

	public override void CreateCharacterAndAgents()
	{
		base.CreateCharacterAndAgents();
		mainController0 = SpawnCharacter(0);
		mainController1 = SpawnCharacter(1);
		if (base.isTrainingMode)
		{
			m_PartyAnimalsAgent0 = BaseAgentTrainer.SpawnAgent(agentPrefab);
			m_PartyAnimalsAgent0.mainController = mainController0;
			m_PartyAnimalsAgent0.baseAgentTrainer = this;
			BehaviorParameters component = m_PartyAnimalsAgent0.GetComponent<BehaviorParameters>();
			component.Model = null;
			component.BehaviorType = BehaviorType.Default;
			TestTrainAgent component2 = m_PartyAnimalsAgent0.GetComponent<TestTrainAgent>();
			component2.selfMainController = mainController0;
			component2.otherMainController = mainController1;
		}
		m_PartyAnimalsAgent1 = BaseAgentTrainer.SpawnAgent(agentPrefab);
		m_PartyAnimalsAgent1.mainController = mainController1;
		m_PartyAnimalsAgent1.baseAgentTrainer = this;
		if (base.isTrainingMode)
		{
			BehaviorParameters component3 = m_PartyAnimalsAgent1.GetComponent<BehaviorParameters>();
			component3.Model = null;
			component3.BehaviorType = BehaviorType.Default;
		}
		else
		{
			BehaviorParameters component4 = m_PartyAnimalsAgent1.GetComponent<BehaviorParameters>();
			component4.Model = resultModel;
			component4.BehaviorType = BehaviorType.InferenceOnly;
		}
		TestTrainAgent component5 = m_PartyAnimalsAgent1.GetComponent<TestTrainAgent>();
		component5.selfMainController = mainController1;
		component5.otherMainController = mainController0;
		AgentsCreateDone();
	}

	protected override void AgentsCreateDone()
	{
		base.AgentsCreateDone();
		if (m_PartyAnimalsAgent0 != null)
		{
			BehaviorParameters component = m_PartyAnimalsAgent0.GetComponent<BehaviorParameters>();
			if (component != null)
			{
				component.TeamId = mainController0.teamIndex - 1;
			}
			m_TestTrainAgent0 = m_PartyAnimalsAgent0.GetComponent<TestTrainAgent>();
			mainController0.SetMaxHealth(0.5f);
			mainController0.SetHealthRecoverSpeed(0f);
			mainController0.AddPlayerCallbacks(this);
		}
		if (mainController1 != null)
		{
			BehaviorParameters component2 = m_PartyAnimalsAgent1.GetComponent<BehaviorParameters>();
			if (component2 != null)
			{
				component2.TeamId = mainController1.teamIndex - 1;
			}
			m_TestTrainAgent1 = m_PartyAnimalsAgent1.GetComponent<TestTrainAgent>();
			mainController1.SetMaxHealth(0.5f);
			mainController1.SetHealthRecoverSpeed(0f);
			mainController1.AddPlayerCallbacks(this);
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		if (!m_IsEpisodeRunning)
		{
			return;
		}
		if (mainController == mainController0)
		{
			if (m_TestTrainAgent1 != null)
			{
				m_TestTrainAgent1.AddReward(1f);
			}
			StartCoroutine(Restart(ResultType.Team1Win));
		}
		else if (mainController == mainController1)
		{
			if (m_TestTrainAgent0 != null)
			{
				m_TestTrainAgent0.AddReward(1f);
			}
			StartCoroutine(Restart(ResultType.Team0Win));
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
	}
}
