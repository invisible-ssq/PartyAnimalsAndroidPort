namespace Recreate.Scripts.Network.Account;

public class RemoveAchievementResult
{
	public enum ResultCode
	{
		Success,
		Error,
		AlreadyRemoved,
		Invalid
	}

	public ResultCode code = ResultCode.Error;
}
