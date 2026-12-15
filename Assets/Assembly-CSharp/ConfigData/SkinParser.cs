using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class SkinParser : BaseTxtParser
{
	private string m_CurrentLineKey;

	private Skin m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<string, Skin> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<string, Skin> dictionary = new Dictionary<string, Skin>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new Skin();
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

	public void Deserialize(byte[] data, out Dictionary<string, Skin> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<string, Skin>>(data);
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
			m_CurrentLineClass.name = string.Empty;
		}
		else
		{
			m_CurrentLineClass.name = array[1];
		}
		if (array.Length <= 2 || IsEmptyOrComment(array[2]))
		{
			m_CurrentLineClass.getWay = 0;
		}
		else
		{
			m_CurrentLineClass.getWay = int.Parse(array[2]);
		}
		if (array.Length <= 3 || IsEmptyOrComment(array[3]))
		{
			m_CurrentLineClass.soloNum = 0;
		}
		else
		{
			m_CurrentLineClass.soloNum = int.Parse(array[3]);
		}
		if (array.Length <= 4 || IsEmptyOrComment(array[4]))
		{
			m_CurrentLineClass.team1Num = 0;
		}
		else
		{
			m_CurrentLineClass.team1Num = int.Parse(array[4]);
		}
		if (array.Length <= 5 || IsEmptyOrComment(array[5]))
		{
			m_CurrentLineClass.team2Num = 0;
		}
		else
		{
			m_CurrentLineClass.team2Num = int.Parse(array[5]);
		}
	}
}
