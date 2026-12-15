using UnityEngine;

namespace Ui.GamepadIcon;

public class GamepadIconHintSetting : MonoBehaviour
{
	public interface IValidateChecker
	{
		bool IsValid();
	}

	public interface IDescriptionGetter
	{
		string GetDescription();
	}

	public GamepadIconDesc gamepadIconDesc;

	public MonoBehaviour actionValidationChecker;

	public MonoBehaviour actionDescriptionGetter;

	private IValidateChecker m_ValidationChecker;

	private IDescriptionGetter m_DescriptionGetter;

	private bool m_IsRegistered;

	private void Awake()
	{
		if (actionValidationChecker != null)
		{
			m_ValidationChecker = actionValidationChecker as IValidateChecker;
		}
		if (actionDescriptionGetter != null)
		{
			m_DescriptionGetter = actionDescriptionGetter as IDescriptionGetter;
		}
	}

	private void Start()
	{
		if (!m_IsRegistered)
		{
			m_IsRegistered = true;
			AutoCreateSingleton<GamepadIconHintManager>.singleton.RegisterIconSetting(this);
		}
	}

	public bool CheckValidation()
	{
		if (m_ValidationChecker == null)
		{
			return true;
		}
		return m_ValidationChecker.IsValid();
	}

	public bool CheckDescription()
	{
		if (m_DescriptionGetter == null)
		{
			return false;
		}
		if (gamepadIconDesc.description != m_DescriptionGetter.GetDescription())
		{
			gamepadIconDesc.description = m_DescriptionGetter.GetDescription();
			return true;
		}
		return false;
	}

	private void OnDestroy()
	{
		if (m_IsRegistered)
		{
			m_IsRegistered = true;
			AutoCreateSingleton<GamepadIconHintManager>.singleton.UnregisterIconSetting(this);
		}
	}
}
