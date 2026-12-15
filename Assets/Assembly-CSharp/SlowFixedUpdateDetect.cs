using UnityEngine;

public class SlowFixedUpdateDetect
{
	private int fixedupdateCount = 0;

	private float updateTimer = 0f;

	public SlowFixedUpdateDetect()
	{
		updateTimer = Time.realtimeSinceStartup;
	}

	public void FixedUpdate()
	{
		fixedupdateCount++;
	}

	public void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup - updateTimer >= 1f)
		{
			float num = (float)fixedupdateCount / (realtimeSinceStartup - updateTimer);
			if (num < 49.4f && BoltNetwork.isServer && SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ongoing)
			{
				Debug.LogError("FixedUpdate is too slow! Running at " + num + " per second!");
			}
			updateTimer = realtimeSinceStartup;
			fixedupdateCount = 0;
		}
	}
}
