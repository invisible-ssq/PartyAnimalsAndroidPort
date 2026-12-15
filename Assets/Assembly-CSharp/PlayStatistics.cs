using System;
using System.Collections.Generic;
using System.IO;
using Character;
using Network.OrchestratorAgent;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayStatistics : SingletonMonoBehaviour<PlayStatistics>
{
	public struct PlayStats
	{
		public int localGamesPlayed;

		public int onlineGamesPlayed;

		public int onlineGamesWon;

		public float playTime;

		public float localPlayTime;

		public float appTime;

		public int quitCounts;

		public DateTime firstLoginOfDay;
	}

	private List<float> m_LevelFinishTimes = new List<float> { -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f };

	private PlayStats m_PlayStats;

	private bool m_InLanGame;

	private bool m_InLocalGame;

	private const float kRecordTimeInterval = 600f;

	private int m_LastNumOnlineGamePlayed;

	private int m_LastNumOnlineGameWon;

	private bool m_ShouldReportData => !Application.isEditor;

	protected override void Awake()
	{
		base.Awake();
		m_PlayStats = default(PlayStats);
		try
		{
			string json = File.ReadAllText(Application.persistentDataPath + "/PlayStatisticsBackUp.json");
			m_PlayStats = JsonUtility.FromJson<PlayStats>(json);
		}
		catch (FileNotFoundException)
		{
			Debug.LogFormat("New playStat file created.");
		}
		catch (ArgumentException)
		{
			File.Delete(Application.persistentDataPath + "/PlayStatisticsBackUp.json");
			Debug.LogFormat("Empty file found.");
		}
		if (m_PlayStats.firstLoginOfDay.Date != DateTime.Now.Date)
		{
			m_PlayStats.firstLoginOfDay = DateTime.Now;
			AnalyticsUtility.CustomEvent("First log in of the day.");
			Debug.LogFormat("[PlayStatistics]First log in of the day");
		}
		Application.quitting += OnQuit;
	}

	public void UpdateLogic()
	{
		m_PlayStats.appTime += Time.unscaledDeltaTime;
		if (m_PlayStats.appTime % 10f < Time.unscaledDeltaTime)
		{
			BackUpPlayStats();
		}
		if (m_InLanGame || m_InLocalGame)
		{
			m_PlayStats.playTime += Time.unscaledDeltaTime;
			if (m_InLocalGame)
			{
				m_PlayStats.localPlayTime += Time.unscaledDeltaTime;
			}
		}
	}

	public void SetIsInLanGame(bool inGame)
	{
		m_InLanGame = inGame;
	}

	public void SetIsInLocalGame(bool inGame)
	{
		m_InLocalGame = inGame;
	}

	public void LanGameOver(bool playerWon)
	{
		m_PlayStats.onlineGamesPlayed++;
		if (playerWon)
		{
			m_PlayStats.onlineGamesWon++;
		}
		if (m_ShouldReportData && ClientAgent.singleton != null)
		{
			ClientAgent.singleton.UpdateRoundCount(1f, ClientAgent.RoundType.ONLINE);
		}
	}

	public void LocalGameOver()
	{
		m_PlayStats.localGamesPlayed++;
		if (m_ShouldReportData && ClientAgent.singleton != null)
		{
			ClientAgent.singleton.UpdateRoundCount(1f, ClientAgent.RoundType.LOCAL);
		}
	}

	public void TutorialLevelFinished(int level)
	{
		m_LevelFinishTimes[level] = Time.unscaledTime;
	}

	public void OnTutorialFinish()
	{
		if (!m_ShouldReportData)
		{
			return;
		}
		List<float> list = new List<float> { -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f };
		for (int i = 0; i < m_LevelFinishTimes.Count - 1; i++)
		{
			if (m_LevelFinishTimes[i + 1] > 0f)
			{
				list[i] = m_LevelFinishTimes[i + 1] - m_LevelFinishTimes[i];
			}
		}
		AnalyticsUtility.CustomEvent("Tutorial Finished", new Dictionary<string, object>
		{
			{
				"Room 1 finish time",
				list[0]
			},
			{
				"Room 2 finish time",
				list[1]
			},
			{
				"Room 3 finish time",
				list[2]
			},
			{
				"Room 4 finish time",
				list[3]
			},
			{
				"Room 5 finish time",
				list[4]
			},
			{
				"Room 6 finish time",
				list[5]
			},
			{
				"Room 7 finish time",
				list[6]
			},
			{
				"Room 8 finish time",
				list[7]
			},
			{
				"Room 9 finish time",
				list[8]
			}
		});
		m_LevelFinishTimes = new List<float> { -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f };
	}

	public void OnGameOver()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Local players count", SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count);
		dictionary.Add("Map selected", SceneManager.GetActiveScene().name);
		foreach (MainController allPlayers in SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList)
		{
			string key = allPlayers.GetSkinName() + " selected";
			if (dictionary.ContainsKey(key))
			{
				int num = (int)dictionary[key];
				dictionary[key] = num++;
			}
			else
			{
				dictionary.Add(key, 1);
			}
		}
		dictionary.Add("Game mode selected", SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType);
		AnalyticsUtility.CustomEvent("On Game Over", dictionary);
	}

	private void ReportSessionStatistics()
	{
		if (m_ShouldReportData)
		{
			AnalyticsUtility.CustomEvent("Game session ended", new Dictionary<string, object>
			{
				{
					"Application running time",
					RoundToTenMinutes(m_PlayStats.appTime)
				},
				{
					"Online games time",
					RoundToTenMinutes(m_PlayStats.playTime - m_PlayStats.localPlayTime)
				},
				{ "Online games played", m_PlayStats.onlineGamesPlayed },
				{ "Online games quit", m_PlayStats.quitCounts },
				{
					"Local games time",
					RoundToTenMinutes(m_PlayStats.localPlayTime)
				},
				{ "Local games played", m_PlayStats.localGamesPlayed }
			});
			Debug.LogFormat("[PlayStatistics]\nGame session ended.\nApplication running time: {0}\nOnline games played: {1}\nOnline games quit: {2}\nLocal games time: {3}\nLocal games played: {4}\n", RoundToTenMinutes(m_PlayStats.appTime), RoundToTenMinutes(m_PlayStats.playTime - m_PlayStats.localPlayTime), m_PlayStats.onlineGamesPlayed, RoundToTenMinutes(m_PlayStats.localPlayTime), m_PlayStats.localGamesPlayed);
		}
	}

	public void ReportQuitEvent(float quitTime)
	{
		m_PlayStats.quitCounts++;
		SetIsInLocalGame(inGame: false);
		SetIsInLanGame(inGame: false);
		if (m_ShouldReportData)
		{
			if (m_PlayStats.onlineGamesPlayed == 0 && ClientAgent.singleton != null)
			{
				ClientAgent.singleton.UpdateRoundCount(0.5f, ClientAgent.RoundType.ONLINE);
			}
			AnalyticsUtility.CustomEvent("Player quit online game.", new Dictionary<string, object> { 
			{
				"Game time when quit",
				RoundToMinute(quitTime)
			} });
			Debug.LogFormat("[PlayStatistics]Game time when quit: {0}", RoundToMinute(quitTime));
		}
	}

	private void OnQuit()
	{
		ReportSessionStatistics();
		File.Delete(Application.persistentDataPath + "/PlayStatisticsBackUp.json");
	}

	private void BackUpPlayStats()
	{
		string contents = JsonUtility.ToJson(m_PlayStats, prettyPrint: true);
		File.WriteAllText(Application.persistentDataPath + "/PlayStatisticsBackUp.json", contents);
	}

	private float RoundToTenMinutes(float number)
	{
		return (int)(number / 60f / 10f) * 10;
	}

	private float RoundToMinute(float number)
	{
		return (int)(number / 60f);
	}
}
