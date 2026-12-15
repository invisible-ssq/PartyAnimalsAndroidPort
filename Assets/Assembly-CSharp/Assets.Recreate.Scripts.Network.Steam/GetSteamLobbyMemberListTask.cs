using System;
using System.Collections.Generic;
using Assets.Recreate.Scripts.Network.Account;
using Recreate.Scripts.Utilities;
using Steamworks;
using UnityEngine;

namespace Assets.Recreate.Scripts.Network.Steam;

public class GetSteamLobbyMemberListTask : AsyncTask<int, List<LobbyMember>>
{
	private Action<List<LobbyMember>> m_Callback;

	private List<LobbyMember> m_List = new List<LobbyMember>();

	private ulong m_LobbyId = 0uL;

	public GetSteamLobbyMemberListTask(ulong lobbyId, Action<List<LobbyMember>> callback)
	{
		m_LobbyId = lobbyId;
		m_Callback = callback;
	}

	public void Start()
	{
		base.Execute(null);
	}

	protected override List<LobbyMember> DoInBackground(params int[] param)
	{
		CSteamID steamIDLobby = new CSteamID(m_LobbyId);
		CSteamID lobbyOwner = SteamMatchmaking.GetLobbyOwner(steamIDLobby);
		int numLobbyMembers = SteamMatchmaking.GetNumLobbyMembers(steamIDLobby);
		for (int i = 0; i < numLobbyMembers; i++)
		{
			CSteamID lobbyMemberByIndex = SteamMatchmaking.GetLobbyMemberByIndex(steamIDLobby, i);
			if (lobbyMemberByIndex.IsValid())
			{
				string id = lobbyMemberByIndex.ToString();
				string friendPersonaName = SteamFriends.GetFriendPersonaName(lobbyMemberByIndex);
				LobbyMember lobbyMember = new LobbyMember();
				lobbyMember.id = id;
				lobbyMember.steamName = friendPersonaName;
				string friendRichPresence = SteamFriends.GetFriendRichPresence(lobbyMemberByIndex, "DisplayName");
				if (string.IsNullOrEmpty(friendRichPresence))
				{
					lobbyMember.displayName = friendPersonaName;
				}
				else
				{
					lobbyMember.displayName = friendRichPresence;
				}
				string friendRichPresence2 = SteamFriends.GetFriendRichPresence(lobbyMemberByIndex, "Avatar");
				if (string.IsNullOrEmpty(friendRichPresence2))
				{
					lobbyMember.avatar = friendRichPresence2;
				}
				else
				{
					lobbyMember.avatar = "200";
				}
				if (lobbyMemberByIndex == lobbyOwner)
				{
					lobbyMember.isOwner = true;
				}
				else
				{
					lobbyMember.isOwner = false;
				}
				m_List.Add(lobbyMember);
			}
			else
			{
				Debug.LogErrorFormat("GetSteamLobbyMemberListTask: invalid member id = {0}", lobbyMemberByIndex.ToString());
			}
		}
		return null;
	}

	protected override void OnPostExecute(List<LobbyMember> result)
	{
		m_Callback?.Invoke(m_List);
	}
}
