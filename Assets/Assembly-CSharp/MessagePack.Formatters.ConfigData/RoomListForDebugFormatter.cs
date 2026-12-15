using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class RoomListForDebugFormatter : IMessagePackFormatter<RoomListForDebug>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, RoomListForDebug value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 9);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.roomName, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.pwdHash, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.gameModeType, formatterResolver);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.isGaming);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.curPlayerNumber);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.ping);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.observerNum);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.closedSeatsMask, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.description, formatterResolver);
		return offset - num;
	}

	public RoomListForDebug Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		string roomName = null;
		string pwdHash = null;
		string gameModeType = null;
		bool isGaming = false;
		int curPlayerNumber = 0;
		int ping = 0;
		int observerNum = 0;
		string closedSeatsMask = null;
		string description = null;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				roomName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				pwdHash = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 2:
				gameModeType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 3:
				isGaming = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 4:
				curPlayerNumber = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 5:
				ping = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 6:
				observerNum = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 7:
				closedSeatsMask = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 8:
				description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		RoomListForDebug roomListForDebug = new RoomListForDebug();
		roomListForDebug.roomName = roomName;
		roomListForDebug.pwdHash = pwdHash;
		roomListForDebug.gameModeType = gameModeType;
		roomListForDebug.isGaming = isGaming;
		roomListForDebug.curPlayerNumber = curPlayerNumber;
		roomListForDebug.ping = ping;
		roomListForDebug.observerNum = observerNum;
		roomListForDebug.closedSeatsMask = closedSeatsMask;
		roomListForDebug.description = description;
		return roomListForDebug;
	}
}
