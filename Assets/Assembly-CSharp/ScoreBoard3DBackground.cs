using UnityEngine;

public class ScoreBoard3DBackground : MonoBehaviour
{
	private void Awake()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.scoreBoard3DBackground = this;
	}
}
