using UnityEngine;

public class FlagDetector : MonoBehaviour
{
	public int ScoreDetected;

	private void OnTriggerEnter(Collider other)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (other != null && other.name.StartsWith("5pts"))
			{
				ScoreDetected += 5;
			}
			if (other != null && other.name.StartsWith("3pts"))
			{
				ScoreDetected += 3;
			}
			if (other != null && other.name.StartsWith("CubeCandy"))
			{
				ScoreDetected++;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (other != null && other.name.StartsWith("5pts"))
			{
				ScoreDetected -= 5;
			}
			if (other != null && other.name.StartsWith("3pts"))
			{
				ScoreDetected -= 3;
			}
			if (other != null && other.name.StartsWith("CubeCandy"))
			{
				ScoreDetected--;
			}
		}
	}
}
