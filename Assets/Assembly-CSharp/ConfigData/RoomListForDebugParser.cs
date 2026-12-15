using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class RoomListForDebugParser : BaseTxtParser
{
	private string m_CurrentLineKey;

	private RoomListForDebug m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<string, RoomListForDebug> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<string, RoomListForDebug> dictionary = new Dictionary<string, RoomListForDebug>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new RoomListForDebug();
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

	public void Deserialize(byte[] data, out Dictionary<string, RoomListForDebug> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<string, RoomListForDebug>>(data);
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
			m_CurrentLineClass.roomName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.roomName = array[1];
		}
		if (array.Length <= 2 || string.IsNullOrEmpty(array[2]) || array[2][0] == '#')
		{
			m_CurrentLineClass.pwdHash = string.Empty;
		}
		else
		{
			m_CurrentLineClass.pwdHash = array[2];
		}
		if (array.Length <= 3 || string.IsNullOrEmpty(array[3]) || array[3][0] == '#')
		{
			m_CurrentLineClass.gameModeType = string.Empty;
		}
		else
		{
			m_CurrentLineClass.gameModeType = array[3];
		}
		if (array.Length <= 4 || IsEmptyOrComment(array[4]))
		{
			m_CurrentLineClass.isGaming = false;
		}
		else
		{
			m_CurrentLineClass.isGaming = bool.Parse(array[4]);
		}
		if (array.Length <= 5 || IsEmptyOrComment(array[5]))
		{
			m_CurrentLineClass.curPlayerNumber = 0;
		}
		else
		{
			m_CurrentLineClass.curPlayerNumber = int.Parse(array[5]);
		}
		if (array.Length <= 6 || IsEmptyOrComment(array[6]))
		{
			m_CurrentLineClass.ping = 0;
		}
		else
		{
			m_CurrentLineClass.ping = int.Parse(array[6]);
		}
		if (array.Length <= 7 || IsEmptyOrComment(array[7]))
		{
			m_CurrentLineClass.observerNum = 0;
		}
		else
		{
			m_CurrentLineClass.observerNum = int.Parse(array[7]);
		}
		if (array.Length <= 8 || string.IsNullOrEmpty(array[8]) || array[8][0] == '#')
		{
			m_CurrentLineClass.closedSeatsMask = string.Empty;
		}
		else
		{
			m_CurrentLineClass.closedSeatsMask = array[8];
		}
		if (array.Length <= 9 || string.IsNullOrEmpty(array[9]) || array[9][0] == '#')
		{
			m_CurrentLineClass.description = string.Empty;
		}
		else
		{
			m_CurrentLineClass.description = array[9];
		}
	}
}
