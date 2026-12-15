using UnityEngine.UI;

namespace Ui;

public class ClearSearchKeywords : SbBehaviour
{
	public InputField searchInputFiled;

	protected override void Awake()
	{
		base.Awake();
		base.gameObject.SetActive(value: false);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		searchInputFiled.text = string.Empty;
	}
}
