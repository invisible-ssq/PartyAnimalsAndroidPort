using System.Collections.Generic;
using Ui.GamepadIcon;

public class GamepadIconHintManager : AutoCreateSingleton<GamepadIconHintManager>
{
	public interface IActionNamesChangedCallbacks
	{
		void OnActionNamesChanged();
	}

	public interface IDisplayRemappingHintCallbacks
	{
		void OnDisplayRemappingHint(bool show);
	}

	private HashSet<IActionNamesChangedCallbacks> m_ActionNamesChangedCallbackses = new HashSet<IActionNamesChangedCallbacks>();

	private HashSet<IDisplayRemappingHintCallbacks> m_DisplayRemappingHintCallbackses = new HashSet<IDisplayRemappingHintCallbacks>();

	private List<GamepadIconDesc> m_IconDescs = new List<GamepadIconDesc>();

	private List<GamepadIconHintSetting> m_IconHintSettings = new List<GamepadIconHintSetting>();

	private List<bool> m_LastIconValidation = new List<bool>();

	private bool m_IsChanged;

	private int m_FooterCount;

	public void AddActionNamesChangedCallbacks(IActionNamesChangedCallbacks callbacks)
	{
		m_ActionNamesChangedCallbackses.Add(callbacks);
	}

	public void RemoveActionNamesChangedCallbacks(IActionNamesChangedCallbacks callbacks)
	{
		m_ActionNamesChangedCallbackses.Remove(callbacks);
	}

	public void AddDisplayRemappingHintCallbacks(IDisplayRemappingHintCallbacks callbacks)
	{
		m_DisplayRemappingHintCallbackses.Add(callbacks);
	}

	public void RemoveDisplayRemappingHintCallbacks(IDisplayRemappingHintCallbacks callbacks)
	{
		m_DisplayRemappingHintCallbackses.Remove(callbacks);
	}

	public void IncFooterCount()
	{
		m_FooterCount++;
	}

	public void DecFooterCount()
	{
		m_FooterCount--;
	}

	public List<GamepadIconDesc> GetIconDescs()
	{
		return m_IconDescs;
	}

	public void InternalUpdate()
	{
		if (m_FooterCount == 0)
		{
			return;
		}
		for (int i = 0; i < m_IconHintSettings.Count; i++)
		{
			bool flag = m_IconHintSettings[i].CheckValidation();
			if (m_LastIconValidation[i] != flag)
			{
				m_LastIconValidation[i] = flag;
				m_IsChanged = true;
			}
			if (flag && m_IconHintSettings[i].CheckDescription())
			{
				m_IsChanged = true;
			}
		}
		if (m_IsChanged)
		{
			m_IconDescs.Clear();
			for (int j = 0; j < m_IconHintSettings.Count; j++)
			{
				if (m_LastIconValidation[j])
				{
					m_IconDescs.Add(m_IconHintSettings[j].gamepadIconDesc);
				}
			}
			foreach (IActionNamesChangedCallbacks actionNamesChangedCallbackse in m_ActionNamesChangedCallbackses)
			{
				actionNamesChangedCallbackse.OnActionNamesChanged();
			}
		}
		m_IsChanged = false;
	}

	public void RegisterIconSetting(GamepadIconHintSetting iconHintSetting)
	{
		if (!(iconHintSetting == null))
		{
			m_IconHintSettings.Add(iconHintSetting);
			m_LastIconValidation.Add(item: false);
		}
	}

	public void UnregisterIconSetting(GamepadIconHintSetting iconHintSetting)
	{
		if (!(iconHintSetting == null))
		{
			int num = m_IconHintSettings.IndexOf(iconHintSetting);
			m_IsChanged = m_LastIconValidation[num];
			if (num >= 0 && num < m_IconHintSettings.Count)
			{
				m_IconHintSettings.RemoveAt(num);
				m_LastIconValidation.RemoveAt(num);
			}
		}
	}

	public void DisplayRemappingHint(bool show)
	{
		foreach (IDisplayRemappingHintCallbacks displayRemappingHintCallbackse in m_DisplayRemappingHintCallbackses)
		{
			displayRemappingHintCallbackse.OnDisplayRemappingHint(show);
		}
	}
}
