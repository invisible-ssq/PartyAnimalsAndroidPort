using System;
using System.Collections.Generic;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Network.Account;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network;
using Recreate.Scripts.Network.Utilities;
using Recreate.Scripts.Utilities;
using Steamworks;
using UnityEngine;

namespace Assets.Recreate.Scripts.Network.Steam;

public class GetSteamFriendListTask : AsyncTask<int, List<FriendInfo>>
{
	private EFriendFlags m_FriendFlags;

	private Action<List<FriendInfo>> m_Callback;

	private List<FriendInfo> m_List = new List<FriendInfo>();

	private int m_CurrentIndex = 0;

	private int m_SkipCount = 100;

	private int m_SteamFriendsCount = -1;

	private HashSet<string> m_IdSet = new HashSet<string>();

	public GetSteamFriendListTask(Action<List<FriendInfo>> callback)
	{
		m_Callback = callback;
	}

	public void Start(EFriendFlags flags = EFriendFlags.k_EFriendFlagImmediate)
	{
		m_FriendFlags = flags;
		base.Execute(null);
	}

	protected override List<FriendInfo> DoInBackground(params int[] param)
	{
		int friendCount = SteamFriends.GetFriendCount(m_FriendFlags);
		if (friendCount == -1)
		{
			Debug.LogError("GetSteamFriendListTask: current player is not logged in.");
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(InvokeCallback, null);
			return null;
		}
		for (int i = 0; i < friendCount; i++)
		{
			CSteamID friendByIndex = SteamFriends.GetFriendByIndex(i, m_FriendFlags);
			if (friendByIndex.IsValid())
			{
				m_IdSet.Add(friendByIndex.ToString());
			}
		}
		foreach (string item in m_IdSet)
		{
			CSteamID steamIDFriend = new CSteamID(Convert.ToUInt64(item));
			string friendPersonaName = SteamFriends.GetFriendPersonaName(steamIDFriend);
			FriendInfo friendInfo = new FriendInfo();
			friendInfo.id = item;
			friendInfo.steamId = item;
			friendInfo.displayName = friendPersonaName;
			friendInfo.steamName = friendPersonaName;
			friendInfo.avatar = "200";
			friendInfo.roomId = SteamFriends.GetFriendRichPresence(steamIDFriend, "GameSessionId");
			string friendRichPresence = SteamFriends.GetFriendRichPresence(steamIDFriend, "State");
			EPersonaState friendPersonaState = SteamFriends.GetFriendPersonaState(steamIDFriend);
			friendInfo.state = AutoCreateSingleton<SteamScript>.singleton.CalculateAccountState(friendRichPresence, (int)friendPersonaState);
			m_List.Add(friendInfo);
		}
		m_SteamFriendsCount = m_List.Count;
		StartOne();
		return null;
	}

	private void StartOne()
	{
		Debug.LogFormat("GetSteamFriendListTask: StartOne, {0}, {1}", m_CurrentIndex, m_SteamFriendsCount);
		int num = 0;
		List<string> list = new List<string>();
		while (num < m_SkipCount && m_CurrentIndex < m_SteamFriendsCount)
		{
			list.Add(m_List[m_CurrentIndex].id);
			num++;
			m_CurrentIndex++;
		}
		if (list.Count > 0)
		{
			AwsLambdaClient.singleton.GetBasicData(list, HandleServerData);
		}
		else
		{
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(InvokeCallback, null);
		}
	}

	protected override void OnPostExecute(List<FriendInfo> result)
	{
	}

	private void HandleServerData(JObject result)
	{
		Debug.LogFormat("GetSteamFriendListTask.HandleServerData: {0}", result);
		if (result == null || AwsLambdaResponseErrorChecker.HasError((string)result["code"]))
		{
			Debug.LogErrorFormat("GetSteamFriendListTask.HandleServerData: error = {0}", result);
		}
		else
		{
			for (int i = 0; i < m_List.Count; i++)
			{
				FriendInfo friendInfo = m_List[i];
				JProperty jProperty = result.Property(friendInfo.id);
				if (jProperty != null)
				{
					JObject jObject = (JObject)jProperty.Value;
					friendInfo.displayName = (string)jObject["DisplayName"];
					friendInfo.avatar = string.Concat((object)jObject["AvatarId"]);
				}
			}
		}
		if (m_CurrentIndex >= m_SteamFriendsCount)
		{
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(InvokeCallback, null);
		}
		else
		{
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(StartOne, 1f);
		}
	}

	private void InvokeCallback(object o)
	{
		m_Callback?.Invoke(m_List);
	}
}
