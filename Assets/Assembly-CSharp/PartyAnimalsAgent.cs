using Character;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;

public class PartyAnimalsAgent : Agent
{
	public enum AgentType
	{
		Unknown,
		MoveTo,
		Chase,
		Headbutt,
		Punch,
		Kick,
		KickCompete,
		Grab,
		ShortRangeWeapon,
		GotoPos,
		AwayFromPoison,
		LastStand,
		LastStandCompete,
		PunchPose,
		HurtEachOther,
		HeavyPunchPose,
		LongRangeWeapon
	}

	private MainController m_MainController;

	private MainController m_MainControllerDes;

	public virtual AgentType agentType => AgentType.Unknown;

	public BaseAgentTrainer baseAgentTrainer { get; set; }

	public MainController mainController
	{
		get
		{
			return m_MainController;
		}
		set
		{
			if (m_MainController != value)
			{
				m_MainController = value;
				if (m_MainController != null)
				{
					m_MainController.isTrainingAgent = true;
				}
			}
		}
	}

	public MainController mainControllerDes
	{
		get
		{
			return m_MainControllerDes;
		}
		set
		{
			if (m_MainControllerDes != value)
			{
				m_MainControllerDes = value;
			}
		}
	}

	protected virtual void Awake()
	{
		DecisionRequester decisionRequester = base.gameObject.AddComponent<DecisionRequester>();
		if (agentType == AgentType.LastStand || agentType == AgentType.LastStandCompete)
		{
			decisionRequester.DecisionPeriod = 150;
			decisionRequester.TakeActionsBetweenDecisions = false;
		}
		else if (agentType == AgentType.GotoPos)
		{
			decisionRequester.DecisionPeriod = 25;
		}
	}

	public override void OnEpisodeBegin()
	{
		base.OnEpisodeBegin();
		if (baseAgentTrainer != null && agentType == baseAgentTrainer.agentType)
		{
			baseAgentTrainer.OnEpisodeBegin();
		}
	}

	public override void OnActionReceived(ActionBuffers actionBuffers)
	{
		baseAgentTrainer.OnActionReceived(this, actionBuffers, agentType);
	}
}
