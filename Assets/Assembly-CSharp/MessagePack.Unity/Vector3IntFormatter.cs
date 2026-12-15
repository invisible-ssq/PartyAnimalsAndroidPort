using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class Vector3IntFormatter : IMessagePackFormatter<Vector3Int>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, Vector3Int value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 3);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.x);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.y);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.z);
		return offset - num;
	}

	public Vector3Int Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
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
		int z = 0;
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
			case 2:
				z = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		Vector3Int result = new Vector3Int(x, y, z);
		result.x = x;
		result.y = y;
		result.z = z;
		return result;
	}
}
