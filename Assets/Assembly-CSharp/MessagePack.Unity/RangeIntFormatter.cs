using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class RangeIntFormatter : IMessagePackFormatter<RangeInt>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, RangeInt value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.start);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.length);
		return offset - num;
	}

	public RangeInt Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			throw new InvalidOperationException("typecode is null, struct not supported");
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		int start = 0;
		int length = 0;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				start = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 1:
				length = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		RangeInt result = new RangeInt(start, length);
		result.start = start;
		result.length = length;
		return result;
	}
}
