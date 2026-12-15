using Rewired.Dev;

namespace RewiredConsts;

public static class Player
{
	[PlayerIdFieldInfo(friendlyName = "System")]
	public const int System = 9999999;

	[PlayerIdFieldInfo(friendlyName = "FirstPlayer")]
	public const int FirstPlayer = 0;

	[PlayerIdFieldInfo(friendlyName = "SecondPlayer")]
	public const int SecondPlayer = 1;

	[PlayerIdFieldInfo(friendlyName = "ThirdPlayer")]
	public const int ThirdPlayer = 2;

	[PlayerIdFieldInfo(friendlyName = "FourthPlayer")]
	public const int FourthPlayer = 3;
}
