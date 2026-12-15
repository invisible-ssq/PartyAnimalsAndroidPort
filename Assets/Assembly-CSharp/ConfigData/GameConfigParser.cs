using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class GameConfigParser : BaseTxtParser
{
	private string m_CurrentLineKey;

	private GameConfig m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<string, GameConfig> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<string, GameConfig> dictionary = new Dictionary<string, GameConfig>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new GameConfig();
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

	public void Deserialize(byte[] data, out Dictionary<string, GameConfig> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<string, GameConfig>>(data);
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
		m_CurrentLineKey = array[0];
		if (array.Length <= 1 || string.IsNullOrEmpty(array[1]) || array[1][0] == '#')
		{
			m_CurrentLineClass.value = string.Empty;
		}
		else
		{
			m_CurrentLineClass.value = array[1];
		}
	}
}
