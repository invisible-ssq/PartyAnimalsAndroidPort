using System;
using System.Collections.Generic;
using Assets.Recreate.Scripts.Network.Steam;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network;
using Recreate.Scripts.Network.Utilities;
using Steamworks;
using UnityEngine;

namespace Network.Account;

public class SteamPlayerFriendsManager : PlayerFriendsManager, SteamScript.IGameRichPresenceJoinRequestedCallback, SteamScript.IFriendRichPresenceUpdatedCallback, SteamScript.IPersonaStateChangedCallback, ClientManager.IDisconnectedCallbacks
{
	private bool m_NeedContinueRefresh = false;

	private bool m_IsRefreshing = false;

	private string m_JoinRequestFriendIdCache;

	private string m_JoinRequestConnectStringCache;

	public SteamPlayerFriendsManager()
	{
		AutoCreateSingleton<SteamScript>.singleton.AddGameRichPresenceJoinRequestedCallback(this);
		AutoCreateSingleton<SteamScript>.singleton.AddFriendRichPresenceUpdatedCallback(this);
		AutoCreateSingleton<SteamScript>.singleton.AddPersonaStateChangedCallback(this);
	}

	~SteamPlayerFriendsManager()
	{
		AutoCreateSingleton<SteamScript>.singleton.RemoveGameRichPresenceJoinRequestedCallback(this);
		AutoCreateSingleton<SteamScript>.singleton.RemoveFriendRichPresenceUpdatedCallback(this);
		AutoCreateSingleton<SteamScript>.singleton.RemovePersonaStateChangedCallback(this);
		ClientManager.singleton.RemoveDisconnectedCallback(this);
	}

	public override void Init()
	{
		ClientManager.singleton.AddDisconnectedCallback(this);
	}

	public override FriendInfo GetFriendInfoById(string id)
	{
		for (int i = 0; i < base.friendsList.Count; i++)
		{
			FriendInfo friendInfo = base.friendsList[i];
			if (friendInfo.id == id)
			{
				return friendInfo;
			}
		}
		return null;
	}

	public override void Refresh()
	{
		if (AccountManager.singleton.authChannel != 0 || !AccountManager.singleton.isAuthenticated)
		{
			return;
		}
		if (m_IsRefreshing)
		{
			m_NeedContinueRefresh = true;
			return;
		}
		m_IsRefreshing = true;
		new GetSteamFriendListTask(delegate(List<FriendInfo> result)
		{
			ClearData();
			m_FriendsList = result;
			if (m_FriendsList != null)
			{
				for (int i = 0; i < m_FriendsList.Count; i++)
				{
					FriendInfo friendInfo = m_FriendsList[i];
					if (friendInfo != null && string.IsNullOrEmpty(friendInfo.displayName))
					{
						friendInfo.displayName = HelperUtil.ValidateAccountName(friendInfo.steamName);
					}
				}
			}
			m_IsRefreshing = false;
			foreach (IRefreshCallback refreshCallback in m_RefreshCallbacks)
			{
				refreshCallback.OnRefreshed();
			}
			if (m_NeedContinueRefresh)
			{
				m_NeedContinueRefresh = false;
				SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(Refresh);
			}
		}).Start();
	}

	protected override void ClearData()
	{
		m_FriendsList.Clear();
		m_RequestingFriendsList.Clear();
		m_PendingFriendsList.Clear();
		m_DeclinedFriendsList.Clear();
		m_YouDeclinedFriendsList.Clear();
		m_PendOvertimeFriendsList.Clear();
	}

	public override void RequestFriend(string id)
	{
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			SteamFriends.ActivateGameOverlayToUser("friendadd", new CSteamID(Convert.ToUInt64(id)));
		}
	}

	public override void AcceptFriend(string id)
	{
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			SteamFriends.ActivateGameOverlayToUser("friendrequestaccept", new CSteamID(Convert.ToUInt64(id)));
			Refresh();
		}
	}

	public override void DeclineFriend(string id)
	{
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			SteamFriends.ActivateGameOverlayToUser("friendrequestignore", new CSteamID(Convert.ToUInt64(id)));
		}
	}

	public override void DeleteFriend(string id)
	{
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			SteamFriends.ActivateGameOverlayToUser("friendremove", new CSteamID(Convert.ToUInt64(id)));
		}
	}

	public override void SearchPlayers(string id, string specialId, string userName, string displayName, Action<List<FriendInfo>> callback)
	{
		throw new NotImplementedException();
	}

	public override void InviteFriend(string id, HeoGameProperty property, int seatNumber, string invitationToken)
	{
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			SteamFriends.InviteUserToGame(new CSteamID(Convert.ToUInt64(id)), "ii-" + SteamUser.GetSteamID().ToString() + "-" + invitationToken + "-" + seatNumber);
		}
	}

	public override void ResponseJoinFriendRoom(string id, HeoGameProperty property)
	{
		throw new NotImplementedException();
	}

	public override void RequestJoinFriendRoom(string id, Action<string> callback)
	{
		throw new NotImplementedException();
	}

	public void OnGameRichPresenceJoinRequestedCallback(string friendId, string connectString)
	{
		Debug.LogFormat("OnGameRichPresenceJoinRequestedCallback: {0}, {1}", SteamFriends.GetFriendPersonaName(new CSteamID(Convert.ToUInt64(friendId))), connectString);
		if (AccountManager.singleton.isAuthenticated)
		{
			if (connectString.StartsWith("ii-"))
			{
				SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(delegate
				{
					string friendPersonaName = SteamFriends.GetFriendPersonaName(new CSteamID(Convert.ToUInt64(friendId)));
					FriendMessage friendMessage = new FriendMessage(FriendMessage.Type.RESPONSE_JOIN_FRIEND_ROOM, friendId, friendPersonaName, connectString);
					Debug.LogFormat("OnGameRichPresenceJoinRequestedCallback: message = {0}", friendMessage);
					foreach (IMessageCallback messageCallback in m_MessageCallbacks)
					{
						messageCallback.OnMessage(friendMessage);
					}
				}, null, 1f);
				return;
			}
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(delegate
			{
				string friendRichPresence = SteamFriends.GetFriendRichPresence(new CSteamID(Convert.ToUInt64(friendId)), "GameSessionId");
				if (!string.IsNullOrEmpty(friendRichPresence))
				{
					AutoCreateSingleton<ConnectRoomHelper>.singleton.JoinRoom(friendRichPresence);
				}
			}, null, 1f);
		}
		else
		{
			m_JoinRequestFriendIdCache = friendId;
			m_JoinRequestConnectStringCache = connectString;
		}
	}

	public void OnFriendRichPresenceUpdatedCallback(string friendId)
	{
		Debug.LogFormat("OnFriendRichPresenceUpdatedCallback: {0}", friendId);
		if (!AccountManager.singleton.isAuthenticated)
		{
			return;
		}
		for (int i = 0; i < base.friendsList.Count; i++)
		{
			if (base.friendsList[i].id == friendId)
			{
				CSteamID steamIDFriend = new CSteamID(Convert.ToUInt64(friendId));
				string friendRichPresence = SteamFriends.GetFriendRichPresence(steamIDFriend, "DisplayName");
				if (!string.IsNullOrEmpty(friendRichPresence))
				{
					base.friendsList[i].displayName = friendRichPresence;
				}
				string friendRichPresence2 = SteamFriends.GetFriendRichPresence(steamIDFriend, "Avatar");
				if (!string.IsNullOrEmpty(friendRichPresence2))
				{
					base.friendsList[i].avatar = friendRichPresence2;
				}
				base.friendsList[i].roomId = SteamFriends.GetFriendRichPresence(steamIDFriend, "GameSessionId");
				string friendRichPresence3 = SteamFriends.GetFriendRichPresence(steamIDFriend, "State");
				EPersonaState friendPersonaState = SteamFriends.GetFriendPersonaState(steamIDFriend);
				base.friendsList[i].state = AutoCreateSingleton<SteamScript>.singleton.CalculateAccountState(friendRichPresence3, (int)friendPersonaState);
				break;
			}
		}
		foreach (IRefreshCallback refreshCallback in m_RefreshCallbacks)
		{
			refreshCallback.OnRefreshed();
		}
	}

	public override bool CheckInvitation()
	{
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			if (!string.IsNullOrEmpty(m_JoinRequestConnectStringCache) && !string.IsNullOrEmpty(m_JoinRequestFriendIdCache))
			{
				string connectString = m_JoinRequestConnectStringCache;
				string friendId3 = m_JoinRequestFriendIdCache;
				if (connectString.StartsWith("ii-"))
				{
					SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(delegate
					{
						string friendPersonaName2 = SteamFriends.GetFriendPersonaName(new CSteamID(Convert.ToUInt64(friendId3)));
						FriendMessage friendMessage2 = new FriendMessage(FriendMessage.Type.RESPONSE_JOIN_FRIEND_ROOM, friendId3, friendPersonaName2, connectString);
						Debug.LogFormat("OnGameRichPresenceJoinRequestedCallback: cache message = {0}", friendMessage2);
						foreach (IMessageCallback messageCallback in m_MessageCallbacks)
						{
							messageCallback.OnMessage(friendMessage2);
						}
					}, null, 1f);
					return true;
				}
				SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(delegate
				{
					string friendRichPresence2 = SteamFriends.GetFriendRichPresence(new CSteamID(Convert.ToUInt64(friendId3)), "GameSessionId");
					if (!string.IsNullOrEmpty(friendRichPresence2))
					{
						AutoCreateSingleton<ConnectRoomHelper>.singleton.JoinRoom(friendRichPresence2);
					}
				}, null, 1f);
				return true;
			}
			SteamApps.GetLaunchCommandLine(out var pszCommandLine, 260);
			Debug.LogFormat("SteamPlayerFriendsManager.CheckInvitation: commandLine = {0}", pszCommandLine);
			if (pszCommandLine.StartsWith("ii-"))
			{
				string invitationToken = pszCommandLine;
				Debug.LogFormat("CheckInvitation: processing invitation token = {0}", invitationToken);
				string friendId2 = GetSteamIdFromConnectString(invitationToken);
				SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(delegate
				{
					string friendPersonaName = SteamFriends.GetFriendPersonaName(new CSteamID(Convert.ToUInt64(friendId2)));
					FriendMessage friendMessage = new FriendMessage(FriendMessage.Type.RESPONSE_JOIN_FRIEND_ROOM, friendId2, friendPersonaName, invitationToken);
					Debug.LogFormat("CheckInvitation: message = {0}", friendMessage);
					foreach (IMessageCallback messageCallback2 in m_MessageCallbacks)
					{
						messageCallback2.OnMessage(friendMessage);
					}
				}, null, 1f);
				return true;
			}
			if (pszCommandLine.StartsWith("ji-"))
			{
				string text = pszCommandLine;
				Debug.LogFormat("CheckInvitation: processing join token = {0}", text);
				string friendId = GetSteamIdFromConnectString(text);
				SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(delegate
				{
					string friendRichPresence = SteamFriends.GetFriendRichPresence(new CSteamID(Convert.ToUInt64(friendId)), "GameSessionId");
					if (!string.IsNullOrEmpty(friendRichPresence))
					{
						AutoCreateSingleton<ConnectRoomHelper>.singleton.JoinRoom(friendRichPresence);
					}
				}, null, 1f);
				return true;
			}
		}
		return false;
	}

	private string GetSteamIdFromConnectString(string s)
	{
		string[] array = s.Split('-');
		return array[1];
	}

	public void OnDisconnected(StatusCode statusCode)
	{
		Debug.LogFormat("SteamPlayerFriendsManager.OnDisconnected");
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			SteamFriends.SetRichPresence("GameSessionId", "");
			SteamFriends.SetRichPresence("connect", "");
		}
	}

	public void OnPersonaStateChanged(string friendId, int steamPersonaChangeEnum)
	{
		Debug.LogFormat("OnPersonaStateChanged: {0}, {1}", SteamFriends.GetFriendPersonaName(new CSteamID(Convert.ToUInt64(friendId))), (EPersonaChange)steamPersonaChangeEnum);
		if (((EPersonaChange)steamPersonaChangeEnum).HasFlag(EPersonaChange.k_EPersonaChangeComeOnline) || ((EPersonaChange)steamPersonaChangeEnum).HasFlag(EPersonaChange.k_EPersonaChangeGoneOffline) || ((EPersonaChange)steamPersonaChangeEnum).HasFlag(EPersonaChange.k_EPersonaChangeName) || ((EPersonaChange)steamPersonaChangeEnum).HasFlag(EPersonaChange.k_EPersonaChangeNickname) || ((EPersonaChange)steamPersonaChangeEnum).HasFlag(EPersonaChange.k_EPersonaChangeRelationshipChanged) || ((EPersonaChange)steamPersonaChangeEnum).HasFlag(EPersonaChange.k_EPersonaChangeNameFirstSet))
		{
			UpdateFriendSteamDataById(friendId);
		}
	}

	private void UpdateFriendSteamDataById(string friendId)
	{
		int num = -1;
		for (int i = 0; i < base.friendsList.Count; i++)
		{
			if (base.friendsList[i].id == friendId)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			Refresh();
			return;
		}
		if (SteamFriends.GetFriendRelationship(new CSteamID(Convert.ToUInt64(friendId))) == EFriendRelationship.k_EFriendRelationshipNone)
		{
			Refresh();
			return;
		}
		CSteamID steamIDFriend = new CSteamID(Convert.ToUInt64(friendId));
		string friendRichPresence = SteamFriends.GetFriendRichPresence(steamIDFriend, "State");
		EPersonaState friendPersonaState = SteamFriends.GetFriendPersonaState(steamIDFriend);
		base.friendsList[num].state = AutoCreateSingleton<SteamScript>.singleton.CalculateAccountState(friendRichPresence, (int)friendPersonaState);
		base.friendsList[num].steamName = SteamFriends.GetFriendPersonaName(steamIDFriend);
		foreach (IRefreshCallback refreshCallback in m_RefreshCallbacks)
		{
			refreshCallback.OnRefreshed();
		}
	}

	public override void ClearPlayerInfoOnPlatform()
	{
		SteamFriends.ClearRichPresence();
	}

	public override void SetPlayerInfoOnPlatform(string key, string value)
	{
		SteamFriends.SetRichPresence(key, value);
	}
}
