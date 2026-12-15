using UnityEngine;

public class ScaleChange : NetworkBehaviour
{
	[SyncField]
	public float scale = 8f;

	public float countDown = 180f;

	public float scaleChange = 0.00052f;

	private void Start()
	{
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			countDown -= Time.deltaTime;
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && scale > 0.0002f)
			{
				scale -= scaleChange;
			}
			base.transform.localScale = new Vector3(scale, scale, scale);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Ending)
		{
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				scale = 8f;
			}
			base.transform.localScale = new Vector3(scale, scale, scale);
		}
	}
}
