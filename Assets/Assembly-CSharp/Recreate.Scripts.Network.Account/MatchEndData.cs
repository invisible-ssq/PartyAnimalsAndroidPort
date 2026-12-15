using System.Text;

namespace Recreate.Scripts.Network.Account;

public class MatchEndData
{
	public enum GameType
	{
		QuickMatch,
		OnlineMatch,
		LocalGame
	}

	public string playerId = "";

	public GameType gameType;

	public long battleTime = 0L;

	public int killCount = 0;

	public int assistCount = 0;

	public int deathCount = 0;

	public bool win = false;

	public bool matchFinish = false;

	public bool consecutiveMatch = false;

	public bool firstPlace = false;

	public bool secondPlace = false;

	public bool thirdPlace = false;

	public bool backfillBonus = false;

	public MatchEndData(GameType type)
	{
		gameType = type;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[playerId:{0}", playerId);
		stringBuilder.AppendFormat(", gameType:{0}", gameType);
		stringBuilder.AppendFormat(", battleTime:{0}", battleTime);
		stringBuilder.AppendFormat(", killCount:{0}", killCount);
		stringBuilder.AppendFormat(", assistCount:{0}", assistCount);
		stringBuilder.AppendFormat(", deathCount:{0}", deathCount);
		stringBuilder.AppendFormat(", win:{0}", win);
		stringBuilder.AppendFormat(", matchFinish:{0}", matchFinish);
		stringBuilder.AppendFormat(", consecutiveMatch:{0}", consecutiveMatch);
		stringBuilder.AppendFormat(", firstPlace:{0}", firstPlace);
		stringBuilder.AppendFormat(", secondPlace:{0}", secondPlace);
		stringBuilder.AppendFormat(", thirdPlace:{0}", thirdPlace);
		stringBuilder.AppendFormat(", backfillBonus:{0}.]", backfillBonus);
		return stringBuilder.ToString();
	}
}
