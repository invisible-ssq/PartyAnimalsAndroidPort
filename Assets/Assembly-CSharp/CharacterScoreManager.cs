using System.Collections.Generic;
using Character;
using UnityEngine;

public class CharacterScoreManager : SingletonMonoBehaviour<CharacterScoreManager>, CharacterListManager.ICharacterCallbacks, MainController.IScoreChangedCallback, StaticGameInfo.ICurrentMapGameModeTeamTypeChangedCallbacks
{
	public interface ICharacterScoreSortedCallbacks
	{
		void OnCharacterScoreSortedCallback();
	}

	private HashSet<ICharacterScoreSortedCallbacks> m_CharacterScoreSortedCallbackses = new HashSet<ICharacterScoreSortedCallbacks>();

	private float m_MaxTime = 180f;

	public List<CharacterScoreDataForSort> sortedListByCharacterScore = new List<CharacterScoreDataForSort>();

	public List<CharacterScoreDataForSort> sortedListByCharacterScoreTeam1 = new List<CharacterScoreDataForSort>();

	public List<CharacterScoreDataForSort> sortedListByCharacterScoreTeam2 = new List<CharacterScoreDataForSort>();

	private CharacterScoreDataComparer m_CharacterScoreDataComparer = new CharacterScoreDataComparer();

	private bool m_IsDirty = false;

	private bool m_IsDisabled = false;

	private List<MainController> m_NewAddedMainController = new List<MainController>();

	private List<MainController> m_NewDeletedMainController = new List<MainController>();

	private GlobalVariables.GameModeTeamType m_GameModeTeamType = GlobalVariables.GameModeTeamType.Unknown;

	public bool isDisabled
	{
		get
		{
			return m_IsDisabled;
		}
		set
		{
			if (m_IsDisabled == value)
			{
				return;
			}
			m_IsDisabled = value;
			if (m_IsDisabled)
			{
				if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
				{
					SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterCallback(this);
				}
				m_NewAddedMainController.Clear();
				m_NewDeletedMainController.Clear();
			}
		}
	}

	public GlobalVariables.GameModeTeamType gameModeTeamType
	{
		get
		{
			return m_GameModeTeamType;
		}
		set
		{
			if (m_GameModeTeamType == value)
			{
				return;
			}
			m_GameModeTeamType = value;
			if (m_GameModeTeamType == GlobalVariables.GameModeTeamType.Solo || m_GameModeTeamType == GlobalVariables.GameModeTeamType.Team)
			{
				SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
				for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
				{
					MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
					Debug.LogFormat("[CharacterScoreManager] OnCharacterAdded:{0}", mainController);
					m_NewAddedMainController.Add(mainController);
				}
			}
		}
	}

	public void AddCharacterScoreSortedCallbacks(ICharacterScoreSortedCallbacks callbacks)
	{
		m_CharacterScoreSortedCallbackses.Add(callbacks);
	}

	public void RemoveCharacterScoreSortedCallbacks(ICharacterScoreSortedCallbacks callbacks)
	{
		m_CharacterScoreSortedCallbackses.Remove(callbacks);
	}

	private void Start()
	{
		gameModeTeamType = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddCurrentMapGameModeTeamTypeChangeCallback(this);
	}

	private void FillDataByIndex(int arrayIndex, int gamerInfoIndex, List<CharacterScoreDataForSort> sortedList)
	{
		if (gamerInfoIndex == 0)
		{
			if (sortedList.Count > arrayIndex)
			{
				sortedList.RemoveAt(arrayIndex);
				m_IsDirty = true;
			}
			return;
		}
		CharacterScoreDataForSort characterScoreDataForSort = null;
		if (sortedList.Count <= arrayIndex)
		{
			characterScoreDataForSort = new CharacterScoreDataForSort();
			sortedList.Add(characterScoreDataForSort);
		}
		else
		{
			characterScoreDataForSort = sortedList[arrayIndex];
		}
		characterScoreDataForSort.currentIndex = arrayIndex;
		if (characterScoreDataForSort.gamerInfoIndex != gamerInfoIndex)
		{
			characterScoreDataForSort.mainController = null;
			characterScoreDataForSort.gamerInfoIndex = gamerInfoIndex;
		}
	}

	public void FillDataByIndex(int arrayIndex, int gamerInfoIndex)
	{
		if (gameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			FillDataByIndex(arrayIndex, gamerInfoIndex, sortedListByCharacterScore);
		}
		else if (gameModeTeamType == GlobalVariables.GameModeTeamType.Team)
		{
			if (arrayIndex < 4)
			{
				FillDataByIndex(arrayIndex, gamerInfoIndex, sortedListByCharacterScoreTeam1);
				return;
			}
			arrayIndex -= 4;
			FillDataByIndex(arrayIndex, gamerInfoIndex, sortedListByCharacterScoreTeam2);
		}
	}

	private void Update()
	{
		if (gameModeTeamType == GlobalVariables.GameModeTeamType.Unknown)
		{
			return;
		}
		CheckItemMainController();
		if (!isDisabled)
		{
			if (gameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
			{
				if (m_NewAddedMainController.Count > 0 || m_NewDeletedMainController.Count > 0)
				{
					m_IsDirty = true;
				}
				for (int i = 0; i < m_NewAddedMainController.Count; i++)
				{
					MainController mainController = m_NewAddedMainController[i];
					mainController.AddScoreChangedCallback(this);
					CharacterScoreDataForSort characterScoreDataForSort = new CharacterScoreDataForSort();
					characterScoreDataForSort.mainController = mainController;
					characterScoreDataForSort.currentIndex = sortedListByCharacterScore.Count;
					sortedListByCharacterScore.Add(characterScoreDataForSort);
				}
				for (int j = 0; j < m_NewDeletedMainController.Count; j++)
				{
					MainController mainController2 = m_NewDeletedMainController[j];
					mainController2.RemoveScoreChangedCallback(this);
					for (int k = 0; k < sortedListByCharacterScore.Count; k++)
					{
						CharacterScoreDataForSort characterScoreDataForSort2 = sortedListByCharacterScore[k];
						if (characterScoreDataForSort2.mainController == mainController2)
						{
							sortedListByCharacterScore.RemoveAt(k);
							break;
						}
					}
				}
				m_NewAddedMainController.Clear();
				m_NewDeletedMainController.Clear();
			}
			else if (gameModeTeamType == GlobalVariables.GameModeTeamType.Team)
			{
				for (int l = 0; l < m_NewAddedMainController.Count; l++)
				{
					MainController mainController3 = m_NewAddedMainController[l];
					if (mainController3.teamIndex == 1 || mainController3.teamIndex == 2)
					{
						mainController3.AddScoreChangedCallback(this);
						CharacterScoreDataForSort characterScoreDataForSort3 = new CharacterScoreDataForSort();
						characterScoreDataForSort3.mainController = mainController3;
						if (mainController3.teamIndex == 1)
						{
							characterScoreDataForSort3.currentIndex = sortedListByCharacterScoreTeam1.Count;
							sortedListByCharacterScoreTeam1.Add(characterScoreDataForSort3);
						}
						else
						{
							characterScoreDataForSort3.currentIndex = sortedListByCharacterScoreTeam2.Count;
							sortedListByCharacterScoreTeam2.Add(characterScoreDataForSort3);
						}
						m_IsDirty = true;
						if (m_NewAddedMainController.Count > l)
						{
							m_NewAddedMainController.RemoveAt(l);
						}
						l--;
					}
				}
				for (int m = 0; m < m_NewDeletedMainController.Count; m++)
				{
					MainController mainController4 = m_NewDeletedMainController[m];
					mainController4.RemoveScoreChangedCallback(this);
					if (mainController4.teamIndex == 1)
					{
						for (int n = 0; n < sortedListByCharacterScoreTeam1.Count; n++)
						{
							CharacterScoreDataForSort characterScoreDataForSort4 = sortedListByCharacterScoreTeam1[n];
							if (characterScoreDataForSort4.mainController == mainController4)
							{
								if (sortedListByCharacterScoreTeam1.Count > n)
								{
									sortedListByCharacterScoreTeam1.RemoveAt(n);
								}
								m_IsDirty = true;
								break;
							}
						}
					}
					else
					{
						if (mainController4.teamIndex != 2)
						{
							continue;
						}
						for (int num = 0; num < sortedListByCharacterScoreTeam2.Count; num++)
						{
							CharacterScoreDataForSort characterScoreDataForSort5 = sortedListByCharacterScoreTeam2[num];
							if (characterScoreDataForSort5.mainController == mainController4)
							{
								if (sortedListByCharacterScoreTeam2.Count > num)
								{
									sortedListByCharacterScoreTeam2.RemoveAt(num);
								}
								m_IsDirty = true;
								break;
							}
						}
					}
				}
				m_NewDeletedMainController.Clear();
			}
		}
		if (m_IsDirty)
		{
			SortList();
			m_IsDirty = false;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveCurrentMapGameModeTeamTypeChangeCallback(this);
		}
	}

	private void SortList()
	{
		if (gameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			sortedListByCharacterScore.Sort(m_CharacterScoreDataComparer);
			for (int i = 0; i < sortedListByCharacterScore.Count; i++)
			{
				CharacterScoreDataForSort characterScoreDataForSort = sortedListByCharacterScore[i];
				characterScoreDataForSort.currentIndex = i;
			}
		}
		else if (gameModeTeamType == GlobalVariables.GameModeTeamType.Team)
		{
			sortedListByCharacterScoreTeam1.Sort(m_CharacterScoreDataComparer);
			sortedListByCharacterScoreTeam2.Sort(m_CharacterScoreDataComparer);
			for (int j = 0; j < sortedListByCharacterScoreTeam1.Count; j++)
			{
				CharacterScoreDataForSort characterScoreDataForSort2 = sortedListByCharacterScoreTeam1[j];
				characterScoreDataForSort2.currentIndex = j;
			}
			for (int k = 0; k < sortedListByCharacterScoreTeam2.Count; k++)
			{
				CharacterScoreDataForSort characterScoreDataForSort3 = sortedListByCharacterScoreTeam2[k];
				characterScoreDataForSort3.currentIndex = k;
			}
		}
		foreach (ICharacterScoreSortedCallbacks characterScoreSortedCallbackse in m_CharacterScoreSortedCallbackses)
		{
			characterScoreSortedCallbackse.OnCharacterScoreSortedCallback();
		}
	}

	private void CheckItemMainController(List<CharacterScoreDataForSort> itemList)
	{
		for (int i = 0; i < itemList.Count; i++)
		{
			CharacterScoreDataForSort characterScoreDataForSort = itemList[i];
			if (!(characterScoreDataForSort.mainController == null))
			{
				continue;
			}
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(characterScoreDataForSort.gamerInfoIndex);
			if (gamerInfo != null)
			{
				MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.GetMainController(gamerInfo);
				if (characterScoreDataForSort.mainController != mainController)
				{
					m_IsDirty = true;
					characterScoreDataForSort.mainController = mainController;
				}
			}
		}
	}

	private void CheckItemMainController()
	{
		CheckItemMainController(sortedListByCharacterScore);
		CheckItemMainController(sortedListByCharacterScoreTeam1);
		CheckItemMainController(sortedListByCharacterScoreTeam2);
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterAdded(MainController mainController)
	{
		Debug.LogFormat("[CharacterScoreManager] OnCharacterAdded:{0}", mainController);
		m_NewAddedMainController.Add(mainController);
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterRemoved(MainController mainController)
	{
		Debug.LogFormat("[CharacterScoreManager] OnCharacterRemoved:{0}", mainController);
		m_NewAddedMainController.Remove(mainController);
		m_NewDeletedMainController.Add(mainController);
	}

	void MainController.IScoreChangedCallback.OnScoreChanged(MainController mainController, int score)
	{
		m_IsDirty = true;
	}

	void StaticGameInfo.ICurrentMapGameModeTeamTypeChangedCallbacks.OnCurrentMapGameModeTeamTypeChanged(GlobalVariables.GameModeTeamType gameModeTeamType)
	{
		this.gameModeTeamType = gameModeTeamType;
	}
}
