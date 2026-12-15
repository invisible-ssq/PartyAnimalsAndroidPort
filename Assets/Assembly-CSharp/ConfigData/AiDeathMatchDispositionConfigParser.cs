using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class AiDeathMatchDispositionConfigParser : BaseTxtParser
{
	private int m_CurrentLineKey;

	private AiDeathMatchDispositionConfig m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<int, AiDeathMatchDispositionConfig> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<int, AiDeathMatchDispositionConfig> dictionary = new Dictionary<int, AiDeathMatchDispositionConfig>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new AiDeathMatchDispositionConfig();
						HandleLine(line);
						dictionary.Add(m_CurrentLineKey, m_CurrentLineClass);
					}
				}
			}
			output = dictionary;
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			output = null;
		}
	}

	public void Deserialize(byte[] data, out Dictionary<int, AiDeathMatchDispositionConfig> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<int, AiDeathMatchDispositionConfig>>(data);
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			output = null;
		}
	}

	private void HandleLine(string line)
	{
		string[] array = line.Split('\t');
		m_CurrentLineKey = int.Parse(array[0]);
		if (array.Length <= 1 || string.IsNullOrEmpty(array[1]) || array[1][0] == '#')
		{
			m_CurrentLineClass.map = string.Empty;
		}
		else
		{
			m_CurrentLineClass.map = array[1];
		}
		if (array.Length <= 2 || string.IsNullOrEmpty(array[2]) || array[2][0] == '#')
		{
			m_CurrentLineClass.gameType = string.Empty;
		}
		else
		{
			m_CurrentLineClass.gameType = array[2];
		}
		if (array.Length <= 3 || string.IsNullOrEmpty(array[3]) || array[3][0] == '#')
		{
			m_CurrentLineClass.disposition = string.Empty;
		}
		else
		{
			m_CurrentLineClass.disposition = array[3];
		}
		if (array.Length <= 4 || IsEmptyOrComment(array[4]))
		{
			m_CurrentLineClass.attackPreferScale = 0f;
		}
		else
		{
			m_CurrentLineClass.attackPreferScale = float.Parse(array[4]);
		}
		if (array.Length <= 5 || IsEmptyOrComment(array[5]))
		{
			m_CurrentLineClass.fleePreferScale = 0f;
		}
		else
		{
			m_CurrentLineClass.fleePreferScale = float.Parse(array[5]);
		}
		if (array.Length <= 6 || IsEmptyOrComment(array[6]))
		{
			m_CurrentLineClass.deadZonePreferScale = 0f;
		}
		else
		{
			m_CurrentLineClass.deadZonePreferScale = float.Parse(array[6]);
		}
		if (array.Length <= 7 || IsEmptyOrComment(array[7]))
		{
			m_CurrentLineClass.throwPreferScale = 0f;
		}
		else
		{
			m_CurrentLineClass.throwPreferScale = float.Parse(array[7]);
		}
		if (array.Length <= 8 || IsEmptyOrComment(array[8]))
		{
			m_CurrentLineClass.grabWeaponPreferScale = 0f;
		}
		else
		{
			m_CurrentLineClass.grabWeaponPreferScale = float.Parse(array[8]);
		}
	}
}
