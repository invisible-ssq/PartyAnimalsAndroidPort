using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class AnimationCurveFormatter : IMessagePackFormatter<AnimationCurve>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, AnimationCurve value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 3);
		offset += formatterResolver.GetFormatterWithVerify<Keyframe[]>().Serialize(ref bytes, offset, value.keys, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<WrapMode>().Serialize(ref bytes, offset, value.postWrapMode, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<WrapMode>().Serialize(ref bytes, offset, value.preWrapMode, formatterResolver);
		return offset - num;
	}

	public AnimationCurve Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		Keyframe[] keys = null;
		WrapMode postWrapMode = WrapMode.Default;
		WrapMode preWrapMode = WrapMode.Default;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				keys = formatterResolver.GetFormatterWithVerify<Keyframe[]>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				postWrapMode = formatterResolver.GetFormatterWithVerify<WrapMode>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 2:
				preWrapMode = formatterResolver.GetFormatterWithVerify<WrapMode>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		AnimationCurve animationCurve = new AnimationCurve();
		animationCurve.keys = keys;
		animationCurve.postWrapMode = postWrapMode;
		animationCurve.preWrapMode = preWrapMode;
		return animationCurve;
	}
}
