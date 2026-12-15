using AssetBundles;
using Ui;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterScoreUIForTeam : MonoBehaviour, TeamScoreManager.ITeamScoreChangedCallbacks
{
	public Transform background;

	public Transform team1Root;

	public Text vsText;

	public Transform team2Root;

	public Color backgroundColorWhite = Color.white;

	public Color backgroundShadowColorWhite = Color.white;

	public Color textColorWhite = Color.white;

	public float scoreAnimationDuration = 1f;

	public float changeTextTime = 0.5f;

	public float tensStartDelay = 0.2f;

	public AnimationCurve rotationCurve;

	public AnimationCurve colorCurve;

	private Image m_BackgroundImage;

	private CharacterScoreUiForTeamItem m_Team1Ten;

	private CharacterScoreUiForTeamItem m_Team1One;

	private CharacterScoreUiForTeamItem m_Team2Ten;

	private CharacterScoreUiForTeamItem m_Team2One;

	public Sprite[] animationSpriteArray { get; set; }

	private void Awake()
	{
		m_BackgroundImage = background.GetComponent<Image>();
		bool flag = true;
		if (SceneManager.GetActiveScene().name == "101_LollipopFactory")
		{
			flag = false;
		}
		if (flag)
		{
			m_BackgroundImage.color = backgroundColorWhite;
			Shadow[] components = background.GetComponents<Shadow>();
			for (int i = 0; i < components.Length; i++)
			{
				Shadow shadow = components[i];
				if (shadow.effectDistance == new Vector2(0f, -6f))
				{
					shadow.effectColor = backgroundShadowColorWhite;
					continue;
				}
				Object.Destroy(shadow);
				i--;
				break;
			}
			vsText.color = textColorWhite;
			Shadow component = vsText.GetComponent<Shadow>();
			Object.Destroy(component);
			animationSpriteArray = AssetBundleManager.LoadSubAssets<Sprite>("ui", "Scoreboard_Team_FlipBoard_Animation_White");
		}
		else
		{
			animationSpriteArray = AssetBundleManager.LoadSubAssets<Sprite>("ui", "Scoreboard_Team_FlipBoard_Animation_Black");
		}
		m_Team1Ten = GenerateItem(isTeam1: true, flag);
		m_Team1One = GenerateItem(isTeam1: true, flag);
		m_Team2Ten = GenerateItem(isTeam1: false, flag);
		m_Team2One = GenerateItem(isTeam1: false, flag);
	}

	private void OnEnable()
	{
		int teamScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1);
		int valueImmediately = 10;
		int valueImmediately2 = 10;
		if (teamScore < 100)
		{
			valueImmediately = teamScore / 10;
			valueImmediately2 = teamScore % 10;
		}
		m_Team1Ten.SetValueImmediately(valueImmediately);
		m_Team1One.SetValueImmediately(valueImmediately2);
		teamScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2);
		valueImmediately = 10;
		valueImmediately2 = 10;
		if (teamScore < 100)
		{
			valueImmediately = teamScore / 10;
			valueImmediately2 = teamScore % 10;
		}
		m_Team2Ten.SetValueImmediately(valueImmediately);
		m_Team2One.SetValueImmediately(valueImmediately2);
		SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScoreChangedCallbacks(this);
	}

	private void OnDisable()
	{
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.RemoveTeamScoreChangedCallbacks(this);
		}
	}

	private CharacterScoreUiForTeamItem GenerateItem(bool isTeam1, bool isWhite)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "CharacterScoreUiForTeamItem";
		createUiItemTask.parentTransform = (isTeam1 ? team1Root : team2Root);
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		CharacterScoreUiForTeamItem component = gameObject.GetComponent<CharacterScoreUiForTeamItem>();
		component.isWhite = isWhite;
		component.teamIndex = (isTeam1 ? 1 : 2);
		component.characterScoreUiForTeam = this;
		return component;
	}

	void TeamScoreManager.ITeamScoreChangedCallbacks.OnTeamScoreChangedCallback(int teamIndex, int score)
	{
		Debug.LogFormat("[CharacterScoreUIForTeam] OnTeamScoreChangedCallback teamIndex:{0}", teamIndex);
		Debug.LogFormat("[CharacterScoreUIForTeam] OnTeamScoreChangedCallback score:{0}", score);
		int value = 10;
		int value2 = 10;
		if (score < 100)
		{
			value = score / 10;
			value2 = score % 10;
		}
		switch (teamIndex)
		{
		case 1:
		{
			bool flag3 = m_Team1Ten.SetValue(value);
			bool flag4 = m_Team1One.SetValue(value2);
			if (flag3 && flag4)
			{
				m_Team1Ten.SetAnimationStartDelay(tensStartDelay);
			}
			break;
		}
		case 2:
		{
			bool flag = m_Team2Ten.SetValue(value);
			bool flag2 = m_Team2One.SetValue(value2);
			if (flag && flag2)
			{
				m_Team2Ten.SetAnimationStartDelay(tensStartDelay);
			}
			break;
		}
		}
	}
}
