namespace Recreate.Scripts.Network.Utilities;

public class AwsLambdaResponseErrorChecker
{
	public static bool HasNoError(string code)
	{
		return code == "0" || code == "10";
	}

	public static bool IsInQueue(string code)
	{
		return code == "10";
	}

	public static bool HasError(string code)
	{
		return code != "0" && code != "10";
	}

	public static bool IsInvalidVersionError(string code)
	{
		return code == "110";
	}

	public static bool IsCreateGameSessionTooFrequentlyError(string code)
	{
		return code == "108";
	}

	public static bool IsPlayerSessionAlreadyExistsError(string code)
	{
		return code == "106";
	}

	public static bool IsJwtExpiredError(string code)
	{
		return code == "100";
	}

	public static bool IsGameSessionFullError(string code)
	{
		return code == "139";
	}

	public static bool IsWrongRoomError(string code)
	{
		return code == "140";
	}

	public static bool IsMatchmakingIsProcessingError(string code)
	{
		return code == "113";
	}
}
