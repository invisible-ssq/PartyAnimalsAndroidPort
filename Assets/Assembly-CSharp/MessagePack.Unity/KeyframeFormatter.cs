using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class KeyframeFormatter : IMessagePackFormatter<Keyframe>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, Keyframe value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.time);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.value);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.inTangent);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.outTangent);
		return offset - num;
	}

	public Keyframe Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			throw new InvalidOperationException("typecode is null, struct not supported");
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		float time = 0f;
		float value = 0f;
		float inTangent = 0f;
		float outTangent = 0f;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				time = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 1:
				value = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 2:
				inTangent = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 3:
				outTangent = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		Keyframe result = new Keyframe(time, value, inTangent, outTangent);
		result.time = time;
		result.value = value;
		result.inTangent = inTangent;
		result.outTangent = outTangent;
		return result;
	}
}
