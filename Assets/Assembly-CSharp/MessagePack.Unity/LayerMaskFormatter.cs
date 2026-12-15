using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class LayerMaskFormatter : IMessagePackFormatter<LayerMask>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, LayerMask value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 1);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.value);
		return offset - num;
	}

	public LayerMask Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			throw new InvalidOperationException("typecode is null, struct not supported");
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		int value = 0;
		for (int i = 0; i < num2; i++)
		{
			if (i == 0)
			{
				value = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
			}
			else
			{
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
			}
			offset += readSize;
		}
		readSize = offset - num;
		LayerMask result = default(LayerMask);
		result.value = value;
		return result;
	}
}
