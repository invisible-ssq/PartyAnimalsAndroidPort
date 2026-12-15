using System.Collections.Generic;
using System.Text;
using Character;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using UnityEngine;

namespace Ui;

public class CharacterScoreUiForSolo : MonoBehaviour, TeamScoreManager.ITeamScoreResortedCallbacks
{
	public enum ItemsType
	{
		SelfOther,
		AllSelf,
		AllOther
	}

	public struct ExchangeData
	{
		public Vector2 rootPosition;

		public Vector2 rootSize;

		public Vector2 backgroundShadowSize;

		public float fontBaseScale;

		public Vector2 portraitSize;

		public Vector2 portraitPosition;

		public Vector2 namePosition;

		public Vector2 cutOffLineSize;

		public Vector2 backgroundSize;

		public float goldAlpha;

		public Color rankColor;

		public Color nameColor;

		public Color scoreColor;

		public Color cutOffLineColor;

		public Color rankShadowColor;

		public Color nameShadowColor;

		public Color scoreShadowColor;

		public Color backgroundGoldColor;

		public Color circleColor;

		public Vector3 circleSize;

		public Sprite crownSprite;

		public Vector3 starScale;

		public Vector2 nameSize;
	}

	public class FadeInOutData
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

	public class FadingData
	{
		public bool isFading;

		public float currentTime;

		public CanvasGroup fadeInCanvasGroup;

		public CanvasGroup fadeOutCanvasGroup;
	}

	public CharacterScoreUiForSoloItem selfTemplate;

	public CharacterScoreUiForSoloItem nonSelfTemplate;

	private CharacterScoreUiForSoloItem m_FirstCharacterScoreUiForSoloItem;

	private CharacterScoreUiForSoloItem m_SecondCharacterScoreUiForSoloItem;

	public Color selfBackgroundHighlightColor = Color.yellow;

	[Header("Self Score Animation")]
	public float selfScoreAnimationDuration = 5f;

	public float scoreTextChangeTime = 2f;

	[Header("Non Self Score Animation")]
	public float nonSelfScoreAnimationDuration = 0.8f;

	public Ease nonSelfScoreAnimationEase = Ease.InOutQuad;

	[Header("Exchange Animation")]
	public float exchangeAnimationDuration = 0.5f;

	public Ease exchangeEase = Ease.InOutQuad;

	[Header("Fade In Out Animation")]
	public float fadeAnimationDuration = 0.5f;

	public Ease fadeEase = Ease.InOutQuad;

	private bool m_MarkExchangeItem = false;

	private bool m_ExchangeAnimationRuning = false;

	private float m_ExchangeAnimationTime = 0f;

	private ExchangeData m_SelfFirstExchangeData = default(ExchangeData);

	private ExchangeData m_NonSelfFirstExchangeData = default(ExchangeData);

	private ExchangeData m_SecondExchangeData = default(ExchangeData);

	private List<CharacterScoreUiForSoloItem> m_SelfBackupGoList = new List<CharacterScoreUiForSoloItem>();

	private List<CharacterScoreUiForSoloItem> m_NonSelfBackupGoList = new List<CharacterScoreUiForSoloItem>();

	private Queue<FadeInOutData> m_FirstFadeInOutQueue = new Queue<FadeInOutData>();

	private Queue<FadeInOutData> m_SecondFadeInOutQueue = new Queue<FadeInOutData>();

	private FadingData m_FirstFadingData = new FadingData();

	private FadingData m_SecondFadingData = new FadingData();

	private MainController m_FirstMainController = null;

	private MainController m_SecondMainController = null;

	private bool m_IsFirstSelf = false;

	private bool m_IsSecondSelf = false;

	private ItemsType m_ItemsType = ItemsType.SelfOther;

	public CharacterScoreUiForSoloItem firstCharacterScoreUiForSoloItem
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

	public CharacterScoreUiForSoloItem secondCharacterScoreUiForSoloItem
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

	public Vector2 nonSelfScoreAnimationOriPosition { get; set; }

	public Vector2 nonSelfScoreAnimationDesPosition { get; set; }

	public Vector2 nonSelfScoreAnimationPositionOffset { get; set; }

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

	public bool isFirstSelf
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

	public bool isSecondSelf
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

	public ItemsType itemType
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
				firstCharacterScoreUiForSoloItem.rankText.text = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(firstMainController.teamIndex).ToString();
				int teamScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(firstMainController.teamIndex);
				firstCharacterScoreUiForSoloItem.SetScoreState(teamScore);
			}
		}
		if (secondMainController != null)
		{
			secondCharacterScoreUiForSoloItem.mainController = secondMainController;
			if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
			{
				secondCharacterScoreUiForSoloItem.rankText.text = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(secondMainController.teamIndex).ToString();
				int teamScore2 = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(secondMainController.teamIndex);
				secondCharacterScoreUiForSoloItem.SetScoreState(teamScore2);
			}
		}
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScoreResortedCallbacks(this);
		}
	}

	private void Start()
	{
		if (firstCharacterScoreUiForSoloItem != null)
		{
			firstCharacterScoreUiForSoloItem.StartLogic();
		}
		if (secondCharacterScoreUiForSoloItem != null)
		{
			secondCharacterScoreUiForSoloItem.StartLogic();
		}
	}

	private void Update()
	{
		firstCharacterScoreUiForSoloItem.UpdateLogic();
		secondCharacterScoreUiForSoloItem.UpdateLogic();
		if (m_MarkExchangeItem)
		{
			m_MarkExchangeItem = false;
			m_ExchangeAnimationRuning = true;
			m_ExchangeAnimationTime = 0f;
		}
		if (m_ExchangeAnimationRuning)
		{
			m_ExchangeAnimationTime += Time.unscaledDeltaTime;
			if (m_ExchangeAnimationTime <= exchangeAnimationDuration)
			{
				float curveValue = EaseManager.Evaluate(exchangeEase, null, m_ExchangeAnimationTime, exchangeAnimationDuration, 0f, 0f);
				if (firstCharacterScoreUiForSoloItem.isSelf)
				{
					MoveItem(firstCharacterScoreUiForSoloItem, m_SelfFirstExchangeData, m_SecondExchangeData, curveValue);
				}
				else
				{
					MoveItem(firstCharacterScoreUiForSoloItem, m_NonSelfFirstExchangeData, m_SecondExchangeData, curveValue);
				}
				if (secondCharacterScoreUiForSoloItem.isSelf)
				{
					MoveItem(secondCharacterScoreUiForSoloItem, m_SecondExchangeData, m_SelfFirstExchangeData, curveValue);
				}
				else
				{
					MoveItem(secondCharacterScoreUiForSoloItem, m_SecondExchangeData, m_NonSelfFirstExchangeData, curveValue);
				}
			}
			else
			{
				m_ExchangeAnimationRuning = false;
				m_ExchangeAnimationTime = 0f;
				CharacterScoreUiForSoloItem characterScoreUiForSoloItem = firstCharacterScoreUiForSoloItem;
				firstCharacterScoreUiForSoloItem = secondCharacterScoreUiForSoloItem;
				secondCharacterScoreUiForSoloItem = characterScoreUiForSoloItem;
				firstCharacterScoreUiForSoloItem.characterNameText.ForceDirty();
				secondCharacterScoreUiForSoloItem.characterNameText.ForceDirty();
			}
		}
		if (m_FirstFadeInOutQueue.Count > 0 && !m_FirstFadingData.isFading)
		{
			FadeInOutData fadeInOutData = m_FirstFadeInOutQueue.Dequeue();
			CharacterScoreUiForSoloItem backupGo = GetBackupGo(fadeInOutData.isSelf, isFirst: true);
			backupGo.mainController = fadeInOutData.mainController;
			backupGo.rankText.text = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(fadeInOutData.mainController.teamIndex).ToString();
			int teamScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(fadeInOutData.mainController.teamIndex);
			backupGo.SetScoreState(teamScore);
			m_FirstFadingData.isFading = true;
			m_FirstFadingData.currentTime = 0f;
			m_FirstFadingData.fadeInCanvasGroup = backupGo.canvasGroup;
			m_FirstFadingData.fadeOutCanvasGroup = firstCharacterScoreUiForSoloItem.canvasGroup;
			Debug.LogFormat("[CharacterScoreUIForSolo] fi fadeIn:{0}", m_FirstFadingData.fadeInCanvasGroup.gameObject.name);
			Debug.LogFormat("[CharacterScoreUIForSolo] fi fadeOut:{0}", m_FirstFadingData.fadeOutCanvasGroup.gameObject.name);
			firstCharacterScoreUiForSoloItem = backupGo;
		}
		if (m_SecondFadeInOutQueue.Count > 0 && !m_SecondFadingData.isFading)
		{
			FadeInOutData fadeInOutData2 = m_SecondFadeInOutQueue.Dequeue();
			CharacterScoreUiForSoloItem backupGo2 = GetBackupGo(fadeInOutData2.isSelf, isFirst: false);
			backupGo2.mainController = fadeInOutData2.mainController;
			backupGo2.rankText.text = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(fadeInOutData2.mainController.teamIndex).ToString();
			int teamScore2 = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(fadeInOutData2.mainController.teamIndex);
			backupGo2.SetScoreState(teamScore2);
			m_SecondFadingData.isFading = true;
			m_SecondFadingData.currentTime = 0f;
			m_SecondFadingData.fadeInCanvasGroup = backupGo2.canvasGroup;
			m_SecondFadingData.fadeOutCanvasGroup = secondCharacterScoreUiForSoloItem.canvasGroup;
			Debug.LogFormat("[CharacterScoreUIForSolo] se fadeIn:{0}", m_SecondFadingData.fadeInCanvasGroup.gameObject.name);
			Debug.LogFormat("[CharacterScoreUIForSolo] se fadeOut:{0}", m_SecondFadingData.fadeOutCanvasGroup.gameObject.name);
			secondCharacterScoreUiForSoloItem = backupGo2;
		}
		if (m_FirstFadingData.isFading)
		{
			m_FirstFadingData.currentTime += Time.unscaledDeltaTime;
			if (m_FirstFadingData.currentTime <= fadeAnimationDuration)
			{
				float num = EaseManager.Evaluate(fadeEase, null, m_FirstFadingData.currentTime, fadeAnimationDuration, 0f, 0f);
				m_FirstFadingData.fadeInCanvasGroup.alpha = num;
				m_FirstFadingData.fadeOutCanvasGroup.alpha = 1f - num;
			}
			else
			{
				m_FirstFadingData.isFading = false;
				CharacterScoreUiForSoloItem component = m_FirstFadingData.fadeOutCanvasGroup.GetComponent<CharacterScoreUiForSoloItem>();
				AddBackupGoList(component.isSelf, component);
				Debug.LogFormat("[CharacterScoreUIForSolo] first fadeInOut done");
			}
		}
		if (m_SecondFadingData.isFading)
		{
			m_SecondFadingData.currentTime += Time.unscaledDeltaTime;
			if (m_SecondFadingData.currentTime <= fadeAnimationDuration)
			{
				float num2 = EaseManager.Evaluate(fadeEase, null, m_SecondFadingData.currentTime, fadeAnimationDuration, 0f, 0f);
				m_SecondFadingData.fadeInCanvasGroup.alpha = num2;
				m_SecondFadingData.fadeOutCanvasGroup.alpha = 1f - num2;
			}
			else
			{
				m_SecondFadingData.isFading = false;
				CharacterScoreUiForSoloItem component2 = m_SecondFadingData.fadeOutCanvasGroup.GetComponent<CharacterScoreUiForSoloItem>();
				AddBackupGoList(component2.isSelf, component2);
				Debug.LogFormat("[CharacterScoreUIForSolo] second fadeInOut done");
			}
		}
	}

	private void OnDisable()
	{
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.RemoveTeamScoreResortedCallbacks(this);
		}
		if (firstCharacterScoreUiForSoloItem != null)
		{
			AddBackupGoList(firstCharacterScoreUiForSoloItem.isSelf, firstCharacterScoreUiForSoloItem);
		}
		if (secondCharacterScoreUiForSoloItem != null)
		{
			AddBackupGoList(secondCharacterScoreUiForSoloItem.isSelf, secondCharacterScoreUiForSoloItem);
		}
	}

	private void MoveItem(CharacterScoreUiForSoloItem characterScoreUiForSoloItem, ExchangeData oriExchangeData, ExchangeData desExchangeData, float curveValue)
	{
		characterScoreUiForSoloItem.TweenPos(oriExchangeData, desExchangeData, curveValue);
	}

	private void OnDestroy()
	{
		firstCharacterScoreUiForSoloItem.DestroyLogic();
		secondCharacterScoreUiForSoloItem.DestroyLogic();
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.RemoveTeamScoreResortedCallbacks(this);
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

	private void GetExchangeDate(ref ExchangeData exchangeData, CharacterScoreUiForSoloItem characterScoreUiForSoloItem)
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
			itemType = ItemsType.AllOther;
		}
		else if (isFirstSelf && isSecondSelf)
		{
			itemType = ItemsType.AllSelf;
		}
		else
		{
			itemType = ItemsType.SelfOther;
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

	private void AddBackupGoList(bool isSelf, CharacterScoreUiForSoloItem characterScoreUiForSoloItem)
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

	private CharacterScoreUiForSoloItem GetBackupGo(bool isSelf, bool isFirst)
	{
		Debug.LogFormat("[CharacterScoreUIForSolo] GetBackupGo isSelf:{0}, isFirst:{1}", isSelf, isFirst);
		CharacterScoreUiForSoloItem characterScoreUiForSoloItem = null;
		List<CharacterScoreUiForSoloItem> list = null;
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
			characterScoreUiForSoloItem = list[0];
			list.RemoveAt(0);
			Debug.LogFormat("[CharacterScoreUIForSolo] GetBackupGo in list:{0}", characterScoreUiForSoloItem);
		}
		else
		{
			GameObject gameObject2 = Object.Instantiate(gameObject, base.transform);
			characterScoreUiForSoloItem = gameObject2.GetComponent<CharacterScoreUiForSoloItem>();
			characterScoreUiForSoloItem.StartLogic();
			Debug.LogFormat("[CharacterScoreUIForSolo] GetBackupGo new:{0}", characterScoreUiForSoloItem);
		}
		characterScoreUiForSoloItem.canvasGroup.alpha = 1f;
		if (isFirst)
		{
			if (isSelf)
			{
				InitItemByState(characterScoreUiForSoloItem, m_SelfFirstExchangeData);
			}
			else
			{
				InitItemByState(characterScoreUiForSoloItem, m_NonSelfFirstExchangeData);
			}
			characterScoreUiForSoloItem.fontBaseScale = 0.5f;
		}
		else
		{
			InitItemByState(characterScoreUiForSoloItem, m_SecondExchangeData);
			characterScoreUiForSoloItem.fontBaseScale = 0.4f;
		}
		return characterScoreUiForSoloItem;
	}

	private void InitItemByState(CharacterScoreUiForSoloItem characterScoreUiForSoloItem, ExchangeData exchangeData)
	{
		characterScoreUiForSoloItem.SetStateByData(exchangeData);
	}

	void TeamScoreManager.ITeamScoreResortedCallbacks.OnTeamScoreResortedCallback()
	{
		UpdateStates();
		int num = 1;
		if (firstMainController != null)
		{
			num = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(firstMainController.teamIndex);
		}
		int num2 = 2;
		if (secondMainController != null)
		{
			num2 = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(secondMainController.teamIndex);
		}
		if (firstMainController == secondCharacterScoreUiForSoloItem.mainController && secondMainController == firstCharacterScoreUiForSoloItem.mainController)
		{
			firstCharacterScoreUiForSoloItem.rankText.text = num2.ToString();
			secondCharacterScoreUiForSoloItem.rankText.text = num.ToString();
			firstCharacterScoreUiForSoloItem.fontBaseScale = 0.4f;
			secondCharacterScoreUiForSoloItem.fontBaseScale = 0.5f;
			m_MarkExchangeItem = true;
			return;
		}
		if (firstCharacterScoreUiForSoloItem.mainController != firstMainController)
		{
			FadeInOutData fadeInOutData = new FadeInOutData();
			fadeInOutData.isSelf = isFirstSelf;
			fadeInOutData.mainController = firstMainController;
			m_FirstFadeInOutQueue.Enqueue(fadeInOutData);
			Debug.LogFormat("[CharacterScoreUIForSolo] first enqueue fadeInOutData:{0}", fadeInOutData);
		}
		else
		{
			firstCharacterScoreUiForSoloItem.rankText.text = num.ToString();
		}
		if (secondCharacterScoreUiForSoloItem.mainController != secondMainController)
		{
			FadeInOutData fadeInOutData2 = new FadeInOutData();
			fadeInOutData2.isSelf = isSecondSelf;
			fadeInOutData2.mainController = secondMainController;
			m_SecondFadeInOutQueue.Enqueue(fadeInOutData2);
			Debug.LogFormat("[CharacterScoreUIForSolo] second enqueue fadeInOutData:{0}", fadeInOutData2);
		}
		else
		{
			secondCharacterScoreUiForSoloItem.rankText.text = num2.ToString();
		}
	}

	private MainController GetMainControllerOfRank(int rank)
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
