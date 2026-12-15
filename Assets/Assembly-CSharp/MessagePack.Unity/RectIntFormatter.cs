using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class RectIntFormatter : IMessagePackFormatter<RectInt>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, RectInt value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.x);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.y);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.width);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.height);
		return offset - num;
	}

	public RectInt Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			throw new InvalidOperationException("typecode is null, struct not supported");
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		int num3 = 0;
		int num4 = 0;
		int width = 0;
		int height = 0;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				num3 = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 1:
				num4 = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 2:
				width = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 3:
				height = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		RectInt result = new RectInt(num3, num4, width, height);
		result.x = num3;
		result.y = num4;
		result.width = width;
		result.height = height;
		return result;
	}
}
