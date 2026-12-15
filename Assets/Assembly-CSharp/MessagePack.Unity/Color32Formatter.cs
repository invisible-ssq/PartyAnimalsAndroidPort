using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class Color32Formatter : IMessagePackFormatter<Color32>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, Color32 value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4);
		offset += MessagePackBinary.WriteByte(ref bytes, offset, value.r);
		offset += MessagePackBinary.WriteByte(ref bytes, offset, value.g);
		offset += MessagePackBinary.WriteByte(ref bytes, offset, value.b);
		offset += MessagePackBinary.WriteByte(ref bytes, offset, value.a);
		return offset - num;
	}

	public Color32 Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			throw new InvalidOperationException("typecode is null, struct not supported");
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		byte r = 0;
		byte g = 0;
		byte b = 0;
		byte a = 0;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				r = MessagePackBinary.ReadByte(bytes, offset, out readSize);
				break;
			case 1:
				g = MessagePackBinary.ReadByte(bytes, offset, out readSize);
				break;
			case 2:
				b = MessagePackBinary.ReadByte(bytes, offset, out readSize);
				break;
			case 3:
				a = MessagePackBinary.ReadByte(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		Color32 result = new Color32(r, g, b, a);
		result.r = r;
		result.g = g;
		result.b = b;
		result.a = a;
		return result;
	}
}
