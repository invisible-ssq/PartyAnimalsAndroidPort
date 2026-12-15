using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class BaseScoreItem : MonoBehaviour
{
	public Text rankText;

	public Image playerPhoto;

	public Text playerName;

	public RectTransform you;

	public Text youText;

	public float offset;

	public float maxNameLength;

	public int localIndex;

	public bool isSelf;

	private AutoStrText m_NameAutoStrText;

	private const string kYou = "YOU";

	private static readonly string[] s_PlayerIndicators = new string[4] { "P1", "P2", "P3", "P4" };

	private void Awake()
	{
		m_NameAutoStrText = playerName.GetComponent<AutoStrText>();
	}

	public void SetSelfIndicator()
	{
		List<GamerInfo> allSelfGamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo;
		if (allSelfGamerInfo.Count > 1)
		{
			if (localIndex - 1 >= 0 && localIndex - 1 < s_PlayerIndicators.Length)
			{
				youText.text = s_PlayerIndicators[localIndex - 1];
			}
			else
			{
				youText.text = "YOU";
			}
		}
		else
		{
			youText.text = "YOU";
		}
	}

	public IEnumerator SetPlayerNameDelay(string displayName)
	{
		yield return null;
		RectTransform nameRectTransform = m_NameAutoStrText.GetComponent<RectTransform>();
		float realMaxNameWidth2 = maxNameLength;
		you.gameObject.SetActive(isSelf);
		if (isSelf)
		{
			float fullTextWidth = m_NameAutoStrText.GetWidth(displayName);
			float desWidth = Mathf.Min(fullTextWidth, realMaxNameWidth2);
			nameRectTransform.sizeDelta = new Vector2(desWidth, nameRectTransform.sizeDelta.y);
			you.anchoredPosition = new Vector2(desWidth * nameRectTransform.localScale.x + offset, you.anchoredPosition.y);
			SetSelfIndicator();
		}
		else
		{
			RectTransform youRectTransform = you.GetComponent<RectTransform>();
			realMaxNameWidth2 += (offset + youRectTransform.sizeDelta.x) / nameRectTransform.localScale.x;
			nameRectTransform.sizeDelta = new Vector2(realMaxNameWidth2, nameRectTransform.sizeDelta.y);
		}
		m_NameAutoStrText.text = displayName;
	}

	public virtual void SetItemProperty(ScoreBoardRoot.ScoreBoardItemData scoreBoardItemData)
	{
		localIndex = scoreBoardItemData.localIndex;
		StartCoroutine(SetPlayerNameDelay(scoreBoardItemData.playerName));
		isSelf = scoreBoardItemData.isSelf;
		playerPhoto.sprite = scoreBoardItemData.portrait;
	}

	public void FillRankInfo(int rank)
	{
		rankText.text = rank.ToString();
	}
}
