using UnityEngine;

public class OnlineStatusIcon : MonoBehaviour
{
	public GameObject onlineIcon;

	public GameObject invisibleIcon;

	private void Update()
	{
		onlineIcon.SetActive(!SingletonMonoBehaviour<PlayerOnlineStateManager>.singleton.isInvisible);
		invisibleIcon.SetActive(SingletonMonoBehaviour<PlayerOnlineStateManager>.singleton.isInvisible);
	}
}
