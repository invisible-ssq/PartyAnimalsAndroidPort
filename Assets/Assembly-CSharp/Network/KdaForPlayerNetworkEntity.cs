using UnityEngine;

namespace Network;

public class KdaForPlayerNetworkEntity : MonoBehaviour
{
	private KdaForPlayer m_KdaForPlayer;

	private void Awake()
	{
		if (BoltNetwork.isRunning)
		{
			m_KdaForPlayer = GetComponent<KdaForPlayer>();
			if (BoltNetwork.isClient)
			{
				Object.Destroy(m_KdaForPlayer);
				m_KdaForPlayer = null;
			}
		}
		else
		{
			Object.Destroy(this);
		}
	}
}
