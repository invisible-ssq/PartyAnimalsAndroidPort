using System;
using System.Text;
using Bolt;
using Network.Account;
using UdpKit;

namespace Network;

public class LoginToken : IProtocolToken
{
	public string playerId;

	public string name;

	public string[] sessionId = new string[4];

	public int[] localId = new int[4];

	public string sceneName;

	public int gameModeType;

	public string password;

	public int maxPlayerNum;

	public int[] afkTime = new int[4];

	public int indexInRoom = 0;

	public string inviterAccountInfoId = string.Empty;

	public string invitationToken = string.Empty;

	public int requestCounter;

	public static LoginToken DefaultLoginTokenForClient()
	{
		if (BoltNetwork.isServer)
		{
			throw new InvalidOperationException("DefaultLoginTokenForClient() can not be call on server");
		}
		return new LoginToken
		{
			playerId = AccountManager.singleton.accountInfo.id,
			name = AccountManager.singleton.accountInfo.displayName,
			sceneName = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexListStr,
			gameModeType = (int)SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType,
			maxPlayerNum = 8,
			indexInRoom = 0,
			inviterAccountInfoId = string.Empty,
			invitationToken = string.Empty
		};
	}

	public void Read(UdpPacket packet)
	{
		playerId = packet.ReadString();
		name = packet.ReadString();
		for (int i = 0; i < 4; i++)
		{
			sessionId[i] = packet.ReadString();
		}
		for (int j = 0; j < 4; j++)
		{
			localId[j] = packet.ReadInt();
		}
		sceneName = packet.ReadString();
		gameModeType = packet.ReadInt();
		maxPlayerNum = packet.ReadInt();
		password = packet.ReadString();
		for (int k = 0; k < 4; k++)
		{
			afkTime[k] = packet.ReadInt();
		}
		indexInRoom = packet.ReadInt();
		inviterAccountInfoId = packet.ReadString();
		invitationToken = packet.ReadString();
		requestCounter = packet.ReadInt();
	}

	public void Write(UdpPacket packet)
	{
		packet.WriteString(playerId);
		packet.WriteString(name);
		for (int i = 0; i < 4; i++)
		{
			packet.WriteString(sessionId[i]);
		}
		for (int j = 0; j < 4; j++)
		{
			packet.WriteInt(localId[j]);
		}
		packet.WriteString(sceneName);
		packet.WriteInt(gameModeType);
		packet.WriteInt(maxPlayerNum);
		packet.WriteString(password);
		for (int k = 0; k < 4; k++)
		{
			packet.WriteInt(afkTime[k]);
		}
		packet.WriteInt(indexInRoom);
		packet.WriteString(inviterAccountInfoId);
		packet.WriteString(invitationToken);
		packet.WriteInt(requestCounter);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("PlayerId:{0}", playerId);
		stringBuilder.AppendFormat(", Name:{0}", name);
		for (int i = 0; i < 4; i++)
		{
			stringBuilder.AppendFormat(", sessionId{0}:{1}", i, sessionId[i]);
		}
		for (int j = 0; j < 4; j++)
		{
			stringBuilder.AppendFormat(", localId{0}:{1}", j, localId[j]);
		}
		stringBuilder.AppendFormat(", sceneName:{0}", sceneName);
		stringBuilder.AppendFormat(", gameModeType:{0}", gameModeType);
		stringBuilder.AppendFormat(", password:{0}", password);
		stringBuilder.AppendFormat(", maxPlayerNum:{0}", maxPlayerNum);
		for (int k = 0; k < 4; k++)
		{
			stringBuilder.AppendFormat(", afkTime{0}:{1}", k, afkTime[k]);
		}
		stringBuilder.AppendFormat(", indexInRoom:{0}", indexInRoom);
		stringBuilder.AppendFormat(", inviterAccountInfoId:{0}", inviterAccountInfoId);
		stringBuilder.AppendFormat(", invitationToken:{0}", invitationToken);
		stringBuilder.AppendFormat(", requestCounter:{0}", requestCounter);
		return stringBuilder.ToString();
	}
}
