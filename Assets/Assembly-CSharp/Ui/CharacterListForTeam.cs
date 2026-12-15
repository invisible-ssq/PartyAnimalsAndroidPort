using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Ui;

public class CharacterListForTeam : MonoBehaviour, CharacterScoreManager.ICharacterScoreSortedCallbacks
{
	private List<BaseCharacterItem> m_AllBaseCharacterItems = new List<BaseCharacterItem>();

	public CharacterList characterList { get; set; }

	public Color selfCharacterColor { get; set; }

	public Color otherCharacterColor { get; set; }

	private void Start()
	{
		SingletonMonoBehaviour<CharacterScoreManager>.singleton.AddCharacterScoreSortedCallbacks(this);
		int count = SingletonMonoBehaviour<KdaManager>.singleton.sortedListByKillNumberTeam1.Count;
		int count2 = SingletonMonoBehaviour<KdaManager>.singleton.sortedListByKillNumberTeam2.Count;
		int num = count + count2;
		float num2 = (float)(num + 1) * characterList.itemHeight + (float)(num - 2) * characterList.itemInterval + characterList.teamInterval + characterList.titleItemInterval;
		float num3 = num2 * 0.5f - characterList.itemHeight * 0.5f;
		float num4 = characterList.parentCanvasSize.y / 2f - num3;
		RectTransform rectTransform = characterList.titleGo.transform as RectTransform;
		rectTransform.anchoredPosition = new Vector2(0f, -1f * num4);
		num4 += characterList.itemHeight + characterList.titleItemInterval;
		List<BaseCharacterItem> list = characterList.GenerateItem(SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam1, base.transform, ref num4);
		for (int i = 0; i < list.Count; i++)
		{
			BaseCharacterItem item = list[i];
			m_AllBaseCharacterItems.Add(item);
		}
		num4 = num4 + characterList.teamInterval - characterList.itemInterval;
		list = characterList.GenerateItem(SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam2, base.transform, ref num4);
		for (int j = 0; j < list.Count; j++)
		{
			BaseCharacterItem item2 = list[j];
			m_AllBaseCharacterItems.Add(item2);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<CharacterScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterScoreManager>.singleton.RemoveCharacterScoreSortedCallbacks(this);
		}
	}

	public void UpdateLogic()
	{
		for (int i = 0; i < m_AllBaseCharacterItems.Count; i++)
		{
			BaseCharacterItem baseCharacterItem = m_AllBaseCharacterItems[i];
			if (!(baseCharacterItem.mainController != null))
			{
				continue;
			}
			if (baseCharacterItem.mainController.teamIndex == 1)
			{
				if (baseCharacterItem.rankText.color != GlobalVariables.kTeam1Color)
				{
					baseCharacterItem.rankText.color = GlobalVariables.kTeam1Color;
					Debug.LogFormat("[CharacterListForTeam] UpdateLogic team1 characterItem:{0}", baseCharacterItem);
				}
			}
			else if (baseCharacterItem.mainController.teamIndex == 2 && baseCharacterItem.rankText.color != GlobalVariables.kTeam2Color)
			{
				baseCharacterItem.rankText.color = GlobalVariables.kTeam2Color;
				Debug.LogFormat("[CharacterListForTeam] UpdateLogic team2 characterItem:{0}", baseCharacterItem);
			}
		}
	}

	public void AddCharacterItem(BaseCharacterItem baseCharacterItem)
	{
		m_AllBaseCharacterItems.Add(baseCharacterItem);
	}

	void CharacterScoreManager.ICharacterScoreSortedCallbacks.OnCharacterScoreSortedCallback()
	{
		int count = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam1.Count;
		int count2 = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam2.Count;
		int num = count + count2;
		float num2 = (float)(num + 1) * characterList.itemHeight + (float)(num - 2) * characterList.itemInterval + characterList.teamInterval + characterList.titleItemInterval;
		float num3 = num2 * 0.5f - characterList.itemHeight * 0.5f;
		float num4 = characterList.parentCanvasSize.y / 2f - num3;
		RectTransform rectTransform = characterList.titleGo.transform as RectTransform;
		if (!Mathf.Approximately(rectTransform.anchoredPosition.y, -1f * num4))
		{
			rectTransform.DOAnchorPosY(-1f * num4, characterList.itemSlideInDuration).SetEase(characterList.ease);
		}
		num4 = num4 + characterList.itemHeight + characterList.titleItemInterval;
		characterList.TweenItem(SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam1, ref num4);
		num4 = num4 + characterList.teamInterval - characterList.itemInterval;
		characterList.TweenItem(SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam2, ref num4);
		for (int i = 0; i < characterList.itemRoot.transform.childCount; i++)
		{
			Transform childTransform = characterList.itemRoot.transform.GetChild(i);
			RectTransform target = childTransform as RectTransform;
			BaseCharacterItem baseCharacterItem = childTransform.GetComponent<BaseCharacterItem>();
			bool flag = false;
			if (baseCharacterItem.mainController != null)
			{
				if (baseCharacterItem.mainController.teamIndex == 1)
				{
					for (int j = 0; j < SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam1.Count; j++)
					{
						CharacterScoreDataForSort characterScoreDataForSort = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam1[j];
						if (characterScoreDataForSort.mainController == baseCharacterItem.mainController)
						{
							flag = true;
							break;
						}
					}
				}
				else if (baseCharacterItem.mainController.teamIndex == 2)
				{
					for (int k = 0; k < SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam2.Count; k++)
					{
						CharacterScoreDataForSort characterScoreDataForSort2 = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam2[k];
						if (characterScoreDataForSort2.mainController == baseCharacterItem.mainController)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (!flag)
			{
				target.DOAnchorPosX(characterList.outScreenPosX, characterList.itemSlideInDuration).SetEase(characterList.ease).OnComplete(delegate
				{
					m_AllBaseCharacterItems.Remove(baseCharacterItem);
					Object.Destroy(childTransform.gameObject);
				});
			}
		}
	}
}
