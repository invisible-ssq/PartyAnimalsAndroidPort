using UnityEngine;

public class DestroyOnServer : MonoBehaviour
{
	private void Awake()
	{
		if (BoltNetwork.isServer)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
