using System.Collections.Generic;

namespace Ui.GamepadIcon;

public class KeyboardIdentifierConverter
{
	private static readonly Dictionary<string, string> m_ConverterMap = new Dictionary<string, string>();

	private static void Initialize()
	{
		m_ConverterMap.Add("Back Quote", "`");
		m_ConverterMap.Add("Caps Lock", "C Lock");
		m_ConverterMap.Add("Left Shift", "L Shift");
		m_ConverterMap.Add("Left Control", "L Ctrl");
		m_ConverterMap.Add("Left Alt", "L Alt");
		m_ConverterMap.Add("Left Command", "L Cmd");
		m_ConverterMap.Add("Right Shift", "R Shift");
		m_ConverterMap.Add("Right Control", "R Ctrl");
		m_ConverterMap.Add("Right Alt", "R Alt");
		m_ConverterMap.Add("Backspace", "Back");
		m_ConverterMap.Add("Up Arrow", "Up");
		m_ConverterMap.Add("Down Arrow", "Down");
		m_ConverterMap.Add("Left Arrow", "Left");
		m_ConverterMap.Add("Right Arrow", "Right");
		m_ConverterMap.Add("Scroll Lock", "S Lock");
		m_ConverterMap.Add("Page Up", "Pg Up");
		m_ConverterMap.Add("Page Down", "Pg Dn");
		m_ConverterMap.Add("Keypad 0", "Kp 0");
		m_ConverterMap.Add("Keypad 1", "Kp 1");
		m_ConverterMap.Add("Keypad 2", "Kp 2");
		m_ConverterMap.Add("Keypad 3", "Kp 3");
		m_ConverterMap.Add("Keypad 4", "Kp 4");
		m_ConverterMap.Add("Keypad 5", "Kp 5");
		m_ConverterMap.Add("Keypad 6", "Kp 6");
		m_ConverterMap.Add("Keypad 7", "Kp 7");
		m_ConverterMap.Add("Keypad 8", "Kp 8");
		m_ConverterMap.Add("Keypad 9", "Kp 9");
		m_ConverterMap.Add("Keypad .", "Kp .");
		m_ConverterMap.Add("Keypad +", "Kp +");
		m_ConverterMap.Add("Keypad -", "Kp -");
		m_ConverterMap.Add("Keypad /", "Kp /");
		m_ConverterMap.Add("Keypad *", "Kp *");
		m_ConverterMap.Add("Keypad Enter", "Kp Enter");
		m_ConverterMap.Add("Numlock", "N Lock");
		m_ConverterMap.Add("Windows", "Win");
	}

	public static string Convert(string identifier)
	{
		if (m_ConverterMap.Count == 0)
		{
			Initialize();
		}
		if (string.IsNullOrEmpty(identifier))
		{
			return identifier;
		}
		if (m_ConverterMap.ContainsKey(identifier))
		{
			return m_ConverterMap[identifier];
		}
		return identifier;
	}
}
