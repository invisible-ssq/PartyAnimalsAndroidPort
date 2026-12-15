namespace NeoAi;

public class DeadMatchPlayerAiWrapper : PlayerAiInterfacesWrapper
{
	private IDeadMatchDispositionContext m_DispositionContext = null;

	public IDeadMatchDispositionContext DispositionContext
	{
		get
		{
			if (m_DispositionContext == null)
			{
				m_DispositionContext = base.transform.parent.GetComponent<IDeadMatchDispositionContext>();
			}
			return m_DispositionContext;
		}
	}
}
