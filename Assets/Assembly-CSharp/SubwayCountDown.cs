using UnityEngine;
using UnityEngine.UI;

public class SubwayCountDown : MonoBehaviour
{
	public Text timeDisplay;

	private bool m_IsTrainReady;

	private float m_Time;

	private void OnTriggerEnter(Collider other)
	{
		m_IsTrainReady = true;
		m_Time = 0f;
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && m_IsTrainReady)
		{
			m_Time += Time.deltaTime;
			int num = (int)(18f - m_Time);
			timeDisplay.text = "Train coming in: " + num + "s";
			if (num < 0)
			{
				timeDisplay.text = string.Empty;
			}
		}
	}
}
