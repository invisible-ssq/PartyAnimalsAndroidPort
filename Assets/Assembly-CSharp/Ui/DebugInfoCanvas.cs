using System;
using System.Text;
using Network;
using TMPro;
using UnityEngine;

namespace Ui;

public class DebugInfoCanvas : MonoBehaviour
{
	public TextMeshProUGUI fpsText;

	public TextMeshProUGUI pingText;

	public TextMeshProUGUI versionText;

	public TextMeshProUGUI timeText;

	private Canvas m_Canvas;

	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		versionText.text = Application.version;
		m_Canvas = GetComponent<Canvas>();
		m_Canvas.enabled = Debug.isDebugBuild || HelperUtil.IsRedPillExist();
	}

	private void Update()
	{
		if ((KMInput.GetKey(KeyCode.LeftAlt) || KMInput.GetKey(KeyCode.RightAlt)) && (KMInput.GetKey(KeyCode.LeftControl) || KMInput.GetKey(KeyCode.RightControl)) && (KMInput.GetKey(KeyCode.LeftShift) || KMInput.GetKey(KeyCode.RightShift)) && KMInput.GetKeyDown(KeyCode.BackQuote))
		{
			m_Canvas.enabled = !m_Canvas.enabled;
		}
		if (m_Canvas.enabled)
		{
			fpsText.text = (1f / Time.smoothDeltaTime).ToString("00");
			if (BoltNetwork.isClient && ClientManager.currentConnection != null)
			{
				pingText.text = (ClientManager.currentConnection.PingNetwork * 1000f).ToString("00");
			}
			else
			{
				pingText.text = "00";
			}
			DateTime dateTimeUtcNow = HelperUtil.dateTimeUtcNow;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0:d4}/{1:d2}/{2:d2} {3:d2}:{4:d2}:{5:d2}:{6:d3}", dateTimeUtcNow.Year, dateTimeUtcNow.Month, dateTimeUtcNow.Day, dateTimeUtcNow.Hour, dateTimeUtcNow.Minute, dateTimeUtcNow.Second, dateTimeUtcNow.Millisecond);
			timeText.text = stringBuilder.ToString();
		}
	}
}
