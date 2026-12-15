using UnityEngine;

public class DeleteTransReplayOnWingsWhenNonLocalGameMode : MonoBehaviour
{
	public TransformReplayHelper transformReplayHelper;

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			Object.Destroy(transformReplayHelper);
		}
	}
}
