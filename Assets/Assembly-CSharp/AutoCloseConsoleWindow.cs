using UnityEngine;

public class AutoCloseConsoleWindow
{
	private float m_TimeToCloseWindow = 5f;

	public void UpdateLogic()
	{
		if (Debug.developerConsoleVisible)
		{
			m_TimeToCloseWindow -= Time.unscaledDeltaTime;
			if (m_TimeToCloseWindow <= 0f)
			{
				Debug.developerConsoleVisible = false;
				m_TimeToCloseWindow = 5f;
			}
		}
	}
}
