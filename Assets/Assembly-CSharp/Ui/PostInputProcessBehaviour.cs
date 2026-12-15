using UnityEngine;

namespace Ui;

public class PostInputProcessBehaviour : BasePostInput
{
	private SpriteButton m_SpriteButton;

	private float m_LastSubmitTime;

	private ControllerButton m_ActionButton;

	protected override void Start()
	{
		base.Start();
		m_SpriteButton = GetComponent<SpriteButton>();
	}

	protected override void OnPostInputProcess()
	{
		if (m_ActionButton == null)
		{
			m_ActionButton = new ControllerButton(actionName);
		}
		if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_ActionButton) && !(Time.unscaledTime - m_LastSubmitTime < cooldown))
		{
			m_SpriteButton.OnSubmit(null);
			m_LastSubmitTime = Time.unscaledTime;
		}
	}

	protected override bool CheckInputValidation()
	{
		if (!base.CheckInputValidation())
		{
			return false;
		}
		if (m_SpriteButton == null || !m_SpriteButton.isActiveAndEnabled)
		{
			return false;
		}
		if (!UiHelperUtility.IsInteractableRecursively(m_SpriteButton))
		{
			return false;
		}
		return true;
	}
}
