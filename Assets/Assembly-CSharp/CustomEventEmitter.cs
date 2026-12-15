using System;
using Character;
using FMOD.Studio;
using FMODUnity;
using Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

public class CustomEventEmitter : MonoBehaviour, MainController.ISkinChangedCallbacks
{
	[Header("Hover")]
	public string overrideHoverId;

	public SoundInfoTemplate customHoverTemplate;

	[FormerlySerializedAs("overrideClickId")]
	[Header("Press")]
	public string overridePressId;

	[FormerlySerializedAs("customClickTemplate")]
	public SoundInfoTemplate customPressTemplate;

	[FormerlySerializedAs("overrideRightClickId")]
	[Header("Right Press")]
	public string overrideRightPressId;

	[FormerlySerializedAs("customRightClickTemplate")]
	public SoundInfoTemplate customRightPressTemplate;

	[Header("Release")]
	public string overrideReleaseId;

	public SoundInfoTemplate customReleaseTemplate;

	[Header("Right Release")]
	public string overrideRightReleaseId;

	[Header("LockButton")]
	public string lockStateRelease;

	public string unlockStateRelease;

	[Header("WaitingCharacterItem")]
	public string playerItemHover;

	public string playerItemPress;

	public string playerItemRelease;

	public string playerItemRightPress;

	public string playerItemRightRelease;

	public string emptyItemHover;

	public string emptyItemPress;

	public string emptyItemRelease;

	public string emptyItemRightPress;

	public string emptyItemRightRelease;

	[Header("Password")]
	public string backspaceId;

	public string inputId;

	public string wrongPasswordId;

	[Header("Ready")]
	public string readyId;

	public string unReadyId;

	[Header("SkinChange")]
	public string changeHero;

	public string changeColor;

	[Header("Others")]
	public string accountNameTipPopUp;

	public string lastStandNewScore;

	public string addGameMap;

	public string removeGameMap;

	public SoundInfoTemplate customFilterMenuPopsClose;

	public SoundInfoTemplate customFilterMenuPopsOpen;

	public SoundInfoTemplate customSearchInputCollapse;

	public SoundInfoTemplate customSearchInputExpand;

	[FormerlySerializedAs("clickSound")]
	public bool pressSound = true;

	[FormerlySerializedAs("rightClickSound")]
	public bool rightPressSound = false;

	public bool hoverSound = true;

	public bool releaseSound = true;

	public bool rightReleaseSound = false;

	private EventInstance m_CurrentEvent;

	private SpriteButton m_SpriteButton;

	private bool m_HasSpriteButton;

	private EventInstance m_HoverEvent;

	private MainController m_MainController;

	public string customPressId { get; set; }

	public string customHoverId { get; set; }

	public string customReleaseId { get; set; }

	public string customRightPressId { get; set; }

	public string customRightReleaseId { get; set; }

	public bool disableAllSounds { get; set; }

	private void Awake()
	{
		m_MainController = GetComponent<MainController>();
		if (m_MainController != null)
		{
			m_MainController.AddSkinChangedCallback(this);
		}
		m_SpriteButton = GetComponent<SpriteButton>();
		if (customPressTemplate != null)
		{
			customPressId = customPressTemplate.soundId;
		}
		else if (overridePressId != "")
		{
			customPressId = overridePressId;
		}
		else
		{
			customPressId = string.Empty;
		}
		if (customHoverTemplate != null)
		{
			customHoverId = customHoverTemplate.soundId;
		}
		else if (overrideHoverId != "")
		{
			customHoverId = overrideHoverId;
		}
		else
		{
			customHoverId = string.Empty;
		}
		if (customReleaseTemplate != null)
		{
			customReleaseId = customReleaseTemplate.soundId;
		}
		else if (overrideReleaseId != "")
		{
			customReleaseId = overrideReleaseId;
		}
		else
		{
			customReleaseId = string.Empty;
		}
		if (customRightPressTemplate != null)
		{
			customRightPressId = customRightPressTemplate.soundId;
		}
		else if (overrideRightPressId != "")
		{
			customRightPressId = overrideRightPressId;
		}
		else
		{
			customRightPressId = string.Empty;
		}
		if (overrideRightReleaseId != "")
		{
			customRightReleaseId = overrideRightReleaseId;
		}
		else
		{
			customRightReleaseId = string.Empty;
		}
		if (m_SpriteButton != null)
		{
			m_HasSpriteButton = true;
			if (hoverSound)
			{
				SpriteButton spriteButton = m_SpriteButton;
				spriteButton.onButtonEntered = (Action<bool>)Delegate.Combine(spriteButton.onButtonEntered, new Action<bool>(PlayHover));
				SpriteButton spriteButton2 = m_SpriteButton;
				spriteButton2.onButtonSelectedSound = (Action<bool>)Delegate.Combine(spriteButton2.onButtonSelectedSound, new Action<bool>(PlayHover));
				SpriteButton spriteButton3 = m_SpriteButton;
				spriteButton3.onButtonExited = (Action<bool>)Delegate.Combine(spriteButton3.onButtonExited, new Action<bool>(StopHover));
			}
			if (releaseSound)
			{
				SpriteButton spriteButton4 = m_SpriteButton;
				spriteButton4.onButtonUp = (Action<bool>)Delegate.Combine(spriteButton4.onButtonUp, new Action<bool>(PlayRelease));
				SpriteButton spriteButton5 = m_SpriteButton;
				spriteButton5.onButtonSubmitSound = (Action<bool>)Delegate.Combine(spriteButton5.onButtonSubmitSound, new Action<bool>(PlayRelease));
			}
			if (rightReleaseSound)
			{
				SpriteButton spriteButton6 = m_SpriteButton;
				spriteButton6.onRightButtonUp = (Action<bool>)Delegate.Combine(spriteButton6.onRightButtonUp, new Action<bool>(PlayRightRelease));
			}
		}
		else
		{
			m_HasSpriteButton = false;
			if (hoverSound)
			{
				EventTriggerListener eventTriggerListener = EventTriggerListener.Get(base.gameObject);
				eventTriggerListener.onEnter = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener.onEnter, new Action<PointerEventData>(PlayHover));
				EventTriggerListener eventTriggerListener2 = EventTriggerListener.Get(base.gameObject);
				eventTriggerListener2.onAxisSelect = (Action<AxisEventData>)Delegate.Combine(eventTriggerListener2.onAxisSelect, new Action<AxisEventData>(PlaySelect));
			}
			if (releaseSound)
			{
				EventTriggerListener eventTriggerListener3 = EventTriggerListener.Get(base.gameObject);
				eventTriggerListener3.onUp = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener3.onUp, new Action<PointerEventData>(PlayRelease));
				EventTriggerListener eventTriggerListener4 = EventTriggerListener.Get(base.gameObject);
				eventTriggerListener4.onSubmit = (Action<BaseEventData>)Delegate.Combine(eventTriggerListener4.onSubmit, new Action<BaseEventData>(PlayRelease));
			}
			if (rightReleaseSound)
			{
				EventTriggerListener eventTriggerListener5 = EventTriggerListener.Get(base.gameObject);
				eventTriggerListener5.onRightUp = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener5.onRightUp, new Action<PointerEventData>(PlayRightRelease));
			}
		}
	}

	private void Start()
	{
		if (!(customHoverId == ""))
		{
			m_HoverEvent = RuntimeManager.CreateInstance(Guid.Parse(customHoverId));
		}
	}

	private void OnDestroy()
	{
		if (m_MainController != null)
		{
			m_MainController.RemoveSkinChangedCallback(this);
		}
		m_HoverEvent.release();
	}

	private void Play(string id)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && (!m_HasSpriteButton || m_SpriteButton.needSound))
		{
			Guid result;
			if (id == "")
			{
				Debug.LogWarningFormat("[CustomEventEmitter] name: {0} has empty sound event", base.gameObject.name);
			}
			else if (!Guid.TryParse(id, out result))
			{
				Debug.LogWarningFormat("[CustomEventEmitter] name: {0} has invalid sound event guid: {1}", base.gameObject.name, id);
			}
			else if (!disableAllSounds && SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.PlayCustomEvent(m_CurrentEvent, result);
			}
		}
	}

	private void PlayHoverEvent()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && (!m_HasSpriteButton || m_SpriteButton.needSound) && !(customHoverId == "") && !disableAllSounds && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.PlayHoverEvent(m_HoverEvent);
		}
	}

	private void StopHoverEvent()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.StopHoverEvent(m_HoverEvent);
		}
	}

	private void PlayRightPress(PointerEventData obj)
	{
		PlayRightPress(obj: true);
	}

	private void PlayRightPress(bool obj)
	{
		if (!(customRightPressId == ""))
		{
			Play(customRightPressId);
		}
	}

	private void PlayHover(PointerEventData obj)
	{
		PlayHover(obj: true);
	}

	private void PlaySelect(AxisEventData obj)
	{
		PlayHover(obj: true);
	}

	public void PlayHover(bool obj)
	{
		if (!SingletonMonoBehaviour<SoundManager>.singleton.ignoreHoverSound)
		{
			PlayHoverEvent();
		}
	}

	private void StopHover(bool obj)
	{
		StopHoverEvent();
	}

	public void PlayRelease(bool obj)
	{
		if (customReleaseId != "")
		{
			Play(customReleaseId);
		}
	}

	private void PlayRelease(PointerEventData obj)
	{
		PlayRelease(obj: true);
	}

	private void PlayRelease(BaseEventData data)
	{
		PlayRelease(obj: true);
	}

	public void PlayRightRelease(bool obj)
	{
		if (customRightReleaseId != "")
		{
			Play(customRightReleaseId);
		}
	}

	private void PlayRightRelease(PointerEventData obj)
	{
		PlayRightRelease(obj: true);
	}

	private void PlayPress(PointerEventData obj)
	{
		PlayPress(obj: true);
	}

	public void PlayPress(bool obj)
	{
		if (!(customPressId == ""))
		{
			Play(customPressId);
		}
	}

	public void PlayFilterMenuPopsClose()
	{
		if (!(customFilterMenuPopsClose == null) && !(customFilterMenuPopsClose.soundId == ""))
		{
			Play(customFilterMenuPopsClose.soundId);
		}
	}

	public void PlayFilterMenuPopsOpen()
	{
		if (!(customFilterMenuPopsOpen == null) && !(customFilterMenuPopsOpen.soundId == ""))
		{
			Play(customFilterMenuPopsOpen.soundId);
		}
	}

	public void PlaySearchInputCollapse()
	{
		if (!(customSearchInputCollapse == null) && !(customSearchInputCollapse.soundId == ""))
		{
			Play(customSearchInputCollapse.soundId);
		}
	}

	public void PlaySearchInputExpand()
	{
		if (!(customSearchInputExpand == null) && !(customSearchInputExpand.soundId == ""))
		{
			Play(customSearchInputExpand.soundId);
		}
	}

	public void PlayLockButtonRelease(bool isLock)
	{
		string text = (isLock ? lockStateRelease : unlockStateRelease);
		if (!(text == ""))
		{
			Play(text);
		}
	}

	public void PlayCharacterItemHover(bool isEmpty)
	{
		string text = (isEmpty ? emptyItemHover : playerItemHover);
		if (!(text == ""))
		{
			Play(text);
		}
	}

	public void PlayCharacterItemPress(bool isEmpty)
	{
		string text = (isEmpty ? emptyItemPress : playerItemPress);
		if (!(text == ""))
		{
			Play(text);
		}
	}

	public void PlayCharacterItemRelease(bool isEmpty)
	{
		string text = (isEmpty ? emptyItemRelease : playerItemRelease);
		if (!(text == ""))
		{
			Play(text);
		}
	}

	public void PlayCharacterItemRightPress(bool isEmpty)
	{
		string text = (isEmpty ? emptyItemRightPress : playerItemRightPress);
		if (!(text == ""))
		{
			Play(text);
		}
	}

	public void PlayCharacterItemRightRelease(bool isEmpty)
	{
		string text = (isEmpty ? emptyItemRightRelease : playerItemRightRelease);
		if (!(text == ""))
		{
			Play(text);
		}
	}

	public void PlayPasswordInput()
	{
		if (!(inputId == ""))
		{
			Play(inputId);
		}
	}

	public void PlayPasswordBackspace()
	{
		if (!(backspaceId == ""))
		{
			Play(backspaceId);
		}
	}

	public void PlayWrongPassword()
	{
		if (!(wrongPasswordId == ""))
		{
			Play(wrongPasswordId);
		}
	}

	public void PlayAccountNameTipPopUp()
	{
		if (!(accountNameTipPopUp == ""))
		{
			Play(accountNameTipPopUp);
		}
	}

	public void PlayReadySound(bool isReady)
	{
		string text = (isReady ? readyId : unReadyId);
		if (!(text == ""))
		{
			Play(text);
		}
	}

	public void PlayChangeHeroSound()
	{
		if (!(changeHero == ""))
		{
			Play(changeHero);
		}
	}

	public void PlayChangeColorSound()
	{
		if (!(changeColor == ""))
		{
			Play(changeColor);
		}
	}

	public void PlayLastStandNewScoreSound()
	{
		if (!(lastStandNewScore == ""))
		{
			Play(lastStandNewScore);
		}
	}

	public void PlayGameMapSound(bool isAdd)
	{
		string id;
		if (isAdd)
		{
			if (addGameMap == "")
			{
				return;
			}
			id = addGameMap;
		}
		else
		{
			if (removeGameMap == "")
			{
				return;
			}
			id = removeGameMap;
		}
		Play(id);
	}

	void MainController.ISkinChangedCallbacks.OnSkinChanged(MainController mainController, SkinColorData oriSkinColorData, SkinColorData newSkinColorData)
	{
		if (mainController.isSelfControlled && mainController.clientId != "AiClientId" && oriSkinColorData.skinName != null)
		{
			if (oriSkinColorData.skinName != newSkinColorData.skinName)
			{
				PlayChangeHeroSound();
			}
			else if (oriSkinColorData.skinColorName != newSkinColorData.skinColorName)
			{
				PlayChangeColorSound();
			}
		}
	}
}
