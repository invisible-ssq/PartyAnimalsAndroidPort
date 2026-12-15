using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class SkinFormatter : IMessagePackFormatter<Skin>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, Skin value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 5);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.name, formatterResolver);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.getWay);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.soloNum);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.team1Num);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.team2Num);
		return offset - num;
	}

	public Skin Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		string name = null;
		int getWay = 0;
		int soloNum = 0;
		int team1Num = 0;
		int team2Num = 0;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				getWay = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 2:
				soloNum = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 3:
				team1Num = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 4:
				team2Num = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		Skin skin = new Skin();
		skin.name = name;
		skin.getWay = getWay;
		skin.soloNum = soloNum;
		skin.team1Num = team1Num;
		skin.team2Num = team2Num;
		return skin;
	}
}
