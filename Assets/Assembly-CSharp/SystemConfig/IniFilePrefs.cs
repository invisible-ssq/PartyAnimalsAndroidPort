using IniParser;
using IniParser.Model;

namespace SystemConfig;

public class IniFilePrefs
{
	private IniData m_ParsedData;

	private FileIniDataParser m_FileIniData;

	private string m_FilePath;

	public IniFilePrefs(string filePath)
	{
		m_FileIniData = new FileIniDataParser();
		m_FilePath = filePath;
		try
		{
			m_ParsedData = m_FileIniData.ReadFile(filePath);
		}
		catch
		{
			m_ParsedData = new IniData();
		}
		finally
		{
			m_ParsedData.Configuration.AllowCreateSectionsOnFly = true;
		}
	}

	private bool TryGetKey(string section, string key, out string value)
	{
		value = string.Empty;
		if (m_ParsedData == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(section))
		{
			if (m_ParsedData.Global.ContainsKey(key))
			{
				value = m_ParsedData.Global[key];
				return true;
			}
			return false;
		}
		if (!m_ParsedData.Sections.ContainsSection(section))
		{
			return false;
		}
		KeyDataCollection keyDataCollection = m_ParsedData.Sections[section];
		if (keyDataCollection.ContainsKey(key))
		{
			value = keyDataCollection[key];
			return true;
		}
		return false;
	}

	private void SetKey(string section, string key, string value)
	{
		if (m_ParsedData == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(section))
		{
			m_ParsedData.Global[key] = value;
			return;
		}
		if (!m_ParsedData.Sections.ContainsSection(section))
		{
			m_ParsedData.Sections.AddSection(section);
		}
		m_ParsedData.Sections[section][key] = value;
	}

	public float GetFloat(string section, string key, float defaultValue)
	{
		if (!TryGetKey(section, key, out var value))
		{
			return defaultValue;
		}
		if (!float.TryParse(value, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public void SetFloat(string section, string key, float value)
	{
		SetKey(section, key, value.ToString());
	}

	public int GetInt(string section, string key, int defaultValue)
	{
		if (!TryGetKey(section, key, out var value))
		{
			return defaultValue;
		}
		if (!int.TryParse(value, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public void SetInt(string section, string key, int value)
	{
		SetKey(section, key, value.ToString());
	}

	public bool GetBoolean(string section, string key, bool defaultValue)
	{
		return GetInt(section, key, defaultValue ? 1 : 0) != 0;
	}

	public void SetBoolean(string section, string key, bool value)
	{
		SetKey(section, key, (value ? 1 : 0).ToString());
	}

	public void Save()
	{
		if (m_FileIniData != null && m_ParsedData != null)
		{
			try
			{
				m_FileIniData.WriteFile(m_FilePath, m_ParsedData);
			}
			catch
			{
			}
		}
	}
}
