using System.Collections;
using NeoAi;
using NeoAi.CaptureFlag;
using UnityEngine;

public class DelayActive : MonoBehaviour
{
	public GameObject prepareAwakeGameObj;

	public int teamId = 0;

	public float delayActiveTime = 2f;

	public int Id = 0;

	public AnimationCurve curveTemp;

	public Camera followCamera = null;

	public PlayerAgent agent = null;

	public Vector3 offset;

	public bool forbidShake = false;

	public AiMainFacade.AiCtrlType CtrlType;

	protected AiMainFacade m_Facade = null;

	protected bool m_Init = false;

	private void Awake()
	{
	}

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(delayActiveTime);
		prepareAwakeGameObj.SetActive(value: true);
	}

	private void afterAiModuleAwaked(PlayerAgent agent)
	{
		lock (prepareAwakeGameObj)
		{
			agent.GetDesc().TeamId = teamId;
		}
	}

	private void Update()
	{
		m_Facade = prepareAwakeGameObj.GetComponentInChildren<AiMainFacade>();
		if (m_Facade == null)
		{
			return;
		}
		agent = m_Facade.Agent;
		agent.GetDesc().Id = new AgentId(Id);
		agent.GetDesc().TeamId = teamId;
		agent.Difficulty = Difficulty.Hard;
		if (followCamera != null && agent != null)
		{
			Vector3 position = agent.GetPosition() + offset;
			if (forbidShake && followCamera.transform.position.y < position.y)
			{
				followCamera.transform.position = position;
			}
			else if (!forbidShake)
			{
				followCamera.transform.position = position;
			}
		}
		if (agent is CfHostedAiAgent)
		{
			CfHostedAiAgent cfHostedAiAgent = agent as CfHostedAiAgent;
			cfHostedAiAgent.SetProfession(Profession.Gatekeeper);
		}
	}
}
