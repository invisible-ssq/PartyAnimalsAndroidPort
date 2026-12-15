using UnityEngine;
using UnityEngine.UI;

public class NameTagCountDown : NetworkBehaviour
{
	[SyncField]
	public float timeCount;

	public Text timeText;

	private void Awake()
	{
		timeCount = float.PositiveInfinity;
	}

	private void Update()
	{
		timeText.text = (int)timeCount + "s";
		if (timeCount < 0f)
		{
			timeText.text = string.Empty;
		}
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			timeCount -= Time.deltaTime;
			if (!SingletonMonoBehaviour<NameTagController>.singleton.isWaitingForRespawn && timeCount < 0f)
			{
				SingletonMonoBehaviour<NameTagController>.singleton.TimeUp();
			}
		}
	}
}
