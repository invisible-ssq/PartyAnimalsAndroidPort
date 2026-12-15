using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class BoundsIntFormatter : IMessagePackFormatter<BoundsInt>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, BoundsInt value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
		offset += formatterResolver.GetFormatterWithVerify<Vector3Int>().Serialize(ref bytes, offset, value.position, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Vector3Int>().Serialize(ref bytes, offset, value.size, formatterResolver);
		return offset - num;
	}

	public BoundsInt Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			throw new InvalidOperationException("typecode is null, struct not supported");
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		Vector3Int position = default(Vector3Int);
		Vector3Int size = default(Vector3Int);
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				position = formatterResolver.GetFormatterWithVerify<Vector3Int>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				size = formatterResolver.GetFormatterWithVerify<Vector3Int>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		BoundsInt result = new BoundsInt(position, size);
		result.position = position;
		result.size = size;
		return result;
	}
}
