using System.Text;
using UnityEngine;

namespace Network;

public class NetworkAccountInfo : MonoBehaviour
{
	private string m_AccountId;

	private string m_InvitationToken;

	private string[] m_SessionId = new string[4];

	public string accountId
	{
		get
		{
			return m_AccountId;
		}
		set
		{
			if (m_AccountId != value)
			{
				m_AccountId = value;
				Debug.LogFormat("[NetworkAccountInfo] new accountId:{0}", m_AccountId);
			}
		}
	}

	public string invitationToken
	{
		get
		{
			return m_InvitationToken;
		}
		set
		{
			if (m_InvitationToken != value)
			{
				m_InvitationToken = value;
				Debug.LogFormat("[NetworkAccountInfo] new invitationToken:{0}", m_InvitationToken);
			}
		}
	}

	public string[] sessionId => m_SessionId;

	private void Awake()
	{
		if (BoltNetwork.isServer)
		{
			SingletonMonoBehaviour<NetworkAccountInfoManager>.singleton.AddNetworkAccountInfo(this);
		}
		else if (BoltNetwork.isClient)
		{
			SingletonMonoBehaviour<NetworkAccountInfoManager>.singleton.currentNetworkAccountInfo = this;
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<NetworkAccountInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<NetworkAccountInfoManager>.singleton.RemoveNetworkAccountInfo(this);
			SingletonMonoBehaviour<NetworkAccountInfoManager>.singleton.currentNetworkAccountInfo = null;
		}
	}

	public void SetGamerSessionId(int index, string gamerSessionId)
	{
		if (index < 0 || index >= 4)
		{
			Debug.LogErrorFormat("[NetworkAccountInfo] SetGamerSessionId index {0} out of range.", index);
			return;
		}
		Debug.LogFormat("[NetworkAccountInfo] SetGamerSessionId index:{0}, gamerSessionId:{1}", index, gamerSessionId);
		sessionId[index] = gamerSessionId;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("accountId:{0}", accountId);
		stringBuilder.AppendFormat("invitationToken:{0}", invitationToken);
		for (int i = 0; i < 4; i++)
		{
			stringBuilder.AppendFormat(", sessionId{0}:{1}", i, sessionId[i]);
		}
		return stringBuilder.ToString();
	}
}
