using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class AfkWarning : MonoBehaviour
{
	public Text countDownText;

	private float m_CountDownTime = 30f;

	public float countDownTime
	{
		get
		{
			return m_CountDownTime;
		}
		set
		{
			if (m_CountDownTime != value)
			{
				m_CountDownTime = value;
			}
		}
	}

	private void Update()
	{
		if (m_CountDownTime > 0f)
		{
			m_CountDownTime -= Time.deltaTime;
			int value = Mathf.CeilToInt(m_CountDownTime);
			value = Mathf.Clamp(value, 0, 30);
			countDownText.text = value.ToString();
		}
		else
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		}
	}
}
