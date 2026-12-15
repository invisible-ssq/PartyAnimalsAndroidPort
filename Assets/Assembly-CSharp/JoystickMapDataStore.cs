using System.Collections.Generic;
using Rewired;
using UnityEngine;

public class JoystickMapDataStore : ControllerMapDataStore
{
	private readonly ControllerTemplateMap[] m_DefaultTemplateMaps = new ControllerTemplateMap[3];

	private readonly ControllerTemplateMap[] m_SavedTemplateMaps = new ControllerTemplateMap[3];

	private const string kJoystickMapVersionKey = "Joystick Version";

	private const uint kJoystickMapVersion = 2u;

	private string GetKey(int categoryId)
	{
		return "Joystick_Map_Category_" + categoryId;
	}

	public override void Initialize(Player player)
	{
		base.Initialize(player);
		for (int i = 0; i < 3; i++)
		{
			m_DefaultTemplateMaps[i] = ReInput.mapping.GetControllerTemplateMapInstance(GamepadTemplate.typeGuid, m_AssignableCategoryIds[i], 0);
		}
		LoadMaps(resetIfNoPreviousSetting: false);
	}

	public override void LoadMaps(bool resetIfNoPreviousSetting)
	{
		if (!PlayerPrefs.HasKey(GetKey(0)) || (long)PlayerPrefs.GetInt("Joystick Version", 0) < 2L)
		{
			if (resetIfNoPreviousSetting)
			{
				ClearMap();
			}
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			if (PlayerPrefs.HasKey(GetKey(m_AssignableCategoryIds[i])))
			{
				string @string = PlayerPrefs.GetString(GetKey(m_AssignableCategoryIds[i]));
				m_SavedTemplateMaps[i] = ControllerTemplateMap.FromXml(@string);
				SetMapToAllPlayers(m_SavedTemplateMaps[i]);
			}
		}
	}

	public override void ClearMap()
	{
		for (int i = 0; i < 3; i++)
		{
			m_SavedTemplateMaps[i] = null;
			PlayerPrefs.DeleteKey(GetKey(m_AssignableCategoryIds[i]));
		}
		IList<Player> allPlayers = ReInput.players.AllPlayers;
		for (int j = 0; j < allPlayers.Count; j++)
		{
			Player player = allPlayers[j];
			player.controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
		}
	}

	public void SaveMap(Controller controller)
	{
		if (ReInput.isReady && m_Player != null && controller != null && controller.type == ControllerType.Joystick && controller.templateCount != 0)
		{
			for (int i = 0; i < 3; i++)
			{
				m_SavedTemplateMaps[i] = SaveMap(controller, m_AssignableCategoryIds[i]);
			}
		}
	}

	private ControllerTemplateMap SaveMap(Controller controller, int category)
	{
		ControllerMap firstMapInCategory = m_Player.controllers.maps.GetFirstMapInCategory(controller, category);
		if (firstMapInCategory == null)
		{
			return null;
		}
		IControllerTemplate controllerTemplate = controller.Templates[0];
		ControllerTemplateMap controllerTemplateMap = firstMapInCategory.ToControllerTemplateMap(controllerTemplate.typeGuid);
		PlayerPrefs.SetString(GetKey(category), controllerTemplateMap.ToXmlString());
		SetMapToAllPlayers(controllerTemplateMap);
		PlayerPrefs.SetInt("Joystick Version", 2);
		return controllerTemplateMap;
	}

	private void SetMapToAllPlayers(ControllerTemplateMap templateMap)
	{
		if (templateMap == null)
		{
			return;
		}
		IList<Player> allPlayers = ReInput.players.AllPlayers;
		for (int i = 0; i < allPlayers.Count; i++)
		{
			Player player = allPlayers[i];
			IList<Joystick> joysticks = player.controllers.Joysticks;
			for (int j = 0; j < joysticks.Count; j++)
			{
				Joystick joystick = joysticks[j];
				if (joystick.templateCount != 0)
				{
					player.controllers.maps.AddMap(joystick.type, joystick.id, templateMap.ToControllerMap(joystick));
				}
			}
		}
	}

	public void SetJoystickMapToPlayer(Player player, Joystick joystick)
	{
		if (player == null || joystick == null || joystick.templateCount == 0)
		{
			return;
		}
		ControllerTemplateMap[] savedTemplateMaps = m_SavedTemplateMaps;
		foreach (ControllerTemplateMap controllerTemplateMap in savedTemplateMaps)
		{
			if (controllerTemplateMap != null)
			{
				player.controllers.maps.AddMap(joystick.type, joystick.id, controllerTemplateMap.ToControllerMap(joystick));
			}
		}
	}

	public void GetIdentifierIds(int actionId, List<int> res)
	{
		res.Clear();
		for (int i = 0; i < 3; i++)
		{
			ControllerTemplateMap controllerTemplateMap = m_SavedTemplateMaps[i] ?? m_DefaultTemplateMaps[i];
			if (controllerTemplateMap == null)
			{
				continue;
			}
			IList<ControllerTemplateActionElementMap> elementMaps = controllerTemplateMap.ElementMaps;
			bool flag = false;
			for (int j = 0; j < elementMaps.Count; j++)
			{
				if (elementMaps[j].actionId == actionId)
				{
					res.Add(elementMaps[j].elementIdentifierId);
					flag = true;
				}
			}
			if (flag)
			{
				break;
			}
		}
	}
}
