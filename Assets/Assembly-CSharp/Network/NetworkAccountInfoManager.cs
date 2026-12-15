using System.Collections.Generic;
using UnityEngine;

namespace Network;

public class NetworkAccountInfoManager : SingletonMonoBehaviour<NetworkAccountInfoManager>
{
	private NetworkAccountInfo m_CurrentNetworkAccountInfo;

	public List<NetworkAccountInfo> allNetworkAccountInfos = new List<NetworkAccountInfo>();

	public NetworkAccountInfo currentNetworkAccountInfo
	{
		get
		{
			return m_CurrentNetworkAccountInfo;
		}
		set
		{
			if (m_CurrentNetworkAccountInfo != value)
			{
				m_CurrentNetworkAccountInfo = value;
				if (m_CurrentNetworkAccountInfo != null)
				{
					Debug.LogFormat("[NetworkAccountInfoManager] new currentNetworkAccountInfo:{0}", m_CurrentNetworkAccountInfo);
				}
				else
				{
					Debug.LogFormat("[NetworkAccountInfoManager] new currentNetworkAccountInfo to null", m_CurrentNetworkAccountInfo);
				}
			}
		}
	}

	public void AddNetworkAccountInfo(NetworkAccountInfo networkAccountInfo)
	{
		if (!allNetworkAccountInfos.Contains(networkAccountInfo))
		{
			Debug.LogFormat("[NetworkAccountInfoManager] AddNetworkAccountInfo networkAccountInfo:{0}", networkAccountInfo);
			allNetworkAccountInfos.Add(networkAccountInfo);
		}
	}

	public void RemoveNetworkAccountInfo(NetworkAccountInfo networkAccountInfo)
	{
		if (allNetworkAccountInfos.Contains(networkAccountInfo))
		{
			Debug.LogFormat("[NetworkAccountInfoManager] RemoveNetworkAccountInfo networkAccountInfo:{0}", networkAccountInfo);
			allNetworkAccountInfos.Remove(networkAccountInfo);
		}
	}

	public NetworkAccountInfo GetNetworkAccountInfo(string accountId)
	{
		for (int i = 0; i < allNetworkAccountInfos.Count; i++)
		{
			NetworkAccountInfo networkAccountInfo = allNetworkAccountInfos[i];
			if (networkAccountInfo.accountId == accountId)
			{
				return networkAccountInfo;
			}
		}
		return null;
	}
}
