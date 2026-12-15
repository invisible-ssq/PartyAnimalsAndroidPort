using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class Tips : MonoBehaviour
{
	public Text text;

	private string m_ShowTipStr;

	public string showTipStr
	{
		get
		{
			return m_ShowTipStr;
		}
		set
		{
			m_ShowTipStr = value;
			text.text = showTipStr;
		}
	}

	public float currentTime { get; set; }

	private void Update()
	{
		if (currentTime > 0f)
		{
			currentTime -= Time.deltaTime;
			string arg = currentTime.ToString("0");
			arg = string.Format(showTipStr, arg);
			text.text = arg;
		}
	}
}
