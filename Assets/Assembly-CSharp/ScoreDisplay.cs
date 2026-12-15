using Bolt;
using UnityEngine;
using UnityEngine.UI;

public class ScoreDisplay : EntityBehaviour<IScoreState>
{
	private int TeamScore = 0;

	public GameObject TextBoard;

	public void AddScore()
	{
		TeamScore++;
		OnScoreChanged();
	}

	public override void Attached()
	{
		if (BoltNetwork.isClient)
		{
			base.state.AddCallback("Score", OnScoreChanged);
		}
	}

	private void OnScoreChanged()
	{
		if (BoltNetwork.isServer)
		{
			base.state.Score = TeamScore;
		}
		else if (BoltNetwork.isClient)
		{
			TeamScore = base.state.Score;
		}
		TextBoard.GetComponent<Text>().text = TeamScore.ToString();
	}
}
