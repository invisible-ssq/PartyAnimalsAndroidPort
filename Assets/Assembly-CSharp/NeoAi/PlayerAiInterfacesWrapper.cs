using NeoAi.BehaviorTree;
using UnityEngine;

namespace NeoAi;

public class PlayerAiInterfacesWrapper : MonoBehaviour
{
	private IPlayerContext m_Context = null;

	private IHostedCtrlPlayer m_Controller = null;

	private INormalizedUtility m_INormalizedUtility = null;

	private IBehaviorGroup m_BehaviorGroup = null;

	public IPlayerContext Context
	{
		get
		{
			if (m_Context == null)
			{
				m_Context = base.transform.parent.GetComponent<PlayerAgent>();
			}
			return m_Context;
		}
	}

	public IHostedCtrlPlayer Controller
	{
		get
		{
			if (m_Controller == null)
			{
				m_Controller = base.transform.parent.GetComponent<HostedAiPlayerAgent>();
			}
			if (m_Controller == null)
			{
				m_Controller = base.transform.parent.GetComponent<HostedCtrlPlayerAgent>();
			}
			return m_Controller;
		}
	}

	public INormalizedUtility UntilityCounter
	{
		get
		{
			if (m_INormalizedUtility == null)
			{
				m_INormalizedUtility = base.transform.parent.GetComponent<PlayerAgent>();
			}
			return m_INormalizedUtility;
		}
	}

	public IBehaviorGroup BehaviorGroup
	{
		get
		{
			if (m_BehaviorGroup == null)
			{
				m_BehaviorGroup = base.transform.parent.GetComponent<HostedAiPlayerAgent>();
			}
			if (m_Controller == null)
			{
				m_Controller = base.transform.parent.GetComponent<HostedCtrlPlayerAgent>();
			}
			return m_BehaviorGroup;
		}
	}
}
