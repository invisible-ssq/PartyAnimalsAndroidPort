using UnityEngine;

namespace Network;

public class WaitingSceneLoader : MonoBehaviour
{
	private void Awake()
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<WaitingCharacterManager>();
	}
}
