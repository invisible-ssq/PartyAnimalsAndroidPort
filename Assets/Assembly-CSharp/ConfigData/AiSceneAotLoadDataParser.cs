using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class AiSceneAotLoadDataParser : BaseTxtParser
{
	private int m_CurrentLineKey;

	private AiSceneAotLoadData m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<int, AiSceneAotLoadData> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<int, AiSceneAotLoadData> dictionary = new Dictionary<int, AiSceneAotLoadData>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new AiSceneAotLoadData();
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

	public void Deserialize(byte[] data, out Dictionary<int, AiSceneAotLoadData> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<int, AiSceneAotLoadData>>(data);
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
			m_CurrentLineClass.sceneCtrl = string.Empty;
		}
		else
		{
			m_CurrentLineClass.sceneCtrl = array[3];
		}
		if (array.Length <= 4 || string.IsNullOrEmpty(array[4]) || array[4][0] == '#')
		{
			m_CurrentLineClass.aiModule = string.Empty;
		}
		else
		{
			m_CurrentLineClass.aiModule = array[4];
		}
		if (array.Length <= 5 || string.IsNullOrEmpty(array[5]) || array[5][0] == '#')
		{
			m_CurrentLineClass.assetBundle_NavMesh = string.Empty;
		}
		else
		{
			m_CurrentLineClass.assetBundle_NavMesh = array[5];
		}
		if (array.Length <= 6 || string.IsNullOrEmpty(array[6]) || array[6][0] == '#')
		{
			m_CurrentLineClass.assetBundle_HeightMap = string.Empty;
		}
		else
		{
			m_CurrentLineClass.assetBundle_HeightMap = array[6];
		}
		if (array.Length <= 7 || string.IsNullOrEmpty(array[7]) || array[7][0] == '#')
		{
			m_CurrentLineClass.aiCtrlType_HostedAi = string.Empty;
		}
		else
		{
			m_CurrentLineClass.aiCtrlType_HostedAi = array[7];
		}
		if (array.Length <= 8 || string.IsNullOrEmpty(array[8]) || array[8][0] == '#')
		{
			m_CurrentLineClass.aiCtrlType_Ai = string.Empty;
		}
		else
		{
			m_CurrentLineClass.aiCtrlType_Ai = array[8];
		}
		if (array.Length <= 9 || string.IsNullOrEmpty(array[9]) || array[9][0] == '#')
		{
			m_CurrentLineClass.aiCtrlType_HostedCtrl = string.Empty;
		}
		else
		{
			m_CurrentLineClass.aiCtrlType_HostedCtrl = array[9];
		}
		if (array.Length <= 10 || string.IsNullOrEmpty(array[10]) || array[10][0] == '#')
		{
			m_CurrentLineClass.aiCtrlType_Ctrl = string.Empty;
		}
		else
		{
			m_CurrentLineClass.aiCtrlType_Ctrl = array[10];
		}
	}
}
