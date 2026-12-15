using UnityEngine;

namespace Network;

public class DisableOnServer : MonoBehaviour
{
	private void Awake()
	{
		if (BoltNetwork.isServer)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
