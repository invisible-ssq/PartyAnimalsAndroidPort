using UnityEngine;
using UnityEngine.UI;

public class ScoreBoardSystem : SingletonMonoBehaviour<ScoreBoardSystem>
{
	public Text RedScore;

	public Text BlueScore;

	public Text GreenScore;

	public Text YellowScore;

	[SyncField]
	public int TRedScore;

	[SyncField]
	public int TBlueScore;

	[SyncField]
	public int TGreenScore;

	[SyncField]
	public int TYellowScore;

	public bool GameEnds = false;

	[SyncField]
	public float GameTime;

	public Text Timer;

	protected override void Awake()
	{
		base.Awake();
		GameEnds = false;
	}

	private void Start()
	{
	}

	private void Update()
	{
		RedScore.text = TRedScore.ToString();
		BlueScore.text = TBlueScore.ToString();
		GreenScore.text = TGreenScore.ToString();
		YellowScore.text = TYellowScore.ToString();
		if (Timer != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
		{
			if (GameTime <= 0f)
			{
				GameEnds = true;
				return;
			}
			GameEnds = false;
			GameTime -= Time.deltaTime;
			Timer.text = GameTime.ToString();
		}
	}
}
