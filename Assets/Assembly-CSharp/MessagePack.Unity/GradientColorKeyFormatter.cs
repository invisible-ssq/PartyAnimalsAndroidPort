using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class GradientColorKeyFormatter : IMessagePackFormatter<GradientColorKey>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, GradientColorKey value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
		offset += formatterResolver.GetFormatterWithVerify<Color>().Serialize(ref bytes, offset, value.color, formatterResolver);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.time);
		return offset - num;
	}

	public GradientColorKey Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			throw new InvalidOperationException("typecode is null, struct not supported");
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		Color color = default(Color);
		float time = 0f;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				color = formatterResolver.GetFormatterWithVerify<Color>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				time = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		GradientColorKey result = new GradientColorKey(color, time);
		result.color = color;
		result.time = time;
		return result;
	}
}
