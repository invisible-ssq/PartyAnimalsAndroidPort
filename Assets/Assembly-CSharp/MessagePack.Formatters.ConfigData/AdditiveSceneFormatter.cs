using System.Collections.Generic;
using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class AdditiveSceneFormatter : IMessagePackFormatter<AdditiveScene>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, AdditiveScene value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 1);
		offset += formatterResolver.GetFormatterWithVerify<List<string>>().Serialize(ref bytes, offset, value.scenes, formatterResolver);
		return offset - num;
	}

	public AdditiveScene Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		List<string> scenes = null;
		for (int i = 0; i < num2; i++)
		{
			if (i == 0)
			{
				scenes = formatterResolver.GetFormatterWithVerify<List<string>>().Deserialize(bytes, offset, formatterResolver, out readSize);
			}
			else
			{
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
			}
			offset += readSize;
		}
		readSize = offset - num;
		AdditiveScene additiveScene = new AdditiveScene();
		additiveScene.scenes = scenes;
		return additiveScene;
	}
}
