namespace NeoAi;

public class AiPlayerDescriptor : PlayerDescriptor
{
	protected NavPathDescriptor m_NavPathDesc;

	public NavPathDescriptor NavPathDesc => m_NavPathDesc;

	public AiPlayerDescriptor(AgentId id)
	{
		base.Id = id;
		m_NavPathDesc = new NavPathDescriptor();
	}

	public AiPlayerDescriptor()
	{
	}
}
