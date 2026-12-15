using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class RectOffsetFormatter : IMessagePackFormatter<RectOffset>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, RectOffset value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.left);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.right);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.top);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.bottom);
		return offset - num;
	}

	public RectOffset Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		int left = 0;
		int right = 0;
		int top = 0;
		int bottom = 0;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				left = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 1:
				right = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 2:
				top = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 3:
				bottom = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		RectOffset rectOffset = new RectOffset();
		rectOffset.left = left;
		rectOffset.right = right;
		rectOffset.top = top;
		rectOffset.bottom = bottom;
		return rectOffset;
	}
}
