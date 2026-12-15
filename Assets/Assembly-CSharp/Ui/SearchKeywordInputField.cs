using UnityEngine;

namespace Ui;

public class SearchKeywordInputField : MonoBehaviour
{
	private const float kMaxTimeToClearKeyword = 0.1f;

	private const float kMaxTimeToSearch = 1f;

	public OnlineMenu onlineMenu;

	public int caretWidth = 5;

	private CustomInputField m_InputField;

	private float m_LastKeywordChangedTime;

	private string m_LastKeyword = string.Empty;

	private void Start()
	{
		m_InputField = GetComponent<CustomInputField>();
		m_InputField.caretWidth = caretWidth;
	}

	private void Update()
	{
		if (m_LastKeyword != m_InputField.text)
		{
			if (!string.IsNullOrEmpty(m_InputField.text) && m_InputField.text.Length > 40)
			{
				m_InputField.text = m_InputField.text.Substring(0, 40);
			}
			m_LastKeyword = m_InputField.text;
			if (string.IsNullOrEmpty(m_LastKeyword))
			{
				m_LastKeywordChangedTime = 0.1f;
			}
			else
			{
				m_LastKeywordChangedTime = 1f;
			}
		}
		if (m_LastKeywordChangedTime > 0f)
		{
			m_LastKeywordChangedTime -= Time.unscaledDeltaTime;
			if (m_LastKeywordChangedTime <= 0f)
			{
				onlineMenu.SearchRoom(m_LastKeyword);
			}
		}
	}
}
