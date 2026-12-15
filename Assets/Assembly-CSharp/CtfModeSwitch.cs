using UnityEngine;

public class CtfModeSwitch : MonoBehaviour
{
	private CtfGameControllerRoot m_Controller;

	private void Awake()
	{
		GameObject gameObject = new GameObject("CtfGameController");
		if (SingletonMonoBehaviour<GameConfigManager>.singleton.modeForCtf == 0)
		{
			m_Controller = gameObject.AddComponent<CtfRoundBasedGameController>();
		}
		else
		{
			m_Controller = gameObject.AddComponent<CtfScoreMatchController>();
		}
		m_Controller.Team1_ResPos = GameObject.Find("Team1 Res");
		m_Controller.Team2_ResPos = GameObject.Find("Team2 Res");
		GameObject gameObject2 = GameObject.Find("CtfWaitingZone");
		if (gameObject2 != null)
		{
			m_Controller.waitingZonePosition = gameObject2.transform.position;
		}
	}
}
