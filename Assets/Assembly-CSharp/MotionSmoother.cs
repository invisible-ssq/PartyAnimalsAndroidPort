using UnityEngine;

[DisallowMultipleComponent]
public class MotionSmoother : MonoBehaviour
{
	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton == null || !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			SingletonMonoBehaviour<MotionSmootherManager>.singleton.RegisterTransform(base.transform);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<MotionSmootherManager>.singleton != null)
		{
			SingletonMonoBehaviour<MotionSmootherManager>.singleton.RemoveTransform(base.transform);
		}
	}
}
