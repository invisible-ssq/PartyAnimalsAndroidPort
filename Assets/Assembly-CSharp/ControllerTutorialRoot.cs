using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using I2.Loc;
using Rewired;
using TMPro;
using Ui;
using Ui.GamepadIcon;
using UnityEngine;
using UnityEngine.UI;

public class ControllerTutorialRoot : WindowUiBase
{
	private enum TutorialType
	{
		Walk,
		Jump,
		Punch,
		HeadButt,
		Kick,
		Run,
		HeavyPunch,
		Roll,
		JumpKick,
		GrabThrow,
		Weapon,
		Climb
	}

	public SpriteButton closeButton;

	public SpriteButton walkButton;

	public SpriteButton jumpButton;

	public SpriteButton punchButton;

	public SpriteButton headbuttButton;

	public SpriteButton kickButton;

	public SpriteButton runButton;

	public SpriteButton heavyPunchButton;

	public SpriteButton rollButton;

	public SpriteButton jumpKickButton;

	public SpriteButton grabThrowButton;

	public SpriteButton weaponButton;

	public SpriteButton climbButton;

	public TextMeshProUGUI textMeshProUgui;

	public RawImage rawImage;

	public HorizontalLayoutGroup textHorizontalLayoutGroup;

	public string iconPrefix = "<space=0.15em><size=170%><sprite=";

	public string iconPostfix = "><size=100%><space=0.15em>";

	public string alphabetPrefix = "<color=\"red\"><i>";

	public string alphabetPostfix = "</i><color=#444A58>";

	public int paddingYIcon = 40;

	public int paddingYAlphabet = 40;

	public TemplateIconSettings templateIconSettings;

	public MediaPlayerCtrl mediaPlayerCtrl;

	private Dictionary<TutorialType, Text> textDic = new Dictionary<TutorialType, Text>();

	private HashSet<int> m_ActionIds = new HashSet<int>();

	private List<int> m_JoystickIdentifierIds = new List<int>();

	private HashSet<string> m_JoystickIconIds = new HashSet<string>();

	protected override void Awake()
	{
		base.Awake();
		SpriteButton spriteButton = closeButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnCloseButtonClicked));
		SpriteButton spriteButton2 = walkButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnWalkButtonClicked));
		SpriteButton spriteButton3 = jumpButton;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnJumpButtonClicked));
		SpriteButton spriteButton4 = punchButton;
		spriteButton4.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton4.onButtonClicked, new Action<bool>(OnPunchButtonClicked));
		SpriteButton spriteButton5 = headbuttButton;
		spriteButton5.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton5.onButtonClicked, new Action<bool>(OnHeadButtClicked));
		SpriteButton spriteButton6 = kickButton;
		spriteButton6.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton6.onButtonClicked, new Action<bool>(OnKickButtonClicked));
		SpriteButton spriteButton7 = runButton;
		spriteButton7.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton7.onButtonClicked, new Action<bool>(OnRunButtonClicked));
		SpriteButton spriteButton8 = heavyPunchButton;
		spriteButton8.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton8.onButtonClicked, new Action<bool>(OnHeavyPunchButtonClicked));
		SpriteButton spriteButton9 = rollButton;
		spriteButton9.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton9.onButtonClicked, new Action<bool>(OnRollButtonClicked));
		SpriteButton spriteButton10 = jumpKickButton;
		spriteButton10.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton10.onButtonClicked, new Action<bool>(OnJumpKickButtonClicked));
		SpriteButton spriteButton11 = grabThrowButton;
		spriteButton11.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton11.onButtonClicked, new Action<bool>(OnGrabThrowButtonClicked));
		SpriteButton spriteButton12 = weaponButton;
		spriteButton12.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton12.onButtonClicked, new Action<bool>(OnWeaponButtonClicked));
		SpriteButton spriteButton13 = climbButton;
		spriteButton13.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton13.onButtonClicked, new Action<bool>(OnClimbButtonClicked));
		textDic.Add(TutorialType.Walk, walkButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.Jump, jumpButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.Punch, punchButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.HeadButt, headbuttButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.Kick, kickButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.Run, runButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.HeavyPunch, heavyPunchButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.Roll, rollButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.JumpKick, jumpKickButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.GrabThrow, grabThrowButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.Weapon, weaponButton.GetComponentInChildren<Text>());
		textDic.Add(TutorialType.Climb, climbButton.GetComponentInChildren<Text>());
		Texture source = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Texture2D>("tutorial", "TutotialFirstFrame");
		Graphics.Blit(source, rawImage.texture as RenderTexture);
	}

	private void Start()
	{
		PlayVideo(TutorialType.Walk);
	}

	private void PlayVideo(TutorialType tutorialType)
	{
		mediaPlayerCtrl.Load($"{tutorialType}.mp4");
		string text = $"TutorialTip/{tutorialType}";
		string str = LocalizationManager.GetTranslation(text);
		GamepadManager.ControllerDeviceType lastControllerDeviceType = SingletonMonoBehaviour<GamepadManager>.singleton.GetLastControllerDeviceType();
		textHorizontalLayoutGroup.padding.top = ((lastControllerDeviceType == GamepadManager.ControllerDeviceType.Keyboard) ? paddingYAlphabet : paddingYIcon);
		if (lastControllerDeviceType == GamepadManager.ControllerDeviceType.Keyboard && HelperUtil.GetMouseButtonCount() > 2 && LocalizationManager.TryGetTranslation(text + "_Mouse", out var Translation))
		{
			str = Translation;
		}
		SetText(str, lastControllerDeviceType);
		foreach (KeyValuePair<TutorialType, Text> item in textDic)
		{
			if (item.Key == tutorialType)
			{
				item.Value.color = new Color(1f, 0.7921569f, 0.29803923f, 1f);
			}
			else
			{
				item.Value.color = new Color(4f / 15f, 0.2901961f, 0.34509805f, 1f);
			}
		}
	}

	private void SetText(string str, GamepadManager.ControllerDeviceType deviceType)
	{
		str = str.Replace("\\n", "\n");
		MatchCollection matchCollection = Regex.Matches(str, "\\{([^{}]*)\\}");
		foreach (Match item in matchCollection)
		{
			m_ActionIds.Clear();
			string value = item.Groups[1].Value;
			if (value == "Move")
			{
				m_ActionIds.Add(0);
				m_ActionIds.Add(1);
			}
			else
			{
				int actionId = ReInput.mapping.GetActionId(value);
				m_ActionIds.Add(actionId);
			}
			string replacement;
			if (deviceType == GamepadManager.ControllerDeviceType.Keyboard)
			{
				string text = string.Empty;
				foreach (int actionId2 in m_ActionIds)
				{
					string keyboardMouseIdentifierName = SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.GetKeyboardMouseIdentifierName(actionId2, iconPrefix, iconPostfix, alphabetPrefix, alphabetPostfix, templateIconSettings);
					if (!string.IsNullOrEmpty(keyboardMouseIdentifierName))
					{
						if (text != string.Empty)
						{
							text += ",";
						}
						text += keyboardMouseIdentifierName;
					}
				}
				replacement = text;
			}
			else
			{
				m_JoystickIconIds.Clear();
				string text2 = string.Empty;
				foreach (int actionId3 in m_ActionIds)
				{
					SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.GetJoystickIdentifierIds(actionId3, m_JoystickIdentifierIds);
					foreach (int joystickIdentifierId in m_JoystickIdentifierIds)
					{
						m_JoystickIconIds.Add(templateIconSettings.Get(joystickIdentifierId, deviceType));
					}
				}
				foreach (string joystickIconId in m_JoystickIconIds)
				{
					if (text2 != string.Empty)
					{
						text2 += ",";
					}
					text2 = text2 + iconPrefix + joystickIconId + iconPostfix;
				}
				replacement = text2;
			}
			str = Regex.Replace(str, item.Groups[0].Value, replacement);
		}
		textMeshProUgui.text = str;
	}

	private void OnCloseButtonClicked(bool isSelected)
	{
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	private void OnWalkButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.Walk);
	}

	private void OnJumpButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.Jump);
	}

	private void OnPunchButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.Punch);
	}

	private void OnHeadButtClicked(bool isSelected)
	{
		PlayVideo(TutorialType.HeadButt);
	}

	private void OnKickButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.Kick);
	}

	private void OnRunButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.Run);
	}

	private void OnHeavyPunchButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.HeavyPunch);
	}

	private void OnRollButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.Roll);
	}

	private void OnJumpKickButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.JumpKick);
	}

	private void OnGrabThrowButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.GrabThrow);
	}

	private void OnWeaponButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.Weapon);
	}

	private void OnClimbButtonClicked(bool isSelected)
	{
		PlayVideo(TutorialType.Climb);
	}

	protected override void FriendInvitationAcceptHandler()
	{
		OnCloseButtonClicked(isSelected: false);
	}
}
