using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class LevelExperienceParser : BaseTxtParser
{
	private int m_CurrentLineKey;

	private LevelExperience m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<int, LevelExperience> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<int, LevelExperience> dictionary = new Dictionary<int, LevelExperience>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new LevelExperience();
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

	public void Deserialize(byte[] data, out Dictionary<int, LevelExperience> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<int, LevelExperience>>(data);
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
		if (array.Length <= 1 || IsEmptyOrComment(array[1]))
		{
			m_CurrentLineClass.experience = 0;
		}
		else
		{
			m_CurrentLineClass.experience = int.Parse(array[1]);
		}
		if (array.Length <= 2 || string.IsNullOrEmpty(array[2]) || array[2][0] == '#')
		{
			m_CurrentLineClass.portarit = string.Empty;
		}
		else
		{
			m_CurrentLineClass.portarit = array[2];
		}
		if (array.Length <= 3 || string.IsNullOrEmpty(array[3]) || array[3][0] == '#')
		{
			m_CurrentLineClass.skin = string.Empty;
		}
		else
		{
			m_CurrentLineClass.skin = array[3];
		}
	}
}
