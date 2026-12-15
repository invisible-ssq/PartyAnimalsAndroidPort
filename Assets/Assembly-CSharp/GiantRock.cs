using Character;
using UnityEngine;

public class GiantRock : PropGrabMonitor
{
	private IchibanVarGameController controller;

	private void Start()
	{
		controller = IchibanVarGameController.singleton;
	}

	private void Update()
	{
		if (m_GrabbingChars.Count != 1 || !(controller.gameTimePassed % controller.tickingInterval <= Time.deltaTime))
		{
			return;
		}
		foreach (MainController key in m_GrabbingChars.Keys)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(key.teamIndex, controller.tickingScore);
		}
	}
}
