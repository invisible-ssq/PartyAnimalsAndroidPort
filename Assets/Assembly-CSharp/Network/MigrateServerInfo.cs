using UnityEngine;

namespace Network;

public class MigrateServerInfo : MonoBehaviour
{
	private string m_Id;

	private string m_Ip;

	private int m_Port;

	public string id
	{
		get
		{
			return m_Id;
		}
		set
		{
			if (m_Id != value)
			{
				m_Id = value;
				Debug.LogFormat("[MigrateServerInfo] new id:{0}", m_Id);
			}
		}
	}

	public string ip
	{
		get
		{
			return m_Ip;
		}
		set
		{
			if (m_Ip != value)
			{
				m_Ip = value;
				Debug.LogFormat("[MigrateServerInfo] new ip:{0}", m_Ip);
			}
		}
	}

	public int port
	{
		get
		{
			return m_Port;
		}
		set
		{
			if (m_Port != value)
			{
				m_Port = value;
				Debug.LogFormat("[MigrateServerInfo] new port:{0}", m_Port);
			}
		}
	}

	private void Awake()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.migrateServerInfo = this;
	}
}
