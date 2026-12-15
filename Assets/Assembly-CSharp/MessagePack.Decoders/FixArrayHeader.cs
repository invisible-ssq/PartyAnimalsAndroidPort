namespace MessagePack.Decoders;

internal sealed class FixArrayHeader : IArrayHeaderDecoder
{
	internal static readonly IArrayHeaderDecoder Instance = new FixArrayHeader();

	private FixArrayHeader()
	{
	}

	public uint Read(byte[] bytes, int offset, out int readSize)
	{
		readSize = 1;
		return bytes[offset] & 0xFu;
	}
}
