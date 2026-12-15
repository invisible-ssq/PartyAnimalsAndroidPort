using System.Collections.Generic;
using Character;
using UnityEngine;

public class TeamScoreManager : SingletonMonoBehaviour<TeamScoreManager>, CharacterListManager.ICharacterCallbacks
{
	public interface ITeamScoreChangedCallbacks
	{
		void OnTeamScoreChangedCallback(int teamIndex, int score);
	}

	public interface ITeamScoreResortedCallbacks
	{
		void OnTeamScoreResortedCallback();
	}

	private HashSet<ITeamScoreChangedCallbacks> m_TeamScoreChangedCallbackses = new HashSet<ITeamScoreChangedCallbacks>();

	private HashSet<ITeamScoreResortedCallbacks> m_TeamScoreResortedCallbackses = new HashSet<ITeamScoreResortedCallbacks>();

	public const int kScoreOffsetForSync = 1;

	public const int kArrayAndTeamIndexOffset = 1;

	private bool m_LastFrameResorted = false;

	private ScoreDataComparer m_ScoreDataComparer = new ScoreDataComparer();

	public List<ScoreData> sortedScoreData = new List<ScoreData>();

	private int[] m_SyncScoreArray = new int[8];

	private List<MainController> m_NewAddedMainController = new List<MainController>();

	private bool m_IsDirty = false;

	private bool m_IsDisabled = false;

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
			}
		}
	}

	public void AddTeamScoreChangedCallbacks(ITeamScoreChangedCallbacks callbacks)
	{
		m_TeamScoreChangedCallbackses.Add(callbacks);
	}

	public void RemoveTeamScoreChangedCallbacks(ITeamScoreChangedCallbacks callbacks)
	{
		m_TeamScoreChangedCallbackses.Remove(callbacks);
	}

	public void AddTeamScoreResortedCallbacks(ITeamScoreResortedCallbacks callbacks)
	{
		m_TeamScoreResortedCallbackses.Add(callbacks);
	}

	public void RemoveTeamScoreResortedCallbacks(ITeamScoreResortedCallbacks callbacks)
	{
		m_TeamScoreResortedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < 8; i++)
		{
			m_SyncScoreArray[i] = 0;
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			for (int j = 0; j < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; j++)
			{
				m_NewAddedMainController.Add(SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[j]);
			}
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
		}
	}

	private void Update()
	{
		if (!isDisabled)
		{
			for (int i = 0; i < m_NewAddedMainController.Count; i++)
			{
				MainController mainController = m_NewAddedMainController[i];
				if (mainController.teamIndex != 0)
				{
					if (m_SyncScoreArray[mainController.teamIndex - 1] == 0)
					{
						m_SyncScoreArray[mainController.teamIndex - 1] = 1;
					}
					m_NewAddedMainController.RemoveAt(i);
					i--;
					m_IsDirty = true;
				}
			}
			if (m_IsDirty)
			{
				ResortAllScore();
				m_IsDirty = false;
			}
		}
		if (!m_LastFrameResorted)
		{
			return;
		}
		foreach (ITeamScoreResortedCallbacks teamScoreResortedCallbackse in m_TeamScoreResortedCallbackses)
		{
			teamScoreResortedCallbackse.OnTeamScoreResortedCallback();
		}
		m_LastFrameResorted = false;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterCallback(this);
		}
	}

	public int GetSyncScore(int arrayIndex)
	{
		return m_SyncScoreArray[arrayIndex];
	}

	public int SetSyncScore(int arrayIndex, int syncScore)
	{
		if (m_SyncScoreArray[arrayIndex] != syncScore)
		{
			Debug.LogFormat("[TeamScoreManager] SetSyncScore arrayIndex:{0}, syncScore:{1}", arrayIndex, syncScore);
			m_SyncScoreArray[arrayIndex] = syncScore;
			int teamIndex = arrayIndex + 1;
			foreach (ITeamScoreChangedCallbacks teamScoreChangedCallbackse in m_TeamScoreChangedCallbackses)
			{
				teamScoreChangedCallbackse.OnTeamScoreChangedCallback(teamIndex, GetTeamScore(teamIndex));
			}
			m_IsDirty = true;
		}
		return syncScore;
	}

	public int GetTeamScore(int teamIndex)
	{
		int b = m_SyncScoreArray[teamIndex - 1] - 1;
		return Mathf.Max(0, b);
	}

	public int SetTeamScore(int teamIndex, int score)
	{
		score = Mathf.Max(0, score);
		int arrayIndex = teamIndex - 1;
		int syncScore = GetSyncScore(arrayIndex);
		int num = score + 1;
		if (syncScore != num)
		{
			Debug.LogFormat("[TeamScoreManager] SetTeamScore teamIndex:{0}, score:{1}", teamIndex, score);
			SetSyncScore(arrayIndex, num);
		}
		return score;
	}

	public int AddTeamScore(int teamIndex, int scoreOffset)
	{
		Debug.LogFormat("[TeamScoreManager] AddTeamScore teamIndex:{0}, scoreOffset:{1}", teamIndex, scoreOffset);
		int teamScore = GetTeamScore(teamIndex);
		int score = teamScore + scoreOffset;
		return SetTeamScore(teamIndex, score);
	}

	public void ResortAllScore()
	{
		for (int i = 0; i < m_SyncScoreArray.Length; i++)
		{
			bool flag = false;
			int index = 0;
			for (int j = 0; j < sortedScoreData.Count; j++)
			{
				ScoreData scoreData = sortedScoreData[j];
				if (scoreData.teamIndex == i + 1)
				{
					flag = true;
					index = j;
					break;
				}
			}
			if (m_SyncScoreArray[i] < 1)
			{
				if (flag)
				{
					sortedScoreData.RemoveAt(index);
				}
				continue;
			}
			ScoreData scoreData2 = null;
			if (flag)
			{
				scoreData2 = sortedScoreData[index];
			}
			else
			{
				scoreData2 = new ScoreData();
				scoreData2.teamIndex = i + 1;
				scoreData2.currentIndex = sortedScoreData.Count;
				sortedScoreData.Add(scoreData2);
			}
			scoreData2.score = m_SyncScoreArray[i] - 1;
		}
		sortedScoreData.Sort(m_ScoreDataComparer);
		for (int k = 0; k < sortedScoreData.Count; k++)
		{
			ScoreData scoreData3 = sortedScoreData[k];
			scoreData3.currentIndex = k;
		}
		m_LastFrameResorted = true;
	}

	public void FillSortedData(int arrayIndex, int teamIndex)
	{
		if (teamIndex == 0)
		{
			if (sortedScoreData.Count > arrayIndex)
			{
				sortedScoreData.RemoveAt(arrayIndex);
				m_LastFrameResorted = true;
			}
			return;
		}
		while (sortedScoreData.Count <= arrayIndex)
		{
			ScoreData item = new ScoreData();
			sortedScoreData.Add(item);
			m_LastFrameResorted = true;
		}
		if (sortedScoreData[arrayIndex].teamIndex != teamIndex)
		{
			sortedScoreData[arrayIndex].teamIndex = teamIndex;
			m_LastFrameResorted = true;
		}
	}

	public int GetTeamRank(int teamIndex)
	{
		for (int i = 0; i < sortedScoreData.Count; i++)
		{
			ScoreData scoreData = sortedScoreData[i];
			if (scoreData.teamIndex == teamIndex)
			{
				return i + 1;
			}
		}
		return sortedScoreData.Count + 1;
	}

	public int GetTeamIndexWithMaxScore()
	{
		if (m_IsDirty)
		{
			ResortAllScore();
			m_IsDirty = false;
		}
		return sortedScoreData[0].teamIndex;
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterAdded(MainController mainController)
	{
		m_NewAddedMainController.Add(mainController);
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterRemoved(MainController mainController)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			GlobalVariables.GameModeTeamType gameModeTeamType = HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType);
			if (gameModeTeamType == GlobalVariables.GameModeTeamType.Solo && mainController.teamIndex != 0)
			{
				m_SyncScoreArray[mainController.teamIndex - 1] = 0;
				m_IsDirty = true;
			}
		}
	}
}
