using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using Ui.GamepadIcon;
using Ui.JoystickEvents;
using UnityEngine;

namespace Ui;

public class OptionsTabRoot : SbBehaviour, CustomRewiredInputModule.IPostInputProcessCallbacks, GamepadIconHintSetting.IValidateChecker
{
	public interface ITabIndexChangedCallbacks
	{
		void OnTabIndexChanged(Tab oriIndex, Tab newIndex);
	}

	public enum Tab
	{
		Display,
		Graphic,
		Sound,
		Control,
		MAX
	}

	private HashSet<ITabIndexChangedCallbacks> m_TabIndexChangedCallbackses = new HashSet<ITabIndexChangedCallbacks>();

	public const int kTabCount = 4;

	public string displayTabSoundId;

	public string graphicTabSoundId;

	public string soundTabSoundId;

	public string controlTabSoundId;

	public RectTransform buttonRoot;

	public RectTransform frontTextRoot;

	public Ease ease = Ease.InOutQuad;

	public float tweenTime = 0.1f;

	private JoystickSoundHandler m_JoystickSoundHandler = new JoystickSoundHandler();

	private RectTransform m_RectTransform;

	private float m_ButtonInitPos = 0f;

	private float m_ButtonWidth = 0f;

	private float m_ButonPosY = 0f;

	private Tweener m_Tweener;

	private Tab m_CurrentTab = Tab.Display;

	private ControllerButton m_NextButton = new ControllerButton("UINext");

	private ControllerButton m_PrevButton = new ControllerButton("UIPrev");

	public Tab currentTab
	{
		get
		{
			return m_CurrentTab;
		}
		set
		{
			if (m_CurrentTab == value)
			{
				return;
			}
			Tab oriIndex = m_CurrentTab;
			m_CurrentTab = value;
			foreach (ITabIndexChangedCallbacks tabIndexChangedCallbackse in m_TabIndexChangedCallbackses)
			{
				tabIndexChangedCallbackse.OnTabIndexChanged(oriIndex, m_CurrentTab);
			}
		}
	}

	public void AddTabIndexChangeCallback(ITabIndexChangedCallbacks callbacks)
	{
		m_TabIndexChangedCallbackses.Add(callbacks);
	}

	public void RemoveTabIndexChangeCallback(ITabIndexChangedCallbacks callbacks)
	{
		m_TabIndexChangedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		m_RectTransform = GetComponent<RectTransform>();
		float width = m_RectTransform.rect.width;
		m_ButtonWidth = width * 0.25f;
		m_ButonPosY = buttonRoot.anchoredPosition.y;
		m_ButtonInitPos = buttonRoot.anchoredPosition.x;
		m_JoystickSoundHandler.Initialize(base.gameObject);
		CustomRewiredInputModule.AddPostInputProcessCallbacks(this);
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_Tweener);
		m_TabIndexChangedCallbackses.Clear();
		CustomRewiredInputModule.RemovePostInputProcessCallbacks(this);
	}

	protected override void OnButtonDown(bool isSelected)
	{
		base.OnButtonDown(isSelected);
		float x = ((Vector2)KMInput.mousePosition).x;
		Vector3[] array = new Vector3[4];
		m_RectTransform.GetWorldCorners(array);
		float x2 = array[0].x;
		float x3 = (array[2] - array[0]).x;
		float num = x3 * 0.25f;
		float num2 = 0f;
		if (x >= x2 && x < x2 + num)
		{
			num2 = 0f;
			if (!Mathf.Approximately(buttonRoot.anchoredPosition.x, num2))
			{
				ChangeToTab(Tab.Display);
			}
		}
		else if (x >= x2 + num && x < x2 + 2f * num)
		{
			ChangeToTab(Tab.Graphic);
		}
		else if (x >= x2 + 2f * num && x < x2 + 3f * num)
		{
			ChangeToTab(Tab.Sound);
		}
		else if (x >= x2 + 3f * num && x < x2 + 4f * num)
		{
			ChangeToTab(Tab.Control);
		}
	}

	private void KillTweener()
	{
		if (m_Tweener != null && m_Tweener.active && !m_Tweener.IsComplete())
		{
			m_Tweener.Kill();
			m_Tweener = null;
		}
	}

	private void ChangeToTab(Tab newTab)
	{
		if (currentTab != newTab)
		{
			string soundId = "";
			switch (newTab)
			{
			case Tab.Display:
				soundId = displayTabSoundId;
				break;
			case Tab.Graphic:
				soundId = graphicTabSoundId;
				break;
			case Tab.Sound:
				soundId = soundTabSoundId;
				break;
			case Tab.Control:
				soundId = controlTabSoundId;
				break;
			}
			PlayTabSound(soundId);
		}
		currentTab = newTab;
		TweenButtonPosX((float)currentTab * m_ButtonWidth + m_ButtonInitPos);
	}

	private void PlayTabSound(string soundId)
	{
		if (!(soundId == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(soundId);
		}
	}

	private void TweenButtonPosX(float desPosX)
	{
		KillTweener();
		float handleCurrentPosX = buttonRoot.anchoredPosition.x;
		float ratio = 0f;
		m_Tweener = DOTween.To(() => ratio, delegate(float x)
		{
			ratio = x;
			float num = EaseManager.Evaluate(ease, EaseManager.ToEaseFunction(ease), ratio, 1f, 0f, 0f);
			float num2 = handleCurrentPosX + (desPosX - handleCurrentPosX) * num;
			buttonRoot.anchoredPosition = new Vector2(num2, m_ButonPosY);
			frontTextRoot.anchoredPosition = new Vector2(-1f * num2, frontTextRoot.anchoredPosition.y);
		}, 1f, tweenTime);
	}

	void CustomRewiredInputModule.IPostInputProcessCallbacks.PostInputProcess()
	{
		if (!(DefaultSelectable.GetCurrentAutoNavigate() != GetComponentInParent<NavigatePanel>()))
		{
			int num = (int)currentTab;
			int num2 = num;
			if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_NextButton))
			{
				num2 = Mathf.Clamp(num + 1, 0, 3);
			}
			else if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_PrevButton))
			{
				num2 = Mathf.Clamp(num - 1, 0, 3);
			}
			if (num2 != num)
			{
				ChangeToTab((Tab)num2);
			}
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
		return UiHelperUtility.IsInteractableRecursively(m_SpriteButton);
	}
}
