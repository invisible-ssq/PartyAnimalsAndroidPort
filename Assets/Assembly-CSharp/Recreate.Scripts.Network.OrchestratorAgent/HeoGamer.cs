using System;
using Newtonsoft.Json;

namespace Recreate.Scripts.Network.OrchestratorAgent;

public class HeoGamer
{
	public string accountId { get; set; }

	public int localId { get; set; }

	public string sessionId { get; set; }

	public int teamIndex { get; set; }

	public bool isReserved { get; set; }

	public int roomIndex { get; set; }

	public string gamerName { get; set; }

	public bool isAi { get; set; }

	public GlobalVariables.AiDifficulty aiDifficulty { get; set; }

	[Obsolete("Only used by JsonDeserializer")]
	public HeoGamer()
	{
	}

	public HeoGamer(string accountId, int localId)
	{
		this.accountId = accountId;
		this.localId = localId;
	}

	public HeoGamer(HeoGamer gamer)
	{
		accountId = gamer.accountId;
		localId = gamer.localId;
		sessionId = gamer.sessionId;
		teamIndex = gamer.teamIndex;
		isReserved = gamer.isReserved;
		roomIndex = gamer.roomIndex;
		isAi = gamer.isAi;
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}

	public string GetKey()
	{
		return accountId + localId;
	}
}
