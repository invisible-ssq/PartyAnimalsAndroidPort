using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using ConfigData;
using DG.Tweening;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class SetModeAndMapsRoot : WindowUiBase
{
	public enum UiPurposeType
	{
		Unknown,
		Create,
		Set
	}

	public delegate void ConfigResultDelegate(GameMapConfigData gameMapConfigData);

	public RectTransform rootRectTransform;

	public float extraSizeHeight = 400f;

	[Header("Ui size")]
	public float rootWidth = 2340f;

	public float topHeight = 280f;

	public float bottomHeight = 280f;

	[Header("Animation time")]
	public float tweenTime = 0.5f;

	public AnimationCurve animationCurve;

	[Header("Top")]
	public CanvasGroup topForMode;

	public CanvasGroup topForMaps;

	public SpriteButton closeButton;

	[Header("Middle")]
	public RectTransform middleBackground;

	public RectTransform itemRootForModeMask;

	public RectTransform itemRootForMode;

	public RectTransform itemRootForMapsMask;

	public RectTransform itemRootForMapsParent;

	public RectTransform itemRootForMaps;

	public float middleHeightForMode = 320f;

	public float middleHeightForMaps = 1120f;

	[Header("Bottom")]
	public Color bottomColorForMode;

	public Color bottomColorForMaps;

	public Image bottomBackground;

	public CanvasGroup bottomButtonRoot;

	public Localize createApplyLocalize;

	[Header("Mode background")]
	public Sprite deathMatchBgSprite;

	public Sprite deathMatchSprite;

	public Sprite roundBaseBgSprite;

	public Sprite roundBaseSprite;

	public Sprite captureTheFlagBgSprite;

	public Sprite captureTheFlagSprite;

	public Sprite randomSprite;

	[Header("Maps item")]
	public SpriteButton applyButton;

	public SpriteButton cancelButton;

	public GameObject gameModeTextShadow;

	public GameObject gameModeText;

	public GameObject lastStandGameModeTextShadow;

	public GameObject lastStandGameModeText;

	public SoloTeamExchangeRoot soloTeamExchangeRoot;

	public SpriteButton changeModeButton;

	public SpriteButton selectAllMapButton;

	public SpriteButton selectNoneMapButton;

	public Localize selectMapNumLocalize;

	public float modeSlideTweenTime = 0.2f;

	private bool m_IsMode = true;

	private UiPurposeType m_UiPurposeType = UiPurposeType.Unknown;

	public List<MapData> m_AllSelectableScene = new List<MapData>();

	private ConfigResultDelegate m_ConfigResultDelegate;

	private GameMapConfigData m_GameMapConfigData = new GameMapConfigData();

	private Sequence m_Sequence;

	public bool isMode
	{
		get
		{
			return m_IsMode;
		}
		set
		{
			if (m_IsMode != value)
			{
				m_IsMode = value;
				Debug.LogFormat("[SetModeAndMapsRoot] isMode:{0}", m_IsMode);
			}
		}
	}

	public GlobalVariables.GameMode gameMode { get; set; }

	public UiPurposeType uiPurposeType
	{
		get
		{
			return m_UiPurposeType;
		}
		set
		{
			if (m_UiPurposeType != value)
			{
				m_UiPurposeType = value;
				if (m_UiPurposeType == UiPurposeType.Create)
				{
					createApplyLocalize.SetTerm("Button/Create");
				}
				else if (m_UiPurposeType == UiPurposeType.Set)
				{
					createApplyLocalize.SetTerm("Button/Apply");
				}
			}
		}
	}

	public bool isTeamMode { get; set; }

	public ReadOnlyCollection<MapData> allSelectableScene => m_AllSelectableScene.AsReadOnly();

	protected override void Awake()
	{
		base.Awake();
		SpriteButton spriteButton = closeButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnCloseButtonClicked));
		SpriteButton spriteButton2 = applyButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnApplyButtonClicked));
		SpriteButton spriteButton3 = cancelButton;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnCancelButtonClicked));
		SpriteButton spriteButton4 = changeModeButton;
		spriteButton4.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton4.onButtonClicked, new Action<bool>(OnChangeModeButtonClicked));
		SpriteButton spriteButton5 = selectAllMapButton;
		spriteButton5.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton5.onButtonClicked, new Action<bool>(OnSelectAllMapButtonClicked));
		SpriteButton spriteButton6 = selectNoneMapButton;
		spriteButton6.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton6.onButtonClicked, new Action<bool>(OnSelectNoneMapButtonClicked));
		itemRootForMapsMask.offsetMin = new Vector2(rootWidth, -1f * middleHeightForMode);
		soloTeamExchangeRoot.setModeAndMapsRoot = this;
		GenerateModeItem();
		UpdateSelectedMapNum();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_Sequence);
	}

	public void SetConfigResultCallback(ConfigResultDelegate configResultDelegate)
	{
		m_ConfigResultDelegate = configResultDelegate;
	}

	private void OnCloseButtonClicked(bool isSelected)
	{
		SingletonMonoBehaviour<RootCanvas>.singleton.DestroySetModeAndMapsRoot();
	}

	private void OnApplyButtonClicked(bool isSelected)
	{
		ConfigDone();
	}

	private void OnCancelButtonClicked(bool isSelected)
	{
		SingletonMonoBehaviour<RootCanvas>.singleton.DestroySetModeAndMapsRoot();
	}

	private void OnChangeModeButtonClicked(bool isSelected)
	{
		AnimateToMode();
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.IgnoreHoverSound(tweenTime);
		}
	}

	private void OnSelectAllMapButtonClicked(bool isSelected)
	{
		m_AllSelectableScene.Clear();
		for (int i = 0; i < itemRootForMaps.childCount; i++)
		{
			Transform child = itemRootForMaps.GetChild(i);
			GameMapItem component = child.GetComponent<GameMapItem>();
			m_AllSelectableScene.Add(component.mapData);
			component.SetSelected(selected: true);
		}
		UpdateSelectedMapNum();
		applyButton.TweenToDisabled(m_AllSelectableScene.Count == 0);
	}

	private void OnSelectNoneMapButtonClicked(bool isSelected)
	{
		m_AllSelectableScene.Clear();
		for (int i = 0; i < itemRootForMaps.childCount; i++)
		{
			Transform child = itemRootForMaps.GetChild(i);
			GameMapItem component = child.GetComponent<GameMapItem>();
			component.SetSelected(selected: false);
		}
		UpdateSelectedMapNum();
		applyButton.TweenToDisabled(m_AllSelectableScene.Count == 0);
	}

	public void ResetMapsItemIndex(bool isTeamMode, GlobalVariables.GameMode _gameMode)
	{
		for (int i = 0; i < itemRootForMaps.childCount; i++)
		{
			Transform child = itemRootForMaps.GetChild(i);
			GameMapItem component = child.GetComponent<GameMapItem>();
			string displayName = component.mapData.displayName;
			foreach (KeyValuePair<int, SelectableScene> item in SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllSelectableScene())
			{
				if (item.Value.isTeamMode == isTeamMode && item.Value.disPlayName == displayName && item.Value.gameMode == _gameMode.ToString())
				{
					component.mapData.mapIndex = item.Key;
					break;
				}
			}
		}
	}

	public bool AddOrRemoveMap(MapData mapData)
	{
		bool flag = false;
		for (int i = 0; i < m_AllSelectableScene.Count; i++)
		{
			if (m_AllSelectableScene[i] == mapData)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			m_AllSelectableScene.Remove(mapData);
		}
		else
		{
			m_AllSelectableScene.Add(mapData);
		}
		for (int j = 0; j < itemRootForMaps.childCount; j++)
		{
			Transform child = itemRootForMaps.GetChild(j);
			GameMapItem component = child.GetComponent<GameMapItem>();
			component.SetSelected(allSelectableScene.Contains(component.mapData));
		}
		applyButton.TweenToDisabled(m_AllSelectableScene.Count == 0);
		UpdateSelectedMapNum();
		return flag;
	}

	private void UpdateSelectedMapNum()
	{
		Debug.LogFormat("[SetModeAndMapsRoot] UpdateSelectedMapNum allSelectableScene.Count:{0}", allSelectableScene.Count);
		int count = allSelectableScene.Count;
		if (count <= 1)
		{
			selectMapNumLocalize.SetTerm("UI-Title/x Map Selected");
		}
		else
		{
			selectMapNumLocalize.SetTerm("UI-Title/x Maps Selected");
		}
		selectMapNumLocalize.TermPrefix = count.ToString();
		selectMapNumLocalize.OnLocalize(Force: true);
	}

	private void CreateModeItemUi(GlobalVariables.GameMode gameMode)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "GameModeTypeItem";
		createUiItemTask.parentTransform = itemRootForMode;
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		Color white = Color.white;
		GameModeTypeItem component = gameObject.GetComponent<GameModeTypeItem>();
		switch (gameMode)
		{
		case GlobalVariables.GameMode.DeathMatch:
			component.background.sprite = deathMatchBgSprite;
			component.backgroundMode.sprite = deathMatchSprite;
			component.modeLocalize.SetTerm("GameModes/FIGHT CLUB");
			white = new Color(0.75686276f, 0.22745098f, 0.11764706f, 1f);
			break;
		case GlobalVariables.GameMode.CaptureTheFlag:
			component.background.sprite = captureTheFlagBgSprite;
			component.backgroundMode.sprite = captureTheFlagSprite;
			component.modeLocalize.SetTerm("GameModes/SNATCH SQUAD");
			white = new Color(29f / 85f, 36f / 85f, 0.8901961f, 1f);
			break;
		case GlobalVariables.GameMode.RoundBase:
			component.background.sprite = roundBaseBgSprite;
			component.backgroundMode.sprite = roundBaseSprite;
			component.modeLocalize.SetTerm("GameModes/LAST STAND");
			white = new Color(0.5294118f, 0.34509805f, 0.20784314f, 1f);
			break;
		default:
			component.background.sprite = randomSprite;
			component.modeLocalize.SetTerm("GameModes/RANDOM");
			white = new Color(48f / 85f, 0.40392157f, 0.28627452f, 1f);
			break;
		}
		component.soloGraphic.gameObject.SetActive(gameMode == GlobalVariables.GameMode.RoundBase || gameMode == GlobalVariables.GameMode.DeathMatch);
		component.lineGraphic.gameObject.SetActive(gameMode == GlobalVariables.GameMode.DeathMatch);
		component.teamGraphic.gameObject.SetActive(gameMode == GlobalVariables.GameMode.CaptureTheFlag || gameMode == GlobalVariables.GameMode.DeathMatch);
		component.allModeGraphic.gameObject.SetActive(gameMode == GlobalVariables.GameMode.Random);
		component.soloGraphic.color = white;
		component.lineGraphic.color = new Color(white.r, white.g, white.b, 0.5f);
		component.teamGraphic.color = white;
		component.allModeGraphic.color = white;
		component.gameMode = gameMode;
		component.setModeAndMapsRoot = this;
	}

	private GameMapItem CreateMapsItemUi(MapData mapData)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "GameMapItem";
		createUiItemTask.parentTransform = itemRootForMaps;
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		GameMapItem component = gameObject.GetComponent<GameMapItem>();
		component.mapData = mapData;
		component.setModeAndMapsRoot = this;
		return component;
	}

	public void GameModeSetDone(GlobalVariables.GameMode _gameMode)
	{
		gameMode = _gameMode;
		if (_gameMode == GlobalVariables.GameMode.Random)
		{
			ConfigDone();
			return;
		}
		AnimateToMaps(_gameMode);
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.IgnoreHoverSound(tweenTime);
		}
	}

	public void ConfigDone()
	{
		if (gameMode != GlobalVariables.GameMode.Random && m_AllSelectableScene.Count == 0)
		{
			return;
		}
		if (m_ConfigResultDelegate != null)
		{
			if (gameMode == GlobalVariables.GameMode.Random)
			{
				m_GameMapConfigData.gameModeType = GlobalVariables.GameModeType.RandomTeam;
			}
			else if (gameMode == GlobalVariables.GameMode.CaptureTheFlag)
			{
				m_GameMapConfigData.gameModeType = GlobalVariables.GameModeType.CaptureTheFlagTeamMode;
			}
			else if (gameMode == GlobalVariables.GameMode.DeathMatch)
			{
				if (isTeamMode)
				{
					m_GameMapConfigData.gameModeType = GlobalVariables.GameModeType.DeathMatchTeamMode;
				}
				else
				{
					m_GameMapConfigData.gameModeType = GlobalVariables.GameModeType.DeathMatchSolo;
				}
			}
			else if (gameMode == GlobalVariables.GameMode.RoundBase)
			{
				m_GameMapConfigData.gameModeType = GlobalVariables.GameModeType.RoundBaseSolo;
			}
			string text = string.Empty;
			for (int i = 0; i < m_AllSelectableScene.Count; i++)
			{
				text += $"{m_AllSelectableScene[i].mapIndex};";
			}
			text = text.TrimEnd(';');
			m_GameMapConfigData.mapIndexListStr = text;
			Debug.LogFormat("[SetModeAndMapsRoot] ConfigDone:{0}", m_GameMapConfigData);
			m_ConfigResultDelegate(m_GameMapConfigData);
			m_ConfigResultDelegate = null;
		}
		SingletonMonoBehaviour<RootCanvas>.singleton.DestroySetModeAndMapsRoot();
	}

	private void TweenCanvasGroup(CanvasGroup canvasGroup, bool show, Sequence sequence)
	{
		if (show)
		{
			if (!canvasGroup.gameObject.activeSelf)
			{
				canvasGroup.gameObject.SetActive(value: true);
				canvasGroup.alpha = 0f;
			}
			sequence.Join(canvasGroup.DOFade(1f, tweenTime).SetEase(animationCurve));
		}
		else
		{
			sequence.Join(canvasGroup.DOFade(0f, tweenTime).SetEase(animationCurve).OnComplete(delegate
			{
				canvasGroup.gameObject.SetActive(value: false);
			}));
		}
	}

	private void GenerateModeItem()
	{
		CreateModeItemUi(GlobalVariables.GameMode.RoundBase);
		CreateModeItemUi(GlobalVariables.GameMode.CaptureTheFlag);
	}

	private void GenerateMapsItem(GlobalVariables.GameMode _gameMode)
	{
		for (int i = 0; i < itemRootForMaps.childCount; i++)
		{
			Transform child = itemRootForMaps.GetChild(i);
			UnityEngine.Object.Destroy(child.gameObject);
		}
		gameModeTextShadow.SetActive(_gameMode == GlobalVariables.GameMode.CaptureTheFlag);
		gameModeText.SetActive(_gameMode == GlobalVariables.GameMode.CaptureTheFlag);
		lastStandGameModeTextShadow.SetActive(_gameMode == GlobalVariables.GameMode.RoundBase);
		lastStandGameModeText.SetActive(_gameMode == GlobalVariables.GameMode.RoundBase);
		GlobalVariables.GameModeTeamType gameModeTeamType = HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		if (gameModeTeamType == GlobalVariables.GameModeTeamType.Team)
		{
			isTeamMode = true;
			soloTeamExchangeRoot.SetState(isTeam: true);
		}
		else
		{
			isTeamMode = false;
			soloTeamExchangeRoot.SetState(isTeam: false);
		}
		if (GlobalVariables.kSupportsSoloAndTeam[_gameMode])
		{
			soloTeamExchangeRoot.gameObject.SetActive(value: true);
		}
		else
		{
			soloTeamExchangeRoot.gameObject.SetActive(value: false);
		}
		List<GameMapItem> list = new List<GameMapItem>();
		Dictionary<int, SelectableScene> dictionary = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllSelectableScene();
		foreach (KeyValuePair<int, SelectableScene> item3 in dictionary)
		{
			GlobalVariables.GameMode gameMode = (GlobalVariables.GameMode)Enum.Parse(typeof(GlobalVariables.GameMode), item3.Value.gameMode);
			if (gameMode == _gameMode && (!GlobalVariables.kSupportsSoloAndTeam[gameMode] || item3.Value.isTeamMode == isTeamMode))
			{
				MapData mapData = new MapData();
				mapData.mapName = item3.Value.sceneName;
				mapData.mapIndex = item3.Key;
				mapData.displayName = item3.Value.disPlayName;
				mapData.isFormalMap = item3.Value.isFormalMap;
				GameMapItem item = CreateMapsItemUi(mapData);
				list.Add(item);
			}
		}
		m_AllSelectableScene.Clear();
		UpdateSelectedMapNum();
		GlobalVariables.GameMode gameMode2 = HelperUtil.GetGameMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		if (_gameMode == gameMode2 && SingletonMonoBehaviour<MapsLoopController>.singleton != null)
		{
			HashSet<int> hashSet = new HashSet<int>();
			for (int j = 0; j < SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length; j++)
			{
				int item2 = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList[j];
				hashSet.Add(item2);
			}
			for (int k = 0; k < list.Count; k++)
			{
				GameMapItem gameMapItem = list[k];
				if (hashSet.Contains(gameMapItem.mapData.mapIndex))
				{
					gameMapItem.SetSelected(selected: true);
					AddOrRemoveMap(gameMapItem.mapData);
				}
				else
				{
					gameMapItem.SetSelected(selected: false);
				}
			}
		}
		else
		{
			for (int l = 0; l < list.Count; l++)
			{
				GameMapItem gameMapItem2 = list[l];
				gameMapItem2.SetSelected(selected: false);
			}
		}
		applyButton.TweenToDisabled(m_AllSelectableScene.Count == 0);
	}

	public void ShowMode()
	{
		isMode = true;
		topForMode.gameObject.SetActive(value: true);
		topForMode.alpha = 1f;
		topForMaps.gameObject.SetActive(value: false);
		middleBackground.sizeDelta = new Vector2(rootWidth, middleHeightForMode);
		Vector2 anchoredPosition = itemRootForMode.anchoredPosition;
		anchoredPosition.x = 0.5f * rootWidth;
		itemRootForMode.anchoredPosition = anchoredPosition;
		itemRootForMode.GetComponent<CanvasGroup>().alpha = 1f;
		itemRootForModeMask.offsetMax = new Vector2(0f, itemRootForModeMask.offsetMax.y);
		itemRootForMapsParent.gameObject.SetActive(value: false);
		bottomBackground.color = bottomColorForMode;
		bottomButtonRoot.gameObject.SetActive(value: false);
	}

	private void AnimateToMode()
	{
		isMode = true;
		m_AllSelectableScene.Clear();
		UpdateSelectedMapNum();
		KillPrevSequence();
		m_Sequence = DOTween.Sequence();
		m_Sequence.Append(rootRectTransform.DOSizeDelta(new Vector2(rootRectTransform.sizeDelta.x, middleHeightForMode + topHeight + bottomHeight), tweenTime).SetEase(animationCurve));
		TweenCanvasGroup(topForMode, isMode, m_Sequence);
		TweenCanvasGroup(topForMaps, !isMode, m_Sequence);
		m_Sequence.Join(middleBackground.DOSizeDelta(new Vector2(rootWidth, middleHeightForMode), tweenTime).SetEase(animationCurve));
		float offsetMaxX = itemRootForModeMask.offsetMax.x;
		m_Sequence.Join(DOTween.To(() => offsetMaxX, delegate(float x)
		{
			offsetMaxX = x;
			Vector2 offsetMax = new Vector2(offsetMaxX, itemRootForModeMask.offsetMax.y);
			itemRootForModeMask.offsetMax = offsetMax;
		}, 0f, tweenTime).SetEase(animationCurve));
		m_Sequence.Join(itemRootForMode.DOAnchorPosX(0.5f * rootWidth, tweenTime).SetEase(animationCurve));
		float offsetMinX = itemRootForMapsMask.offsetMin.x;
		m_Sequence.Join(DOTween.To(() => offsetMinX, delegate(float x)
		{
			offsetMinX = x;
			Vector2 offsetMin2 = new Vector2(offsetMinX, itemRootForMapsMask.offsetMin.y);
			itemRootForMapsMask.offsetMin = offsetMin2;
		}, rootWidth, tweenTime).SetEase(animationCurve));
		float offsetMinY = itemRootForMapsMask.offsetMin.y;
		m_Sequence.Join(DOTween.To(() => offsetMinY, delegate(float x)
		{
			offsetMinY = x;
			Vector2 offsetMin = new Vector2(itemRootForMapsMask.offsetMin.x, offsetMinY);
			itemRootForMapsMask.offsetMin = offsetMin;
		}, -1f * middleHeightForMode, tweenTime).SetEase(animationCurve));
		m_Sequence.Join(itemRootForMapsParent.DOAnchorPosX(0.5f * rootWidth, tweenTime).SetEase(animationCurve));
		TweenCanvasGroup(itemRootForMode.GetComponent<CanvasGroup>(), isMode, m_Sequence);
		TweenCanvasGroup(itemRootForMapsParent.GetComponent<CanvasGroup>(), !isMode, m_Sequence);
		m_Sequence.Join(bottomBackground.DOColor(bottomColorForMode, tweenTime).SetEase(animationCurve));
		TweenCanvasGroup(bottomButtonRoot, !isMode, m_Sequence);
	}

	public void ShowMap()
	{
		isMode = false;
		gameMode = HelperUtil.GetGameMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		CalMapRootHeight(gameMode);
		rootRectTransform.sizeDelta = new Vector2(rootRectTransform.sizeDelta.x, middleHeightForMaps + topHeight + bottomHeight);
		topForMode.gameObject.SetActive(value: false);
		topForMaps.gameObject.SetActive(value: true);
		topForMaps.alpha = 1f;
		middleBackground.sizeDelta = new Vector2(rootWidth, middleHeightForMaps);
		itemRootForModeMask.offsetMax = new Vector2(-1f * rootWidth, itemRootForModeMask.offsetMax.y);
		itemRootForMapsMask.offsetMin = new Vector2(0f, -1f * middleHeightForMaps);
		itemRootForMode.anchoredPosition = new Vector2(-0.5f * rootWidth, itemRootForMode.anchoredPosition.y);
		itemRootForMapsParent.anchoredPosition = new Vector2(-0.5f * rootWidth, itemRootForMapsParent.anchoredPosition.y);
		itemRootForMode.gameObject.SetActive(value: false);
		itemRootForMapsParent.gameObject.SetActive(value: true);
		itemRootForMapsParent.GetComponent<CanvasGroup>().alpha = 1f;
		bottomBackground.color = bottomColorForMaps;
		bottomButtonRoot.gameObject.SetActive(value: true);
		bottomButtonRoot.alpha = 1f;
		GenerateMapsItem(gameMode);
	}

	public void AnimateToMaps(GlobalVariables.GameMode _gameMode)
	{
		isMode = false;
		CalMapRootHeight(_gameMode);
		KillPrevSequence();
		m_Sequence = DOTween.Sequence();
		m_Sequence.Append(rootRectTransform.DOSizeDelta(new Vector2(rootRectTransform.sizeDelta.x, middleHeightForMaps + topHeight + bottomHeight), tweenTime).SetEase(animationCurve));
		TweenCanvasGroup(topForMode, isMode, m_Sequence);
		TweenCanvasGroup(topForMaps, !isMode, m_Sequence);
		m_Sequence.Join(middleBackground.DOSizeDelta(new Vector2(rootWidth, middleHeightForMaps), tweenTime).SetEase(animationCurve));
		float offsetMaxX = itemRootForModeMask.offsetMax.x;
		m_Sequence.Join(DOTween.To(() => offsetMaxX, delegate(float x)
		{
			offsetMaxX = x;
			Vector2 offsetMax = new Vector2(offsetMaxX, itemRootForModeMask.offsetMax.y);
			itemRootForModeMask.offsetMax = offsetMax;
		}, -1f * rootWidth, tweenTime).SetEase(animationCurve));
		m_Sequence.Join(itemRootForMode.DOAnchorPosX(-0.5f * rootWidth, tweenTime).SetEase(animationCurve));
		float offsetMinX = itemRootForMapsMask.offsetMin.x;
		m_Sequence.Join(DOTween.To(() => offsetMinX, delegate(float x)
		{
			offsetMinX = x;
			Vector2 offsetMin2 = new Vector2(offsetMinX, itemRootForMapsMask.offsetMin.y);
			itemRootForMapsMask.offsetMin = offsetMin2;
		}, 0f, tweenTime).SetEase(animationCurve));
		float offsetMinY = itemRootForMapsMask.offsetMin.y;
		m_Sequence.Join(DOTween.To(() => offsetMinY, delegate(float x)
		{
			offsetMinY = x;
			Vector2 offsetMin = new Vector2(itemRootForMapsMask.offsetMin.x, offsetMinY);
			itemRootForMapsMask.offsetMin = offsetMin;
		}, -1f * middleHeightForMaps, tweenTime).SetEase(animationCurve));
		m_Sequence.Join(itemRootForMapsParent.DOAnchorPosX(-0.5f * rootWidth, tweenTime).SetEase(animationCurve));
		TweenCanvasGroup(itemRootForMode.GetComponent<CanvasGroup>(), isMode, m_Sequence);
		TweenCanvasGroup(itemRootForMapsParent.GetComponent<CanvasGroup>(), !isMode, m_Sequence);
		m_Sequence.Join(bottomBackground.DOColor(bottomColorForMaps, tweenTime).SetEase(animationCurve));
		TweenCanvasGroup(bottomButtonRoot, !isMode, m_Sequence);
		GenerateMapsItem(_gameMode);
	}

	private void KillPrevSequence()
	{
		HelperUtil.KillTween(m_Sequence);
	}

	public void CalMapRootHeight(GlobalVariables.GameMode _gameMode)
	{
		int num = 0;
		Dictionary<int, SelectableScene> dictionary = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllSelectableScene();
		foreach (KeyValuePair<int, SelectableScene> item in dictionary)
		{
			GlobalVariables.GameMode gameMode = (GlobalVariables.GameMode)Enum.Parse(typeof(GlobalVariables.GameMode), item.Value.gameMode);
			if (gameMode == _gameMode && (!GlobalVariables.kSupportsSoloAndTeam[gameMode] || item.Value.isTeamMode == isTeamMode))
			{
				num++;
			}
		}
		int num2 = (num - 1) / 4 + 1;
		GridLayoutGroup component = itemRootForMaps.GetComponent<GridLayoutGroup>();
		float num3 = (float)(num2 - 1) * (component.cellSize.y + component.spacing.y) + component.cellSize.y;
		num3 += Mathf.Abs(itemRootForMaps.anchoredPosition.y);
		middleHeightForMaps = num3 + extraSizeHeight;
	}

	protected override void FriendInvitationAcceptHandler()
	{
		OnCloseButtonClicked(isSelected: false);
	}
}
