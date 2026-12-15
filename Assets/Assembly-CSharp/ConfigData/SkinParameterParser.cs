using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class SkinParameterParser : BaseTxtParser
{
	private string m_CurrentLineKey;

	private SkinParameter m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<string, SkinParameter> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<string, SkinParameter> dictionary = new Dictionary<string, SkinParameter>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new SkinParameter();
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

	public void Deserialize(byte[] data, out Dictionary<string, SkinParameter> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<string, SkinParameter>>(data);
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
		if (array.Length <= 1 || IsEmptyOrComment(array[1]))
		{
			m_CurrentLineClass.maxHealth = 0;
		}
		else
		{
			m_CurrentLineClass.maxHealth = int.Parse(array[1]);
		}
		if (array.Length <= 2 || IsEmptyOrComment(array[2]))
		{
			m_CurrentLineClass.maxPower = 0;
		}
		else
		{
			m_CurrentLineClass.maxPower = int.Parse(array[2]);
		}
		if (array.Length <= 3 || IsEmptyOrComment(array[3]))
		{
			m_CurrentLineClass.powerConsumptionSpeed = 0;
		}
		else
		{
			m_CurrentLineClass.powerConsumptionSpeed = int.Parse(array[3]);
		}
		if (array.Length <= 4 || IsEmptyOrComment(array[4]))
		{
			m_CurrentLineClass.powerRegenerationSpeed = 0;
		}
		else
		{
			m_CurrentLineClass.powerRegenerationSpeed = int.Parse(array[4]);
		}
		if (array.Length <= 5 || IsEmptyOrComment(array[5]))
		{
			m_CurrentLineClass.healthRecoverSpeed = 0;
		}
		else
		{
			m_CurrentLineClass.healthRecoverSpeed = int.Parse(array[5]);
		}
		if (array.Length <= 6 || IsEmptyOrComment(array[6]))
		{
			m_CurrentLineClass.dizzyRecoverSpeed = 0;
		}
		else
		{
			m_CurrentLineClass.dizzyRecoverSpeed = int.Parse(array[6]);
		}
		if (array.Length <= 7 || IsEmptyOrComment(array[7]))
		{
			m_CurrentLineClass.antiElectrifiedMinDuration = 0;
		}
		else
		{
			m_CurrentLineClass.antiElectrifiedMinDuration = int.Parse(array[7]);
		}
		if (array.Length <= 8 || IsEmptyOrComment(array[8]))
		{
			m_CurrentLineClass.antiElectrifiedMaxDuration = 0;
		}
		else
		{
			m_CurrentLineClass.antiElectrifiedMaxDuration = int.Parse(array[8]);
		}
		if (array.Length <= 9 || IsEmptyOrComment(array[9]))
		{
			m_CurrentLineClass.antiElectrifiedRiseSpeed = 0;
		}
		else
		{
			m_CurrentLineClass.antiElectrifiedRiseSpeed = int.Parse(array[9]);
		}
		if (array.Length <= 10 || IsEmptyOrComment(array[10]))
		{
			m_CurrentLineClass.antiElectrifiedDropSpeed = 0;
		}
		else
		{
			m_CurrentLineClass.antiElectrifiedDropSpeed = int.Parse(array[10]);
		}
		if (array.Length <= 11 || string.IsNullOrEmpty(array[11]) || array[11][0] == '#')
		{
			m_CurrentLineClass.customBankName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.customBankName = array[11];
		}
		if (array.Length <= 12 || string.IsNullOrEmpty(array[12]) || array[12][0] == '#')
		{
			m_CurrentLineClass.standingId = string.Empty;
		}
		else
		{
			m_CurrentLineClass.standingId = array[12];
		}
		if (array.Length <= 13 || string.IsNullOrEmpty(array[13]) || array[13][0] == '#')
		{
			m_CurrentLineClass.walkingId = string.Empty;
		}
		else
		{
			m_CurrentLineClass.walkingId = array[13];
		}
		if (array.Length <= 14 || string.IsNullOrEmpty(array[14]) || array[14][0] == '#')
		{
			m_CurrentLineClass.runningId = string.Empty;
		}
		else
		{
			m_CurrentLineClass.runningId = array[14];
		}
		if (array.Length <= 15 || IsEmptyOrComment(array[15]))
		{
			m_CurrentLineClass.useDefaultSound = false;
		}
		else
		{
			m_CurrentLineClass.useDefaultSound = bool.Parse(array[15]);
		}
		if (array.Length <= 16 || IsEmptyOrComment(array[16]))
		{
			m_CurrentLineClass.speedThresholdL1 = 0f;
		}
		else
		{
			m_CurrentLineClass.speedThresholdL1 = float.Parse(array[16]);
		}
		if (array.Length <= 17 || IsEmptyOrComment(array[17]))
		{
			m_CurrentLineClass.speedThresholdL2 = 0f;
		}
		else
		{
			m_CurrentLineClass.speedThresholdL2 = float.Parse(array[17]);
		}
		if (array.Length <= 18 || IsEmptyOrComment(array[18]))
		{
			m_CurrentLineClass.speedThresholdL3 = 0f;
		}
		else
		{
			m_CurrentLineClass.speedThresholdL3 = float.Parse(array[18]);
		}
	}
}
