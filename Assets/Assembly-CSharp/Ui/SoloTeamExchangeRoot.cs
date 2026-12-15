using DG.Tweening;
using DG.Tweening.Core.Easing;
using Ui.GamepadIcon;
using Ui.JoystickEvents;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class SoloTeamExchangeRoot : SbBehaviour, CustomRewiredInputModule.IPostInputProcessCallbacks, GamepadIconHintSetting.IValidateChecker
{
	public RectTransform handleRectTransform;

	public RectTransform soloTextRectTransform;

	public RectTransform teamTextRectTransform;

	public Text soloTextBack;

	public Text teamTextBack;

	public Text soloTextFront;

	public Text teamTextFront;

	public float handlePosXSolo = -357f;

	public float handlePosXTeam = 357f;

	public float soloTextPosXSolo = 0f;

	public float soloTextPosXTeam = -721f;

	public float teamTextPosXSolo = 721f;

	public float teamTextPosXTeam = 0f;

	public float handlePosY = -18f;

	public float textPosY = 13f;

	public float tweenTime = 0.2f;

	public Ease slideEase = Ease.OutQuad;

	private JoystickSoundHandler m_JoystickSoundHandler = new JoystickSoundHandler();

	private ControllerButton m_UiNextButton = new ControllerButton("UINext");

	private ControllerButton m_UiPrevButton = new ControllerButton("UIPrev");

	public SetModeAndMapsRoot setModeAndMapsRoot { get; set; }

	protected override void Awake()
	{
		base.Awake();
		soloTextBack.text = "SOLO FIGHT";
		teamTextBack.text = "TEAM FIGHT";
		soloTextFront.text = "SOLO FIGHT";
		teamTextFront.text = "TEAM FIGHT";
	}

	protected override void Start()
	{
		base.Start();
		m_JoystickSoundHandler.Initialize(base.gameObject);
		CustomRewiredInputModule.AddPostInputProcessCallbacks(this);
	}

	private void OnDestroy()
	{
		CustomRewiredInputModule.RemovePostInputProcessCallbacks(this);
	}

	protected override void OnButtonDown(bool isSelected)
	{
		base.OnButtonDown(isSelected);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(null, base.transform.position);
		if (((Vector2)KMInput.mousePosition).x > vector.x)
		{
			setModeAndMapsRoot.isTeamMode = true;
			PlayTransitionAnimation();
		}
		else
		{
			setModeAndMapsRoot.isTeamMode = false;
			PlayTransitionAnimation();
		}
		setModeAndMapsRoot.ResetMapsItemIndex(setModeAndMapsRoot.isTeamMode, setModeAndMapsRoot.gameMode);
	}

	private void PlayTransitionAnimation()
	{
		float ratio = 0f;
		float handleCurrentPosX = handleRectTransform.anchoredPosition.x;
		float soloTextCurrentPosX = soloTextRectTransform.anchoredPosition.x;
		float teamTextCurrentPosX = teamTextRectTransform.anchoredPosition.x;
		if (setModeAndMapsRoot.isTeamMode)
		{
			DOTween.To(() => ratio, delegate(float x)
			{
				ratio = x;
				float num2 = EaseManager.Evaluate(slideEase, EaseManager.ToEaseFunction(slideEase), ratio, 1f, 0f, 0f);
				float x3 = handleCurrentPosX + (handlePosXTeam - handleCurrentPosX) * num2;
				handleRectTransform.anchoredPosition = new Vector2(x3, handlePosY);
				x3 = soloTextCurrentPosX + (soloTextPosXTeam - soloTextCurrentPosX) * num2;
				soloTextRectTransform.anchoredPosition = new Vector2(x3, textPosY);
				x3 = teamTextCurrentPosX + (teamTextPosXTeam - teamTextCurrentPosX) * num2;
				teamTextRectTransform.anchoredPosition = new Vector2(x3, textPosY);
			}, 1f, tweenTime);
		}
		else
		{
			DOTween.To(() => ratio, delegate(float x)
			{
				ratio = x;
				float num = EaseManager.Evaluate(slideEase, EaseManager.ToEaseFunction(slideEase), ratio, 1f, 0f, 0f);
				float x2 = handleCurrentPosX + (handlePosXSolo - handleCurrentPosX) * num;
				handleRectTransform.anchoredPosition = new Vector2(x2, handlePosY);
				x2 = soloTextCurrentPosX + (soloTextPosXSolo - soloTextCurrentPosX) * num;
				soloTextRectTransform.anchoredPosition = new Vector2(x2, textPosY);
				x2 = teamTextCurrentPosX + (teamTextPosXSolo - teamTextCurrentPosX) * num;
				teamTextRectTransform.anchoredPosition = new Vector2(x2, textPosY);
			}, 1f, tweenTime);
		}
	}

	public void SetState(bool isTeam)
	{
		if (isTeam)
		{
			handleRectTransform.anchoredPosition = new Vector2(handlePosXTeam, handlePosY);
			soloTextRectTransform.anchoredPosition = new Vector2(soloTextPosXTeam, textPosY);
			teamTextRectTransform.anchoredPosition = new Vector2(teamTextPosXTeam, textPosY);
		}
		else
		{
			handleRectTransform.anchoredPosition = new Vector2(handlePosXSolo, handlePosY);
			soloTextRectTransform.anchoredPosition = new Vector2(soloTextPosXSolo, textPosY);
			teamTextRectTransform.anchoredPosition = new Vector2(teamTextPosXSolo, textPosY);
		}
	}

	void CustomRewiredInputModule.IPostInputProcessCallbacks.PostInputProcess()
	{
		if (DefaultSelectable.GetCurrentAutoNavigate() != GetComponentInParent<NavigatePanel>())
		{
			return;
		}
		if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_UiNextButton))
		{
			if (!setModeAndMapsRoot.isTeamMode)
			{
				setModeAndMapsRoot.isTeamMode = true;
				PlayTransitionAnimation();
				setModeAndMapsRoot.ResetMapsItemIndex(setModeAndMapsRoot.isTeamMode, setModeAndMapsRoot.gameMode);
				m_JoystickSoundHandler.PlayRelease();
			}
		}
		else if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_UiPrevButton) && setModeAndMapsRoot.isTeamMode)
		{
			setModeAndMapsRoot.isTeamMode = false;
			PlayTransitionAnimation();
			setModeAndMapsRoot.ResetMapsItemIndex(setModeAndMapsRoot.isTeamMode, setModeAndMapsRoot.gameMode);
			m_JoystickSoundHandler.PlayRelease();
		}
	}

	bool GamepadIconHintSetting.IValidateChecker.IsValid()
	{
		if (!base.isActiveAndEnabled)
		{
			return false;
		}
		if (DefaultSelectable.GetCurrentAutoNavigate() != GetComponentInParent<NavigatePanel>())
		{
			return false;
		}
		return true;
	}
}
