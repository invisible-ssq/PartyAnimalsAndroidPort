using System;

public class AlienSync : NetworkBehaviour
{
	[SyncField]
	public int alienStatus;

	private KillAliens[] m_KillAliens;

	private char[] m_Temp;

	private void Start()
	{
		m_KillAliens = GetComponentsInChildren<KillAliens>();
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			alienStatus = 0;
			for (int i = 0; i < m_KillAliens.Length; i++)
			{
				alienStatus = (alienStatus << 1) + (m_KillAliens[i].gameObject.activeSelf ? 1 : 0);
			}
		}
		else
		{
			m_Temp = Convert.ToString(alienStatus, 2).PadLeft(m_KillAliens.Length, '0').ToCharArray();
			for (int j = 0; j < m_Temp.Length; j++)
			{
				m_KillAliens[j].gameObject.SetActive(m_Temp[j].Equals('1'));
			}
		}
	}
}
