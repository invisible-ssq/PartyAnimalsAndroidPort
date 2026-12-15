using Ui;
using UnityEngine;
using UnityEngine.UI;

public class ButtonIconTextCountingTime : MonoBehaviour
{
	public GameObject iconRoot;

	public GameObject timeRoot;

	public HorizontalLayoutGroup horizontalLayoutGroup;

	public Vector2 iconTextTimePadding;

	public Vector2 iconTextPadding;

	public Vector2 textTimePadding;

	public Vector2 textPadding;

	public float widthWithIcon = 400f;

	public float widthNoIcon = 360f;

	private RectTransform m_SelfRectTransform;

	private ResizeEffect m_ResizeEffect;

	private bool m_IsInJoystick;

	private void Awake()
	{
		m_SelfRectTransform = GetComponent<RectTransform>();
		m_ResizeEffect = GetComponent<ResizeEffect>();
		m_IsInJoystick = SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick();
		Vector2 sizeDelta = m_SelfRectTransform.sizeDelta;
		sizeDelta = (m_IsInJoystick ? new Vector2(widthWithIcon, sizeDelta.y) : new Vector2(widthNoIcon, sizeDelta.y));
		m_SelfRectTransform.sizeDelta = sizeDelta;
		if (m_ResizeEffect != null)
		{
			m_ResizeEffect.oriSize = m_SelfRectTransform.sizeDelta;
		}
	}

	public void UpdateState(bool needAutoCancel)
	{
		if (m_IsInJoystick)
		{
			iconRoot.SetActive(value: true);
			if (needAutoCancel)
			{
				timeRoot.SetActive(value: true);
			}
			else
			{
				timeRoot.SetActive(value: false);
			}
		}
		else
		{
			iconRoot.SetActive(value: false);
			if (needAutoCancel)
			{
				timeRoot.SetActive(value: true);
			}
			else
			{
				timeRoot.SetActive(value: false);
			}
		}
		if (m_IsInJoystick)
		{
			if (needAutoCancel)
			{
				horizontalLayoutGroup.padding = new RectOffset((int)iconTextTimePadding.x, (int)iconTextTimePadding.y, 0, 0);
			}
			else
			{
				horizontalLayoutGroup.padding = new RectOffset((int)iconTextPadding.x, (int)iconTextPadding.y, 0, 0);
			}
		}
		else if (needAutoCancel)
		{
			horizontalLayoutGroup.padding = new RectOffset((int)textTimePadding.x, (int)textTimePadding.y, 0, 0);
		}
		else
		{
			horizontalLayoutGroup.padding = new RectOffset((int)textPadding.x, (int)textPadding.y, 0, 0);
		}
	}
}
