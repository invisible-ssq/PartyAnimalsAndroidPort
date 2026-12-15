using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class AdditiveSceneParser : BaseTxtParser
{
	private string m_CurrentLineKey;

	private AdditiveScene m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<string, AdditiveScene> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<string, AdditiveScene> dictionary = new Dictionary<string, AdditiveScene>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new AdditiveScene();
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

	public void Deserialize(byte[] data, out Dictionary<string, AdditiveScene> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<string, AdditiveScene>>(data);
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
		if (array.Length <= 1 || string.IsNullOrEmpty(array[1]) || array[1][0] != '(')
		{
			throw new Exception("Parse List Error");
		}
		List<string> list = new List<string>();
		for (int i = 2; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (string.IsNullOrEmpty(text) || text[0] == '#')
			{
				list.Add(string.Empty);
			}
			else
			{
				if (text[0] == ')')
				{
					break;
				}
				list.Add(array[i]);
			}
			if (i == array.Length - 1)
			{
				throw new Exception("Parse List Error");
			}
		}
		m_CurrentLineClass.scenes = list;
	}
}
