using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class AccountPortraitParser : BaseTxtParser
{
	private string m_CurrentLineKey;

	private AccountPortrait m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<string, AccountPortrait> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<string, AccountPortrait> dictionary = new Dictionary<string, AccountPortrait>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new AccountPortrait();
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

	public void Deserialize(byte[] data, out Dictionary<string, AccountPortrait> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<string, AccountPortrait>>(data);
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
	}
}
