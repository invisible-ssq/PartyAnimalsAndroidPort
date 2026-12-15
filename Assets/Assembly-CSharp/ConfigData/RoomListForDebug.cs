using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class RoomListForDebug
{
	[Key(0)]
	public string roomName { get; set; }

	[Key(1)]
	public string pwdHash { get; set; }

	[Key(2)]
	public string gameModeType { get; set; }

	[Key(3)]
	public bool isGaming { get; set; }

	[Key(4)]
	public int curPlayerNumber { get; set; }

	[Key(5)]
	public int ping { get; set; }

	[Key(6)]
	public int observerNum { get; set; }

	[Key(7)]
	public string closedSeatsMask { get; set; }

	[Key(8)]
	public string description { get; set; }
}
