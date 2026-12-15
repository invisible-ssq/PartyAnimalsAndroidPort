using Recreate.Scripts.Network.Account;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class AccountPortraitItemRoot : MonoBehaviour
{
	public PortraitData currentPortraitData;

	public ScrollRect scrollRect;

	protected void Start()
	{
		GridLayoutGroup component = GetComponent<GridLayoutGroup>();
		int num = Mathf.CeilToInt((float)AutoCreateSingleton<AccountPortraitLoadManager>.singleton.allPortraitData.Count / (float)component.constraintCount);
		float y = (float)(component.padding.top + component.padding.bottom) + component.cellSize.y * (float)num + (float)(num - 1) * component.spacing.y;
		RectTransform component2 = GetComponent<RectTransform>();
		component2.sizeDelta = new Vector2(component2.sizeDelta.x, y);
		Item currentAvatar = AutoCreateSingleton<ItemManager>.singleton.currentAvatar;
		string text = string.Empty;
		if (currentAvatar != null)
		{
			text = currentAvatar.shortCode;
		}
		PortraitData portraitData = null;
		int num2 = 0;
		for (int i = 0; i < AutoCreateSingleton<AccountPortraitLoadManager>.singleton.allPortraitData.Count; i++)
		{
			PortraitData portraitData2 = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.allPortraitData[i];
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "AccountPortraitItem";
			createUiItemTask.parentTransform = base.transform;
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			AccountPortraitItem component3 = gameObject.GetComponent<AccountPortraitItem>();
			component3.accountPortraitItemRoot = this;
			component3.portraitData = portraitData2;
			if (!string.IsNullOrEmpty(text) && portraitData2.shortCode == text)
			{
				portraitData = portraitData2;
				num2 = i;
			}
		}
		if (portraitData == null)
		{
			SelectPortrait(AutoCreateSingleton<AccountPortraitLoadManager>.singleton.allPortraitData[0]);
			return;
		}
		SelectPortrait(portraitData);
		SnapTo(num2 / component.constraintCount);
	}

	public void SnapTo(int rowNum)
	{
		float y = scrollRect.viewport.sizeDelta.y;
		RectTransform component = GetComponent<RectTransform>();
		if (!(component.sizeDelta.y <= y) && rowNum != 0)
		{
			GridLayoutGroup component2 = GetComponent<GridLayoutGroup>();
			float num = (float)(rowNum - 1) * (component2.cellSize.y + component2.spacing.y) + 0.5f * component2.cellSize.y;
			float value = num - 0.5f * y;
			value = Mathf.Clamp(value, 0f, component.sizeDelta.y - y);
			component.anchoredPosition = new Vector2(component.anchoredPosition.x, value);
		}
	}

	public void SelectPortrait(PortraitData portraitData)
	{
		currentPortraitData = portraitData;
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Transform child = base.transform.GetChild(i);
			AccountPortraitItem component = child.GetComponent<AccountPortraitItem>();
			if (component.portraitData == portraitData)
			{
				component.SetSelected(selected: true);
				UiHelperUtility.NavigateToTarget(component.gameObject);
			}
			else
			{
				component.SetSelected(selected: false);
			}
		}
	}
}
