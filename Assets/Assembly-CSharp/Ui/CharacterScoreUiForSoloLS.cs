using System.Collections.Generic;
using System.Text;
using Character;
using UnityEngine;

namespace Ui;

public class CharacterScoreUiForSoloLS : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks, TeamScoreManager.ITeamScoreResortedCallbacks
{
	private class FadeInOutData
	{
		public bool isSelf;

		public MainController mainController;

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("[isSelf:{0}", isSelf);
			stringBuilder.AppendFormat(", mainController:{0}.]", mainController);
			return stringBuilder.ToString();
		}
	}

	private class FadingData
	{
		public bool isFading;

		public CanvasGroup fadeInCanvasGroup;

		public CanvasGroup fadeOutCanvasGroup;
	}

	public CharacterScoreUiForSoloItemLastStand selfTemplate;

	public CharacterScoreUiForSoloItemLastStand nonSelfTemplate;

	public float updateStatesDelay = 5.5f;

	private CharacterScoreUiForSoloItemLastStand m_FirstCharacterScoreUiForSoloItem;

	private CharacterScoreUiForSoloItemLastStand m_SecondCharacterScoreUiForSoloItem;

	private bool m_ReadyToUpdateState = false;

	private float m_ReadyToUpdateStateTime = 0f;

	private float m_ReadyToUpdateStateLastTime = 0f;

	private bool m_MarkExchangeItem = false;

	private bool m_UpdateItem = false;

	private CharacterScoreUiForSolo.ExchangeData m_SelfFirstExchangeData = default(CharacterScoreUiForSolo.ExchangeData);

	private CharacterScoreUiForSolo.ExchangeData m_NonSelfFirstExchangeData = default(CharacterScoreUiForSolo.ExchangeData);

	private CharacterScoreUiForSolo.ExchangeData m_SecondExchangeData = default(CharacterScoreUiForSolo.ExchangeData);

	private List<CharacterScoreUiForSoloItemLastStand> m_SelfBackupGoList = new List<CharacterScoreUiForSoloItemLastStand>();

	private List<CharacterScoreUiForSoloItemLastStand> m_NonSelfBackupGoList = new List<CharacterScoreUiForSoloItemLastStand>();

	private Queue<FadeInOutData> m_FirstFadeInOutQueue = new Queue<FadeInOutData>();

	private Queue<FadeInOutData> m_SecondFadeInOutQueue = new Queue<FadeInOutData>();

	private FadingData m_FirstFadingData = new FadingData();

	private FadingData m_SecondFadingData = new FadingData();

	private MainController m_FirstMainController = null;

	private MainController m_SecondMainController = null;

	private bool m_IsFirstSelf = false;

	private bool m_IsSecondSelf = false;

	private CharacterScoreUiForSolo.ItemsType m_ItemsType = CharacterScoreUiForSolo.ItemsType.SelfOther;

	private CharacterScoreUiForSoloItemLastStand firstCharacterScoreUiForSoloItem
	{
		get
		{
			return m_FirstCharacterScoreUiForSoloItem;
		}
		set
		{
			if (m_FirstCharacterScoreUiForSoloItem != value)
			{
				m_FirstCharacterScoreUiForSoloItem = value;
				Debug.LogFormat("[CharacterScoreUIForSolo] new firstCharacterScoreUIForSoloItem:{0}", m_FirstCharacterScoreUiForSoloItem);
			}
		}
	}

	private CharacterScoreUiForSoloItemLastStand secondCharacterScoreUiForSoloItem
	{
		get
		{
			return m_SecondCharacterScoreUiForSoloItem;
		}
		set
		{
			if (m_SecondCharacterScoreUiForSoloItem != value)
			{
				m_SecondCharacterScoreUiForSoloItem = value;
				Debug.LogFormat("[CharacterScoreUIForSolo] new secondCharacterScoreUIForSoloItem:{0}", m_SecondCharacterScoreUiForSoloItem);
			}
		}
	}

	private Vector2 nonSelfScoreAnimationOriPosition { get; set; }

	private Vector2 nonSelfScoreAnimationDesPosition { get; set; }

	private Vector2 nonSelfScoreAnimationPositionOffset { get; set; }

	private MainController firstMainController
	{
		get
		{
			return m_FirstMainController;
		}
		set
		{
			if (m_FirstMainController != value)
			{
				m_FirstMainController = value;
				Debug.LogFormat("[CharacterScoreUIForSolo] new firstMainController:{0}", m_FirstMainController);
			}
		}
	}

	private MainController secondMainController
	{
		get
		{
			return m_SecondMainController;
		}
		set
		{
			if (m_SecondMainController != value)
			{
				m_SecondMainController = value;
				Debug.LogFormat("[CharacterScoreUIForSolo] new secondMainController:{0}", m_SecondMainController);
			}
		}
	}

	private bool isFirstSelf
	{
		get
		{
			return m_IsFirstSelf;
		}
		set
		{
			if (m_IsFirstSelf != value)
			{
				m_IsFirstSelf = value;
				Debug.LogFormat("[CharacterScoreUIForSolo] new isFirstSelf:{0}", m_IsFirstSelf);
			}
		}
	}

	private bool isSecondSelf
	{
		get
		{
			return m_IsSecondSelf;
		}
		set
		{
			if (m_IsSecondSelf != value)
			{
				m_IsSecondSelf = value;
				Debug.LogFormat("[CharacterScoreUIForSolo] new isSecondSelf:{0}", m_IsSecondSelf);
			}
		}
	}

	private CharacterScoreUiForSolo.ItemsType itemType
	{
		get
		{
			return m_ItemsType;
		}
		set
		{
			if (m_ItemsType != value)
			{
				m_ItemsType = value;
				Debug.LogFormat("[CharacterScoreUIForSolo] new itemType:{0}", m_ItemsType);
			}
		}
	}

	private void Awake()
	{
		GetExchangeDate(ref m_SelfFirstExchangeData, selfTemplate);
		GetExchangeDate(ref m_SecondExchangeData, nonSelfTemplate);
		GenerateNonSelfFirstExchangeData();
		nonSelfScoreAnimationOriPosition = nonSelfTemplate.tempScoreRectTransform.anchoredPosition;
		nonSelfScoreAnimationDesPosition = nonSelfTemplate.characterScoreRectTransform.anchoredPosition;
		nonSelfScoreAnimationPositionOffset = nonSelfScoreAnimationDesPosition - nonSelfScoreAnimationOriPosition;
		AddBackupGoList(isSelf: true, selfTemplate);
		AddBackupGoList(isSelf: false, nonSelfTemplate);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private void OnEnable()
	{
		UpdateStates();
		firstCharacterScoreUiForSoloItem = GetBackupGo(isFirstSelf, isFirst: true);
		secondCharacterScoreUiForSoloItem = GetBackupGo(isSecondSelf, isFirst: false);
		if (firstMainController != null)
		{
			firstCharacterScoreUiForSoloItem.mainController = firstMainController;
			if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
			{
				firstCharacterScoreUiForSoloItem.SetRank(SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(firstMainController.teamIndex));
				int teamScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(firstMainController.teamIndex);
				firstCharacterScoreUiForSoloItem.SetScoreState(teamScore);
			}
		}
		if (secondMainController != null)
		{
			secondCharacterScoreUiForSoloItem.mainController = secondMainController;
			if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
			{
				secondCharacterScoreUiForSoloItem.SetRank(SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(secondMainController.teamIndex));
				int teamScore2 = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(secondMainController.teamIndex);
				secondCharacterScoreUiForSoloItem.SetScoreState(teamScore2);
			}
		}
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScoreResortedCallbacks(this);
		}
	}

	private void Update()
	{
		firstCharacterScoreUiForSoloItem.UpdateLogic();
		secondCharacterScoreUiForSoloItem.UpdateLogic();
		if (m_MarkExchangeItem)
		{
			m_MarkExchangeItem = false;
			firstCharacterScoreUiForSoloItem.SetStateByData(m_SecondExchangeData);
			secondCharacterScoreUiForSoloItem.SetStateByData(secondCharacterScoreUiForSoloItem.isSelf ? m_SelfFirstExchangeData : m_NonSelfFirstExchangeData);
			CharacterScoreUiForSoloItemLastStand characterScoreUiForSoloItemLastStand = firstCharacterScoreUiForSoloItem;
			firstCharacterScoreUiForSoloItem = secondCharacterScoreUiForSoloItem;
			secondCharacterScoreUiForSoloItem = characterScoreUiForSoloItemLastStand;
			firstCharacterScoreUiForSoloItem.characterNameText.ForceDirty();
			secondCharacterScoreUiForSoloItem.characterNameText.ForceDirty();
		}
		if (m_FirstFadeInOutQueue.Count > 0 && !m_FirstFadingData.isFading)
		{
			FadeInOutData fadeInOutData = m_FirstFadeInOutQueue.Dequeue();
			CharacterScoreUiForSoloItemLastStand backupGo = GetBackupGo(fadeInOutData.isSelf, isFirst: true);
			backupGo.mainController = fadeInOutData.mainController;
			backupGo.SetRank(SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(fadeInOutData.mainController.teamIndex));
			int teamScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(fadeInOutData.mainController.teamIndex);
			backupGo.SetScoreState(teamScore);
			m_FirstFadingData.isFading = true;
			m_FirstFadingData.fadeInCanvasGroup = backupGo.canvasGroup;
			m_FirstFadingData.fadeOutCanvasGroup = firstCharacterScoreUiForSoloItem.canvasGroup;
			Debug.LogFormat("[CharacterScoreUIForSolo] fi fadeIn:{0}", m_FirstFadingData.fadeInCanvasGroup.gameObject.name);
			Debug.LogFormat("[CharacterScoreUIForSolo] fi fadeOut:{0}", m_FirstFadingData.fadeOutCanvasGroup.gameObject.name);
			firstCharacterScoreUiForSoloItem = backupGo;
		}
		if (m_SecondFadeInOutQueue.Count > 0 && !m_SecondFadingData.isFading)
		{
			FadeInOutData fadeInOutData2 = m_SecondFadeInOutQueue.Dequeue();
			CharacterScoreUiForSoloItemLastStand backupGo2 = GetBackupGo(fadeInOutData2.isSelf, isFirst: false);
			backupGo2.mainController = fadeInOutData2.mainController;
			backupGo2.SetRank(SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(fadeInOutData2.mainController.teamIndex));
			int teamScore2 = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(fadeInOutData2.mainController.teamIndex);
			backupGo2.SetScoreState(teamScore2);
			m_SecondFadingData.isFading = true;
			m_SecondFadingData.fadeInCanvasGroup = backupGo2.canvasGroup;
			m_SecondFadingData.fadeOutCanvasGroup = secondCharacterScoreUiForSoloItem.canvasGroup;
			Debug.LogFormat("[CharacterScoreUIForSolo] se fadeIn:{0}", m_SecondFadingData.fadeInCanvasGroup.gameObject.name);
			Debug.LogFormat("[CharacterScoreUIForSolo] se fadeOut:{0}", m_SecondFadingData.fadeOutCanvasGroup.gameObject.name);
			secondCharacterScoreUiForSoloItem = backupGo2;
		}
		if (m_FirstFadingData.isFading)
		{
			m_FirstFadingData.fadeInCanvasGroup.alpha = 1f;
			m_FirstFadingData.fadeOutCanvasGroup.alpha = 0f;
			m_FirstFadingData.isFading = false;
			CharacterScoreUiForSoloItemLastStand component = m_FirstFadingData.fadeOutCanvasGroup.GetComponent<CharacterScoreUiForSoloItemLastStand>();
			AddBackupGoList(component.isSelf, component);
			Debug.LogFormat("[CharacterScoreUIForSolo] first fadeInOut done");
		}
		if (m_SecondFadingData.isFading)
		{
			m_SecondFadingData.fadeInCanvasGroup.alpha = 1f;
			m_SecondFadingData.fadeOutCanvasGroup.alpha = 0f;
			m_SecondFadingData.isFading = false;
			CharacterScoreUiForSoloItemLastStand component2 = m_SecondFadingData.fadeOutCanvasGroup.GetComponent<CharacterScoreUiForSoloItemLastStand>();
			AddBackupGoList(component2.isSelf, component2);
			Debug.LogFormat("[CharacterScoreUIForSolo] second fadeInOut done");
		}
		if (m_ReadyToUpdateState)
		{
			m_ReadyToUpdateStateTime += Time.unscaledDeltaTime;
			if (m_ReadyToUpdateStateTime >= updateStatesDelay && m_ReadyToUpdateStateLastTime < updateStatesDelay)
			{
				m_ReadyToUpdateState = false;
				if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
				{
					m_UpdateItem = true;
				}
			}
			m_ReadyToUpdateStateLastTime = m_ReadyToUpdateStateTime;
		}
		if (m_UpdateItem)
		{
			GetNewScoreData();
			firstCharacterScoreUiForSoloItem.GetNewScoreData();
			secondCharacterScoreUiForSoloItem.GetNewScoreData();
			m_UpdateItem = false;
		}
	}

	private void OnDisable()
	{
		if (firstCharacterScoreUiForSoloItem != null)
		{
			AddBackupGoList(firstCharacterScoreUiForSoloItem.isSelf, firstCharacterScoreUiForSoloItem);
		}
		if (secondCharacterScoreUiForSoloItem != null)
		{
			AddBackupGoList(secondCharacterScoreUiForSoloItem.isSelf, secondCharacterScoreUiForSoloItem);
		}
	}

	private void OnDestroy()
	{
		firstCharacterScoreUiForSoloItem.DestroyLogic();
		secondCharacterScoreUiForSoloItem.DestroyLogic();
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	private void GenerateNonSelfFirstExchangeData()
	{
		m_NonSelfFirstExchangeData.rootPosition = m_SelfFirstExchangeData.rootPosition;
		m_NonSelfFirstExchangeData.rootSize = m_SelfFirstExchangeData.rootSize;
		m_NonSelfFirstExchangeData.backgroundShadowSize = m_SelfFirstExchangeData.backgroundShadowSize;
		m_NonSelfFirstExchangeData.fontBaseScale = m_SelfFirstExchangeData.fontBaseScale;
		m_NonSelfFirstExchangeData.portraitSize = m_SelfFirstExchangeData.portraitSize;
		m_NonSelfFirstExchangeData.portraitPosition = m_SelfFirstExchangeData.portraitPosition;
		m_NonSelfFirstExchangeData.namePosition = m_SelfFirstExchangeData.namePosition;
		m_NonSelfFirstExchangeData.cutOffLineSize = m_SelfFirstExchangeData.cutOffLineSize;
		m_NonSelfFirstExchangeData.backgroundSize = m_SelfFirstExchangeData.backgroundSize;
		m_NonSelfFirstExchangeData.circleSize = m_SelfFirstExchangeData.circleSize;
		m_NonSelfFirstExchangeData.starScale = m_SelfFirstExchangeData.starScale;
		m_NonSelfFirstExchangeData.nameSize = m_SelfFirstExchangeData.nameSize;
		m_NonSelfFirstExchangeData.goldAlpha = m_SecondExchangeData.goldAlpha;
		m_NonSelfFirstExchangeData.rankColor = m_SecondExchangeData.rankColor;
		m_NonSelfFirstExchangeData.nameColor = m_SecondExchangeData.nameColor;
		m_NonSelfFirstExchangeData.scoreColor = m_SecondExchangeData.scoreColor;
		m_NonSelfFirstExchangeData.cutOffLineColor = m_SecondExchangeData.cutOffLineColor;
		m_NonSelfFirstExchangeData.rankShadowColor = m_SecondExchangeData.rankShadowColor;
		m_NonSelfFirstExchangeData.nameShadowColor = m_SecondExchangeData.nameShadowColor;
		m_NonSelfFirstExchangeData.scoreShadowColor = m_SecondExchangeData.scoreShadowColor;
		m_NonSelfFirstExchangeData.backgroundGoldColor = m_SecondExchangeData.backgroundGoldColor;
		m_NonSelfFirstExchangeData.circleColor = m_SecondExchangeData.circleColor;
		m_NonSelfFirstExchangeData.crownSprite = m_SecondExchangeData.crownSprite;
	}

	private static void GetExchangeDate(ref CharacterScoreUiForSolo.ExchangeData exchangeData, CharacterScoreUiForSoloItemLastStand characterScoreUiForSoloItem)
	{
		characterScoreUiForSoloItem.FillExchangeData(ref exchangeData);
	}

	private void UpdateStates()
	{
		MainController mainControllerOfRank = GetMainControllerOfRank(1);
		MainController mainControllerOfRank2 = GetMainControllerOfRank(2);
		isFirstSelf = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(mainControllerOfRank);
		isSecondSelf = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(mainControllerOfRank2);
		firstMainController = mainControllerOfRank;
		secondMainController = mainControllerOfRank2;
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
		{
			itemType = CharacterScoreUiForSolo.ItemsType.AllOther;
		}
		else if (isFirstSelf && isSecondSelf)
		{
			itemType = CharacterScoreUiForSolo.ItemsType.AllSelf;
		}
		else
		{
			itemType = CharacterScoreUiForSolo.ItemsType.SelfOther;
		}
		if (itemType != 0 || isFirstSelf)
		{
			return;
		}
		Dictionary<int, MainController> dictionary = new Dictionary<int, MainController>();
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[i];
			dictionary.Add(mainController.teamIndex, mainController);
		}
		for (int j = 0; j < SingletonMonoBehaviour<TeamScoreManager>.singleton.sortedScoreData.Count; j++)
		{
			ScoreData scoreData = SingletonMonoBehaviour<TeamScoreManager>.singleton.sortedScoreData[j];
			if (dictionary.ContainsKey(scoreData.teamIndex))
			{
				secondMainController = dictionary[scoreData.teamIndex];
				isSecondSelf = true;
				break;
			}
		}
	}

	private void AddBackupGoList(bool isSelf, CharacterScoreUiForSoloItemLastStand characterScoreUiForSoloItem)
	{
		Debug.LogFormat("[CharacterScoreUIForSolo] AddBackupGoList isSelf:{0}, characterScoreUiForSoloItem:{1}", isSelf, characterScoreUiForSoloItem);
		characterScoreUiForSoloItem.ResetValue();
		if (isSelf)
		{
			m_SelfBackupGoList.Add(characterScoreUiForSoloItem);
		}
		else
		{
			m_NonSelfBackupGoList.Add(characterScoreUiForSoloItem);
		}
	}

	private CharacterScoreUiForSoloItemLastStand GetBackupGo(bool isSelf, bool isFirst)
	{
		Debug.LogFormat("[CharacterScoreUIForSolo] GetBackupGo isSelf:{0}, isFirst:{1}", isSelf, isFirst);
		CharacterScoreUiForSoloItemLastStand characterScoreUiForSoloItemLastStand = null;
		List<CharacterScoreUiForSoloItemLastStand> list = null;
		GameObject gameObject = null;
		if (isSelf)
		{
			list = m_SelfBackupGoList;
			gameObject = selfTemplate.gameObject;
		}
		else
		{
			list = m_NonSelfBackupGoList;
			gameObject = nonSelfTemplate.gameObject;
		}
		if (list.Count > 0)
		{
			characterScoreUiForSoloItemLastStand = list[0];
			list.RemoveAt(0);
			Debug.LogFormat("[CharacterScoreUIForSolo] GetBackupGo in list:{0}", characterScoreUiForSoloItemLastStand);
		}
		else
		{
			GameObject gameObject2 = Object.Instantiate(gameObject, base.transform);
			characterScoreUiForSoloItemLastStand = gameObject2.GetComponent<CharacterScoreUiForSoloItemLastStand>();
			Debug.LogFormat("[CharacterScoreUIForSolo] GetBackupGo new:{0}", characterScoreUiForSoloItemLastStand);
		}
		characterScoreUiForSoloItemLastStand.canvasGroup.alpha = 1f;
		if (isFirst)
		{
			InitItemByState(characterScoreUiForSoloItemLastStand, isSelf ? m_SelfFirstExchangeData : m_NonSelfFirstExchangeData);
			characterScoreUiForSoloItemLastStand.fontBaseScale = 0.5f;
		}
		else
		{
			InitItemByState(characterScoreUiForSoloItemLastStand, m_SecondExchangeData);
			characterScoreUiForSoloItemLastStand.fontBaseScale = 0.4f;
		}
		return characterScoreUiForSoloItemLastStand;
	}

	private static void InitItemByState(CharacterScoreUiForSoloItemLastStand characterScoreUiForSoloItem, CharacterScoreUiForSolo.ExchangeData exchangeData)
	{
		characterScoreUiForSoloItem.SetStateByData(exchangeData);
	}

	private void GetNewScoreData()
	{
		UpdateStates();
		int rank = 1;
		if (firstMainController != null)
		{
			rank = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(firstMainController.teamIndex);
		}
		int rank2 = 2;
		if (secondMainController != null)
		{
			rank2 = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(secondMainController.teamIndex);
		}
		if (firstMainController == secondCharacterScoreUiForSoloItem.mainController && secondMainController == firstCharacterScoreUiForSoloItem.mainController)
		{
			firstCharacterScoreUiForSoloItem.SetRank(rank2);
			secondCharacterScoreUiForSoloItem.SetRank(rank);
			firstCharacterScoreUiForSoloItem.fontBaseScale = 0.4f;
			secondCharacterScoreUiForSoloItem.fontBaseScale = 0.5f;
			m_MarkExchangeItem = true;
			return;
		}
		if (firstCharacterScoreUiForSoloItem.mainController != firstMainController)
		{
			FadeInOutData fadeInOutData = new FadeInOutData
			{
				isSelf = isFirstSelf,
				mainController = firstMainController
			};
			m_FirstFadeInOutQueue.Enqueue(fadeInOutData);
			Debug.LogFormat("[CharacterScoreUIForSolo] first enqueue fadeInOutData:{0}", fadeInOutData);
		}
		else
		{
			firstCharacterScoreUiForSoloItem.SetRank(rank);
		}
		if (secondCharacterScoreUiForSoloItem.mainController != secondMainController)
		{
			FadeInOutData fadeInOutData2 = new FadeInOutData
			{
				isSelf = isSecondSelf,
				mainController = secondMainController
			};
			m_SecondFadeInOutQueue.Enqueue(fadeInOutData2);
			Debug.LogFormat("[CharacterScoreUIForSolo] second enqueue fadeInOutData:{0}", fadeInOutData2);
		}
		else
		{
			secondCharacterScoreUiForSoloItem.SetRank(rank2);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.RoundBaseSolo && roundState == GameStateManager.RoundState.Ending && SingletonMonoBehaviour<CharacterListManager>.singleton != null && SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
		{
			m_ReadyToUpdateState = true;
			m_ReadyToUpdateStateTime = 0f;
			m_ReadyToUpdateStateLastTime = 0f;
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}

	void TeamScoreManager.ITeamScoreResortedCallbacks.OnTeamScoreResortedCallback()
	{
		m_UpdateItem = true;
	}

	private static MainController GetMainControllerOfRank(int rank)
	{
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null && SingletonMonoBehaviour<TeamScoreManager>.singleton.sortedScoreData.Count >= rank)
		{
			int teamIndex = SingletonMonoBehaviour<TeamScoreManager>.singleton.sortedScoreData[rank - 1].teamIndex;
			if (teamIndex != 0)
			{
				GamerInfo gamerInfoByTeamIndex = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoByTeamIndex(teamIndex);
				if (gamerInfoByTeamIndex != null)
				{
					return SingletonMonoBehaviour<CharacterListManager>.singleton.GetMainController(gamerInfoByTeamIndex);
				}
			}
		}
		return null;
	}
}
