using UnityEngine.EventSystems;

namespace Ui;

public class ClearInputFieldBeforeInput : UIBehaviour, CustomRewiredInputModule.IBeforeInputProcessCallbacks
{
	public string actionName;

	public bool responseOnTopPanel = true;

	public bool alwaysResponse = true;

	private NavigatePanel m_NavigatePanel;

	private bool m_IsStarted;

	private InputFieldWrapper m_InputFieldWrapper = new InputFieldWrapper();

	private ControllerButton m_ActionButton;

	protected override void Start()
	{
		base.Start();
		m_IsStarted = true;
		m_NavigatePanel = GetComponentInParent<NavigatePanel>();
		m_InputFieldWrapper.Initialize(base.gameObject);
		CustomRewiredInputModule.AddBeforeInputProcessCallbacks(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (m_IsStarted)
		{
			CustomRewiredInputModule.RemoveBeforeInputProcessCallbacks(this);
		}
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
		if (!m_InputFieldWrapper.IsValid())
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
		if (m_InputFieldWrapper.text == string.Empty)
		{
			return false;
		}
		return true;
	}

	bool CustomRewiredInputModule.IBeforeInputProcessCallbacks.BeforeInputProcess()
	{
		if (!CheckInputValidation())
		{
			return false;
		}
		if (m_ActionButton == null)
		{
			m_ActionButton = new ControllerButton(actionName);
		}
		if (!SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_ActionButton))
		{
			return false;
		}
		m_InputFieldWrapper.ClearAndFocus();
		return true;
	}
}
