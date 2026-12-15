using BeautifyEffect;
using UnityEngine;

namespace Network;

public class CameraItemNetworkEntity : BaseNetworkEntityWithoutState
{
	private CameraItem m_CameraItem;

	protected override void Awake()
	{
		base.Awake();
		m_CameraItem = GetComponent<CameraItem>();
		if (!BoltNetwork.isServer)
		{
			return;
		}
		Object.Destroy(m_CameraItem.camTargetManager);
		Object.Destroy(m_CameraItem.camHolderRotator);
		Object.Destroy(m_CameraItem.ppReplayHelper);
		Object.Destroy(m_CameraItem.camReplayHelper);
		Object.Destroy(m_CameraItem.visualEffectController);
		if (m_CameraItem.beautify == null)
		{
			m_CameraItem.beautify = GetComponentInChildren<Beautify>();
			if (m_CameraItem.beautify != null)
			{
				Object.Destroy(m_CameraItem.beautify);
			}
		}
	}
}
