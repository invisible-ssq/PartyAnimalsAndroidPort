using System.Collections.Generic;
using SystemConfig;
using Rewired;
using Ui.GamepadIcon;

public class GamepadDataStore
{
	private JoystickMapDataStore m_JoystickMapDataStore = new JoystickMapDataStore();

	private KeyboardMouseMapDataStore m_KeyboardMapDataStore = new KeyboardMouseMapDataStore(ControllerType.Keyboard);

	private KeyboardMouseMapDataStore m_MouseMapDataStore = new KeyboardMouseMapDataStore(ControllerType.Mouse);

	private const string kControllerSection = "Controller";

	private const string kMouseSensitivityMultiplierKey = "Mouse Sensitivity";

	private float m_DefaultMouseSensitivity = 0.3f;

	private float m_MouseSensitivityMultiplier = 1f;

	public float mouseSensitivityMultiplier => m_MouseSensitivityMultiplier;

	public void Initialize()
	{
		Player systemPlayer = ReInput.players.GetSystemPlayer();
		m_MouseMapDataStore.Initialize(systemPlayer);
		m_KeyboardMapDataStore.Initialize(systemPlayer);
		m_JoystickMapDataStore.Initialize(systemPlayer);
		InputBehavior systemPlayerInputBehavior = ReInput.mapping.GetSystemPlayerInputBehavior(0);
		m_DefaultMouseSensitivity = systemPlayerInputBehavior.mouseXYAxisSensitivity;
		m_MouseSensitivityMultiplier = global::SystemConfig.SystemConfig.GetFloat("Controller", "Mouse Sensitivity", 1f);
		SetMouseSensitivity();
	}

	public void SaveControllerMaps(Controller controller)
	{
		m_MouseMapDataStore.SaveMap();
		m_KeyboardMapDataStore.SaveMap();
		m_JoystickMapDataStore.SaveMap(controller);
		ClearTempData();
	}

	public void SaveTempMap(ControllerType controllerType)
	{
		if (controllerType == ControllerType.Mouse)
		{
			m_MouseMapDataStore.isMapChanged = true;
		}
		if (controllerType == ControllerType.Keyboard)
		{
			m_KeyboardMapDataStore.isMapChanged = true;
		}
		if (controllerType == ControllerType.Joystick)
		{
			m_JoystickMapDataStore.isMapChanged = true;
		}
	}

	public void Clear()
	{
		m_MouseMapDataStore.ClearMap();
		m_KeyboardMapDataStore.ClearMap();
		m_JoystickMapDataStore.ClearMap();
	}

	public void RevertControllerMap()
	{
		if (m_MouseMapDataStore.isMapChanged)
		{
			m_MouseMapDataStore.LoadMaps(resetIfNoPreviousSetting: true);
		}
		if (m_KeyboardMapDataStore.isMapChanged)
		{
			m_KeyboardMapDataStore.LoadMaps(resetIfNoPreviousSetting: true);
		}
		if (m_JoystickMapDataStore.isMapChanged)
		{
			m_JoystickMapDataStore.LoadMaps(resetIfNoPreviousSetting: true);
		}
		ClearTempData();
	}

	public void ClearTempData()
	{
		m_MouseMapDataStore.isMapChanged = false;
		m_KeyboardMapDataStore.isMapChanged = false;
		m_JoystickMapDataStore.isMapChanged = false;
	}

	public bool IsGamepadDataChanged()
	{
		return m_MouseMapDataStore.isMapChanged || m_KeyboardMapDataStore.isMapChanged || m_JoystickMapDataStore.isMapChanged;
	}

	public void GetJoystickIdentifierIds(int actionId, List<int> res)
	{
		m_JoystickMapDataStore.GetIdentifierIds(actionId, res);
	}

	public string GetKeyboardMouseIdentifierName(int actionId, string iconPrefix, string iconPostfix, string alphabetPrefix, string alphabetPostfix, TemplateIconSettings templateIconSettings)
	{
		if (actionId == 3 || actionId == 9)
		{
			actionId = 73;
		}
		int mouseButtonCount = HelperUtil.GetMouseButtonCount();
		ActionElementMap[] elementMaps;
		if (mouseButtonCount > 2)
		{
			elementMaps = m_MouseMapDataStore.GetElementMaps(actionId);
			if (elementMaps != null && elementMaps.Length != 0)
			{
				return m_MouseMapDataStore.GetKeyboardMouseIdentifierName(elementMaps, iconPrefix, iconPostfix, alphabetPrefix, alphabetPostfix, templateIconSettings);
			}
		}
		elementMaps = m_KeyboardMapDataStore.GetElementMaps(actionId);
		return m_KeyboardMapDataStore.GetKeyboardMouseIdentifierName(elementMaps, iconPrefix, iconPostfix, alphabetPrefix, alphabetPostfix, templateIconSettings);
	}

	public void SetJoystickMapToPlayer(Player player, Joystick joystick)
	{
		m_JoystickMapDataStore.SetJoystickMapToPlayer(player, joystick);
	}

	private void SetMouseSensitivity()
	{
		InputBehavior systemPlayerInputBehavior = ReInput.mapping.GetSystemPlayerInputBehavior(0);
		systemPlayerInputBehavior.mouseXYAxisSensitivity = m_DefaultMouseSensitivity * m_MouseSensitivityMultiplier;
	}

	public void SaveSensitivity(float newValue)
	{
		m_MouseSensitivityMultiplier = newValue;
		SetMouseSensitivity();
		global::SystemConfig.SystemConfig.SetFloat("Controller", "Mouse Sensitivity", newValue);
	}
}
