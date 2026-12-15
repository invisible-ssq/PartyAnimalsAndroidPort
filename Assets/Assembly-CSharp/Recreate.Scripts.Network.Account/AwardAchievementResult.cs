namespace Recreate.Scripts.Network.Account;

public class AwardAchievementResult
{
	public enum ResultCode
	{
		Success,
		Error,
		AlreadyHas,
		Invalid
	}

	public ResultCode code = ResultCode.Error;
}
