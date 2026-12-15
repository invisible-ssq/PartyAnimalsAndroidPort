using System.Collections.Generic;

public class EventParamTemplate
{
	private const int kInvalidValue = -1;

	private List<bool> m_BoolListParam = new List<bool>();

	private List<int> m_IntListParam = new List<int>();

	private List<float> m_FloatListParam = new List<float>();

	private List<string> m_StringListParam = new List<string>();

	public void AddBoolParam(bool boolParam)
	{
		m_BoolListParam.Add(boolParam);
	}

	public bool GetBoolParam(int index)
	{
		if (index >= 0 && index < m_BoolListParam.Count)
		{
			return m_BoolListParam[index];
		}
		return false;
	}

	public void AddIntParam(int intParam)
	{
		m_IntListParam.Add(intParam);
	}

	public int GetIntParam(int index)
	{
		if (index >= 0 && index < m_IntListParam.Count)
		{
			return m_IntListParam[index];
		}
		return -1;
	}

	public void AddFloatParam(float floatParam)
	{
		m_FloatListParam.Add(floatParam);
	}

	public float GetFloatParam(int index)
	{
		if (index >= 0 && index < m_FloatListParam.Count)
		{
			return m_FloatListParam[index];
		}
		return -1f;
	}

	public void AddStringParam(string stringParam)
	{
		m_StringListParam.Add(stringParam);
	}

	public string GetStringParam(int index)
	{
		if (index >= 0 && index < m_StringListParam.Count)
		{
			return m_StringListParam[index];
		}
		return string.Empty;
	}
}
