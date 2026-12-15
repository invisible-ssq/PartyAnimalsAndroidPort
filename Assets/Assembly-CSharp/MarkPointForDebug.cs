using Network;
using UnityEngine;

public class MarkPointForDebug
{
	private int m_Index;

	public void UpdateLogic()
	{
		if (KMInput.GetKey(KeyCode.LeftControl) && KMInput.GetKeyDown(KeyCode.M))
		{
			Debug.LogErrorFormat("Mark point for local {0}", m_Index);
			if (BoltNetwork.isClient)
			{
				EventSender.SendClientToServerEvent(ServerEventId.MarkPointForDebug, m_Index.ToString());
			}
			else if (BoltNetwork.isServer)
			{
				EventSender.SendServerToAllClientEvent(ClientEventId.MarkPointForDebug, m_Index.ToString());
			}
			m_Index++;
		}
	}
}
