using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class ClientTips : MonoBehaviour
{
	[SerializeField]
	private Text m_Text;

	private float m_SetNewTipTime;

	private float m_SustainTime = 5f;

	public void SetTip(string tip)
	{
		m_Text.text = tip;
		m_SetNewTipTime = Time.realtimeSinceStartup;
	}

	private void Update()
	{
		if (Time.realtimeSinceStartup - m_SetNewTipTime >= m_SustainTime)
		{
			m_Text.text = string.Empty;
		}
	}
}
