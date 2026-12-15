using UnityEngine;
using UnityEngine.UI;

public class QuadCTF : NetworkBehaviour
{
	public GameObject TeamRedTrigger;

	public GameObject TeamYellowTrigger;

	public GameObject TeamBlueTrigger;

	public GameObject TeamGreenTrigger;

	public GameObject TargetBall;

	[SyncField]
	public int TeamRedScore;

	[SyncField]
	public int TeamYellowScore;

	[SyncField]
	public int TeamBlueScore;

	[SyncField]
	public int TeamGreenScore;

	public Text TeamRedScoreBoard;

	public Text TeamYellowScoreBoard;

	public Text TeamBlueScoreBoard;

	public Text TeamGreenScoreBoard;

	public Text Timer;

	public int TeamScoreLimit = 200;

	public float CheckInterval = 30f;

	public float OneSecInterval = 1f;

	[SyncField]
	public float CheckTimer;

	private void Start()
	{
		CheckTimer = CheckInterval;
		TeamRedScore = 200;
		TeamYellowScore = 200;
		TeamBlueScore = 200;
		TeamGreenScore = 200;
	}

	private void Update()
	{
		if (TeamRedScore == 0 || TeamYellowScore == 0 || TeamBlueScore == 0 || TeamGreenScore == 0)
		{
			Timer.text = "GG";
			return;
		}
		if (CheckTimer >= 0f)
		{
			CheckTimer -= Time.deltaTime;
		}
		else
		{
			if (TeamRedScore > 10)
			{
				TeamRedScore -= TeamRedTrigger.GetComponent<FlagDetector>().ScoreDetected;
			}
			if (TeamYellowScore > 10)
			{
				TeamYellowScore -= TeamYellowTrigger.GetComponent<FlagDetector>().ScoreDetected;
			}
			if (TeamBlueScore > 10)
			{
				TeamBlueScore -= TeamBlueTrigger.GetComponent<FlagDetector>().ScoreDetected;
			}
			if (TeamGreenScore > 10)
			{
				TeamGreenScore -= TeamGreenTrigger.GetComponent<FlagDetector>().ScoreDetected;
			}
			if (TargetBall != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
			{
				TargetBall.GetComponent<Rigidbody>().AddForce(new Vector3(Random.Range(-1000, 1000), 0f, Random.Range(-1000, 1000)), ForceMode.Impulse);
			}
			CheckTimer = CheckInterval;
		}
		if (OneSecInterval > 0f)
		{
			OneSecInterval -= Time.deltaTime;
		}
		else
		{
			TeamRedScore -= TeamRedTrigger.GetComponent<FlagDetector>().ScoreDetected / 5;
			TeamYellowScore -= TeamYellowTrigger.GetComponent<FlagDetector>().ScoreDetected / 5;
			TeamBlueScore -= TeamBlueTrigger.GetComponent<FlagDetector>().ScoreDetected / 5;
			TeamGreenScore -= TeamGreenTrigger.GetComponent<FlagDetector>().ScoreDetected / 5;
			OneSecInterval = 1f;
			TeamRedScoreBoard.text = TeamRedScore.ToString();
			TeamYellowScoreBoard.text = TeamYellowScore.ToString();
			TeamBlueScoreBoard.text = TeamBlueScore.ToString();
			TeamGreenScoreBoard.text = TeamGreenScore.ToString();
		}
		if (CheckTimer > CheckInterval - 1f)
		{
		}
		Timer.text = CheckTimer.ToString();
	}
}
