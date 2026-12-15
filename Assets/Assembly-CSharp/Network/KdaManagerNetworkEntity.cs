namespace Network;

public class KdaManagerNetworkEntity : BaseNetworkEntity<IKdaManagerState>
{
	private void Update()
	{
		if (SingletonMonoBehaviour<KdaManager>.singleton == null || !m_IsAttached)
		{
			return;
		}
		if (BoltNetwork.isServer)
		{
			if (SingletonMonoBehaviour<KdaManager>.singleton.gameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
			{
				for (int i = 0; i < 8; i++)
				{
					if (SingletonMonoBehaviour<KdaManager>.singleton.sortedListByKillNumber.Count > i)
					{
						base.state.sortedKillNumberArray[i] = SingletonMonoBehaviour<KdaManager>.singleton.sortedListByKillNumber[i].mainController.index;
					}
					else
					{
						base.state.sortedKillNumberArray[i] = 0;
					}
				}
			}
			else
			{
				if (SingletonMonoBehaviour<KdaManager>.singleton.gameModeTeamType != GlobalVariables.GameModeTeamType.Team)
				{
					return;
				}
				for (int j = 0; j < 4; j++)
				{
					if (SingletonMonoBehaviour<KdaManager>.singleton.sortedListByKillNumberTeam1.Count > j)
					{
						base.state.sortedKillNumberArray[j] = SingletonMonoBehaviour<KdaManager>.singleton.sortedListByKillNumberTeam1[j].mainController.index;
					}
					else
					{
						base.state.sortedKillNumberArray[j] = 0;
					}
					if (SingletonMonoBehaviour<KdaManager>.singleton.sortedListByKillNumberTeam2.Count > j)
					{
						base.state.sortedKillNumberArray[j + 4] = SingletonMonoBehaviour<KdaManager>.singleton.sortedListByKillNumberTeam2[j].mainController.index;
					}
					else
					{
						base.state.sortedKillNumberArray[j + 4] = 0;
					}
				}
			}
		}
		else if (BoltNetwork.isClient)
		{
			SingletonMonoBehaviour<KdaManager>.singleton.isDisabled = true;
			for (int k = 0; k < 8; k++)
			{
				SingletonMonoBehaviour<KdaManager>.singleton.FillDataByIndex(k, base.state.sortedKillNumberArray[k]);
			}
		}
	}
}
