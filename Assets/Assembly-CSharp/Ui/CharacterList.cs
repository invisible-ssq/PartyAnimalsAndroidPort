using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class CharacterList : MonoBehaviour
{
	private delegate void SlideDoneDelegate();

	public float itemHeight = 140f;

	public float titleItemInterval = 50f;

	public float itemInterval = 30f;

	public float teamInterval = 90f;

	public float distanceToLeftEdge = 100f;

	public float itemSlideInDuration = 0.5f;

	public float itemSlideOutEaseDuration = 0.4f;

	public float itemSlideOutCurveDuration = 0.4f;

	public GameObject titleGo;

	public Localize gameModeTypeLocalize;

	public Image titleImage;

	public GameObject itemRoot;

	public Sprite killSprite;

	public Sprite boxSprite;

	public Color selfCharacterColor = Color.yellow;

	public Color otherCharacterColor = Color.black;

	public Ease ease = Ease.Linear;

	public string characterItemUiName = "CharacterItem";

	public AnimationCurve slideOutCurve;

	private float m_ItemWidth;

	private bool m_IsShow = false;

	private SlideDoneDelegate m_SlideDoneDelegate;

	private bool m_IsNewSlideOut = false;

	private bool m_SlideAnimationRunning;

	private float m_SlideCurrentTime;

	private Vector2 m_StartPos;

	private RectTransform m_RectTransform;

	private IntroOutroSound m_IntroOutroSound;

	public CharacterListForSolo characterListForSolo { get; set; }

	public CharacterListForTeam characterListForTeam { get; set; }

	public Canvas parentCanvas { get; set; }

	public Vector2 parentCanvasSize => parentCanvas.GetComponent<RectTransform>().sizeDelta;

	public float outScreenPosX => -1f * (m_ItemWidth + distanceToLeftEdge);

	private void Awake()
	{
		m_IntroOutroSound = GetComponent<IntroOutroSound>();
		m_RectTransform = GetComponent<RectTransform>();
		m_RectTransform.anchoredPosition = new Vector2(-1f * m_RectTransform.sizeDelta.x, 0f);
		m_ItemWidth = m_RectTransform.sizeDelta.x;
		string term = GlobalVariables.GameModeTypeToString(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		gameModeTypeLocalize.SetTerm(term);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.DeathMatchSolo || SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.DeathMatchTeamMode)
		{
			titleImage.sprite = killSprite;
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.CaptureTheFlagTeamMode)
		{
			titleImage.sprite = boxSprite;
		}
		GlobalVariables.GameModeTeamType gameModeTeamType = HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType);
		if (gameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			characterListForSolo = itemRoot.AddComponent<CharacterListForSolo>();
			characterListForSolo.characterList = this;
			characterListForSolo.selfCharacterColor = selfCharacterColor;
			characterListForSolo.otherCharacterColor = otherCharacterColor;
		}
		else if (HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType) == GlobalVariables.GameModeTeamType.Team)
		{
			characterListForTeam = itemRoot.AddComponent<CharacterListForTeam>();
			characterListForTeam.characterList = this;
			characterListForTeam.selfCharacterColor = selfCharacterColor;
			characterListForTeam.otherCharacterColor = otherCharacterColor;
		}
		else
		{
			Debug.LogErrorFormat("[CharacterList] gameModeTeamType:{0} error.", SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType);
		}
	}

	private void Update()
	{
		UpdateLogic();
		if (!m_SlideAnimationRunning)
		{
			return;
		}
		m_SlideCurrentTime += Time.unscaledDeltaTime;
		if (m_IsShow)
		{
			if (m_SlideCurrentTime <= itemSlideInDuration)
			{
				float t = EaseManager.Evaluate(ease, null, m_SlideCurrentTime, itemSlideInDuration, 0f, 0f);
				float x = Mathf.Lerp(m_StartPos.x, distanceToLeftEdge, t);
				m_RectTransform.anchoredPosition = new Vector2(x, m_StartPos.y);
			}
			else
			{
				m_SlideAnimationRunning = false;
			}
			return;
		}
		float num = (m_IsNewSlideOut ? itemSlideOutCurveDuration : itemSlideOutEaseDuration);
		if (m_SlideCurrentTime <= num)
		{
			float num2 = 0f;
			num2 = (m_IsNewSlideOut ? slideOutCurve.Evaluate(m_SlideCurrentTime / num) : EaseManager.Evaluate(ease, null, m_SlideCurrentTime, num, 0f, 0f));
			float x2 = m_StartPos.x + num2 * (-1f * m_ItemWidth - m_StartPos.x);
			m_RectTransform.anchoredPosition = new Vector2(x2, m_StartPos.y);
		}
		else
		{
			m_SlideAnimationRunning = false;
			DestroySelf();
		}
	}

	public void UpdateLogic()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			characterListForSolo.UpdateLogic();
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Team)
		{
			characterListForTeam.UpdateLogic();
		}
	}

	public List<BaseCharacterItem> GenerateItem(List<CharacterScoreDataForSort> data, Transform parentTransform, ref float itemPosY)
	{
		List<BaseCharacterItem> list = new List<BaseCharacterItem>();
		for (int i = 0; i < data.Count; i++)
		{
			CharacterScoreDataForSort characterScoreDataForSort = data[i];
			GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", characterItemUiName, characterItemUiName, parentTransform);
			RectTransform rectTransform = gameObject.transform as RectTransform;
			rectTransform.anchoredPosition = new Vector2(0f, -1f * itemPosY);
			BaseCharacterItem component = gameObject.GetComponent<BaseCharacterItem>();
			component.selfCharacterColor = selfCharacterColor;
			component.otherCharacterColor = otherCharacterColor;
			component.SetRankText(i + 1);
			component.SetMainController(characterScoreDataForSort.mainController);
			itemPosY += itemHeight + itemInterval;
			list.Add(component);
		}
		return list;
	}

	public void DestroySelf()
	{
		Debug.LogFormat("[CharacterList] DestroySelf");
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	public void SlideIn()
	{
		if (!m_IsShow)
		{
			m_IsShow = true;
			m_SlideAnimationRunning = true;
			m_SlideCurrentTime = 0f;
			m_StartPos = m_RectTransform.anchoredPosition;
			m_IntroOutroSound.PlayCharacterListOpenSound();
		}
	}

	public void SlideOut(bool isEase)
	{
		if (m_IsShow)
		{
			m_IsShow = false;
			m_IsNewSlideOut = !isEase;
			m_SlideAnimationRunning = true;
			m_SlideCurrentTime = 0f;
			m_StartPos = m_RectTransform.anchoredPosition;
			m_IntroOutroSound.PlayCharacterListCloseSound();
		}
	}

	public void TweenItem(List<CharacterScoreDataForSort> data, ref float nextItemPosY)
	{
		int num = 1;
		for (int i = 0; i < data.Count; i++)
		{
			CharacterScoreDataForSort characterScoreDataForSort = data[i];
			bool flag = false;
			for (int j = 0; j < itemRoot.transform.childCount; j++)
			{
				Transform child = itemRoot.transform.GetChild(j);
				RectTransform rectTransform = child as RectTransform;
				BaseCharacterItem component = child.GetComponent<BaseCharacterItem>();
				if (component.mainController == characterScoreDataForSort.mainController)
				{
					component.SetRankText(num++);
					if (!Mathf.Approximately(rectTransform.anchoredPosition.y, -1f * nextItemPosY))
					{
						rectTransform.DOAnchorPosY(-1f * nextItemPosY, itemSlideInDuration).SetEase(ease);
					}
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", characterItemUiName, characterItemUiName, itemRoot.transform);
				RectTransform rectTransform2 = gameObject.transform as RectTransform;
				rectTransform2.anchoredPosition = new Vector2(outScreenPosX, -1f * nextItemPosY);
				rectTransform2.DOAnchorPosX(0f, itemSlideInDuration).SetEase(ease);
				BaseCharacterItem component2 = gameObject.GetComponent<BaseCharacterItem>();
				component2.selfCharacterColor = selfCharacterColor;
				component2.otherCharacterColor = otherCharacterColor;
				component2.SetRankText(num++);
				component2.SetMainController(characterScoreDataForSort.mainController);
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
				{
					characterListForSolo.AddCharacterItem(component2);
				}
				else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Team)
				{
					characterListForTeam.AddCharacterItem(component2);
				}
			}
			nextItemPosY = nextItemPosY + itemHeight + itemInterval;
		}
	}
}
