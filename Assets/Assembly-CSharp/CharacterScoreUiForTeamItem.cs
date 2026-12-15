using UnityEngine;
using UnityEngine.UI;

public class CharacterScoreUiForTeamItem : MonoBehaviour
{
	public Image bottomImage;

	public Image topImage;

	public Image animationImage;

	public Text bottomText;

	public Text topText;

	public Text animationText;

	public Image selfImage;

	public Image bottomWin;

	public Image topWin;

	public Image animationWin;

	public Image wheelImage;

	public Sprite selfWhiteSprite;

	public Sprite bottomWhiteSprite;

	public Sprite topWhiteSprite;

	public Sprite wheelWhiteSprite;

	private bool m_ScoreAnimationRuning = false;

	private int m_CurrentScoreValue = 0;

	private int m_ScoreAnimationDes = 0;

	private float m_ScoreAnimationTime = 0f;

	private float m_ScoreAnimationLastTime = 0f;

	private float m_AnimationStartDelay = 0f;

	private Color m_AnimationTextOriColor = Color.white;

	private int m_NewValueDes = 0;

	public CharacterScoreUIForTeam characterScoreUiForTeam { get; set; }

	public bool isWhite { get; set; }

	public int teamIndex { get; set; }

	private bool m_IsDesWin => m_ScoreAnimationDes >= 10;

	private void Start()
	{
		if (isWhite)
		{
			Shadow component = bottomText.GetComponent<Shadow>();
			Object.Destroy(component);
			component = topText.GetComponent<Shadow>();
			Object.Destroy(component);
			component = animationText.GetComponent<Shadow>();
			Object.Destroy(component);
			selfImage.sprite = selfWhiteSprite;
			bottomImage.sprite = bottomWhiteSprite;
			topImage.sprite = topWhiteSprite;
			wheelImage.sprite = wheelWhiteSprite;
		}
		animationImage.sprite = characterScoreUiForTeam.animationSpriteArray[0];
		if (teamIndex == 1)
		{
			bottomText.color = GlobalVariables.kTeam1Color;
			topText.color = GlobalVariables.kTeam1Color;
			animationText.color = GlobalVariables.kTeam1Color;
		}
		m_AnimationTextOriColor = animationText.color;
	}

	private void Update()
	{
		if (m_AnimationStartDelay > 0f)
		{
			m_AnimationStartDelay -= Time.unscaledDeltaTime;
		}
		if (!m_ScoreAnimationRuning && m_CurrentScoreValue != m_NewValueDes && m_AnimationStartDelay <= 0f)
		{
			m_ScoreAnimationRuning = true;
			m_ScoreAnimationDes = m_NewValueDes;
			InitScoreAnimationState();
		}
		if (!m_ScoreAnimationRuning)
		{
			return;
		}
		m_ScoreAnimationTime += Time.unscaledDeltaTime;
		if (m_ScoreAnimationTime <= characterScoreUiForTeam.scoreAnimationDuration)
		{
			float num = m_ScoreAnimationTime / characterScoreUiForTeam.scoreAnimationDuration;
			int num2 = Mathf.FloorToInt(num * (float)characterScoreUiForTeam.animationSpriteArray.Length);
			if (num2 >= 0 && num2 < characterScoreUiForTeam.animationSpriteArray.Length)
			{
				animationImage.sprite = characterScoreUiForTeam.animationSpriteArray[num2];
			}
			float num3 = characterScoreUiForTeam.rotationCurve.Evaluate(num);
			if (num < characterScoreUiForTeam.changeTextTime / characterScoreUiForTeam.scoreAnimationDuration)
			{
				animationText.transform.rotation = Quaternion.Euler(new Vector3(num3 * -90f, 0f, 0f));
			}
			else if (m_IsDesWin)
			{
				animationWin.gameObject.SetActive(value: true);
				animationText.gameObject.SetActive(value: false);
				animationWin.transform.rotation = Quaternion.Euler(new Vector3(num3 * 90f, 0f, 0f));
			}
			else
			{
				animationText.transform.rotation = Quaternion.Euler(new Vector3(num3 * 90f, 0f, 0f));
				animationText.text = m_ScoreAnimationDes.ToString();
			}
			num3 = characterScoreUiForTeam.colorCurve.Evaluate(num);
			Color animationTextOriColor = m_AnimationTextOriColor;
			animationTextOriColor.r *= num3;
			animationTextOriColor.g *= num3;
			animationTextOriColor.b *= num3;
			animationText.color = animationTextOriColor;
		}
		else
		{
			if (m_IsDesWin)
			{
				bottomWin.gameObject.SetActive(value: true);
				bottomText.gameObject.SetActive(value: false);
			}
			else
			{
				bottomText.text = m_ScoreAnimationDes.ToString();
			}
			animationText.transform.rotation = Quaternion.identity;
			animationImage.sprite = characterScoreUiForTeam.animationSpriteArray[0];
			m_CurrentScoreValue = m_ScoreAnimationDes;
			m_ScoreAnimationRuning = false;
		}
	}

	private void InitScoreAnimationState()
	{
		m_ScoreAnimationTime = 0f;
		if (m_IsDesWin)
		{
			topWin.gameObject.SetActive(value: true);
			topText.gameObject.SetActive(value: false);
		}
		else
		{
			topText.text = m_ScoreAnimationDes.ToString();
		}
	}

	public bool SetValue(int value)
	{
		if (m_ScoreAnimationRuning)
		{
			if (m_ScoreAnimationDes != value)
			{
				m_NewValueDes = value;
				return true;
			}
		}
		else if (m_CurrentScoreValue != value)
		{
			m_NewValueDes = value;
			return true;
		}
		return false;
	}

	public void SetAnimationStartDelay(float delay)
	{
		m_AnimationStartDelay = delay;
	}

	public void SetValueImmediately(int value)
	{
		if (value >= 10)
		{
			topWin.gameObject.SetActive(value: true);
			bottomWin.gameObject.SetActive(value: true);
			topText.gameObject.SetActive(value: false);
			bottomText.gameObject.SetActive(value: false);
		}
		else
		{
			topText.text = value.ToString();
			bottomText.text = value.ToString();
		}
		animationText.text = value.ToString();
		animationText.transform.rotation = Quaternion.identity;
		animationImage.sprite = characterScoreUiForTeam.animationSpriteArray[0];
		m_NewValueDes = value;
		m_CurrentScoreValue = value;
		m_ScoreAnimationRuning = false;
	}
}
