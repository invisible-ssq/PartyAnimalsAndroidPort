using UnityEngine;

public class DestroyOnOffline : MonoBehaviour
{
	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
