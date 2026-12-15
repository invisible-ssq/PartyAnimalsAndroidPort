using System.Collections.Generic;
using Network.OrchestratorAgent;

namespace Assets.Recreate.Scripts.Network.Account;

public class NoPlatformLobbyManager : LobbyManager
{
	public override bool isInLobby()
	{
		return false;
	}

	public override void UpdateLobbyInfo(string id, string ip, int port, List<MatchedPlayerSessionInfo> matchedPlayers)
	{
	}

	public override void RefreshMemberList()
	{
	}

	public override void Invite(string inviteeId)
	{
	}

	public override void CreateLobby()
	{
	}

	public override void LeaveLobby()
	{
	}

	public override void JoinLobby(ulong lobbyId)
	{
	}

	public override bool CheckInvitation()
	{
		return false;
	}
}
