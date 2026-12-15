using BehaviorDesigner.Runtime;
using NeoAi.CaptureFlag;
using UnityEngine;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

public class CaptureFlagSequence : NeoSequence
{
	[Tooltip("The context of the agent")]
	public SharedGameObject PlayerInterfacesWrapper;

	private ICfPlayerContext m_ICfPlayerContext = null;

	private ICfHostedCtrlPlayer m_ICfPlayerCtrl;

	private ICfSceneContext m_ICfSceneContext;

	protected ICfPlayerContext curCfPlayerContext
	{
		get
		{
			if (m_ICfPlayerContext == null && PlayerInterfacesWrapper.Value != null)
			{
				m_ICfPlayerContext = PlayerInterfacesWrapper.Value.GetComponent<CaptureFlagPlayerAiWrapper>().CfContext;
			}
			return m_ICfPlayerContext;
		}
	}

	protected ICfHostedCtrlPlayer curCfPlayerCtrl
	{
		get
		{
			if (m_ICfPlayerCtrl == null && PlayerInterfacesWrapper.Value != null)
			{
				m_ICfPlayerCtrl = PlayerInterfacesWrapper.Value.GetComponent<CaptureFlagPlayerAiWrapper>().CfController;
			}
			return m_ICfPlayerCtrl;
		}
	}

	protected ICfSceneContext curCfSceneContext
	{
		get
		{
			if (m_ICfSceneContext == null && PlayerInterfacesWrapper.Value != null)
			{
				m_ICfSceneContext = PlayerInterfacesWrapper.Value.GetComponent<CaptureFlagSceneContextWrapper>().CfContext;
			}
			return m_ICfSceneContext;
		}
	}

	protected ICfBaseCampContext curBaseCampContext
	{
		get
		{
			if (curCfPlayerContext != null)
			{
				return curCfPlayerContext.GetMyCampContext();
			}
			return null;
		}
	}

	public override float GetUtility()
	{
		float num = -1f;
		for (int i = 0; i < children.Count; i++)
		{
			float utility = children[i].GetUtility();
			if (utility > num)
			{
				num = utility;
			}
		}
		return num;
	}
}
