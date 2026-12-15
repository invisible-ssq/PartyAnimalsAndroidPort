using Bolt;
using UdpKit;

namespace Network;

public class CharacterToken : IProtocolToken
{
	public string playerId;

	public void Write(UdpPacket packet)
	{
		packet.WriteString(playerId);
	}

	public void Read(UdpPacket packet)
	{
		playerId = packet.ReadString();
	}
}
