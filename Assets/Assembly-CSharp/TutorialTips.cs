using System.Collections.Generic;
using System.Text.RegularExpressions;
using I2.Loc;
using Rewired;
using TMPro;
using Ui;
using Ui.GamepadIcon;
using UnityEngine.UI;

public class TutorialTips : WindowUiBase, GamepadManager.IControllerChangedCallbacks
{
	private TutorialType m_Task;

	private HashSet<int> m_ActionIds = new HashSet<int>();

	private List<int> m_JoystickIdentifierIds = new List<int>();

	private HashSet<string> m_JoystickIconIds = new HashSet<string>();

	public HorizontalLayoutGroup textHorizontalLayoutGroup;

	public string iconPrefix = "<space=0.15em><size=170%><sprite=";

	public string iconPostfix = "><size=100%><space=0.15em>";

	public string alphabetPrefix = "<color=\"red\"><i>";

	public string alphabetPostfix = "</i><color=#444A58>";

	public int paddingYIcon = 40;

	public int paddingYAlphabet = 40;

	public TemplateIconSettings templateIconSettings;

	public TextMeshProUGUI textMeshProUgui;

	private void Start()
	{
		SingletonMonoBehaviour<GamepadManager>.singleton.AddControllerChangedCallbacks(this);
	}

	protected override void OnDestroy()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RemoveControllerChangedCallbacks(this);
		}
		base.OnDestroy();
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
		textHorizontalLayoutGroup.padding.top = (str.Contains("<sprite=") ? paddingYIcon : paddingYAlphabet);
	}

	public void ShowTip(TutorialType tutorialType, GamepadManager.ControllerDeviceType deviceType = GamepadManager.ControllerDeviceType.Unknown)
	{
		m_Task = tutorialType;
		string text = $"TutorialTip/{tutorialType}";
		string text2 = LocalizationManager.GetTranslation(text);
		if (deviceType == GamepadManager.ControllerDeviceType.Unknown)
		{
			deviceType = SingletonMonoBehaviour<GamepadManager>.singleton.GetLastControllerDeviceType();
		}
		if (deviceType == GamepadManager.ControllerDeviceType.Keyboard && HelperUtil.GetMouseButtonCount() > 2 && LocalizationManager.TryGetTranslation(text + "_Mouse", out var Translation))
		{
			text2 = Translation;
		}
		if (text2 != null)
		{
			text2 = text2.Replace("[x]", SingletonMonoBehaviour<TutorialLevelManager>.singleton.GetCurrentGoalLeft.ToString());
			SetText(text2, deviceType);
		}
		else
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		}
	}

	public void ShowTip()
	{
		ShowTip(m_Task, SingletonMonoBehaviour<GamepadManager>.singleton.GetLastControllerDeviceType());
	}

	public void OnControllerChanged(Controller controller)
	{
		ShowTip(SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentTask, SingletonMonoBehaviour<GamepadManager>.singleton.GetControllerDeviceType(controller));
	}
}
