using System;
using System.Collections.Generic;
using System.Text;
using Assets.Recreate.Scripts.Network.Steam;
using Network;
using Network.Account;
using Network.OrchestratorAgent;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using Recreate.Scripts.Network.Utilities;
using Steamworks;
using UnityEngine;

namespace Assets.Recreate.Scripts.Network.Account;

public class SteamLobbyManager : LobbyManager
{
	protected Callback<GameLobbyJoinRequested_t> m_GameLobbyJoinRequested;

	protected Callback<LobbyDataUpdate_t> m_LobbyDataUpdated;

	protected Callback<LobbyInvite_t> m_LobbyInvited;

	protected Callback<LobbyChatUpdate_t> m_LobbyChatUpdated;

	protected Callback<LobbyChatMsg_t> m_LobbyChatMsgReceived;

	private CallResult<LobbyEnter_t> OnLobbyEnterCallResult;

	private CallResult<LobbyCreated_t> OnLobbyCreateCallResult;

	protected ulong m_LobbyId = 0uL;

	private ulong m_GameLobbyJoinRequestedLobbyId = 0uL;

	private const string m_PlayerInfoMsgPrefix = "+IdWithSessionId";

	private string m_GameSessionId = "";

	private string m_GameSessionIp = "";

	private string m_GameSessionPort = "";

	public SteamLobbyManager()
	{
		m_LobbyDataUpdated = Callback<LobbyDataUpdate_t>.Create(OnLobbyDataUpdated);
		m_LobbyInvited = Callback<LobbyInvite_t>.Create(OnLobbyInvited);
		m_GameLobbyJoinRequested = Callback<GameLobbyJoinRequested_t>.Create(OnGameLobbyJoinRequested);
		m_LobbyChatUpdated = Callback<LobbyChatUpdate_t>.Create(OnLobbyChatUpdated);
		m_LobbyChatMsgReceived = Callback<LobbyChatMsg_t>.Create(OnLobbyChatMsgReceived);
		OnLobbyEnterCallResult = CallResult<LobbyEnter_t>.Create(OnLobbyEntered);
		OnLobbyCreateCallResult = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
	}

	public override bool isInLobby()
	{
		return m_LobbyId != 0;
	}

	public override void UpdateLobbyInfo(string id, string ip, int port, List<MatchedPlayerSessionInfo> matchedPlayers)
	{
		if (m_LobbyId != 0)
		{
			CSteamID lobbyId = new CSteamID(m_LobbyId);
			SteamMatchmaking.SetLobbyData(lobbyId, "GameSessionId", id);
			SteamMatchmaking.SetLobbyData(lobbyId, "GameSessionIp", ip);
			SteamMatchmaking.SetLobbyData(lobbyId, "GameSessionPort", port.ToString());
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(delegate
			{
				foreach (MatchedPlayerSessionInfo matchedPlayer in matchedPlayers)
				{
					if (matchedPlayer.playerId != AccountManager.singleton.accountInfo.id)
					{
						string s = "+IdWithSessionId:" + matchedPlayer.playerId + ":" + matchedPlayer.playerSessionId;
						byte[] bytes = Encoding.UTF8.GetBytes(s);
						SteamMatchmaking.SendLobbyChatMsg(lobbyId, bytes, bytes.Length);
					}
				}
			}, 1f);
		}
		else
		{
			Debug.LogErrorFormat("UpdateGameInfo: lobby id is 0, {0}", m_LobbyId);
		}
	}

	public override void RefreshMemberList()
	{
		if (m_LobbyId == 0)
		{
			Debug.LogErrorFormat("Refresh: not in a lobby");
			return;
		}
		new GetSteamLobbyMemberListTask(m_LobbyId, delegate(List<LobbyMember> result)
		{
			ClearData();
			m_MemberList = result;
			PrintMemberList();
		}).Start();
	}

	public override void Invite(string inviteeId)
	{
		if (m_LobbyId == 0)
		{
			Debug.LogErrorFormat("LobbyManager.Invite: not in a lobby");
			return;
		}
		if (SteamMatchmaking.InviteUserToLobby(new CSteamID(m_LobbyId), new CSteamID(Convert.ToUInt64(inviteeId))))
		{
			Debug.LogFormat("LobbyManager.Invite: success");
			return;
		}
		Debug.LogErrorFormat("LobbyManager.Invite: fail, {0}, {1}", m_LobbyId, inviteeId);
	}

	public override void CreateLobby()
	{
		Debug.LogFormat("CreateLobby");
		SteamAPICall_t hAPICall = SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, 4);
		OnLobbyCreateCallResult.Set(hAPICall);
	}

	public override void LeaveLobby()
	{
		Debug.LogFormat("LeaveLobby");
		if (m_LobbyId != 0)
		{
			SteamMatchmaking.LeaveLobby(new CSteamID(m_LobbyId));
			m_LobbyId = 0uL;
			m_GameSessionId = "";
			m_GameSessionIp = "";
			m_GameSessionPort = "";
			m_MemberList.Clear();
		}
		else
		{
			Debug.LogErrorFormat("LeaveLobby: not in lobby");
		}
	}

	public override void JoinLobby(ulong lobbyId)
	{
		Debug.LogFormat("JoinLobby: {0}", lobbyId);
		SteamAPICall_t hAPICall = SteamMatchmaking.JoinLobby(new CSteamID(lobbyId));
		OnLobbyEnterCallResult.Set(hAPICall);
	}

	public void OnLobbyChatUpdated(LobbyChatUpdate_t pCallback)
	{
		Debug.LogFormat("OnLobbyChatUpdated: {0}, {1}, {2}", pCallback.m_ulSteamIDLobby, pCallback.m_ulSteamIDUserChanged, pCallback.m_rgfChatMemberStateChange);
		RefreshMemberList();
	}

	public void OnLobbyEntered(LobbyEnter_t pCallback, bool bIOFailure)
	{
		Debug.LogFormat("OnLobbyEntered-cr: {0}, {1}", bIOFailure, pCallback.m_ulSteamIDLobby);
		if (!bIOFailure && pCallback.m_EChatRoomEnterResponse == 1)
		{
			Debug.LogErrorFormat("OnLobbyEntered-cr: {0}", pCallback.m_EChatRoomEnterResponse);
			m_LobbyId = pCallback.m_ulSteamIDLobby;
			RefreshMemberList();
		}
		else
		{
			Debug.LogFormat("OnLobbyEntered-cr: {0}, {1}, {2}", pCallback.m_EChatRoomEnterResponse, pCallback.m_bLocked, pCallback.m_ulSteamIDLobby);
		}
	}

	public void OnLobbyCreated(LobbyCreated_t pCallback, bool bIOFailure)
	{
		Debug.LogFormat("OnLobbyCreated-cr: {0}, {1}", pCallback.m_eResult, pCallback.m_ulSteamIDLobby);
		if (!bIOFailure && pCallback.m_eResult == EResult.k_EResultOK)
		{
			Debug.LogFormat("OnLobbyCreated-cr: success");
			m_LobbyId = pCallback.m_ulSteamIDLobby;
			RefreshMemberList();
		}
		else
		{
			Debug.LogFormat("OnLobbyCreated-cr: fail, {0}", pCallback.m_eResult);
		}
	}

	public void OnLobbyDataUpdated(LobbyDataUpdate_t pCallback)
	{
		Debug.LogFormat("OnLobbyDataUpdated: {0}, {1}, {2}", pCallback.m_bSuccess, pCallback.m_ulSteamIDLobby, pCallback.m_ulSteamIDMember);
		if (pCallback.m_ulSteamIDLobby == pCallback.m_ulSteamIDMember)
		{
			CSteamID steamIDLobby = new CSteamID(pCallback.m_ulSteamIDLobby);
			m_GameSessionId = SteamMatchmaking.GetLobbyData(steamIDLobby, "GameSessionId");
			m_GameSessionIp = SteamMatchmaking.GetLobbyData(steamIDLobby, "GameSessionIp");
			m_GameSessionPort = SteamMatchmaking.GetLobbyData(steamIDLobby, "GameSessionPort");
		}
	}

	public void OnLobbyInvited(LobbyInvite_t pCallback)
	{
		Debug.LogFormat("OnLobbyInvited: {0}, {1}, {2}", pCallback.m_ulGameID, pCallback.m_ulSteamIDLobby, pCallback.m_ulSteamIDUser);
	}

	public void OnGameLobbyJoinRequested(GameLobbyJoinRequested_t pCallback)
	{
		Debug.LogFormat("OnGameLobbyJoinRequested: {0}, {1}", pCallback.m_steamIDLobby, pCallback.m_steamIDFriend);
		if (AccountManager.singleton.isAuthenticated)
		{
			JoinLobby(pCallback.m_steamIDLobby.m_SteamID);
		}
		else
		{
			m_GameLobbyJoinRequestedLobbyId = pCallback.m_steamIDLobby.m_SteamID;
		}
	}

	public void OnLobbyChatMsgReceived(LobbyChatMsg_t pCallback)
	{
		Debug.LogFormat("OnLobbyChatMsgReceived: {0}, {1}, {2}, {3}", pCallback.m_ulSteamIDLobby, pCallback.m_ulSteamIDUser, pCallback.m_eChatEntryType, pCallback.m_iChatID);
		byte[] array = new byte[4096];
		SteamMatchmaking.GetLobbyChatEntry((CSteamID)pCallback.m_ulSteamIDLobby, (int)pCallback.m_iChatID, out var _, array, array.Length, out var _);
		string @string = Encoding.UTF8.GetString(array);
		if (string.IsNullOrEmpty(@string))
		{
			Debug.LogErrorFormat("OnLobbyChatMsgReceived: bad message = {0}, {1}", @string, pCallback.m_eChatEntryType);
			return;
		}
		Debug.LogFormat("OnLobbyChatMsgReceived: message = {0}", @string);
		if (@string.StartsWith("+IdWithSessionId"))
		{
			string[] array2 = @string.Split(':');
			string text = array2[1];
			string playerSessionId = array2[2];
			if (text == AccountManager.singleton.accountInfo.id)
			{
				StartConnectGameSession(playerSessionId);
			}
		}
	}

	public override bool CheckInvitation()
	{
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			if (m_GameLobbyJoinRequestedLobbyId != 0)
			{
				JoinLobby(m_GameLobbyJoinRequestedLobbyId);
				return true;
			}
			string commandLine = Environment.CommandLine;
			Debug.LogFormat("LobbyManager.CheckInvitation: commandLine = {0}", commandLine);
			string[] array = commandLine.Split(' ');
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].StartsWith("+connect_lobby"))
				{
					string s = array[i + 1];
					JoinLobby(ulong.Parse(s));
					return true;
				}
			}
		}
		return false;
	}

	public override string ToString()
	{
		JObject jObject = new JObject
		{
			["GameSessionId"] = m_GameSessionId,
			["GameSessionIp"] = m_GameSessionIp,
			["GameSessionPort"] = m_GameSessionPort,
			["LobbyId"] = m_LobbyId
		};
		JArray jArray = new JArray();
		foreach (LobbyMember member in m_MemberList)
		{
			jArray.Add(member.ToString());
		}
		jObject["MemberList"] = jArray;
		return JsonConvert.SerializeObject(jObject, Formatting.None, new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		});
	}

	private void StartConnectGameSession(string playerSessionId)
	{
		if (!string.IsNullOrEmpty(m_GameSessionId) && !string.IsNullOrEmpty(m_GameSessionIp) && !string.IsNullOrEmpty(m_GameSessionPort))
		{
			HeoGameProperty room = new HeoGameProperty
			{
				id = m_GameSessionId,
				ip = m_GameSessionIp,
				port = int.Parse(m_GameSessionPort)
			};
			LoginToken loginToken = LoginToken.DefaultLoginTokenForClient();
			loginToken.sessionId[0] = playerSessionId;
			ClientAgent.singleton.ConnectRoom(room, loginToken, delegate(ConnectRoomResult result)
			{
				if (result.code == ConnectRoomResult.ConnectRoomResultCode.Connecting)
				{
					Debug.LogFormat("LobbyManager.StartConnectGameSession: success");
				}
				else
				{
					Debug.LogErrorFormat("LobbyManager.StartConnectGameSession: fail, {0}", result.code);
				}
			});
		}
		else
		{
			Debug.LogErrorFormat("StartConnectGameSession: bad game session info, {0}, {1}, {2}", m_GameSessionId, m_GameSessionIp, m_GameSessionPort);
		}
	}

	private void ClearData()
	{
		m_MemberList.Clear();
	}
}
