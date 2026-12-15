using Ui;
using UnityEngine.UI;

public class DeathMatchScoreItem : BaseScoreItem
{
	public Text killNumber;

	public Text deathNumber;

	public override void SetItemProperty(ScoreBoardRoot.ScoreBoardItemData scoreBoardItemData)
	{
		base.SetItemProperty(scoreBoardItemData);
		killNumber.text = scoreBoardItemData.score.ToString();
		deathNumber.text = scoreBoardItemData.deathNumber.ToString();
	}
}
