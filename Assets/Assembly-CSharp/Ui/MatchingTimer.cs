using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class MatchingTimer : MonoBehaviour
{
	private Text m_Text;

	private float m_Seconds = 0f;

	private int m_Minutes = 0;

	private void Start()
	{
		m_Text = GetComponent<Text>();
	}

	private void Update()
	{
		m_Seconds += Time.deltaTime;
		if (m_Seconds >= 60f)
		{
			m_Seconds -= 60f;
			m_Minutes++;
		}
		m_Text.text = string.Format("{0}:{1}", m_Minutes.ToString("00"), m_Seconds.ToString("00"));
	}
}
