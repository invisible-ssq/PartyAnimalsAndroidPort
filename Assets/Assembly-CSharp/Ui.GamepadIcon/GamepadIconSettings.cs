using System;
using Recreate.Serializable;
using UnityEngine;

namespace Ui.GamepadIcon;

[CreateAssetMenu(fileName = "GamepadIconSettings", menuName = "Rewired/Gamepad Icon Settings")]
public class GamepadIconSettings : ScriptableObject
{
	[Serializable]
	public class DictionaryOfStringAndSprite : SerializableDictionary<string, Sprite>
	{
	}

	public DictionaryOfStringAndSprite iconMap = new DictionaryOfStringAndSprite();

	public Sprite unknownIcon;

	public Sprite Get(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return null;
		}
		if (!iconMap.ContainsKey(key))
		{
			return unknownIcon;
		}
		if (iconMap[key] == null)
		{
			return unknownIcon;
		}
		return iconMap[key];
	}

	public void Set(string key, Sprite value)
	{
		if (!string.IsNullOrEmpty(key))
		{
			iconMap[key] = value;
		}
	}

	public void SetUnknown(Sprite sprite)
	{
		unknownIcon = sprite;
	}
}
