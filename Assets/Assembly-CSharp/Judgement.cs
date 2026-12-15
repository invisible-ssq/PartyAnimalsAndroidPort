using UnityEngine;
using UnityEngine.UI;

public class Judgement : NetworkBehaviour
{
	public Text CountDownTimer;

	public Text JudgementText;

	[SyncField]
	public float countdown;

	public ArcadeController Team1;

	public ArcadeController Team2;

	private void Start()
	{
		countdown = 10f;
	}

	private void Update()
	{
		if (countdown <= 0f)
		{
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				countdown = 10f;
			}
			if (Team1.Selector == 0)
			{
				if (Team2.Selector == 0)
				{
					JudgementText.text = "Draw";
				}
				if (Team2.Selector == 1)
				{
					JudgementText.text = "Team 2 Win";
					if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
					{
						ProtoGameController.singleton.AddScoreToTeam(2, 5);
					}
				}
				if (Team2.Selector == 2)
				{
					JudgementText.text = "Team 1 Win";
					if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
					{
						ProtoGameController.singleton.AddScoreToTeam(1, 10);
					}
				}
			}
			if (Team1.Selector == 1)
			{
				if (Team2.Selector == 0)
				{
					JudgementText.text = "Team 1 Win";
					if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
					{
						ProtoGameController.singleton.AddScoreToTeam(1, 5);
					}
				}
				if (Team2.Selector == 1)
				{
					JudgementText.text = "Draw";
				}
				if (Team2.Selector == 2)
				{
					JudgementText.text = "Team 2 Win";
					if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
					{
						ProtoGameController.singleton.AddScoreToTeam(2, 2);
					}
				}
			}
			if (Team1.Selector != 2)
			{
				return;
			}
			if (Team2.Selector == 0)
			{
				JudgementText.text = "Team 2 Win";
				if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
				{
					ProtoGameController.singleton.AddScoreToTeam(2, 10);
				}
			}
			if (Team2.Selector == 1)
			{
				JudgementText.text = "Team 1 Win";
				if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
				{
					ProtoGameController.singleton.AddScoreToTeam(1, 2);
				}
			}
			if (Team2.Selector == 2)
			{
				JudgementText.text = "Draw";
			}
		}
		else
		{
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				countdown -= Time.deltaTime;
			}
			JudgementText.text = "Judgement In";
			CountDownTimer.text = countdown.ToString();
		}
	}
}
