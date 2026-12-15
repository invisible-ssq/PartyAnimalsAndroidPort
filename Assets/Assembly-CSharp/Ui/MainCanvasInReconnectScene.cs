using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class MainCanvasInReconnectScene : WindowUiBase
{
	public ScoreBoardContentTransSetter scoreBoardContentTransSetter;

	public GameObject backButton;

	public GameObject nextLocal;

	public GameObject nextOnline;

	public Text nextLocalText;

	public Text nextOnlineText;

	public CountingAnimation nextLocalCounting;

	public CountingAnimation nextOnlineCounting;

	public string nextTextLocalizeKey = "NEXT";

	public string endTextLocalizeKey = "END";

	private ScoreBoardRoot m_ScoreBoardRoot;

	private RectTransform m_ReconnectMenuTrans;

	private float m_OriAnchoredPosY;

	private Localize m_NextLocalLocalize;

	private Localize m_NextOnlineLocalize;

	private void Start()
	{
		m_NextLocalLocalize = nextLocalText.GetComponent<Localize>();
		m_NextOnlineLocalize = nextOnlineText.GetComponent<Localize>();
		m_ReconnectMenuTrans = (RectTransform)base.transform;
		m_OriAnchoredPosY = m_ReconnectMenuTrans.anchoredPosition.y;
		ShowScoreBoard();
	}

	public void ShowScoreBoard()
	{
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "ScoreBoard3D", "ScoreBoardForGame", scoreBoardContentTransSetter.transform);
		m_ScoreBoardRoot = gameObject.GetComponent<ScoreBoardRoot>();
		m_ScoreBoardRoot.scoreBoardContentTransSetter = scoreBoardContentTransSetter;
		m_ScoreBoardRoot.mainCanvasInReconnectScene = this;
		backButton.SetActive(SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner);
	}

	public void UpdateAnchoredPosY(float offset)
	{
		float y = m_OriAnchoredPosY - offset * m_ReconnectMenuTrans.localScale.x;
		m_ReconnectMenuTrans.anchoredPosition = new Vector2(m_ReconnectMenuTrans.anchoredPosition.x, y);
	}

	public void SetNextButtonText()
	{
		bool isOfflineMode = SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode;
		bool flag = !(SingletonMonoBehaviour<MapsLoopController>.singleton != null) || SingletonMonoBehaviour<MapsLoopController>.singleton.IsMapIndexValid(SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex);
		if (isOfflineMode)
		{
			m_NextLocalLocalize.SetTerm(flag ? nextTextLocalizeKey : endTextLocalizeKey);
		}
		else
		{
			m_NextOnlineLocalize.SetTerm(flag ? nextTextLocalizeKey : endTextLocalizeKey);
		}
	}
}
