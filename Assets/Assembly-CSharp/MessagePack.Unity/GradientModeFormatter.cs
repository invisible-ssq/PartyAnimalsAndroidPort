using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class GradientModeFormatter : IMessagePackFormatter<GradientMode>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, GradientMode value, IFormatterResolver formatterResolver)
	{
		return MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
	}

	public GradientMode Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		return (GradientMode)MessagePackBinary.ReadInt32(bytes, offset, out readSize);
	}
}
