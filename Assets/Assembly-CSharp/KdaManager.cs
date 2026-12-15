using System.Collections.Generic;
using Character;
using UnityEngine;

public class KdaManager : SingletonMonoBehaviour<KdaManager>, CharacterListManager.ICharacterCallbacks, MainController.IKillNumberChangedCallbacks, StaticGameInfo.ICurrentMapGameModeTeamTypeChangedCallbacks
{
	public interface IKillNumberSortedCallbacks
	{
		void OnKillNumberSortedCallback();
	}

	private HashSet<IKillNumberSortedCallbacks> m_KillNumberSortedCallbackses = new HashSet<IKillNumberSortedCallbacks>();

	private float m_MaxTime = 180f;

	public List<KillNumberDataForSort> sortedListByKillNumber = new List<KillNumberDataForSort>();

	public List<KillNumberDataForSort> sortedListByKillNumberTeam1 = new List<KillNumberDataForSort>();

	public List<KillNumberDataForSort> sortedListByKillNumberTeam2 = new List<KillNumberDataForSort>();

	private KillNumberDataComparer m_KillNumberDataComparer = new KillNumberDataComparer();

	private List<KillInfo> m_AllKillInfoList = new List<KillInfo>();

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
					Debug.LogFormat("[KdaManager] OnCharacterAdded:{0}", mainController);
					m_NewAddedMainController.Add(mainController);
				}
			}
		}
	}

	public void AddKillNumberSortedCallbacks(IKillNumberSortedCallbacks callbacks)
	{
		m_KillNumberSortedCallbackses.Add(callbacks);
	}

	public void RemoveKillNumberSortedCallbacks(IKillNumberSortedCallbacks callbacks)
	{
		m_KillNumberSortedCallbackses.Remove(callbacks);
	}

	private void Start()
	{
		m_MaxTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("KdaMaxTime", 180);
		gameModeTeamType = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddCurrentMapGameModeTeamTypeChangeCallback(this);
	}

	private void FillDataByIndex(int arrayIndex, int gamerInfoIndex, List<KillNumberDataForSort> sortedList)
	{
		if (gamerInfoIndex == 0)
		{
			if (sortedList.Count > arrayIndex)
			{
				sortedList.RemoveAt(arrayIndex);
				m_IsDirty = true;
				Debug.LogFormat("[KdaManager] isDirty is true.");
			}
			return;
		}
		KillNumberDataForSort killNumberDataForSort = null;
		if (sortedList.Count <= arrayIndex)
		{
			killNumberDataForSort = new KillNumberDataForSort();
			sortedList.Add(killNumberDataForSort);
		}
		else
		{
			killNumberDataForSort = sortedList[arrayIndex];
		}
		killNumberDataForSort.currentIndex = arrayIndex;
		if (killNumberDataForSort.gamerInfoIndex != gamerInfoIndex)
		{
			killNumberDataForSort.mainController = null;
			killNumberDataForSort.gamerInfoIndex = gamerInfoIndex;
		}
	}

	public void FillDataByIndex(int arrayIndex, int gamerInfoIndex)
	{
		if (gameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			FillDataByIndex(arrayIndex, gamerInfoIndex, sortedListByKillNumber);
		}
		else if (gameModeTeamType == GlobalVariables.GameModeTeamType.Team)
		{
			if (arrayIndex < 4)
			{
				FillDataByIndex(arrayIndex, gamerInfoIndex, sortedListByKillNumberTeam1);
				return;
			}
			arrayIndex -= 4;
			FillDataByIndex(arrayIndex, gamerInfoIndex, sortedListByKillNumberTeam2);
		}
	}

	private void Update()
	{
		if (!isDisabled)
		{
			for (int i = 0; i < m_AllKillInfoList.Count; i++)
			{
				KillInfo killInfo = m_AllKillInfoList[i];
				if (killInfo.killer == null)
				{
					m_AllKillInfoList.RemoveAt(i);
					i--;
					continue;
				}
				KdaForPlayer component = killInfo.killer.GetComponent<KdaForPlayer>();
				if (Time.realtimeSinceStartup - killInfo.time >= 2f)
				{
					component.AddKillNumberDelay();
					m_AllKillInfoList.RemoveAt(i);
					i--;
					Debug.LogFormat("[KdaManager] add kill number for {0}, victim:{1}, reason:3", killInfo.killer, killInfo.victime);
				}
				else
				{
					if (!killInfo.killer.GetIsCharacterDead())
					{
						continue;
					}
					MainController.KilledBy killedBy = killInfo.killer.killedBy;
					if (killedBy == MainController.KilledBy.Harvester)
					{
						if (component.lastKillerProperty.mainController == null)
						{
							m_AllKillInfoList.RemoveAt(i);
							i--;
						}
						else if (component.lastKillerProperty.time > killInfo.time)
						{
							component.AddKillNumberDelay();
							m_AllKillInfoList.RemoveAt(i);
							i--;
							Debug.LogFormat("[KdaManager] add kill number for {0}, victim:{1}, reason:4", killInfo.killer, killInfo.victime);
						}
						else
						{
							m_AllKillInfoList.RemoveAt(i);
							i--;
						}
					}
					else
					{
						component.AddKillNumberDelay();
						m_AllKillInfoList.RemoveAt(i);
						i--;
						Debug.LogFormat("[KdaManager] add kill number for {0}, victim:{1}, reason:5", killInfo.killer, killInfo.victime);
					}
				}
			}
		}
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
					Debug.LogFormat("[KdaManager] isDirty is true.");
				}
				for (int j = 0; j < m_NewAddedMainController.Count; j++)
				{
					MainController mainController = m_NewAddedMainController[j];
					mainController.AddKillNumberChangedCallback(this);
					KillNumberDataForSort killNumberDataForSort = new KillNumberDataForSort();
					killNumberDataForSort.mainController = mainController;
					killNumberDataForSort.currentIndex = sortedListByKillNumber.Count;
					sortedListByKillNumber.Add(killNumberDataForSort);
				}
				for (int k = 0; k < m_NewDeletedMainController.Count; k++)
				{
					MainController mainController2 = m_NewDeletedMainController[k];
					mainController2.RemoveKillNumberChangedCallback(this);
					for (int l = 0; l < sortedListByKillNumber.Count; l++)
					{
						KillNumberDataForSort killNumberDataForSort2 = sortedListByKillNumber[l];
						if (killNumberDataForSort2.mainController == mainController2)
						{
							sortedListByKillNumber.RemoveAt(l);
							break;
						}
					}
				}
				m_NewAddedMainController.Clear();
				m_NewDeletedMainController.Clear();
			}
			else if (gameModeTeamType == GlobalVariables.GameModeTeamType.Team)
			{
				for (int m = 0; m < m_NewAddedMainController.Count; m++)
				{
					MainController mainController3 = m_NewAddedMainController[m];
					if (mainController3.teamIndex == 1 || mainController3.teamIndex == 2)
					{
						mainController3.AddKillNumberChangedCallback(this);
						KillNumberDataForSort killNumberDataForSort3 = new KillNumberDataForSort();
						killNumberDataForSort3.mainController = mainController3;
						if (mainController3.teamIndex == 1)
						{
							killNumberDataForSort3.currentIndex = sortedListByKillNumberTeam1.Count;
							sortedListByKillNumberTeam1.Add(killNumberDataForSort3);
						}
						else
						{
							killNumberDataForSort3.currentIndex = sortedListByKillNumberTeam2.Count;
							sortedListByKillNumberTeam2.Add(killNumberDataForSort3);
						}
						m_IsDirty = true;
						Debug.LogFormat("[KdaManager] isDirty is true.");
						if (m_NewAddedMainController.Count > m)
						{
							m_NewAddedMainController.RemoveAt(m);
						}
						m--;
					}
				}
				for (int n = 0; n < m_NewDeletedMainController.Count; n++)
				{
					MainController mainController4 = m_NewDeletedMainController[n];
					mainController4.RemoveKillNumberChangedCallback(this);
					if (mainController4.teamIndex == 1)
					{
						for (int num = 0; num < sortedListByKillNumberTeam1.Count; num++)
						{
							KillNumberDataForSort killNumberDataForSort4 = sortedListByKillNumberTeam1[num];
							if (killNumberDataForSort4.mainController == mainController4)
							{
								if (sortedListByKillNumberTeam1.Count > num)
								{
									sortedListByKillNumberTeam1.RemoveAt(num);
								}
								m_IsDirty = true;
								Debug.LogFormat("[KdaManager] isDirty is true.");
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
						for (int num2 = 0; num2 < sortedListByKillNumberTeam2.Count; num2++)
						{
							KillNumberDataForSort killNumberDataForSort5 = sortedListByKillNumberTeam2[num2];
							if (killNumberDataForSort5.mainController == mainController4)
							{
								if (sortedListByKillNumberTeam2.Count > num2)
								{
									sortedListByKillNumberTeam2.RemoveAt(num2);
								}
								m_IsDirty = true;
								Debug.LogFormat("[KdaManager] isDirty is true.");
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
		Debug.LogFormat("[KdaManager] SortList");
		if (gameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			sortedListByKillNumber.Sort(m_KillNumberDataComparer);
			for (int i = 0; i < sortedListByKillNumber.Count; i++)
			{
				KillNumberDataForSort killNumberDataForSort = sortedListByKillNumber[i];
				killNumberDataForSort.currentIndex = i;
			}
		}
		else if (gameModeTeamType == GlobalVariables.GameModeTeamType.Team)
		{
			sortedListByKillNumberTeam1.Sort(m_KillNumberDataComparer);
			sortedListByKillNumberTeam2.Sort(m_KillNumberDataComparer);
			for (int j = 0; j < sortedListByKillNumberTeam1.Count; j++)
			{
				KillNumberDataForSort killNumberDataForSort2 = sortedListByKillNumberTeam1[j];
				killNumberDataForSort2.currentIndex = j;
			}
			for (int k = 0; k < sortedListByKillNumberTeam2.Count; k++)
			{
				KillNumberDataForSort killNumberDataForSort3 = sortedListByKillNumberTeam2[k];
				killNumberDataForSort3.currentIndex = k;
			}
		}
		foreach (IKillNumberSortedCallbacks killNumberSortedCallbackse in m_KillNumberSortedCallbackses)
		{
			killNumberSortedCallbackse.OnKillNumberSortedCallback();
		}
	}

	public bool IsTimeExceed(float time)
	{
		return time > m_MaxTime;
	}

	private void CheckItemMainController(List<KillNumberDataForSort> itemList)
	{
		for (int i = 0; i < itemList.Count; i++)
		{
			KillNumberDataForSort killNumberDataForSort = itemList[i];
			if (!(killNumberDataForSort.mainController == null) || killNumberDataForSort.gamerInfoIndex <= 0)
			{
				continue;
			}
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(killNumberDataForSort.gamerInfoIndex);
			if (gamerInfo != null)
			{
				MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.GetMainController(gamerInfo);
				if (killNumberDataForSort.mainController != mainController)
				{
					m_IsDirty = true;
					killNumberDataForSort.mainController = mainController;
				}
			}
		}
	}

	private void CheckItemMainController()
	{
		CheckItemMainController(sortedListByKillNumber);
		CheckItemMainController(sortedListByKillNumberTeam1);
		CheckItemMainController(sortedListByKillNumberTeam2);
	}

	public void AddKillInfo(KillInfo killInfo)
	{
		m_AllKillInfoList.Add(killInfo);
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterAdded(MainController mainController)
	{
		Debug.LogFormat("[KdaManager] OnCharacterAdded:{0}", mainController);
		m_NewAddedMainController.Add(mainController);
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterRemoved(MainController mainController)
	{
		Debug.LogFormat("[KdaManager] OnCharacterRemoved:{0}", mainController);
		m_NewAddedMainController.Remove(mainController);
		m_NewDeletedMainController.Add(mainController);
	}

	void MainController.IKillNumberChangedCallbacks.OnKillNumberChanged(MainController mainController, int oriKillNumber, int newKillNumber)
	{
		m_IsDirty = true;
		Debug.LogFormat("[KdaManager] isDirty is true.");
	}

	void StaticGameInfo.ICurrentMapGameModeTeamTypeChangedCallbacks.OnCurrentMapGameModeTeamTypeChanged(GlobalVariables.GameModeTeamType gameModeTeamType)
	{
		this.gameModeTeamType = gameModeTeamType;
	}
}
