using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class GradientFormatter : IMessagePackFormatter<Gradient>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, Gradient value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 3);
		offset += formatterResolver.GetFormatterWithVerify<GradientColorKey[]>().Serialize(ref bytes, offset, value.colorKeys, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<GradientAlphaKey[]>().Serialize(ref bytes, offset, value.alphaKeys, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<GradientMode>().Serialize(ref bytes, offset, value.mode, formatterResolver);
		return offset - num;
	}

	public Gradient Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		GradientColorKey[] colorKeys = null;
		GradientAlphaKey[] alphaKeys = null;
		GradientMode mode = GradientMode.Blend;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				colorKeys = formatterResolver.GetFormatterWithVerify<GradientColorKey[]>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				alphaKeys = formatterResolver.GetFormatterWithVerify<GradientAlphaKey[]>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 2:
				mode = formatterResolver.GetFormatterWithVerify<GradientMode>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		Gradient gradient = new Gradient();
		gradient.colorKeys = colorKeys;
		gradient.alphaKeys = alphaKeys;
		gradient.mode = mode;
		return gradient;
	}
}
