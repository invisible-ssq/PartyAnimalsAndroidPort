namespace NeoAi;

public class ControlledPlayerDescriptor : PlayerDescriptor
{
	public ControlledPlayerDescriptor(AgentId id)
	{
		base.Id = id;
	}

	public ControlledPlayerDescriptor()
	{
	}
}
