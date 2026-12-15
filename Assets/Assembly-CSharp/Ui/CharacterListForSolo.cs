using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Ui;

public class CharacterListForSolo : MonoBehaviour, CharacterScoreManager.ICharacterScoreSortedCallbacks
{
	private List<BaseCharacterItem> m_AllBaseCharacterItems = new List<BaseCharacterItem>();

	public CharacterList characterList { get; set; }

	public Color selfCharacterColor { get; set; }

	public Color otherCharacterColor { get; set; }

	private void Start()
	{
		SingletonMonoBehaviour<CharacterScoreManager>.singleton.AddCharacterScoreSortedCallbacks(this);
		int count = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore.Count;
		float num = (float)(count + 1) * characterList.itemHeight + (float)(count - 1) * characterList.itemInterval + characterList.titleItemInterval;
		float num2 = num * 0.5f - characterList.itemHeight * 0.5f;
		float num3 = characterList.parentCanvasSize.y / 2f - num2;
		RectTransform rectTransform = characterList.titleGo.transform as RectTransform;
		rectTransform.anchoredPosition = new Vector2(0f, -1f * num3);
		num3 += characterList.itemHeight + characterList.titleItemInterval;
		List<BaseCharacterItem> list = characterList.GenerateItem(SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore, base.transform, ref num3);
		for (int i = 0; i < list.Count; i++)
		{
			BaseCharacterItem item = list[i];
			m_AllBaseCharacterItems.Add(item);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<CharacterScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterScoreManager>.singleton.RemoveCharacterScoreSortedCallbacks(this);
		}
	}

	public void AddCharacterItem(BaseCharacterItem baseCharacterItem)
	{
		m_AllBaseCharacterItems.Add(baseCharacterItem);
	}

	void CharacterScoreManager.ICharacterScoreSortedCallbacks.OnCharacterScoreSortedCallback()
	{
		int count = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore.Count;
		float num = (float)(count + 1) * characterList.itemHeight + (float)(count - 1) * characterList.itemInterval + characterList.titleItemInterval;
		float num2 = num * 0.5f - characterList.itemHeight * 0.5f;
		float num3 = characterList.parentCanvasSize.y / 2f - num2;
		RectTransform rectTransform = characterList.titleGo.transform as RectTransform;
		if (!Mathf.Approximately(rectTransform.anchoredPosition.y, -1f * num3))
		{
			rectTransform.DOAnchorPosY(-1f * num3, characterList.itemSlideInDuration).SetEase(characterList.ease);
		}
		num3 = num3 + characterList.itemHeight + characterList.titleItemInterval;
		characterList.TweenItem(SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore, ref num3);
		for (int i = 0; i < characterList.itemRoot.transform.childCount; i++)
		{
			Transform childTransform = characterList.itemRoot.transform.GetChild(i);
			RectTransform target = childTransform as RectTransform;
			BaseCharacterItem baseCharacterItem = childTransform.GetComponent<BaseCharacterItem>();
			bool flag = false;
			for (int j = 0; j < SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore.Count; j++)
			{
				CharacterScoreDataForSort characterScoreDataForSort = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore[j];
				if (characterScoreDataForSort.mainController == baseCharacterItem.mainController)
				{
					flag = true;
					break;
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

	public void UpdateLogic()
	{
		for (int i = 0; i < m_AllBaseCharacterItems.Count; i++)
		{
			BaseCharacterItem baseCharacterItem = m_AllBaseCharacterItems[i];
			baseCharacterItem.UpdateLogic();
		}
	}
}
