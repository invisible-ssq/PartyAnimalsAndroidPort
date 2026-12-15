using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class UiDropdownAdjustScrollView : MonoBehaviour
{
	private IEnumerator Start()
	{
		yield return null;
		Toggle selected = null;
		foreach (Transform trans in base.transform)
		{
			if (trans.gameObject.activeInHierarchy)
			{
				Toggle toggle = trans.GetComponent<Toggle>();
				if (toggle != null && toggle.isOn)
				{
					selected = toggle;
					break;
				}
			}
		}
		if (!(selected == null))
		{
			ScrollViewSelectableChild scrollViewSelectalbeChild = selected.GetComponent<ScrollViewSelectableChild>();
			if (scrollViewSelectalbeChild != null)
			{
				scrollViewSelectalbeChild.RecalculateOnSelected();
			}
		}
	}
}
