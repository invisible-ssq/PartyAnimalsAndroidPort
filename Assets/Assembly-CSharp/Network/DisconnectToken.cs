using Bolt;
using UdpKit;

namespace Network;

public class DisconnectToken : IProtocolToken
{
	public StatusCode statusCode;

	public void Read(UdpPacket packet)
	{
		statusCode = (StatusCode)packet.ReadInt();
	}

	public void Write(UdpPacket packet)
	{
		packet.WriteInt((int)statusCode);
	}

	public override string ToString()
	{
		return $"statusCode:{statusCode}";
	}
}
