using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class WeaponParser : BaseTxtParser
{
	private string m_CurrentLineKey;

	private Weapon m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<string, Weapon> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<string, Weapon> dictionary = new Dictionary<string, Weapon>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new Weapon();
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

	public void Deserialize(byte[] data, out Dictionary<string, Weapon> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<string, Weapon>>(data);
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
			m_CurrentLineClass.assetBundleName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.assetBundleName = array[1];
		}
		if (array.Length <= 2 || string.IsNullOrEmpty(array[2]) || array[2][0] == '#')
		{
			m_CurrentLineClass.gameObjectName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.gameObjectName = array[2];
		}
	}
}
