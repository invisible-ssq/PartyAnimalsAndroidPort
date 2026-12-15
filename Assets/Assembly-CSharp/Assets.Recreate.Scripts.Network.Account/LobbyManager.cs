using System.Collections.Generic;
using Network.Account;
using Network.OrchestratorAgent;
using UnityEngine;

namespace Assets.Recreate.Scripts.Network.Account;

public abstract class LobbyManager
{
	protected static LobbyManager s_Singleton;

	protected List<LobbyMember> m_MemberList = new List<LobbyMember>();

	public static LobbyManager singleton
	{
		get
		{
			if (s_Singleton == null)
			{
				if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
				{
					s_Singleton = new SteamLobbyManager();
				}
				else
				{
					s_Singleton = new NoPlatformLobbyManager();
				}
			}
			return s_Singleton;
		}
	}

	public abstract bool isInLobby();

	public abstract void UpdateLobbyInfo(string id, string ip, int port, List<MatchedPlayerSessionInfo> matchedPlayers);

	public abstract void RefreshMemberList();

	public abstract void Invite(string inviteeId);

	public abstract void CreateLobby();

	public abstract void LeaveLobby();

	public abstract void JoinLobby(ulong lobbyId);

	public abstract bool CheckInvitation();

	public List<string> GetMemberIds()
	{
		List<string> list = new List<string>();
		foreach (LobbyMember member in m_MemberList)
		{
			list.Add(member.id);
		}
		return list;
	}

	public void PrintMemberList()
	{
		foreach (LobbyMember member in m_MemberList)
		{
			Debug.LogFormat("PrintMemberList: {0}", member);
		}
	}
}
