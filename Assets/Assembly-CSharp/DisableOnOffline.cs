using UnityEngine;

public class DisableOnOffline : MonoBehaviour
{
	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
