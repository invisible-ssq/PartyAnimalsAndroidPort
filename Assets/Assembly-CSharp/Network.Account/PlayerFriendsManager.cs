using System;
using System.Collections.Generic;
using System.Timers;
using Network.OrchestratorAgent;

namespace Network.Account;

public abstract class PlayerFriendsManager
{
	public interface IRefreshCallback
	{
		void OnRefreshed();
	}

	public interface IMessageCallback
	{
		void OnMessage(FriendMessage message);
	}

	protected static PlayerFriendsManager s_Singleton;

	protected float m_PendOvertime = -1f;

	protected Timer m_RefreshTimer = null;

	protected double m_AutoRefreshDuration = 15000.0;

	protected List<FriendInfo> m_FriendsList = new List<FriendInfo>();

	protected List<FriendInfo> m_PendingFriendsList = new List<FriendInfo>();

	protected List<FriendInfo> m_DeclinedFriendsList = new List<FriendInfo>();

	protected List<FriendInfo> m_YouDeclinedFriendsList = new List<FriendInfo>();

	protected List<FriendInfo> m_RequestingFriendsList = new List<FriendInfo>();

	protected List<FriendInfo> m_PendOvertimeFriendsList = new List<FriendInfo>();

	protected HashSet<IRefreshCallback> m_RefreshCallbacks = new HashSet<IRefreshCallback>();

	protected HashSet<IMessageCallback> m_MessageCallbacks = new HashSet<IMessageCallback>();

	protected Dictionary<string, float> m_RequestFriendTimeDic = new Dictionary<string, float>();

	public static PlayerFriendsManager singleton
	{
		get
		{
			if (s_Singleton == null)
			{
				if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
				{
					s_Singleton = new SteamPlayerFriendsManager();
				}
				else
				{
					s_Singleton = new NoPlatformFriendsManager();
				}
			}
			return s_Singleton;
		}
	}

	public List<FriendInfo> friendsList => m_FriendsList;

	public List<FriendInfo> pendingFriendsList => m_PendingFriendsList;

	public List<FriendInfo> declinedFriendsList => m_DeclinedFriendsList;

	public List<FriendInfo> youDeclinedFriendsList => m_YouDeclinedFriendsList;

	public List<FriendInfo> requestingFriendsList => m_RequestingFriendsList;

	public List<FriendInfo> pendOvertimeFriendsList => m_PendOvertimeFriendsList;

	public void AddRefreshCallback(IRefreshCallback callback)
	{
		m_RefreshCallbacks.Add(callback);
	}

	public void RemoveRefreshCallback(IRefreshCallback callback)
	{
		m_RefreshCallbacks.Remove(callback);
	}

	public void AddMessageCallback(IMessageCallback callback)
	{
		m_MessageCallbacks.Add(callback);
	}

	public void RemoveMessageCallback(IMessageCallback callback)
	{
		m_MessageCallbacks.Remove(callback);
	}

	public abstract void Init();

	public abstract FriendInfo GetFriendInfoById(string id);

	public abstract void Refresh();

	protected abstract void ClearData();

	public abstract void RequestFriend(string id);

	public abstract void AcceptFriend(string id);

	public abstract void DeclineFriend(string id);

	public abstract void DeleteFriend(string id);

	public abstract void SearchPlayers(string id, string specialId, string userName, string displayName, Action<List<FriendInfo>> callback);

	public abstract void InviteFriend(string id, HeoGameProperty property, int seatNumber, string invitationToken);

	public abstract void ResponseJoinFriendRoom(string id, HeoGameProperty property);

	public abstract void RequestJoinFriendRoom(string id, Action<string> callback);

	public abstract bool CheckInvitation();

	public abstract void ClearPlayerInfoOnPlatform();

	public abstract void SetPlayerInfoOnPlatform(string key, string value);
}
