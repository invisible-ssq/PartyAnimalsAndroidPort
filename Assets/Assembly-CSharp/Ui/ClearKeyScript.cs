namespace Ui;

public class ClearKeyScript : SbBehaviour
{
	public SearchBoxScript searchBoxScript;

	public bool isHoverClearKey { get; set; }

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		isHoverClearKey = true;
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		isHoverClearKey = false;
	}

	protected override void OnButtonUp(bool isSelected)
	{
		base.OnButtonUp(isSelected);
		searchBoxScript.inputField.text = string.Empty;
		searchBoxScript.ShrinkSearchBox();
	}
}
