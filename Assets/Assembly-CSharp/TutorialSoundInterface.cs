using System;
using System.Collections.Generic;
using SystemConfig;
using FMOD.Studio;
using I2.Loc;
using TMPro;
using Ui;
using UnityEngine;

public class TutorialSoundInterface : SingletonMonoBehaviour<TutorialSoundInterface>
{
	private Action m_OnPlayFinishedAction;

	public string walkSoundId;

	public string rotateCameraSoundId;

	public string statusBarSoundId;

	public string statusBar2SoundId;

	public string runSoundId;

	public string jumpSoundId;

	public string grabSoundId;

	public string grab2SoundId;

	public string carrySoundId;

	public string grabThrowSoundId;

	public string punchSoundId;

	public string headbuttSoundId;

	public string heavyPunchSoundId;

	public string passOutSoundId;

	public string jumpKickSoundId;

	public string breakGlassSoundId;

	public string pickUpWeaponSoundId;

	public string releaseHoldSoundId;

	public string weaponAttackSoundId;

	public string dropWeaponSoundId;

	public string rollSoundId;

	public string climbSoundId;

	public string aiFightSoundId;

	public string aiPassOutSoundId;

	public string beatAiSoundId;

	public string pickPlayerNameSoundId;

	public string finishSoundId;

	private Dictionary<TutorialType, string> m_TutorialTypeToSoundId = new Dictionary<TutorialType, string>();

	private EventInstance m_EventInstance;

	private bool m_LastFrameIsPlaying;

	public TextMeshProUGUI m_Subtitle;

	private Canvas m_MainCanvas;

	private const string kLanguageIndexParam = "LanguageIndex";

	private int m_LanguageIndex = 0;

	private void Start()
	{
		m_TutorialTypeToSoundId.Add(TutorialType.Walk, walkSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.RotateCamera, rotateCameraSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.StatusBar, statusBarSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.StatusBar2, statusBar2SoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.Run, runSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.Jump, jumpSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.Grab, grabSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.Grab2, grab2SoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.Carry, carrySoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.GrabThrow, grabThrowSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.Punch, punchSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.Headbutt, headbuttSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.HeavyPunch, heavyPunchSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.PassOut, passOutSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.JumpKick, jumpKickSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.BreakGlass, breakGlassSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.PickUpWeapon, pickUpWeaponSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.ReleaseHold, releaseHoldSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.WeaponAttack, weaponAttackSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.DropWeapon, dropWeaponSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.Roll, rollSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.Climb, climbSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.AiFight, aiFightSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.AiPassOut, aiPassOutSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.BeatAi, beatAiSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.PickPlayerName, pickPlayerNameSoundId);
		m_TutorialTypeToSoundId.Add(TutorialType.Finish, finishSoundId);
		m_MainCanvas = GameObject.Find("MainCanvas").GetComponent<Canvas>();
		switch (AutoCreateSingleton<DisplayConfig>.singleton.language)
		{
		case Language.English:
			m_LanguageIndex = 0;
			break;
		case Language.ChineseSimplified:
			m_LanguageIndex = 1;
			break;
		case Language.ChineseTraditional:
			m_LanguageIndex = 1;
			break;
		default:
			m_LanguageIndex = 0;
			break;
		}
	}

	private void Update()
	{
		if (m_EventInstance.isValid())
		{
			m_EventInstance.getPlaybackState(out var state);
			if (m_LastFrameIsPlaying && state == PLAYBACK_STATE.STOPPED)
			{
				m_OnPlayFinishedAction?.Invoke();
			}
			m_LastFrameIsPlaying = state != PLAYBACK_STATE.STOPPED;
		}
		else
		{
			m_LastFrameIsPlaying = false;
		}
	}

	public bool PlayNarration(TutorialType tutorialType, bool showTipImmediate, Action OnPlayFinishedAction)
	{
		Debug.Log($"[TutorialSoundInterface] PlayNarration tutorialType:{tutorialType}");
		m_OnPlayFinishedAction = null;
		if (!m_TutorialTypeToSoundId.ContainsKey(tutorialType))
		{
			return false;
		}
		SingletonMonoBehaviour<SoundManager>.singleton.Stop2DSoundControlled(m_EventInstance, release: true);
		string soundId = m_TutorialTypeToSoundId[tutorialType];
		m_TutorialTypeToSoundId.Remove(tutorialType);
		if (!SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(soundId, out m_EventInstance))
		{
			return false;
		}
		m_EventInstance.setParameterByName("LanguageIndex", m_LanguageIndex);
		SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundControlled(m_EventInstance);
		SingletonMonoBehaviour<TutorialVideoManager>.singleton.PlayVideo(tutorialType);
		ShowSubtitle(tutorialType);
		SingletonMonoBehaviour<TutorialLevelManager>.singleton.ShowTutorialTip(tutorialType);
		m_OnPlayFinishedAction = (Action)Delegate.Combine(m_OnPlayFinishedAction, OnPlayFinishedAction);
		return true;
	}

	public void ShowSubtitle(TutorialType tutorialType)
	{
		if (m_Subtitle == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "menuui";
			createUiItemTask.assetName = "TutorialSubtitle";
			createUiItemTask.parentTransform = m_MainCanvas.transform;
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_Subtitle = gameObject.GetComponentInChildren<TextMeshProUGUI>();
		}
		string term = $"TutorialSubtitle/{tutorialType}";
		string translation = LocalizationManager.GetTranslation(term);
		if (translation != null)
		{
			m_Subtitle.text = translation;
		}
	}

	public void HideSubtitle()
	{
		if (m_Subtitle != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_Subtitle.transform.parent.gameObject);
			m_Subtitle = null;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (m_EventInstance.isValid() && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop2DSoundControlled(m_EventInstance, release: true);
		}
	}
}
