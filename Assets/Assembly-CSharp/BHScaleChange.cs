using UnityEngine;

public class BHScaleChange : NetworkBehaviour
{
	[SyncField]
	public float scale;

	private void Start()
	{
		scale = 2f;
	}

	private void Update()
	{
		base.transform.localScale = new Vector3(scale, scale, scale);
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
			{
				scale += 0.0005f;
			}
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Ending)
			{
				scale = 2f;
			}
		}
	}
}
