using Ui;
using UnityEngine.UI;

public class CaptureFlagScoreItem : BaseScoreItem
{
	public Text score;

	public override void SetItemProperty(ScoreBoardRoot.ScoreBoardItemData scoreBoardItemData)
	{
		base.SetItemProperty(scoreBoardItemData);
		score.text = scoreBoardItemData.score.ToString();
	}
}
