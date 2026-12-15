using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class ButtonIconTextFilter : MonoBehaviour
{
	public Image joystickImage;

	public Text buttonText;

	public float selfSizeXKeyboard = 0f;

	private Vector2 m_SelfSizeJoystick = Vector2.zero;

	private Vector2 m_SelfSizeKeyboard = Vector2.zero;

	private Vector2 m_TextPositionJoystick = Vector2.zero;

	private Vector2 m_TextPositionKeyboard = Vector2.zero;

	private RectTransform m_SelfRectTransform;

	private RectTransform m_TextRectTransform;

	private ResizeEffect m_ResizeEffect;

	private void Awake()
	{
		m_SelfRectTransform = GetComponent<RectTransform>();
		m_TextRectTransform = buttonText.GetComponent<RectTransform>();
		m_SelfSizeJoystick = m_SelfRectTransform.sizeDelta;
		m_SelfSizeKeyboard = new Vector2(selfSizeXKeyboard, m_SelfSizeJoystick.y);
		m_TextPositionJoystick = m_TextRectTransform.anchoredPosition;
		m_TextPositionKeyboard = new Vector2(0f, m_TextPositionJoystick.y);
		UpdateState(SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick());
		m_ResizeEffect = GetComponent<ResizeEffect>();
		if (m_ResizeEffect != null)
		{
			m_ResizeEffect.oriSize = m_SelfRectTransform.sizeDelta;
		}
	}

	private void UpdateState(bool isJoystick)
	{
		if (isJoystick)
		{
			if (joystickImage != null)
			{
				joystickImage.gameObject.SetActive(value: true);
			}
			m_SelfRectTransform.sizeDelta = m_SelfSizeJoystick;
			m_TextRectTransform.anchoredPosition = m_TextPositionJoystick;
		}
		else
		{
			if (joystickImage != null)
			{
				joystickImage.gameObject.SetActive(value: false);
			}
			m_SelfRectTransform.sizeDelta = m_SelfSizeKeyboard;
			m_TextRectTransform.anchoredPosition = m_TextPositionKeyboard;
		}
	}
}
