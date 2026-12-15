using Character;

public class CaptureFlagGameController : BaseGameController
{
	protected float m_CharacterRespawnInterval = 10f;

	protected override void Update()
	{
		base.Update();
		if (m_IsDisabled || base.isSleeping || m_DeadPlayerListInLastFrame.Count <= 0)
		{
			return;
		}
		foreach (MainController mainController in m_DeadPlayerListInLastFrame)
		{
			AddJob(m_DeadPlayerDisappearTime, delegate
			{
				MakeDeadPlayerDisappear(mainController);
			});
			AddJob(m_CharacterRespawnInterval, delegate
			{
				if (mainController.isAboutToDestroy)
				{
					mainController.gamerInfo.isMarkToDestroy = true;
				}
				else
				{
					ReviveCharacter(mainController);
				}
			});
		}
		m_DeadPlayerListInLastFrame.Clear();
	}
}
