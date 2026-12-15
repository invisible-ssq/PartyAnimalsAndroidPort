namespace NeoAi;

public interface IBehaviorGroup
{
	void AddToGroup(IPlayerContext context);

	void LeaveGroup(IPlayerContext context);
}
