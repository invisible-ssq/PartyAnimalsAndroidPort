using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class GradientAlphaKeyFormatter : IMessagePackFormatter<GradientAlphaKey>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, GradientAlphaKey value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.alpha);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.time);
		return offset - num;
	}

	public GradientAlphaKey Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			throw new InvalidOperationException("typecode is null, struct not supported");
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		float alpha = 0f;
		float time = 0f;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				alpha = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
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
		GradientAlphaKey result = new GradientAlphaKey(alpha, time);
		result.alpha = alpha;
		result.time = time;
		return result;
	}
}
