using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class LoadGameScene : Button3DAnimation
{
	public CanvasGroup startCanvasGroup;

	public CanvasGroup startingCanvasGroup;

	public CanvasGroup waitingCanvasGroup;

	public LoadingAnimation loadingAnimation;

	public Color normalUiTextColor;

	public Color normalUiTextShadowColor;

	public Color diableUiTextColor;

	public Color diableUiTextShadowColor;

	public Text startText;

	public Text startingText;

	public Text waitingText;

	public Shadow startTextShadow;

	public Shadow startingTextShadow;

	public Shadow waitingTextShadow;

	private Tweener m_HoverTweener;

	private Sequence m_DisableSequence;

	private Sequence m_ButtonStateTransition;

	public CustomEventEmitter customEventEmitter { get; set; }

	protected override void Awake()
	{
		base.Awake();
		customEventEmitter = GetComponent<CustomEventEmitter>();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_HoverTweener);
		HelperUtil.KillTween(m_DisableSequence);
		HelperUtil.KillTween(m_ButtonStateTransition);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			if (gamerInfo.waitingCharacterType == WaitingCharacterType.Player)
			{
				hashSet.Add(gamerInfo.teamIndex);
			}
		}
		if (hashSet.Count < 2)
		{
			if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType))
			{
				string _2_teams_are_required_to_start_a_game = ScriptLocalization.Tips._2_teams_are_required_to_start_a_game;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(_2_teams_are_required_to_start_a_game);
			}
			else
			{
				string _2_players_are_required_to_start_a_game = ScriptLocalization.Tips._2_players_are_required_to_start_a_game;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(_2_players_are_required_to_start_a_game);
			}
		}
		else
		{
			if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
			{
				SingletonMonoBehaviour<GamepadManager>.singleton.controllerAssignType = GamepadManager.ControllerAssignType.Passive;
			}
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(StartGameDelay());
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(SingletonMonoBehaviour<MenuUiRoot>.singleton.EnableRaycasterDelay());
		}
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		HelperUtil.KillTween(m_HoverTweener);
		m_HoverTweener = mesh.material.DOFloat(hoverBrightness, "_Brightness", 0.15f);
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		HelperUtil.KillTween(m_HoverTweener);
		m_HoverTweener = mesh.material.DOFloat(1f, "_Brightness", 0.15f);
	}

	private IEnumerator StartGameDelay()
	{
		yield return new WaitForSeconds(SingletonMonoBehaviour<MenuUiRoot>.singleton.menuAnimationDelay);
		SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex = 1;
		SingletonMonoBehaviour<MapsLoopController>.singleton.StartGame();
	}

	public void ChangeToStartState(float time)
	{
		HelperUtil.KillTween(m_ButtonStateTransition);
		m_ButtonStateTransition = DOTween.Sequence();
		m_ButtonStateTransition.Append(startCanvasGroup.DOFade(1f, time));
		m_ButtonStateTransition.Join(startingCanvasGroup.DOFade(0f, time));
		m_ButtonStateTransition.Join(waitingCanvasGroup.DOFade(0f, time));
		if (m_SpriteButton.isDisabled)
		{
			m_ButtonStateTransition.Join(startText.DOColor(diableUiTextColor, time));
			m_ButtonStateTransition.Join(DOTween.To(() => startTextShadow.effectColor, delegate(Color x)
			{
				startTextShadow.effectColor = x;
			}, diableUiTextShadowColor, time));
		}
		else
		{
			m_ButtonStateTransition.Join(startText.DOColor(normalUiTextColor, time));
			m_ButtonStateTransition.Join(DOTween.To(() => startTextShadow.effectColor, delegate(Color x)
			{
				startTextShadow.effectColor = x;
			}, normalUiTextShadowColor, time));
		}
		m_ButtonStateTransition.OnComplete(delegate
		{
			loadingAnimation.FadeOut(null);
		});
	}

	public void ChangeToStartingState(float time)
	{
		HelperUtil.KillTween(m_ButtonStateTransition);
		loadingAnimation.FadeIn();
		loadingAnimation.StartLoadingAnimation();
		m_ButtonStateTransition = DOTween.Sequence();
		m_ButtonStateTransition.Append(startCanvasGroup.DOFade(0f, time));
		m_ButtonStateTransition.Join(startingCanvasGroup.DOFade(1f, time));
		m_ButtonStateTransition.Join(waitingCanvasGroup.DOFade(0f, time));
		if (m_SpriteButton.isDisabled)
		{
			m_ButtonStateTransition.Join(startingText.DOColor(diableUiTextColor, time));
			m_ButtonStateTransition.Join(DOTween.To(() => startingTextShadow.effectColor, delegate(Color x)
			{
				startingTextShadow.effectColor = x;
			}, diableUiTextShadowColor, time));
		}
		else
		{
			m_ButtonStateTransition.Join(startingText.DOColor(normalUiTextColor, time));
			m_ButtonStateTransition.Join(DOTween.To(() => startingTextShadow.effectColor, delegate(Color x)
			{
				startingTextShadow.effectColor = x;
			}, normalUiTextShadowColor, time));
		}
	}

	public void ChangeToWaitingState(float time)
	{
		HelperUtil.KillTween(m_ButtonStateTransition);
		m_ButtonStateTransition = DOTween.Sequence();
		m_ButtonStateTransition.Append(startCanvasGroup.DOFade(0f, time));
		m_ButtonStateTransition.Join(startingCanvasGroup.DOFade(0f, time));
		m_ButtonStateTransition.Join(waitingCanvasGroup.DOFade(1f, time));
		if (m_SpriteButton.isDisabled)
		{
			m_ButtonStateTransition.Join(waitingText.DOColor(diableUiTextColor, time));
			m_ButtonStateTransition.Join(DOTween.To(() => waitingTextShadow.effectColor, delegate(Color x)
			{
				waitingTextShadow.effectColor = x;
			}, diableUiTextShadowColor, time));
		}
		else
		{
			m_ButtonStateTransition.Join(waitingText.DOColor(normalUiTextColor, time));
			m_ButtonStateTransition.Join(DOTween.To(() => waitingTextShadow.effectColor, delegate(Color x)
			{
				waitingTextShadow.effectColor = x;
			}, normalUiTextShadowColor, time));
		}
		m_ButtonStateTransition.OnComplete(delegate
		{
			loadingAnimation.FadeOut(null);
		});
	}
}
