using Ui.GamepadIcon;
using UnityEngine.EventSystems;

namespace Ui;

public class BasePostInput : UIBehaviour, CustomRewiredInputModule.IPostInputProcessCallbacks, GamepadIconHintSetting.IValidateChecker
{
	public string actionName;

	public float cooldown = 0.5f;

	public bool responseOnTopPanel = true;

	public bool alwaysResponse = true;

	protected NavigatePanel m_NavigatePanel;

	private bool m_IsStarted;

	protected override void Start()
	{
		base.Start();
		m_IsStarted = true;
		m_NavigatePanel = GetComponentInParent<NavigatePanel>();
		CustomRewiredInputModule.AddPostInputProcessCallbacks(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (m_IsStarted)
		{
			CustomRewiredInputModule.RemovePostInputProcessCallbacks(this);
		}
	}

	protected virtual void OnPostInputProcess()
	{
	}

	protected virtual bool CheckInputValidation()
	{
		if (!base.isActiveAndEnabled)
		{
			return false;
		}
		if (string.IsNullOrEmpty(actionName))
		{
			return false;
		}
		if (!alwaysResponse && !DefaultSelectable.IsPopupFromButtonSupported())
		{
			return false;
		}
		if (responseOnTopPanel)
		{
			if (m_NavigatePanel == null)
			{
				return false;
			}
			if (DefaultSelectable.GetCurrentAutoNavigate() != m_NavigatePanel.GetNavigatePanel())
			{
				return false;
			}
		}
		if (UiHelperUtility.IsInInputFieldFocus())
		{
			return false;
		}
		return true;
	}

	void CustomRewiredInputModule.IPostInputProcessCallbacks.PostInputProcess()
	{
		if (CheckInputValidation())
		{
			OnPostInputProcess();
		}
	}

	bool GamepadIconHintSetting.IValidateChecker.IsValid()
	{
		return CheckInputValidation();
	}
}
