using System;
using System.Collections.Generic;
using System.Text;
using I2.Loc;
using Network;
using UnityEngine;

namespace Ui;

public class RoomSettingRoot : WindowUiBase, OptionsItemSwitchOnOff.IStateChangedCallbacks, OptionsItemSwitchListBox.IValueChangedCallbacks, RoomInfo.IRoomSettingChangedCallback
{
	public OptionsItemSwitchOnOff reselectCharacterEveryGame;

	public OptionsItemSwitchOnOff teamSizeBalancing;

	public OptionsItemSwitchOnOff disableKnockOut;

	public OptionsItemSwitchOnOff disableWeapon;

	public OptionsItemSwitchListBox gameLength;

	public OptionsItemSwitchListBox maximumHp;

	public OptionsItemSwitchListBox maximumStamina;

	public OptionsItemSwitchListBox staminaRegenerationSpeed;

	public SpriteButton cancelButton;

	public SpriteButton closeButton;

	public SpriteButton resetButton;

	public SpriteButton applyButton;

	private RoomInfo m_InitRoomInfo = new RoomInfo();

	private RoomInfo m_RoomInfo = new RoomInfo();

	private void Start()
	{
		reselectCharacterEveryGame.SetDisabledImmediately(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType == GlobalVariables.GameModeType.RandomTeam);
		BackUpInitValue();
		reselectCharacterEveryGame.AddStateChangedCallback(this);
		teamSizeBalancing.AddStateChangedCallback(this);
		disableKnockOut.AddStateChangedCallback(this);
		disableWeapon.AddStateChangedCallback(this);
		gameLength.AddValueChangedCallback(this);
		maximumHp.AddValueChangedCallback(this);
		maximumStamina.AddValueChangedCallback(this);
		staminaRegenerationSpeed.AddValueChangedCallback(this);
		gameLength.SetOptions(new List<string>
		{
			HelperUtil.kFiftyPercent,
			HelperUtil.kOneHundredPercent,
			HelperUtil.kOneHundredAndFiftyPercent
		});
		maximumHp.SetOptions(new List<string>
		{
			HelperUtil.kOnePercent,
			HelperUtil.kFiftyPercent,
			HelperUtil.kOneHundredPercent,
			HelperUtil.kTwoHundredPercent
		});
		maximumStamina.SetOptions(new List<string>
		{
			HelperUtil.kFiftyPercent,
			HelperUtil.kOneHundredPercent,
			HelperUtil.kTwoHundredPercent
		});
		staminaRegenerationSpeed.SetOptions(new List<string>
		{
			HelperUtil.kFiftyPercent,
			HelperUtil.kOneHundredPercent,
			HelperUtil.kTwoHundredPercent
		});
		SpriteButton spriteButton = closeButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnCloseButtonClicked));
		SpriteButton spriteButton2 = cancelButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnCloseButtonClicked));
		SpriteButton spriteButton3 = resetButton;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnResetButtonClicked));
		SpriteButton spriteButton4 = applyButton;
		spriteButton4.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton4.onButtonClicked, new Action<bool>(OnApplyButtonClicked));
		m_RoomInfo.AddRoomSettingChangedCallback(this);
		InitState();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (reselectCharacterEveryGame != null)
		{
			reselectCharacterEveryGame.RemoveStateChangedCallback(this);
		}
		if (teamSizeBalancing != null)
		{
			teamSizeBalancing.RemoveStateChangedCallback(this);
		}
		if (disableKnockOut != null)
		{
			disableKnockOut.RemoveStateChangedCallback(this);
		}
		if (disableWeapon != null)
		{
			disableWeapon.RemoveStateChangedCallback(this);
		}
		if (gameLength != null)
		{
			gameLength.RemoveValueChangedCallback(this);
		}
		if (maximumHp != null)
		{
			maximumHp.RemoveValueChangedCallback(this);
		}
		if (maximumStamina != null)
		{
			maximumStamina.RemoveValueChangedCallback(this);
		}
		if (staminaRegenerationSpeed != null)
		{
			staminaRegenerationSpeed.RemoveValueChangedCallback(this);
		}
		m_RoomInfo?.RemoveRoomSettingChangedCallback(this);
	}

	protected virtual void InitState()
	{
		reselectCharacterEveryGame.SetState(m_InitRoomInfo.reselectCharacterEveryGame);
		teamSizeBalancing.SetState(m_InitRoomInfo.teamSizeBalancing);
		disableKnockOut.SetState(m_InitRoomInfo.isImmuneToDizzy);
		disableWeapon.SetState(m_InitRoomInfo.disableWeapon);
		gameLength.SetValue(HelperUtil.FloatToString(m_InitRoomInfo.gameTimeRatio));
		maximumHp.SetValue(HelperUtil.FloatToString(m_InitRoomInfo.maxHealthRatio));
		maximumStamina.SetValue(HelperUtil.FloatToString(m_InitRoomInfo.maxPowerRatio));
		staminaRegenerationSpeed.SetValue(HelperUtil.FloatToString(m_InitRoomInfo.powerRegenRatio));
	}

	protected virtual void BackUpInitValue()
	{
		m_InitRoomInfo.reselectCharacterEveryGame = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.reselectCharacterEveryGame;
		m_InitRoomInfo.teamSizeBalancing = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.teamSizeBalancing;
		m_InitRoomInfo.isImmuneToDizzy = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.isImmuneToDizzy;
		m_InitRoomInfo.disableWeapon = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.disableWeapon;
		m_InitRoomInfo.gameTimeRatio = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.gameTimeRatio;
		m_InitRoomInfo.maxHealthRatio = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxHealthRatio;
		m_InitRoomInfo.maxPowerRatio = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxPowerRatio;
		m_InitRoomInfo.powerRegenRatio = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.powerRegenRatio;
		m_RoomInfo.CloneValue(m_InitRoomInfo);
	}

	protected virtual void RevertToInitValue()
	{
	}

	public virtual void SaveValue()
	{
	}

	protected virtual void ResetValue()
	{
		m_RoomInfo.reselectCharacterEveryGame = SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType == GlobalVariables.GameModeType.RandomTeam || true;
		m_RoomInfo.teamSizeBalancing = false;
		m_RoomInfo.isImmuneToDizzy = false;
		m_RoomInfo.disableWeapon = false;
		m_RoomInfo.gameTimeRatio = 1f;
		m_RoomInfo.maxHealthRatio = 1f;
		m_RoomInfo.maxPowerRatio = 1f;
		m_RoomInfo.powerRegenRatio = 1f;
	}

	private void OnChangeModeAndMapButtonClicked(bool isSelected)
	{
	}

	private void OnCloseButtonClicked(bool isSelected)
	{
		if (IsValueChanged())
		{
			HideUiItemTask hideUiItemTask = default(HideUiItemTask);
			hideUiItemTask.go = base.gameObject;
			hideUiItemTask.completeAction = delegate
			{
				string discard_unsaved_changes_ = ScriptLocalization.MessageBox.Discard_unsaved_changes_;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowMessgeBox(discard_unsaved_changes_, delegate(bool isOk)
				{
					if (isOk)
					{
						RevertToInitValue();
						DestroySelf(immediately: true);
					}
					else
					{
						base.gameObject.transform.SetAsLastSibling();
						AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(base.gameObject, null, slideAnimOnly: true);
					}
				});
			};
			hideUiItemTask.needDestroy = false;
			hideUiItemTask.animationType = UiBaseAnimation.UiAnimationType.Slide;
			HideUiItemTask hideUiItemTask2 = hideUiItemTask;
			AutoCreateSingleton<UiRootController>.singleton.HideUiItem(hideUiItemTask2);
		}
		else
		{
			RevertToInitValue();
			DestroySelf();
		}
	}

	private void OnResetButtonClicked(bool isSelected)
	{
		ResetValue();
		string settings_are_successfully_reset = ScriptLocalization.Tips.Settings_are_successfully_reset;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(settings_are_successfully_reset);
	}

	private void OnApplyButtonClicked(bool isSelected)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0}={1}|", "RC", m_RoomInfo.reselectCharacterEveryGame);
		stringBuilder.AppendFormat("{0}={1}|", "TB", m_RoomInfo.teamSizeBalancing);
		stringBuilder.AppendFormat("{0}={1}|", "DKO", m_RoomInfo.isImmuneToDizzy);
		stringBuilder.AppendFormat("{0}={1}|", "DW", m_RoomInfo.disableWeapon);
		stringBuilder.AppendFormat("{0}={1}|", "GL", HelperUtil.PercentToInt(m_RoomInfo.gameTimeRatio));
		stringBuilder.AppendFormat("{0}={1}|", "MH", HelperUtil.PercentToInt(m_RoomInfo.maxHealthRatio));
		stringBuilder.AppendFormat("{0}={1}|", "MS", HelperUtil.PercentToInt(m_RoomInfo.maxPowerRatio));
		stringBuilder.AppendFormat("{0}={1}|", "SRS", HelperUtil.PercentToInt(m_RoomInfo.powerRegenRatio));
		EventSender.SendClientToServerEvent(ServerEventId.UpdateRoomSettings, stringBuilder.ToString());
		string changes_are_saved_successfully = ScriptLocalization.Tips.Changes_are_saved_successfully;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(changes_are_saved_successfully);
		DestroySelf();
	}

	private void DestroySelf(bool immediately = false)
	{
		Debug.LogFormat("[RoomSettingRoot] DestroySelf");
		if (immediately || AutoCreateSingleton<UiRootController>.singleton == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		}
	}

	private bool IsValueChanged()
	{
		return m_RoomInfo.reselectCharacterEveryGame != m_InitRoomInfo.reselectCharacterEveryGame || m_RoomInfo.teamSizeBalancing != m_InitRoomInfo.teamSizeBalancing || m_RoomInfo.isImmuneToDizzy != m_InitRoomInfo.isImmuneToDizzy || m_RoomInfo.disableWeapon != m_InitRoomInfo.disableWeapon || m_RoomInfo.gameTimeRatio != m_InitRoomInfo.gameTimeRatio || m_RoomInfo.maxHealthRatio != m_InitRoomInfo.maxHealthRatio || m_RoomInfo.maxPowerRatio != m_InitRoomInfo.maxPowerRatio || m_RoomInfo.powerRegenRatio != m_InitRoomInfo.powerRegenRatio;
	}

	protected override void FriendInvitationAcceptHandler()
	{
		OnApplyButtonClicked(isSelected: false);
	}

	void OptionsItemSwitchOnOff.IStateChangedCallbacks.OnStateChanged(OptionsItemSwitchOnOff optionsItemSwitchOnOff, bool newState)
	{
		if (optionsItemSwitchOnOff == reselectCharacterEveryGame)
		{
			m_RoomInfo.reselectCharacterEveryGame = newState;
		}
		else if (optionsItemSwitchOnOff == teamSizeBalancing)
		{
			m_RoomInfo.teamSizeBalancing = newState;
		}
		else if (optionsItemSwitchOnOff == disableKnockOut)
		{
			m_RoomInfo.isImmuneToDizzy = newState;
		}
		else if (optionsItemSwitchOnOff == disableWeapon)
		{
			m_RoomInfo.disableWeapon = newState;
		}
	}

	void OptionsItemSwitchListBox.IValueChangedCallbacks.OnValueChanged(OptionsItemSwitchListBox optionsItemSwitchListBox, string newValue, int index)
	{
		if (optionsItemSwitchListBox == gameLength)
		{
			m_RoomInfo.gameTimeRatio = HelperUtil.StringToFloat(newValue);
		}
		else if (optionsItemSwitchListBox == maximumHp)
		{
			m_RoomInfo.maxHealthRatio = HelperUtil.StringToFloat(newValue);
		}
		else if (optionsItemSwitchListBox == maximumStamina)
		{
			m_RoomInfo.maxPowerRatio = HelperUtil.StringToFloat(newValue);
		}
		else if (optionsItemSwitchListBox == staminaRegenerationSpeed)
		{
			m_RoomInfo.powerRegenRatio = HelperUtil.StringToFloat(newValue);
		}
	}

	void RoomInfo.IRoomSettingChangedCallback.OnRoomSettingChanged(RoomInfo.ChangeType type)
	{
		switch (type)
		{
		case RoomInfo.ChangeType.ReselectCharacter:
			reselectCharacterEveryGame.TweenToState(m_RoomInfo.reselectCharacterEveryGame);
			break;
		case RoomInfo.ChangeType.TeamBalancing:
			teamSizeBalancing.TweenToState(m_RoomInfo.teamSizeBalancing);
			break;
		case RoomInfo.ChangeType.DisableKnockOut:
			disableKnockOut.TweenToState(m_RoomInfo.isImmuneToDizzy);
			break;
		case RoomInfo.ChangeType.DisableWeapon:
			disableWeapon.TweenToState(m_RoomInfo.disableWeapon);
			break;
		case RoomInfo.ChangeType.GameLength:
			gameLength.SetValue(HelperUtil.FloatToString(m_RoomInfo.gameTimeRatio));
			break;
		case RoomInfo.ChangeType.MaximumHp:
			maximumHp.SetValue(HelperUtil.FloatToString(m_RoomInfo.maxHealthRatio));
			break;
		case RoomInfo.ChangeType.MaximumStamina:
			maximumStamina.SetValue(HelperUtil.FloatToString(m_RoomInfo.maxPowerRatio));
			break;
		case RoomInfo.ChangeType.StaminaRegenSpeed:
			staminaRegenerationSpeed.SetValue(HelperUtil.FloatToString(m_RoomInfo.powerRegenRatio));
			break;
		}
	}
}
