using System.Collections.Generic;

public class LobbyCharacterComparer : IComparer<LobbyCharacterInfo>
{
	int IComparer<LobbyCharacterInfo>.Compare(LobbyCharacterInfo x, LobbyCharacterInfo y)
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null && SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters != null)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = false;
			bool flag2 = false;
			if (x.mainController != null && x.mainController.gamerInfo != null)
			{
				flag = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(x.mainController);
			}
			if (y.mainController != null && y.mainController.gamerInfo != null)
			{
				flag2 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(y.mainController);
			}
			if (flag && !flag2)
			{
				return -1;
			}
			if (!flag && flag2)
			{
				return 1;
			}
			if (flag && flag2)
			{
				if (x.mainController.gamerInfo.isFirstPlayer)
				{
					return -1;
				}
				if (y.mainController.gamerInfo.isFirstPlayer)
				{
					return 1;
				}
				return x.mainController.localId.CompareTo(y.mainController.localId);
			}
		}
		return x.currentIndex.CompareTo(y.currentIndex);
	}
}
