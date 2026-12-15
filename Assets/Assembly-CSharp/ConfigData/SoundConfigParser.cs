using System;
using System.Collections.Generic;
using System.IO;
using MessagePack;
using UnityEngine;

namespace ConfigData;

public class SoundConfigParser : BaseTxtParser
{
	private int m_CurrentLineKey;

	private SoundConfig m_CurrentLineClass;

	public void Parse(string filename, out Dictionary<int, SoundConfig> output)
	{
		string filePath = BaseTxtParser.GetFilePath(filename);
		try
		{
			Dictionary<int, SoundConfig> dictionary = new Dictionary<int, SoundConfig>();
			using (StreamReader streamReader = File.OpenText(filePath))
			{
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					if (IsDataLine(line))
					{
						m_CurrentLineClass = new SoundConfig();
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

	public void Deserialize(byte[] data, out Dictionary<int, SoundConfig> output)
	{
		try
		{
			output = MessagePackSerializer.Deserialize<Dictionary<int, SoundConfig>>(data);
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
			m_CurrentLineClass.soundType = 0;
		}
		else
		{
			m_CurrentLineClass.soundType = int.Parse(array[1]);
		}
		if (array.Length <= 2 || string.IsNullOrEmpty(array[2]) || array[2][0] == '#')
		{
			m_CurrentLineClass.prefabAssetName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.prefabAssetName = array[2];
		}
		if (array.Length <= 3 || string.IsNullOrEmpty(array[3]) || array[3][0] == '#')
		{
			m_CurrentLineClass.prefabAssetPath = string.Empty;
		}
		else
		{
			m_CurrentLineClass.prefabAssetPath = array[3];
		}
		if (array.Length <= 4 || string.IsNullOrEmpty(array[4]) || array[4][0] == '#')
		{
			m_CurrentLineClass.prefabAssetBundleName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.prefabAssetBundleName = array[4];
		}
		if (array.Length <= 5 || string.IsNullOrEmpty(array[5]) || array[5][0] == '#')
		{
			m_CurrentLineClass.audioClipName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.audioClipName = array[5];
		}
		if (array.Length <= 6 || string.IsNullOrEmpty(array[6]) || array[6][0] == '#')
		{
			m_CurrentLineClass.audioClipPath = string.Empty;
		}
		else
		{
			m_CurrentLineClass.audioClipPath = array[6];
		}
		if (array.Length <= 7 || IsEmptyOrComment(array[7]))
		{
			m_CurrentLineClass.soundGroup = 0;
		}
		else
		{
			m_CurrentLineClass.soundGroup = int.Parse(array[7]);
		}
		if (array.Length <= 8 || string.IsNullOrEmpty(array[8]) || array[8][0] == '#')
		{
			m_CurrentLineClass.audioClipAssetBundleName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.audioClipAssetBundleName = array[8];
		}
		if (array.Length <= 9 || string.IsNullOrEmpty(array[9]) || array[9][0] == '#')
		{
			m_CurrentLineClass.audioMixerGroupName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.audioMixerGroupName = array[9];
		}
		if (array.Length <= 10 || string.IsNullOrEmpty(array[10]) || array[10][0] == '#')
		{
			m_CurrentLineClass.audioMixerGroupPath = string.Empty;
		}
		else
		{
			m_CurrentLineClass.audioMixerGroupPath = array[10];
		}
		if (array.Length <= 11 || string.IsNullOrEmpty(array[11]) || array[11][0] == '#')
		{
			m_CurrentLineClass.audioMixerGroupAssetBundleName = string.Empty;
		}
		else
		{
			m_CurrentLineClass.audioMixerGroupAssetBundleName = array[11];
		}
		if (array.Length <= 12 || IsEmptyOrComment(array[12]))
		{
			m_CurrentLineClass.soundPlayMode = 0;
		}
		else
		{
			m_CurrentLineClass.soundPlayMode = int.Parse(array[12]);
		}
		if (array.Length <= 13 || IsEmptyOrComment(array[13]))
		{
			m_CurrentLineClass.playOnStart = false;
		}
		else
		{
			m_CurrentLineClass.playOnStart = bool.Parse(array[13]);
		}
		if (array.Length <= 14 || IsEmptyOrComment(array[14]))
		{
			m_CurrentLineClass.isPersist = false;
		}
		else
		{
			m_CurrentLineClass.isPersist = bool.Parse(array[14]);
		}
		if (array.Length <= 15 || IsEmptyOrComment(array[15]))
		{
			m_CurrentLineClass.mute = false;
		}
		else
		{
			m_CurrentLineClass.mute = bool.Parse(array[15]);
		}
		if (array.Length <= 16 || IsEmptyOrComment(array[16]))
		{
			m_CurrentLineClass.bypassEffects = false;
		}
		else
		{
			m_CurrentLineClass.bypassEffects = bool.Parse(array[16]);
		}
		if (array.Length <= 17 || IsEmptyOrComment(array[17]))
		{
			m_CurrentLineClass.bypassListenerEffects = false;
		}
		else
		{
			m_CurrentLineClass.bypassListenerEffects = bool.Parse(array[17]);
		}
		if (array.Length <= 18 || IsEmptyOrComment(array[18]))
		{
			m_CurrentLineClass.bypassReverbZones = false;
		}
		else
		{
			m_CurrentLineClass.bypassReverbZones = bool.Parse(array[18]);
		}
		if (array.Length <= 19 || IsEmptyOrComment(array[19]))
		{
			m_CurrentLineClass.loop = false;
		}
		else
		{
			m_CurrentLineClass.loop = bool.Parse(array[19]);
		}
		if (array.Length <= 20 || IsEmptyOrComment(array[20]))
		{
			m_CurrentLineClass.priority = 0;
		}
		else
		{
			m_CurrentLineClass.priority = int.Parse(array[20]);
		}
		if (array.Length <= 21 || IsEmptyOrComment(array[21]))
		{
			m_CurrentLineClass.volume = 0f;
		}
		else
		{
			m_CurrentLineClass.volume = float.Parse(array[21]);
		}
		if (array.Length <= 22 || IsEmptyOrComment(array[22]))
		{
			m_CurrentLineClass.pitch = 0f;
		}
		else
		{
			m_CurrentLineClass.pitch = float.Parse(array[22]);
		}
		if (array.Length <= 23 || IsEmptyOrComment(array[23]))
		{
			m_CurrentLineClass.stereoPan = 0f;
		}
		else
		{
			m_CurrentLineClass.stereoPan = float.Parse(array[23]);
		}
		if (array.Length <= 24 || IsEmptyOrComment(array[24]))
		{
			m_CurrentLineClass.spatialBlend = 0f;
		}
		else
		{
			m_CurrentLineClass.spatialBlend = float.Parse(array[24]);
		}
		if (array.Length <= 25 || IsEmptyOrComment(array[25]))
		{
			m_CurrentLineClass.reverbZoneMix = 0f;
		}
		else
		{
			m_CurrentLineClass.reverbZoneMix = float.Parse(array[25]);
		}
		if (array.Length <= 26 || IsEmptyOrComment(array[26]))
		{
			m_CurrentLineClass.dopplerLevel = 0f;
		}
		else
		{
			m_CurrentLineClass.dopplerLevel = float.Parse(array[26]);
		}
		if (array.Length <= 27 || IsEmptyOrComment(array[27]))
		{
			m_CurrentLineClass.spread = 0f;
		}
		else
		{
			m_CurrentLineClass.spread = float.Parse(array[27]);
		}
		if (array.Length <= 28 || IsEmptyOrComment(array[28]))
		{
			m_CurrentLineClass.rolloffMode = 0;
		}
		else
		{
			m_CurrentLineClass.rolloffMode = int.Parse(array[28]);
		}
		if (array.Length <= 29 || IsEmptyOrComment(array[29]))
		{
			m_CurrentLineClass.minDistance = 0f;
		}
		else
		{
			m_CurrentLineClass.minDistance = float.Parse(array[29]);
		}
		if (array.Length <= 30 || IsEmptyOrComment(array[30]))
		{
			m_CurrentLineClass.maxDistance = 0f;
		}
		else
		{
			m_CurrentLineClass.maxDistance = float.Parse(array[30]);
		}
	}
}
