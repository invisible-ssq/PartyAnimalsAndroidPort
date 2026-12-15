using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Network.Account;
using Recreate.Scripts.Network.Account;
using Steamworks;
using UnityEngine;

namespace Recreate.Scripts.Network;

public class SteamScript : AutoCreateSingleton<SteamScript>
{
	public interface IGetAuthSessionTicketCallback
	{
		void OnGetAuthSessionTicket(string ticket);
	}

	public interface IGameOverlayActivatedCallback
	{
		void OnGameOverlayActivatedCallback(bool activated);
	}

	public interface IGameRichPresenceJoinRequestedCallback
	{
		void OnGameRichPresenceJoinRequestedCallback(string friendId, string connectString);
	}

	public interface IFriendRichPresenceUpdatedCallback
	{
		void OnFriendRichPresenceUpdatedCallback(string friendId);
	}

	public interface IPersonaStateChangedCallback
	{
		void OnPersonaStateChanged(string friendId, int steamPersonaChangeEnum);
	}

	private byte[] m_Ticket;

	private uint m_TicketSize;

	private List<Achievement> m_AchievementList;

	private Action<bool> m_RequestCurrentStatsCallback;

	protected Callback<GetAuthSessionTicketResponse_t> m_GetAuthSessionTicketResponse;

	protected Callback<UserStatsReceived_t> m_UserStatsReceived;

	protected Callback<UserStatsStored_t> m_UserStatsStored;

	protected Callback<UserAchievementStored_t> m_UserAchievementStored;

	protected Callback<GameOverlayActivated_t> m_GameOverlayActivated;

	protected Callback<FriendRichPresenceUpdate_t> m_FriendRichPresenceUpdated;

	protected Callback<PersonaStateChange_t> m_PersonaStateChanged;

	protected Callback<GameRichPresenceJoinRequested_t> m_GameRichPresenceJoinRequested;

	protected HashSet<IGetAuthSessionTicketCallback> m_GetAuthSessionTicketCallbacks = new HashSet<IGetAuthSessionTicketCallback>();

	protected HashSet<IGameOverlayActivatedCallback> m_GameOverlayActivatedCallbacks = new HashSet<IGameOverlayActivatedCallback>();

	protected HashSet<IGameRichPresenceJoinRequestedCallback> m_GameRichPresenceJoinRequestedCallbacks = new HashSet<IGameRichPresenceJoinRequestedCallback>();

	protected HashSet<IFriendRichPresenceUpdatedCallback> m_FriendRichPresenceUpdatedCallbacks = new HashSet<IFriendRichPresenceUpdatedCallback>();

	protected HashSet<IPersonaStateChangedCallback> m_PersonaStateChangedCallbacks = new HashSet<IPersonaStateChangedCallback>();

	public ulong appId { get; } = 1260320uL;


	public void AddGetAuthSessionTicketCallback(IGetAuthSessionTicketCallback callback)
	{
		m_GetAuthSessionTicketCallbacks.Add(callback);
	}

	public void RemoveGetAuthSessionTicketCallback(IGetAuthSessionTicketCallback callback)
	{
		m_GetAuthSessionTicketCallbacks.Remove(callback);
	}

	public void AddGameOverlayActivatedCallback(IGameOverlayActivatedCallback callback)
	{
		m_GameOverlayActivatedCallbacks.Add(callback);
	}

	public void RemoveGameOverlayActivatedCallback(IGameOverlayActivatedCallback callback)
	{
		m_GameOverlayActivatedCallbacks.Remove(callback);
	}

	public void AddGameRichPresenceJoinRequestedCallback(IGameRichPresenceJoinRequestedCallback callback)
	{
		m_GameRichPresenceJoinRequestedCallbacks.Add(callback);
	}

	public void RemoveGameRichPresenceJoinRequestedCallback(IGameRichPresenceJoinRequestedCallback callback)
	{
		m_GameRichPresenceJoinRequestedCallbacks.Remove(callback);
	}

	public void AddFriendRichPresenceUpdatedCallback(IFriendRichPresenceUpdatedCallback callback)
	{
		m_FriendRichPresenceUpdatedCallbacks.Add(callback);
	}

	public void RemoveFriendRichPresenceUpdatedCallback(IFriendRichPresenceUpdatedCallback callback)
	{
		m_FriendRichPresenceUpdatedCallbacks.Remove(callback);
	}

	public void AddPersonaStateChangedCallback(IPersonaStateChangedCallback callback)
	{
		m_PersonaStateChangedCallbacks.Add(callback);
	}

	public void RemovePersonaStateChangedCallback(IPersonaStateChangedCallback callback)
	{
		m_PersonaStateChangedCallbacks.Remove(callback);
	}

	public SteamScript()
	{
		string commandLine = Environment.CommandLine;
		Debug.LogFormat("CommandLine: {0}", commandLine);
		string[] source = commandLine.Split(' ');
		if (source.Contains("-pa"))
		{
			appId = 1260320uL;
		}
		else if (source.Contains("-pat"))
		{
			appId = 1401390uL;
		}
		else if (source.Contains("-pad"))
		{
			appId = 1301350uL;
		}
		else
		{
			appId = 1040850uL;
		}
		m_GetAuthSessionTicketResponse = Callback<GetAuthSessionTicketResponse_t>.Create(OnGetAuthSessionTicketResponse);
		m_UserStatsReceived = Callback<UserStatsReceived_t>.Create(OnUserStatsReceived);
		m_UserStatsStored = Callback<UserStatsStored_t>.Create(OnUserStatsStored);
		m_UserAchievementStored = Callback<UserAchievementStored_t>.Create(OnUserAchievementStored);
		m_GameOverlayActivated = Callback<GameOverlayActivated_t>.Create(OnGameOverlayActivated);
		m_GameRichPresenceJoinRequested = Callback<GameRichPresenceJoinRequested_t>.Create(OnGameRichPresenceJoinRequested);
		m_FriendRichPresenceUpdated = Callback<FriendRichPresenceUpdate_t>.Create(OnFriendRichPresenceUpdated);
		m_PersonaStateChanged = Callback<PersonaStateChange_t>.Create(OnPersonaStateChanged);
	}

	public string GetUserId()
	{
		if (Check())
		{
			return SteamUser.GetSteamID().ToString();
		}
		return "";
	}

	public uint GetAppId()
	{
		if (Check())
		{
			return (uint)SteamUtils.GetAppID();
		}
		return 0u;
	}

	public void OpenStorePage()
	{
		if (Check())
		{
			SteamFriends.ActivateGameOverlayToStore(new AppId_t(1260320u), EOverlayToStoreFlag.k_EOverlayToStoreFlag_None);
		}
	}

	public void OpenExternalPage(string s)
	{
		if (Check())
		{
			SteamFriends.ActivateGameOverlayToWebPage(s);
		}
	}

	public bool IsSteamInBigPictureMode()
	{
		if (Check())
		{
			return SteamUtils.IsSteamInBigPictureMode();
		}
		return false;
	}

	public void GetAuthSessionTicket()
	{
		if (Check())
		{
			m_Ticket = new byte[1024];
			HAuthTicket authSessionTicket = SteamUser.GetAuthSessionTicket(m_Ticket, 1024, out m_TicketSize);
		}
	}

	public void RequestCurrentStats(List<Achievement> list, Action<bool> callback)
	{
		if (!Check())
		{
			return;
		}
		if (callback == null)
		{
			Debug.LogWarning("SteamScript.RequestCurrentStats: callback should not be null!");
			return;
		}
		m_AchievementList = list;
		m_RequestCurrentStatsCallback = callback;
		if (SteamUser.BLoggedOn())
		{
			m_RequestCurrentStatsCallback = callback;
			SteamUserStats.RequestCurrentStats();
		}
		else
		{
			Debug.LogWarning("SteamScript.RequestCurrentStats: user is not logged on!");
			m_RequestCurrentStatsCallback(obj: false);
		}
	}

	public bool SetAchievement(string name)
	{
		SteamUserStats.SetAchievement(name);
		return SteamUserStats.StoreStats();
	}

	public bool ClearAchievement(string name)
	{
		SteamUserStats.ClearAchievement(name);
		return SteamUserStats.StoreStats();
	}

	private void OnGetAuthSessionTicketResponse(GetAuthSessionTicketResponse_t pCallback)
	{
		Debug.LogFormat("SteamScript.OnGetAuthSessionTicketResponse: {0}, {1}, {2}", 163, pCallback.m_hAuthTicket, pCallback.m_eResult);
		Array.Resize(ref m_Ticket, (int)m_TicketSize);
		StringBuilder stringBuilder = new StringBuilder();
		byte[] ticket = m_Ticket;
		foreach (byte b in ticket)
		{
			stringBuilder.AppendFormat("{0:x2}", b);
		}
		string text = stringBuilder.ToString();
		Debug.LogFormat("SteamScript.OnGetAuthSessionTicketResponse: {0}", text);
		foreach (IGetAuthSessionTicketCallback getAuthSessionTicketCallback in m_GetAuthSessionTicketCallbacks)
		{
			getAuthSessionTicketCallback.OnGetAuthSessionTicket(text);
		}
	}

	private void OnUserStatsReceived(UserStatsReceived_t pCallback)
	{
		if (appId != pCallback.m_nGameID)
		{
			return;
		}
		if (EResult.k_EResultOK == pCallback.m_eResult)
		{
			Debug.Log("SteamScript.OnUserStatsReceived: Received stats and achievements from Steam");
			for (int i = 0; i < m_AchievementList.Count; i++)
			{
				Achievement achievement = m_AchievementList[i];
				SteamUserStats.GetAchievement(achievement.name, out var pbAchieved);
				if (pbAchieved == achievement.achieved)
				{
					continue;
				}
				string achievementDisplayAttribute = SteamUserStats.GetAchievementDisplayAttribute(achievement.name, "name");
				Debug.LogWarningFormat("SteamScript.OnUserStatsReceived: different value of achievement, {0}: server = {1}, steam = {2}", achievementDisplayAttribute, achievement.achieved, pbAchieved);
				if (achievement.achieved)
				{
					Debug.LogFormat("SteamScript.OnUserStatsReceived: add achievement to steam {0}", achievement.name);
					if (!SetAchievement(achievement.name))
					{
						Debug.LogErrorFormat("SteamScript.OnUserStatsReceived: set achievement error! {0}", achievement.name);
					}
				}
				else
				{
					Debug.LogFormat("SteamScript.OnUserStatsReceived: remove achievement from steam {0}", achievement.name);
					if (!ClearAchievement(achievement.name))
					{
						Debug.LogErrorFormat("SteamScript.OnUserStatsReceived: clear achievement error! {0}", achievement.name);
					}
				}
			}
			m_RequestCurrentStatsCallback(obj: true);
		}
		else
		{
			Debug.LogWarning("SteamScript.OnUserStatsReceived: RequestStats failed!");
			m_RequestCurrentStatsCallback(obj: false);
		}
	}

	private void OnUserStatsStored(UserStatsStored_t pCallback)
	{
		if (appId == pCallback.m_nGameID)
		{
			if (EResult.k_EResultOK == pCallback.m_eResult)
			{
				Debug.Log("SteamScript.OnUserStatsStored: stored stats for steam");
			}
			else
			{
				Debug.LogWarning("SteamScript.OnUserStatsStored: stored stats failed!");
			}
		}
	}

	private void OnUserAchievementStored(UserAchievementStored_t pCallback)
	{
		if (appId == pCallback.m_nGameID)
		{
			Debug.LogFormat("SteamScript.OnUserAchievementStored: achievement stored = {0}", pCallback.m_rgchAchievementName);
		}
	}

	private void OnGameOverlayActivated(GameOverlayActivated_t pCallback)
	{
		if (pCallback.m_bActive != 0)
		{
			foreach (IGameOverlayActivatedCallback gameOverlayActivatedCallback in m_GameOverlayActivatedCallbacks)
			{
				gameOverlayActivatedCallback.OnGameOverlayActivatedCallback(activated: true);
			}
			return;
		}
		foreach (IGameOverlayActivatedCallback gameOverlayActivatedCallback2 in m_GameOverlayActivatedCallbacks)
		{
			gameOverlayActivatedCallback2.OnGameOverlayActivatedCallback(activated: false);
		}
	}

	private void OnFriendRichPresenceUpdated(FriendRichPresenceUpdate_t pCallback)
	{
		if (!(pCallback.m_nAppID == SteamUtils.GetAppID()))
		{
			return;
		}
		foreach (IFriendRichPresenceUpdatedCallback friendRichPresenceUpdatedCallback in m_FriendRichPresenceUpdatedCallbacks)
		{
			friendRichPresenceUpdatedCallback.OnFriendRichPresenceUpdatedCallback(pCallback.m_steamIDFriend.ToString());
		}
	}

	private void OnGameRichPresenceJoinRequested(GameRichPresenceJoinRequested_t pCallback)
	{
		foreach (IGameRichPresenceJoinRequestedCallback gameRichPresenceJoinRequestedCallback in m_GameRichPresenceJoinRequestedCallbacks)
		{
			gameRichPresenceJoinRequestedCallback.OnGameRichPresenceJoinRequestedCallback(pCallback.m_steamIDFriend.ToString(), pCallback.m_rgchConnect);
		}
	}

	private void OnPersonaStateChanged(PersonaStateChange_t pCallback)
	{
		foreach (IPersonaStateChangedCallback personaStateChangedCallback in m_PersonaStateChangedCallbacks)
		{
			personaStateChangedCallback.OnPersonaStateChanged(pCallback.m_ulSteamID.ToString(), (int)pCallback.m_nChangeFlags);
		}
	}

	public bool Check()
	{
		if (SteamManager.Initialized)
		{
			return true;
		}
		Debug.LogError("SteamScript.Check: not initialized!");
		return false;
	}

	public string GetPersonalName()
	{
		return SteamFriends.GetPersonaName();
	}

	public string GetSteamId()
	{
		return SteamUser.GetSteamID().ToString();
	}

	public AccountInfo.State CalculateAccountState(string ourState, int steamPersonaState)
	{
		if (steamPersonaState == 0)
		{
			return AccountInfo.State.Offline;
		}
		return AccountInfo.ConvertStringToState(ourState);
	}
}
