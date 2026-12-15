using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class WrapModeFormatter : IMessagePackFormatter<WrapMode>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, WrapMode value, IFormatterResolver formatterResolver)
	{
		return MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
	}

	public WrapMode Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		return (WrapMode)MessagePackBinary.ReadInt32(bytes, offset, out readSize);
	}
}
