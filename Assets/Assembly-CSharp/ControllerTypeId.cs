using Rewired;

public struct ControllerTypeId
{
	public ControllerType type;

	public int id;

	public ControllerTypeId(ControllerType type, int id)
	{
		this.type = type;
		this.id = id;
	}
}
