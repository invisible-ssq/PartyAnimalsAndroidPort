using System.Collections.Generic;
using Character;
using UnityEngine;

public class LobbyDoorsRoot : MonoBehaviour
{
	private float m_CdTime = float.MaxValue;

	private bool m_IsCountingDownStarted = false;

	private const int kDoorsCount = 10;

	public bool isDisabled { get; set; }

	private void Start()
	{
		CreateDoors();
	}

	private void Update()
	{
		if (!m_IsCountingDownStarted && SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.CountingDown5 && SingletonMonoBehaviour<CharacterListManager>.singleton != null && (SingletonMonoBehaviour<CharacterListManager>.singleton.IsAllControlledCharactersReadyToPlay() || SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode))
		{
			m_IsCountingDownStarted = true;
			if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
			{
				m_CdTime = SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame;
			}
		}
		m_CdTime -= Time.deltaTime;
		if (m_CdTime <= 0f)
		{
			OpenAllDoors();
			m_CdTime = float.MaxValue;
		}
	}

	public void OpenAllDoors()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfCharacterNum(); i++)
		{
			list.Add(i);
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.isSelfControlledCharacterInMainLobby)
		{
			int num = 3;
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfCharacterNum() % 2 == 0)
			{
				num = 4;
			}
			int num2 = 0;
			for (int j = 0; j < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; j++)
			{
				MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[j];
				if (mainController.isInMainLobby)
				{
					num2++;
				}
			}
			Debug.LogFormat("[LobbyDoorsRoot] charactersNumInMainLobby:{0}", num2);
			for (int k = num; k < num + num2 - SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfCharacterNum(); k++)
			{
				list.Add(k);
			}
		}
		for (int l = 0; l < list.Count; l++)
		{
			DoorsController[] componentsInChildren = base.transform.GetChild(list[l]).GetComponentsInChildren<DoorsController>();
			DoorsController[] array = componentsInChildren;
			foreach (DoorsController doorsController in array)
			{
				doorsController.OpenDoor();
			}
		}
	}

	private void CreateDoors()
	{
		if (!isDisabled)
		{
			int num = 3;
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfCharacterNum() % 2 == 0)
			{
				num = 4;
			}
			for (int i = 0; i < num; i++)
			{
				CreateDoor(i, num);
			}
			num = 1;
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfCharacterNum() % 2 == 0)
			{
				num = 2;
			}
			for (int j = num; j < 10 - num; j++)
			{
				CreateDoor(j, num);
			}
		}
	}

	private void CreateDoor(int index, int firstRowNum)
	{
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("lobby", "Door", $"Door{index}", base.transform);
		gameObject.transform.position = HelperUtil.GetCharacterPos(index, firstRowNum);
	}
}
