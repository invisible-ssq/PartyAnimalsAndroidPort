using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class Vector2IntFormatter : IMessagePackFormatter<Vector2Int>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, Vector2Int value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.x);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.y);
		return offset - num;
	}

	public Vector2Int Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			throw new InvalidOperationException("typecode is null, struct not supported");
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		int x = 0;
		int y = 0;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				x = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 1:
				y = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		Vector2Int result = new Vector2Int(x, y);
		result.x = x;
		result.y = y;
		return result;
	}
}
