using UnityEngine;

public class BaseGameSceneReference : MonoBehaviour
{
	private void Start()
	{
		SingletonMonoBehaviour<GameControllerUtility>.singleton.baseGameSceneReference = this;
	}
}
