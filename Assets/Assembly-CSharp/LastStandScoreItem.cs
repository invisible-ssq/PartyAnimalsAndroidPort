using System.Collections.Generic;
using Ui;
using UnityEngine;

public class LastStandScoreItem : BaseScoreItem
{
	public List<GameObject> normalGroup = new List<GameObject>();

	public List<GameObject> starGroup = new List<GameObject>();

	public void SetStar(int num)
	{
		num = Mathf.Clamp(num, 0, normalGroup.Count);
		for (int i = 0; i < num; i++)
		{
			if (i < starGroup.Count)
			{
				starGroup[i].SetActive(value: true);
			}
			normalGroup[i].SetActive(value: false);
		}
	}

	public override void SetItemProperty(ScoreBoardRoot.ScoreBoardItemData scoreBoardItemData)
	{
		base.SetItemProperty(scoreBoardItemData);
		SetStar(scoreBoardItemData.score);
	}
}
