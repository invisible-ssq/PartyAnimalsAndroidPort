using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

namespace SystemConfig;

public class DisplayConfig : AutoCreateSingleton<DisplayConfig>
{
	public interface ILanguageChangeCallback
	{
		void OnLanguageChanged(Language language);
	}

	public interface ISubTitleChangeCallback
	{
		void OnSubtitleChanged(Language language);
	}

	public interface IUiVisibilityChangeCallback
	{
		void OnShowFpsChanged(bool isVisible);

		void OnShowDelayChanged(bool isVisible);

		void OnShowPlayerNamesChanged(bool isVisible);

		void OnShowMainUiChanged(bool isVisible);

		void OnShowPingChanged(bool isVisible);
	}

	public const string kLanguageKey = "Language";

	public const string kSubtitleKey = "Subtitle";

	public const string kShowFpsKey = "Show Fps";

	public const string kShowDelayKey = "Show Delay";

	public const string kShowPlayerNames = "Show Player Names";

	public const string kShowMainUi = "Show Fight Ui";

	public const string kShowPingKey = "Show Ping";

	public const string kDisplaySection = "Display";

	private Language m_Language;

	private Language m_Subtitle;

	private bool m_ShowFps;

	private bool m_ShowPing;

	private bool m_ShowDelay;

	private bool m_ShowPlayerNames;

	private bool m_ShowMainUi;

	private HashSet<ILanguageChangeCallback> m_LanguageChangeCallbacks = new HashSet<ILanguageChangeCallback>();

	private HashSet<ISubTitleChangeCallback> m_SubtitleChangeCallbacks = new HashSet<ISubTitleChangeCallback>();

	private HashSet<IUiVisibilityChangeCallback> m_UiVisibilityChangeCallbacks = new HashSet<IUiVisibilityChangeCallback>();

	public Language language
	{
		get
		{
			return m_Language;
		}
		set
		{
			if (value == m_Language)
			{
				return;
			}
			m_Language = value;
			SystemConfig.SetEnum("Display", "Language", m_Language);
			switch (language)
			{
			case Language.ChineseSimplified:
				LocalizationManager.CurrentLanguage = "Chinese (Simplified)";
				break;
			case Language.ChineseTraditional:
				LocalizationManager.CurrentLanguage = "Chinese (Traditional)";
				break;
			default:
				LocalizationManager.CurrentLanguage = "English (United States)";
				break;
			}
			foreach (ILanguageChangeCallback languageChangeCallback in m_LanguageChangeCallbacks)
			{
				languageChangeCallback.OnLanguageChanged(m_Language);
			}
		}
	}

	public Language subtitle
	{
		get
		{
			return m_Subtitle;
		}
		set
		{
			if (value == m_Subtitle)
			{
				return;
			}
			m_Subtitle = value;
			SystemConfig.SetEnum("Display", "Language", m_Subtitle);
			foreach (ISubTitleChangeCallback subtitleChangeCallback in m_SubtitleChangeCallbacks)
			{
				subtitleChangeCallback.OnSubtitleChanged(m_Subtitle);
			}
		}
	}

	public bool showFps
	{
		get
		{
			return m_ShowFps;
		}
		set
		{
			if (value == m_ShowFps)
			{
				return;
			}
			m_ShowFps = value;
			foreach (IUiVisibilityChangeCallback uiVisibilityChangeCallback in m_UiVisibilityChangeCallbacks)
			{
				uiVisibilityChangeCallback.OnShowFpsChanged(value);
			}
		}
	}

	public bool showPing
	{
		get
		{
			return m_ShowPing;
		}
		set
		{
			if (value == m_ShowPing)
			{
				return;
			}
			m_ShowPing = value;
			foreach (IUiVisibilityChangeCallback uiVisibilityChangeCallback in m_UiVisibilityChangeCallbacks)
			{
				uiVisibilityChangeCallback.OnShowPingChanged(value);
			}
		}
	}

	public bool showDelay
	{
		get
		{
			return m_ShowDelay;
		}
		set
		{
			if (value == m_ShowDelay)
			{
				return;
			}
			m_ShowDelay = value;
			SystemConfig.SetBoolean("Display", "Show Delay", value);
			foreach (IUiVisibilityChangeCallback uiVisibilityChangeCallback in m_UiVisibilityChangeCallbacks)
			{
				uiVisibilityChangeCallback.OnShowDelayChanged(value);
			}
		}
	}

	public bool showPlayerNames
	{
		get
		{
			return m_ShowPlayerNames;
		}
		set
		{
			if (value == m_ShowPlayerNames)
			{
				return;
			}
			m_ShowPlayerNames = value;
			foreach (IUiVisibilityChangeCallback uiVisibilityChangeCallback in m_UiVisibilityChangeCallbacks)
			{
				uiVisibilityChangeCallback.OnShowPlayerNamesChanged(value);
			}
		}
	}

	public bool showMainUi
	{
		get
		{
			return m_ShowMainUi;
		}
		set
		{
			if (value == m_ShowMainUi)
			{
				return;
			}
			m_ShowMainUi = value;
			Debug.LogFormat("[DisplayConfig] new showMainUi:{0}", m_ShowMainUi);
			foreach (IUiVisibilityChangeCallback uiVisibilityChangeCallback in m_UiVisibilityChangeCallbacks)
			{
				uiVisibilityChangeCallback.OnShowMainUiChanged(value);
			}
		}
	}

	public void AddLanguageChangeCallback(ILanguageChangeCallback callback)
	{
		m_LanguageChangeCallbacks.Add(callback);
	}

	public void RemoveLanguageChangeCallback(ILanguageChangeCallback callback)
	{
		m_LanguageChangeCallbacks.Remove(callback);
	}

	public void AddSubtitleChangeCallback(ISubTitleChangeCallback callback)
	{
		m_SubtitleChangeCallbacks.Add(callback);
	}

	public void RemoveSubtitleChangeCallback(ISubTitleChangeCallback callback)
	{
		m_SubtitleChangeCallbacks.Remove(callback);
	}

	public void AddUiVisibilityChangeCallback(IUiVisibilityChangeCallback callback)
	{
		m_UiVisibilityChangeCallbacks.Add(callback);
	}

	public void RemoveUiVisibilityChangeCallback(IUiVisibilityChangeCallback callback)
	{
		m_UiVisibilityChangeCallbacks.Remove(callback);
	}

	public void Init()
	{
		language = SystemConfig.GetEnum("Display", "Language", Language.Unknown);
		subtitle = SystemConfig.GetEnum("Display", "Subtitle", Language.Unknown);
		showFps = SystemConfig.GetBoolean("Display", "Show Fps", defaultValue: false);
		showPing = SystemConfig.GetBoolean("Display", "Show Ping", defaultValue: false);
		showDelay = SystemConfig.GetBoolean("Display", "Show Delay", defaultValue: false);
		showPlayerNames = SystemConfig.GetBoolean("Display", "Show Player Names", defaultValue: true);
		showMainUi = SystemConfig.GetBoolean("Display", "Show Fight Ui", defaultValue: true);
	}

	public void ShowPlayerNamesInGame(bool isEnabled)
	{
		if (showPlayerNames)
		{
			return;
		}
		foreach (IUiVisibilityChangeCallback uiVisibilityChangeCallback in m_UiVisibilityChangeCallbacks)
		{
			uiVisibilityChangeCallback.OnShowPlayerNamesChanged(isEnabled);
		}
	}
}
