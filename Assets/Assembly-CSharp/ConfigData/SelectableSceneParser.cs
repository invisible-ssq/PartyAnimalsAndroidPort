using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class SelectableSceneParser : BaseTxtParser
{
	private int m_CurrentLineKey;

	private SelectableScene m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<int, SelectableScene> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<int, SelectableScene> dictionary = new Dictionary<int, SelectableScene>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new SelectableScene();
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

	public void Deserialize(byte[] data, out Dictionary<int, SelectableScene> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<int, SelectableScene>>(data);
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
			m_CurrentLineClass.sceneName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.sceneName = array[1];
		}
		if (array.Length <= 2 || string.IsNullOrEmpty(array[2]) || array[2][0] == '#')
		{
			m_CurrentLineClass.disPlayName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.disPlayName = array[2];
		}
		if (array.Length <= 3 || IsEmptyOrComment(array[3]))
		{
			m_CurrentLineClass.isTeamMode = false;
		}
		else
		{
			m_CurrentLineClass.isTeamMode = bool.Parse(array[3]);
		}
		if (array.Length <= 4 || string.IsNullOrEmpty(array[4]) || array[4][0] == '#')
		{
			m_CurrentLineClass.gameModeType = string.Empty;
		}
		else
		{
			m_CurrentLineClass.gameModeType = array[4];
		}
		if (array.Length <= 5 || IsEmptyOrComment(array[5]))
		{
			m_CurrentLineClass.isFormalMap = false;
		}
		else
		{
			m_CurrentLineClass.isFormalMap = bool.Parse(array[5]);
		}
		if (array.Length <= 6 || string.IsNullOrEmpty(array[6]) || array[6][0] == '#')
		{
			m_CurrentLineClass.gameMode = string.Empty;
		}
		else
		{
			m_CurrentLineClass.gameMode = array[6];
		}
	}
}
