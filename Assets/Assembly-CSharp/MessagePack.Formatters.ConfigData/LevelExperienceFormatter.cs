using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class LevelExperienceFormatter : IMessagePackFormatter<LevelExperience>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, LevelExperience value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 3);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.experience);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.portarit, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.skin, formatterResolver);
		return offset - num;
	}

	public LevelExperience Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		int experience = 0;
		string portarit = null;
		string skin = null;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				experience = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 1:
				portarit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 2:
				skin = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		LevelExperience levelExperience = new LevelExperience();
		levelExperience.experience = experience;
		levelExperience.portarit = portarit;
		levelExperience.skin = skin;
		return levelExperience;
	}
}
