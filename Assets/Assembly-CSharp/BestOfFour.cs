using UnityEngine;

public class BestOfFour : MonoBehaviour
{
	public int RedScore;

	public int BlueScore;

	public int GreenScore;

	public int YellowScore;

	public float WinnerCountDown = 4f;

	private void Update()
	{
		if (RedScore > 1 || BlueScore > 1 || YellowScore > 1 || GreenScore > 1)
		{
			WinnerCountDown -= Time.deltaTime;
		}
		else
		{
			WinnerCountDown = 3f;
		}
		if (WinnerCountDown <= 0f && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
		{
			ScrambleGameController.singleton.TeamWin(1);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other != null)
		{
			if (other.transform.parent.name.StartsWith("TeamRed"))
			{
				RedScore++;
			}
			else if (other.transform.parent.name.StartsWith("TeamBlue"))
			{
				BlueScore++;
			}
			else if (other.transform.parent.name.StartsWith("TeamYellow"))
			{
				YellowScore++;
			}
			else if (other.transform.parent.name.StartsWith("TeamGreen"))
			{
				GreenScore++;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other != null)
		{
			if (other.transform.parent.name.StartsWith("TeamRed"))
			{
				RedScore--;
			}
			if (other.transform.parent.name.StartsWith("TeamBlue"))
			{
				BlueScore--;
			}
			if (other.transform.parent.name.StartsWith("TeamYellow"))
			{
				YellowScore--;
			}
			if (other.transform.parent.name.StartsWith("TeamGreen"))
			{
				GreenScore--;
			}
		}
	}
}
