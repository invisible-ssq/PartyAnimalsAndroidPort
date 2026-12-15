using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class ScoreBoardRoot : MonoBehaviour
{
	public class ScoreBoardItemData
	{
		public int localIndex;

		public string playerName;

		public int deathNumber;

		public int score;

		public string skinName;

		public bool isSelf;

		public Sprite portrait;

		public ScoreBoardItemData(MainController mainController)
		{
			localIndex = mainController.localIndex;
			playerName = HelperUtil.GetDisplayName(mainController);
			deathNumber = mainController.deathNumber;
			score = mainController.score;
			skinName = mainController.GetSkinName();
			isSelf = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(mainController);
			portrait = mainController.GetPortarit();
		}
	}

	public Color team1DefeatColor;

	public Color team2DefeatColor;

	public Image defeatTeamColorImage;

	public RectTransform victoryItemRoot;

	public RectTransform defeatItemRoot;

	public float victoryTitleHeight;

	public float defeatTitleHeight;

	public float scoreItemHeight;

	public VerticalLayoutGroup victoryLayoutGroup;

	public VerticalLayoutGroup defeatLayoutGroup;

	public GameObject victoryTitle;

	public GameObject team1DrawTitle;

	public GameObject defeatTitle;

	public GameObject team2DrawTitle;

	public GameObject defeatSoloBox;

	public GameObject defeatTeamBox;

	public List<GameObject> deathMatchCaptureFlagGOs;

	public List<GameObject> lastStandGOs;

	private RectTransform m_ScoreBoardRootTrans;

	private VerticalLayoutGroup m_ScoreBoardLayoutGroup;

	private int m_VictoryNum;

	private const int kMinItemNum = 4;

	private const int kMaxItemNum = 8;

	private GlobalVariables.GameModeType m_GameModeType;

	public ScoreBoardContentTransSetter scoreBoardContentTransSetter { get; set; }

	public MainCanvasInReconnectScene mainCanvasInReconnectScene { get; set; }

	private MainCanvas mainCanvas => SingletonMonoBehaviour<MainCanvas>.singleton;

	private void Awake()
	{
		m_ScoreBoardRootTrans = GetComponent<RectTransform>();
		m_ScoreBoardLayoutGroup = GetComponent<VerticalLayoutGroup>();
		m_GameModeType = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType;
	}

	private IEnumerator Start()
	{
		SetScoreBoardType();
		mainCanvasInReconnectScene.SetNextButtonText();
		List<ScoreBoardItemData> scoreBoardItemDataListSolo = SingletonMonoBehaviour<BaseGameController>.singleton.scoreBoardItemDataListSolo;
		List<ScoreBoardItemData> scoreBoardItemDataListTeam1 = SingletonMonoBehaviour<BaseGameController>.singleton.scoreBoardItemDataListTeam1;
		List<ScoreBoardItemData> scoreBoardItemDataListTeam2 = SingletonMonoBehaviour<BaseGameController>.singleton.scoreBoardItemDataListTeam2;
		Debug.LogFormat("[ScoreBoardRoot] Start scoreBoardItemDataListSolo.Count: {0}, scoreBoardItemDataListTeam1.Count: {1}, scoreBoardItemDataListTeam2.Count: {2}", scoreBoardItemDataListSolo.Count, scoreBoardItemDataListTeam1.Count, scoreBoardItemDataListTeam2.Count);
		bool isTeam = HelperUtil.IsTeamMode(SingletonMonoBehaviour<BaseGameController>.singleton.gameModeType);
		if (isTeam)
		{
			int winnerTeamIndex = SingletonMonoBehaviour<BaseGameController>.singleton.winnerTeamIndex;
			Debug.LogFormat("[ScoreBoardRoot] Start winnerTeamIndex: {0}", winnerTeamIndex);
			if (winnerTeamIndex == 0)
			{
				SetScoreBoardTitles(isDraw: true, isTeam: true);
			}
			else
			{
				SetScoreBoardTitles(isDraw: false, isTeam: true);
				SetDefeatTeamColor(winnerTeamIndex == 1);
			}
			if (winnerTeamIndex == 1)
			{
				yield return StartCoroutine(InitItemsProperty(scoreBoardItemDataListTeam1, victoryItemRoot));
				yield return StartCoroutine(InitItemsProperty(scoreBoardItemDataListTeam2, defeatItemRoot));
			}
			else
			{
				yield return StartCoroutine(InitItemsProperty(scoreBoardItemDataListTeam2, victoryItemRoot));
				yield return StartCoroutine(InitItemsProperty(scoreBoardItemDataListTeam1, defeatItemRoot));
			}
		}
		else
		{
			SetScoreBoardTitles(isDraw: false, isTeam: false);
			m_VictoryNum = 0;
			int allowVictoryNum = GetVictoryPlayerNum(scoreBoardItemDataListSolo.Count);
			int index = 0;
			while (index < scoreBoardItemDataListSolo.Count)
			{
				ScoreBoardItemData scoreBoardItemData = scoreBoardItemDataListSolo[index];
				Transform itemRoot;
				if (m_VictoryNum < allowVictoryNum)
				{
					m_VictoryNum++;
					itemRoot = victoryItemRoot;
				}
				else
				{
					itemRoot = defeatItemRoot;
				}
				InitItemsProperty(index, itemRoot, scoreBoardItemData);
				yield return null;
				int num = index + 1;
				index = num;
			}
		}
		int itemTotalNum = (isTeam ? (scoreBoardItemDataListTeam1.Count + scoreBoardItemDataListTeam2.Count) : scoreBoardItemDataListSolo.Count);
		if (itemTotalNum < 4)
		{
			InstantiatePlaceHolderItems(itemTotalNum);
			yield return null;
		}
		CalculateRectTransformHeights();
		float offsetPosY = (defeatLayoutGroup.spacing + scoreItemHeight) * 0.5f * (float)(8 - Mathf.Max(itemTotalNum, 4));
		mainCanvasInReconnectScene.UpdateAnchoredPosY(offsetPosY);
		scoreBoardContentTransSetter.SetBackgroundScaleRadio(m_ScoreBoardRootTrans.sizeDelta.y);
	}

	private int GetVictoryPlayerNum(int count)
	{
		if (m_GameModeType == GlobalVariables.GameModeType.RoundBaseSolo)
		{
			return 1;
		}
		switch (count)
		{
		case 1:
		case 2:
		case 3:
		case 4:
			return 1;
		case 5:
		case 6:
			return 2;
		case 7:
		case 8:
			return 3;
		default:
			return 0;
		}
	}

	private List<ScoreBoardItemData> InitScoreBoardItemList(List<KillNumberDataForSort> killNumberDataForSorts)
	{
		List<ScoreBoardItemData> list = new List<ScoreBoardItemData>();
		for (int i = 0; i < killNumberDataForSorts.Count; i++)
		{
			KillNumberDataForSort killNumberDataForSort = killNumberDataForSorts[i];
			if (killNumberDataForSort.mainController != null)
			{
				ScoreBoardItemData item = new ScoreBoardItemData(killNumberDataForSort.mainController);
				list.Add(item);
			}
		}
		return list;
	}

	private IEnumerator InitItemsProperty(List<ScoreBoardItemData> list, Transform itemRoot)
	{
		int index = 0;
		while (index < list.Count)
		{
			ScoreBoardItemData scoreBoardItemData = list[index];
			InitItemsProperty(index, itemRoot, scoreBoardItemData);
			yield return null;
			int num = index + 1;
			index = num;
		}
	}

	private void InitItemsProperty(int index, Transform itemRoot, ScoreBoardItemData scoreBoardItemData)
	{
		BaseScoreItem component;
		if (m_GameModeType == GlobalVariables.GameModeType.RoundBaseSolo)
		{
			GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "ScoreItem3DLastStand", "ScoreItem3DLastStand", itemRoot);
			component = gameObject.GetComponent<LastStandScoreItem>();
		}
		else if (m_GameModeType == GlobalVariables.GameModeType.DeathMatchSolo || m_GameModeType == GlobalVariables.GameModeType.DeathMatchTeamMode)
		{
			GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "ScoreItem3DDeathMatch", "ScoreItem3DDeathMatch", itemRoot);
			component = gameObject.GetComponent<DeathMatchScoreItem>();
		}
		else
		{
			GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "ScoreItem3DCaptureFlag", "ScoreItem3DCaptureFlag", itemRoot);
			component = gameObject.GetComponent<CaptureFlagScoreItem>();
		}
		component.FillRankInfo(index + 1);
		component.SetItemProperty(scoreBoardItemData);
	}

	private void CalculateRectTransformHeights()
	{
		int childCount = victoryItemRoot.childCount;
		float y = victoryTitleHeight + (float)(childCount - 1) * scoreItemHeight + (float)(childCount - 1) * victoryLayoutGroup.spacing;
		victoryItemRoot.sizeDelta = new Vector2(victoryItemRoot.sizeDelta.x, y);
		childCount = defeatItemRoot.childCount;
		y = defeatTitleHeight + (float)(childCount - 1) * scoreItemHeight + (float)(childCount - 1) * defeatLayoutGroup.spacing;
		defeatItemRoot.sizeDelta = new Vector2(defeatItemRoot.sizeDelta.x, y);
		y = victoryItemRoot.sizeDelta.y + defeatItemRoot.sizeDelta.y + (float)m_ScoreBoardLayoutGroup.padding.top + (float)m_ScoreBoardLayoutGroup.padding.bottom + m_ScoreBoardLayoutGroup.spacing;
		m_ScoreBoardRootTrans.sizeDelta = new Vector2(m_ScoreBoardRootTrans.sizeDelta.x, y);
	}

	private void InstantiatePlaceHolderItems(int count)
	{
		for (int i = 0; i < 4 - count; i++)
		{
			SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "ScoreItem3DNone", "ScoreItem3DNone", defeatItemRoot);
		}
	}

	private void SetScoreBoardTitles(bool isDraw, bool isTeam)
	{
		if (isDraw)
		{
			team1DrawTitle.SetActive(value: true);
			team2DrawTitle.SetActive(value: true);
			victoryTitle.SetActive(value: false);
			defeatTitle.SetActive(value: false);
		}
		else
		{
			team1DrawTitle.SetActive(value: false);
			team2DrawTitle.SetActive(value: false);
			victoryTitle.SetActive(value: true);
			defeatTitle.SetActive(value: true);
			defeatTeamBox.SetActive(isTeam);
			defeatSoloBox.SetActive(!isTeam);
		}
		GlobalVariables.GameModeType gameModeType = m_GameModeType;
		if ((uint)(gameModeType - 5) <= 1u)
		{
			foreach (GameObject deathMatchCaptureFlagGO in deathMatchCaptureFlagGOs)
			{
				deathMatchCaptureFlagGO.SetActive(value: false);
			}
			{
				foreach (GameObject lastStandGO in lastStandGOs)
				{
					lastStandGO.SetActive(value: true);
				}
				return;
			}
		}
		foreach (GameObject deathMatchCaptureFlagGO2 in deathMatchCaptureFlagGOs)
		{
			deathMatchCaptureFlagGO2.SetActive(value: true);
		}
		foreach (GameObject lastStandGO2 in lastStandGOs)
		{
			lastStandGO2.SetActive(value: false);
		}
	}

	private void SetDefeatTeamColor(bool isTeam1Win)
	{
		defeatTeamColorImage.color = (isTeam1Win ? team2DefeatColor : team1DefeatColor);
	}

	private void SetScoreBoardType()
	{
		bool isOfflineMode = SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode;
		mainCanvasInReconnectScene.nextLocal.SetActive(isOfflineMode);
		mainCanvasInReconnectScene.nextOnline.SetActive(!isOfflineMode);
	}
}
