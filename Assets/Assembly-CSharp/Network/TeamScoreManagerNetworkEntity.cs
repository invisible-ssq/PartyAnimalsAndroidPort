namespace Network;

public class TeamScoreManagerNetworkEntity : BaseNetworkEntity<ITeamScoreManagerState>
{
	private void Update()
	{
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton == null || !m_IsAttached)
		{
			return;
		}
		if (BoltNetwork.isServer)
		{
			for (int i = 0; i < 8; i++)
			{
				base.state.scoreArray[i] = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetSyncScore(i);
			}
			for (int j = 0; j < 8; j++)
			{
				if (SingletonMonoBehaviour<TeamScoreManager>.singleton.sortedScoreData.Count > j)
				{
					ScoreData scoreData = SingletonMonoBehaviour<TeamScoreManager>.singleton.sortedScoreData[j];
					base.state.sortedTeamIndexArray[j] = scoreData.teamIndex;
				}
				else
				{
					base.state.sortedTeamIndexArray[j] = 0;
				}
			}
		}
		else if (BoltNetwork.isClient)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.isDisabled = true;
			for (int k = 0; k < 8; k++)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.SetSyncScore(k, base.state.scoreArray[k]);
			}
			for (int l = 0; l < 8; l++)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.FillSortedData(l, base.state.sortedTeamIndexArray[l]);
			}
		}
	}
}
