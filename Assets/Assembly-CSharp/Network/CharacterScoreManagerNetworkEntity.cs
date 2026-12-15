namespace Network;

public class CharacterScoreManagerNetworkEntity : BaseNetworkEntity<ICharacterScoreManagerState>
{
	private void Update()
	{
		if (SingletonMonoBehaviour<CharacterScoreManager>.singleton == null || !m_IsAttached)
		{
			return;
		}
		if (BoltNetwork.isServer)
		{
			if (SingletonMonoBehaviour<CharacterScoreManager>.singleton.gameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
			{
				for (int i = 0; i < 8; i++)
				{
					if (SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore.Count > i)
					{
						base.state.sortedCharacterScoreArray[i] = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore[i].mainController.index;
					}
					else
					{
						base.state.sortedCharacterScoreArray[i] = 0;
					}
				}
			}
			else
			{
				if (SingletonMonoBehaviour<CharacterScoreManager>.singleton.gameModeTeamType != GlobalVariables.GameModeTeamType.Team)
				{
					return;
				}
				for (int j = 0; j < 4; j++)
				{
					if (SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam1.Count > j)
					{
						base.state.sortedCharacterScoreArray[j] = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam1[j].mainController.index;
					}
					else
					{
						base.state.sortedCharacterScoreArray[j] = 0;
					}
					if (SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam2.Count > j)
					{
						base.state.sortedCharacterScoreArray[j + 4] = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScoreTeam2[j].mainController.index;
					}
					else
					{
						base.state.sortedCharacterScoreArray[j + 4] = 0;
					}
				}
			}
		}
		else if (BoltNetwork.isClient)
		{
			SingletonMonoBehaviour<CharacterScoreManager>.singleton.isDisabled = true;
			for (int k = 0; k < 8; k++)
			{
				SingletonMonoBehaviour<CharacterScoreManager>.singleton.FillDataByIndex(k, base.state.sortedCharacterScoreArray[k]);
			}
		}
	}
}
