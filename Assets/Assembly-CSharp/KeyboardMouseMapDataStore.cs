using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using Rewired;
using Ui.GamepadIcon;
using UnityEngine;

public class KeyboardMouseMapDataStore : ControllerMapDataStore
{
	private ControllerType m_ControllerType;

	private const string kKeyboardMouseMapVersionKey = "KM Version";

	private const uint kKeyboardMouseMapVersion = 2u;

	public KeyboardMouseMapDataStore(ControllerType controllerType)
	{
		m_ControllerType = controllerType;
	}

	private string GetKey(int categoryId)
	{
		return string.Concat(m_ControllerType, "_Map_Category_", categoryId);
	}

	public override void Initialize(Player player)
	{
		base.Initialize(player);
		LoadMaps(resetIfNoPreviousSetting: false);
	}

	public override void LoadMaps(bool resetIfNoPreviousSetting)
	{
		if (!PlayerPrefs.HasKey(GetKey(0)) || (long)PlayerPrefs.GetInt("KM Version", 0) < 2L)
		{
			if (resetIfNoPreviousSetting)
			{
				ClearMap();
			}
			return;
		}
		int[] assignableCategoryIds = m_AssignableCategoryIds;
		foreach (int categoryId in assignableCategoryIds)
		{
			LoadMap(categoryId);
		}
	}

	private void LoadMap(int categoryId)
	{
		string key = GetKey(categoryId);
		if (PlayerPrefs.HasKey(key))
		{
			string @string = PlayerPrefs.GetString(key);
			ControllerMap mapToAllPlayers = ControllerMap.CreateFromXml(m_ControllerType, @string);
			SetMapToAllPlayers(mapToAllPlayers);
		}
	}

	public override void ClearMap()
	{
		int[] assignableCategoryIds = m_AssignableCategoryIds;
		foreach (int categoryId in assignableCategoryIds)
		{
			PlayerPrefs.DeleteKey(GetKey(categoryId));
		}
		IList<Player> allPlayers = ReInput.players.AllPlayers;
		for (int j = 0; j < allPlayers.Count; j++)
		{
			Player player = allPlayers[j];
			player.controllers.maps.LoadDefaultMaps(m_ControllerType);
		}
	}

	public void SaveMap()
	{
		if (ReInput.isReady && m_Player != null)
		{
			int[] assignableCategoryIds = m_AssignableCategoryIds;
			foreach (int categoryId in assignableCategoryIds)
			{
				ControllerMap firstMapInCategory = m_Player.controllers.maps.GetFirstMapInCategory(m_ControllerType, 0, categoryId);
				PlayerPrefs.SetString(GetKey(categoryId), firstMapInCategory.ToXmlString());
				SetMapToAllPlayers(firstMapInCategory);
			}
			PlayerPrefs.SetInt("KM Version", 2);
		}
	}

	private void SetMapToAllPlayers(ControllerMap controllerMap)
	{
		if (controllerMap != null)
		{
			string xmlString = controllerMap.ToXmlString();
			Player player = ReInput.players.GetPlayer(0);
			if (m_ControllerType == ControllerType.Mouse)
			{
				player?.controllers.maps.AddMapFromXml(ControllerType.Mouse, 0, xmlString);
			}
			else
			{
				player?.controllers.maps.AddMap(ControllerType.Keyboard, 0, controllerMap);
			}
			Player systemPlayer = ReInput.players.GetSystemPlayer();
			if (m_ControllerType == ControllerType.Mouse)
			{
				systemPlayer?.controllers.maps.AddMapFromXml(ControllerType.Mouse, 0, xmlString);
			}
			else
			{
				systemPlayer?.controllers.maps.AddMap(ControllerType.Keyboard, 0, controllerMap);
			}
		}
	}

	public ActionElementMap[] GetElementMaps(int actionId)
	{
		ControllerMap controllerMap = null;
		return ((actionId != 35 && actionId != 79) ? m_Player.controllers.maps.GetFirstMapInCategory(m_ControllerType, 0, 0) : m_Player.controllers.maps.GetFirstMapInCategory(m_ControllerType, 0, 9))?.GetElementMapsWithAction(actionId);
	}

	public string GetKeyboardMouseIdentifierName(ActionElementMap[] elementMaps, string iconPrefix, string iconPostfix, string alphabetPrefix, string alphabetPostfix, TemplateIconSettings templateIconSettings)
	{
		if (elementMaps == null || elementMaps.Length < 1)
		{
			return string.Empty;
		}
		string text = string.Empty;
		foreach (ActionElementMap actionElementMap in elementMaps)
		{
			if (text != string.Empty)
			{
				text += ",";
			}
			if (m_ControllerType == ControllerType.Keyboard)
			{
				string text2 = KeyboardIdentifierConverter.Convert(actionElementMap.elementIdentifierName);
				text = ((!LocalizationManager.TryGetTranslation("Options/" + text2, out var Translation)) ? (text + alphabetPrefix + text2 + alphabetPostfix) : (text + alphabetPrefix + Translation + alphabetPostfix));
				continue;
			}
			string identifier = actionElementMap.elementIdentifierName.ToLower();
			string mouseSprite = GetMouseSprite(identifier, templateIconSettings);
			if (!string.IsNullOrEmpty(mouseSprite))
			{
				text = text + iconPrefix + mouseSprite + iconPostfix;
			}
			string mouseText = GetMouseText(identifier);
			if (!string.IsNullOrEmpty(mouseText))
			{
				text = text + alphabetPrefix + mouseText + alphabetPostfix;
			}
		}
		return text;
	}

	private string GetMouseSprite(string identifier, TemplateIconSettings templateIconSettings)
	{
		if (templateIconSettings == null)
		{
			return string.Empty;
		}
		if (identifier.Contains("left"))
		{
			return templateIconSettings.mouseLeft.ToString();
		}
		if (identifier.Contains("right"))
		{
			return templateIconSettings.mouseRight.ToString();
		}
		if (identifier.Contains("wheel"))
		{
			return templateIconSettings.mouseMiddle.ToString();
		}
		if (identifier.Contains("3"))
		{
			return templateIconSettings.mouseMiddle.ToString();
		}
		return templateIconSettings.mouseSide.ToString();
	}

	private string GetMouseText(string identifier)
	{
		if (identifier.Contains("wheel"))
		{
			return identifier.Contains("up") ? "↑" : "↓";
		}
		if (identifier.Contains("3"))
		{
			return string.Empty;
		}
		return identifier.Where(char.IsDigit).Aggregate(string.Empty, (string current, char c) => current + c);
	}
}
