namespace NeoAi.CaptureFlag;

public class CaptureFlagPlayerAiWrapper : PlayerAiInterfacesWrapper
{
	private ICfPlayerContext m_CfContext = null;

	private ICfHostedCtrlPlayer m_CfController = null;

	public ICfPlayerContext CfContext
	{
		get
		{
			if (m_CfContext == null)
			{
				m_CfContext = base.transform.parent.GetComponent<CfHostedAiAgent>();
			}
			if (m_CfContext == null)
			{
				m_CfContext = base.transform.parent.GetComponent<CfHostedCtrlAgent>();
			}
			return m_CfContext;
		}
	}

	public ICfHostedCtrlPlayer CfController
	{
		get
		{
			if (m_CfController == null)
			{
				m_CfController = base.transform.parent.GetComponent<CfHostedAiAgent>();
			}
			return m_CfController;
		}
	}
}
