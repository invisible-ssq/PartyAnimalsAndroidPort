using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class GameConfigFormatter : IMessagePackFormatter<GameConfig>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, GameConfig value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 1);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.value, formatterResolver);
		return offset - num;
	}

	public GameConfig Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		string value = null;
		for (int i = 0; i < num2; i++)
		{
			if (i == 0)
			{
				value = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
			}
			else
			{
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
			}
			offset += readSize;
		}
		readSize = offset - num;
		GameConfig gameConfig = new GameConfig();
		gameConfig.value = value;
		return gameConfig;
	}
}
