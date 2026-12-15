using Ui;
using UnityEngine;
using UnityEngine.UI;

public class LastStandCharacterItem : BaseCharacterItem
{
	private const int kMaxRound = 3;

	public Image[] starImageArray = new Image[3];

	public Image[] normalImageArray = new Image[3];

	private bool m_ScoreAnimationRuning = false;

	private float m_ScoreAnimationTime = 0f;

	private float m_ScoreAnimationDuration = 1f;

	private float m_ScoreChangeTime = 0.2f;

	private int m_ScoreIndex = 0;

	private RectTransform m_FlareRectTransform;

	private CanvasGroup m_FlareCanvasGroup;

	private CustomEventEmitter m_CustomEventEmitter;

	private void Awake()
	{
		m_CustomEventEmitter = GetComponent<CustomEventEmitter>();
	}

	protected override void UpdateScoreState(int score)
	{
		UpdateUi(score);
	}

	protected override void SetNewState()
	{
		if (base.mainController != null)
		{
			UpdateUi(base.mainController.score);
		}
	}

	private void UpdateUi(int score)
	{
		Debug.LogFormat("[LastStandCharacterItem] UpdateUi score:{0}", score);
		for (int i = 0; i < 3; i++)
		{
			starImageArray[i].gameObject.SetActive(i + 1 <= score);
			normalImageArray[i].gameObject.SetActive(i + 1 > score);
		}
	}

	protected override void OnScoreChanged(int score)
	{
		Debug.LogFormat("[LastStandCharacterItem] OnScoreChanged score:{0}", score);
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayLastStandNewScoreSound();
		}
		m_ScoreAnimationRuning = true;
		m_ScoreAnimationTime = 0f;
		m_ScoreIndex = score - 1;
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "ui",
			assetName = "Flare",
			parentTransform = base.transform
		};
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		m_FlareRectTransform = gameObject.GetComponent<RectTransform>();
		m_FlareCanvasGroup = gameObject.GetComponent<CanvasGroup>();
		m_FlareRectTransform.localScale = Vector3.zero;
		m_FlareCanvasGroup.alpha = 0f;
		if (m_ScoreIndex >= 0 && m_ScoreIndex < 3)
		{
			Vector3 localPosition = base.transform.InverseTransformPoint(normalImageArray[m_ScoreIndex].transform.position);
			m_FlareRectTransform.localPosition = localPosition;
		}
	}

	public override void UpdateLogic()
	{
		if (!m_ScoreAnimationRuning)
		{
			return;
		}
		m_ScoreAnimationTime += Time.unscaledDeltaTime;
		if (m_ScoreAnimationTime <= m_ScoreAnimationDuration)
		{
			if (m_ScoreAnimationTime >= m_ScoreChangeTime && m_ScoreIndex >= 0 && m_ScoreIndex < 3)
			{
				starImageArray[m_ScoreIndex].gameObject.SetActive(value: true);
				normalImageArray[m_ScoreIndex].gameObject.SetActive(value: false);
			}
			float time = m_ScoreAnimationTime / m_ScoreAnimationDuration;
			float num = SingletonMonoBehaviour<UiAnimationConfig>.singleton.flareScaleCurve.Evaluate(time);
			m_FlareRectTransform.localScale = new Vector3(num, num, 1f);
			num = SingletonMonoBehaviour<UiAnimationConfig>.singleton.flareAlphaCurve.Evaluate(time);
			m_FlareCanvasGroup.alpha = num;
			num = SingletonMonoBehaviour<UiAnimationConfig>.singleton.leftScoreValueScaleCurve.Evaluate(time);
			if (m_ScoreIndex >= 0 && m_ScoreIndex < 3)
			{
				starImageArray[m_ScoreIndex].GetComponent<RectTransform>().localScale = new Vector3(num, num, 1f);
			}
			num = SingletonMonoBehaviour<UiAnimationConfig>.singleton.leftScoreRootScaleCurve.Evaluate(time);
			base.transform.localScale = new Vector3(num, num, 1f);
		}
		else
		{
			m_ScoreAnimationRuning = false;
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_FlareRectTransform.gameObject);
		}
	}
}
