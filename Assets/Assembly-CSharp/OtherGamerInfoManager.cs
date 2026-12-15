using System.Collections.Generic;
using Network.Account;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.Account;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using UnityEngine;

public class OtherGamerInfoManager : SingletonMonoBehaviour<OtherGamerInfoManager>, GamerInfoManager.IGamerInfoCallbacks
{
	public interface ISelfAccountPortraitChangedCallbacks
	{
		void OnSelfAccountPortraitChanged();
	}

	public class OtherGamerInfo
	{
		public string accountId;

		public PortraitData portraitData;

		public string displayName;

		public string specialId;

		public override string ToString()
		{
			return $"accountId:{accountId}, portraitData:{portraitData}, displayName:{displayName}, specialId:{specialId}";
		}
	}

	private HashSet<ISelfAccountPortraitChangedCallbacks> m_SelfAccountPortraitChangedCallbackses = new HashSet<ISelfAccountPortraitChangedCallbacks>();

	private const int kCacheOtherGamerInfoCount = 50;

	private Dictionary<string, OtherGamerInfo> m_CacheOtherGamerInfoDic = new Dictionary<string, OtherGamerInfo>();

	private List<OtherGamerInfo> m_CacheOtherGamerInfoList = new List<OtherGamerInfo>();

	private List<GamerInfo> m_NewAddedGamerInfo = new List<GamerInfo>();

	private List<GamerInfo> m_ProcessedGamerInfo = new List<GamerInfo>();

	private Dictionary<PortraitData, List<GamerInfo>> m_UsedAccountPortraitData = new Dictionary<PortraitData, List<GamerInfo>>();

	private Dictionary<string, PortraitData> m_BackUpAiPortaritInfo = new Dictionary<string, PortraitData>();

	private PortraitData m_SelfPortraitData;

	public PortraitData selfPortraitData
	{
		get
		{
			return m_SelfPortraitData;
		}
		private set
		{
			if (m_SelfPortraitData == value)
			{
				return;
			}
			List<GamerInfo> list = new List<GamerInfo>();
			if (m_SelfPortraitData != null && m_UsedAccountPortraitData.TryGetValue(m_SelfPortraitData, out var value2))
			{
				for (int i = 0; i < value2.Count; i++)
				{
					GamerInfo gamerInfo = value2[i];
					if (gamerInfo.accountId == SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId)
					{
						list.Add(gamerInfo);
						value2.RemoveAt(i);
						i--;
					}
				}
				if (value2.Count == 0)
				{
					m_UsedAccountPortraitData.Remove(m_SelfPortraitData);
				}
			}
			m_SelfPortraitData = value;
			if (m_SelfPortraitData != null)
			{
				if (m_UsedAccountPortraitData.TryGetValue(m_SelfPortraitData, out value2))
				{
					value2.AddRange(list);
				}
				else
				{
					m_UsedAccountPortraitData.Add(m_SelfPortraitData, list);
				}
				Debug.Log($"[OtherGamerInfoManager] selfPortraitData:{m_SelfPortraitData}");
			}
			else
			{
				Debug.Log("[OtherGamerInfoManager] selfPortraitData set to null");
			}
			foreach (ISelfAccountPortraitChangedCallbacks selfAccountPortraitChangedCallbackse in m_SelfAccountPortraitChangedCallbackses)
			{
				selfAccountPortraitChangedCallbackse.OnSelfAccountPortraitChanged();
			}
		}
	}

	public void AddSelfAccountPortraitChangedCallback(ISelfAccountPortraitChangedCallbacks callbacks)
	{
		m_SelfAccountPortraitChangedCallbackses.Add(callbacks);
	}

	public void RemoveSelfAccountPortraitChangedCallback(ISelfAccountPortraitChangedCallbacks callbacks)
	{
		m_SelfAccountPortraitChangedCallbackses.Remove(callbacks);
	}

	private void Start()
	{
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddGamerInfoCallback(this);
	}

	private void Update()
	{
		if (selfPortraitData == null)
		{
			SetSelfPortraitToDefault();
		}
		if (m_NewAddedGamerInfo.Count <= 0)
		{
			return;
		}
		m_ProcessedGamerInfo.Clear();
		for (int i = 0; i < m_NewAddedGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = m_NewAddedGamerInfo[i];
			if (string.IsNullOrEmpty(gamerInfo.accountId) || (m_BackUpAiPortaritInfo.Count != 0 && gamerInfo.accountId == "AiClientId" && string.IsNullOrEmpty(gamerInfo.gamerName)))
			{
				continue;
			}
			m_ProcessedGamerInfo.Add(gamerInfo);
			if (gamerInfo.accountId == SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId)
			{
				if (selfPortraitData != null)
				{
					RecordUsedAccountPortraitData(selfPortraitData, gamerInfo);
				}
				continue;
			}
			if (gamerInfo.accountId == "AiClientId")
			{
				PortraitData value = null;
				if (m_BackUpAiPortaritInfo.TryGetValue(gamerInfo.gamerName, out value))
				{
					Debug.LogFormat("[OtherGamerInfoManager] use ai cache, gamerName:{0}, portraitData:{1}", gamerInfo.gamerName, value);
				}
				else
				{
					value = GetNextUnusedAccountPortrait();
				}
				RecordUsedAccountPortraitData(value, gamerInfo);
				continue;
			}
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode)
			{
				PortraitData portraitData = GetAccountPortrait(gamerInfo.accountId);
				if (portraitData == null)
				{
					portraitData = GetNextUnusedAccountPortrait();
				}
				RecordUsedAccountPortraitData(portraitData, gamerInfo);
				continue;
			}
			OtherGamerInfo value2 = null;
			if (m_CacheOtherGamerInfoDic.TryGetValue(gamerInfo.accountId, out value2))
			{
				Debug.LogFormat("[OtherGamerInfoManager] Use cache, gamerInfo:{0}", gamerInfo);
				RecordUsedAccountPortraitData(value2.portraitData, gamerInfo);
			}
			Debug.LogFormat("[OtherGamerInfoManager] GetPlayerInfo:{0}", gamerInfo.accountId);
			ClientAgent.singleton.GetPlayerInfo(gamerInfo.accountId, GetOtherAccountInfoDone);
		}
		for (int j = 0; j < m_ProcessedGamerInfo.Count; j++)
		{
			GamerInfo item = m_ProcessedGamerInfo[j];
			m_NewAddedGamerInfo.Remove(item);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveGamerInfoCallback(this);
		}
	}

	private PortraitData GetNextUnusedAccountPortrait()
	{
		PortraitData portraitData = null;
		int num = Random.Range(0, AutoCreateSingleton<AccountPortraitLoadManager>.singleton.allPortraitData.Count);
		if (m_UsedAccountPortraitData.Count >= AutoCreateSingleton<AccountPortraitLoadManager>.singleton.allPortraitData.Count)
		{
			portraitData = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.allPortraitData[num];
		}
		else
		{
			while (true)
			{
				portraitData = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.allPortraitData[num];
				if (m_UsedAccountPortraitData.ContainsKey(portraitData))
				{
					if (++num >= AutoCreateSingleton<AccountPortraitLoadManager>.singleton.allPortraitData.Count)
					{
						num = 0;
					}
					continue;
				}
				break;
			}
		}
		return portraitData;
	}

	private void GetOtherAccountInfoDone(GetPlayerInfoResult getPlayerInfoResult)
	{
		Debug.LogFormat("[OtherGamerInfoManager] GetOtherAccountInfoDone:{0}", getPlayerInfoResult);
		string text = "200";
		if (getPlayerInfoResult != null && getPlayerInfoResult.code == GetPlayerInfoResult.GetPlayerInfoCode.Success)
		{
			text = getPlayerInfoResult.info.avatar;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		PortraitData portraitDataByShortCode = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode(text);
		if (portraitDataByShortCode == null)
		{
			return;
		}
		List<GamerInfo> list = new List<GamerInfo>();
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			if (gamerInfo.accountId == getPlayerInfoResult.id)
			{
				list.Add(gamerInfo);
			}
		}
		List<GamerInfo> value = null;
		if (m_UsedAccountPortraitData.TryGetValue(portraitDataByShortCode, out value))
		{
			for (int j = 0; j < list.Count; j++)
			{
				GamerInfo gamerInfo2 = list[j];
				bool flag = false;
				for (int k = 0; k < value.Count; k++)
				{
					if (value[k] == gamerInfo2)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					value.Add(gamerInfo2);
				}
			}
		}
		else
		{
			m_UsedAccountPortraitData.Add(portraitDataByShortCode, list);
		}
		UpdateCache(getPlayerInfoResult.id, portraitDataByShortCode, getPlayerInfoResult.info.displayName, getPlayerInfoResult.info.specialId);
	}

	private void UpdateCache(string accountId, PortraitData portraitData, string displayName, string specialId)
	{
		Debug.LogFormat("[OtherGamerInfoManager] UpdateCache, accountId:{0}, portraitData:{1}", accountId, portraitData);
		OtherGamerInfo value = null;
		if (m_CacheOtherGamerInfoDic.TryGetValue(accountId, out value))
		{
			value.portraitData = portraitData;
			value.displayName = displayName;
			value.specialId = specialId;
			for (int i = 0; i < m_CacheOtherGamerInfoList.Count; i++)
			{
				OtherGamerInfo otherGamerInfo = m_CacheOtherGamerInfoList[i];
				if (otherGamerInfo.accountId == accountId)
				{
					m_CacheOtherGamerInfoList.RemoveAt(i);
					break;
				}
			}
		}
		else
		{
			value = new OtherGamerInfo();
			value.accountId = accountId;
			value.portraitData = portraitData;
			value.displayName = displayName;
			value.specialId = specialId;
			m_CacheOtherGamerInfoDic.Add(accountId, value);
		}
		m_CacheOtherGamerInfoList.Insert(0, value);
		if (m_CacheOtherGamerInfoList.Count > 50)
		{
			m_CacheOtherGamerInfoDic.Remove(m_CacheOtherGamerInfoList[m_CacheOtherGamerInfoList.Count - 1].accountId);
			m_CacheOtherGamerInfoList.RemoveAt(m_CacheOtherGamerInfoList.Count - 1);
		}
	}

	private void GetSelfInfoDone(GetPlayerInfoResult getPlayerInfoResult)
	{
		if (getPlayerInfoResult.code == GetPlayerInfoResult.GetPlayerInfoCode.Success)
		{
			string avatar = getPlayerInfoResult.info.avatar;
			if (!string.IsNullOrEmpty(avatar))
			{
				selfPortraitData = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode(avatar);
			}
		}
	}

	public void SetSelfPortraitToDefault()
	{
		selfPortraitData = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode("200");
	}

	public void RegisterDone(bool success)
	{
		if (success)
		{
			string id = AccountManager.singleton.accountInfo.id;
			if (!string.IsNullOrEmpty(id))
			{
				ClientAgent.singleton.GetPlayerInfo(id, GetSelfInfoDone);
			}
		}
	}

	public void LoginInDone(bool success)
	{
		if (success)
		{
			string id = AccountManager.singleton.accountInfo.id;
			if (!string.IsNullOrEmpty(id))
			{
				ClientAgent.singleton.GetPlayerInfo(id, GetSelfInfoDone);
			}
		}
	}

	public OtherGamerInfo GetOtherGamerInfo(string accountId)
	{
		if (m_CacheOtherGamerInfoDic.ContainsKey(accountId))
		{
			return m_CacheOtherGamerInfoDic[accountId];
		}
		Debug.LogErrorFormat("[OtherGamerInfoManager] Other gamer info for account id: {0} can't be found", accountId);
		return null;
	}

	public PortraitData GetAccountPortrait(GamerInfo gamerInfo)
	{
		foreach (KeyValuePair<PortraitData, List<GamerInfo>> usedAccountPortraitDatum in m_UsedAccountPortraitData)
		{
			for (int i = 0; i < usedAccountPortraitDatum.Value.Count; i++)
			{
				GamerInfo gamerInfo2 = usedAccountPortraitDatum.Value[i];
				if (gamerInfo2 == gamerInfo)
				{
					return usedAccountPortraitDatum.Key;
				}
			}
		}
		return null;
	}

	private PortraitData GetAccountPortrait(string accountId)
	{
		foreach (KeyValuePair<PortraitData, List<GamerInfo>> usedAccountPortraitDatum in m_UsedAccountPortraitData)
		{
			for (int i = 0; i < usedAccountPortraitDatum.Value.Count; i++)
			{
				GamerInfo gamerInfo = usedAccountPortraitDatum.Value[i];
				if (gamerInfo.accountId == accountId)
				{
					return usedAccountPortraitDatum.Key;
				}
			}
		}
		return null;
	}

	public void UpdateSelfAccountPortraitInfo()
	{
		Item currentAvatar = AutoCreateSingleton<ItemManager>.singleton.currentAvatar;
		if (currentAvatar != null && selfPortraitData.shortCode != currentAvatar.shortCode)
		{
			selfPortraitData = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode(currentAvatar.shortCode);
		}
	}

	private void OnGamerInfoDeletedImpl(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[OtherGamerInfoManager] OnGamerInfoDeletedImpl:{0}", gamerInfo);
		PortraitData portraitData = null;
		foreach (KeyValuePair<PortraitData, List<GamerInfo>> usedAccountPortraitDatum in m_UsedAccountPortraitData)
		{
			for (int i = 0; i < usedAccountPortraitDatum.Value.Count; i++)
			{
				GamerInfo gamerInfo2 = usedAccountPortraitDatum.Value[i];
				if (gamerInfo2 == gamerInfo)
				{
					usedAccountPortraitDatum.Value.Remove(gamerInfo);
					if (usedAccountPortraitDatum.Value.Count == 0)
					{
						portraitData = usedAccountPortraitDatum.Key;
						break;
					}
				}
			}
		}
		if (portraitData != null)
		{
			m_UsedAccountPortraitData.Remove(portraitData);
		}
	}

	private void RecordUsedAccountPortraitData(PortraitData portraitData, GamerInfo gamerInfo)
	{
		List<GamerInfo> value = null;
		if (!m_UsedAccountPortraitData.TryGetValue(portraitData, out value))
		{
			value = new List<GamerInfo>();
			m_UsedAccountPortraitData.Add(portraitData, value);
		}
		value.Add(gamerInfo);
	}

	public void BackUpAiPortraitsInfo()
	{
		Debug.LogFormat("[OtherGamerInfoManager] BackUpAiPortraitsInfo");
		ClearBackUpAiPortraitInfo();
		foreach (KeyValuePair<PortraitData, List<GamerInfo>> usedAccountPortraitDatum in m_UsedAccountPortraitData)
		{
			for (int i = 0; i < usedAccountPortraitDatum.Value.Count; i++)
			{
				GamerInfo gamerInfo = usedAccountPortraitDatum.Value[i];
				if (gamerInfo != null && gamerInfo.accountId == "AiClientId" && !string.IsNullOrEmpty(gamerInfo.gamerName))
				{
					if (!m_BackUpAiPortaritInfo.ContainsKey(gamerInfo.gamerName))
					{
						m_BackUpAiPortaritInfo.Add(gamerInfo.gamerName, usedAccountPortraitDatum.Key);
					}
					Debug.LogFormat("[OtherGamerInfoManager] BackUpAiPortraitsInfo, gamerName:{0}, portraitData:{1}", gamerInfo.gamerName, usedAccountPortraitDatum.Key);
				}
			}
		}
	}

	public void ClearBackUpAiPortraitInfo()
	{
		Debug.LogFormat("[OtherGamerInfoManager] ClearBackUpAiPortraitInfo");
		m_BackUpAiPortaritInfo.Clear();
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoCreated(GamerInfo gamerInfo)
	{
		m_NewAddedGamerInfo.Add(gamerInfo);
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoDeleted(GamerInfo gamerInfo)
	{
		if (m_NewAddedGamerInfo.Contains(gamerInfo))
		{
			m_NewAddedGamerInfo.Remove(gamerInfo);
		}
		OnGamerInfoDeletedImpl(gamerInfo);
	}
}
