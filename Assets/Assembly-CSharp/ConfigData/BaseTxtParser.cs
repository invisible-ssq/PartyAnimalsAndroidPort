using System.IO;
using System.Linq;
using UnityEngine;

namespace ConfigData;

public class BaseTxtParser
{
	protected const char Separator = '\t';

	protected const char CommentPrefix = '#';

	private bool m_IsHeaderRead;

	private bool m_IsNameRead;

	protected static string GetFilePath(string filename)
	{
		return Path.Combine(Path.Combine(Application.streamingAssetsPath, "AutoParseConfig"), filename);
	}

	protected bool IsDataLine(string line)
	{
		if (!m_IsHeaderRead)
		{
			SkipHeader(line);
			return false;
		}
		if (IsEmptyOrComment(line))
		{
			return false;
		}
		int num = line.IndexOf('\t');
		if (num < 0)
		{
			return false;
		}
		int num2 = line.TakeWhile(char.IsWhiteSpace).Count();
		if (num < num2)
		{
			return false;
		}
		return true;
	}

	private void SkipHeader(string line)
	{
		if (!IsEmptyOrComment(line))
		{
			if (m_IsNameRead)
			{
				m_IsHeaderRead = true;
			}
			m_IsNameRead = true;
		}
	}

	protected bool IsEmptyOrComment(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return true;
		}
		string text = str.Trim();
		if (string.IsNullOrEmpty(text) || text[0] == '#')
		{
			return true;
		}
		return false;
	}
}
