using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class RoomInfo
{
	public enum ChangeType
	{
		Unknown,
		ReselectCharacter,
		TeamBalancing,
		DisableKnockOut,
		DisableWeapon,
		GameLength,
		MaximumHp,
		MaximumStamina,
		StaminaRegenSpeed
	}

	public interface IRoomSettingChangedCallback
	{
		void OnRoomSettingChanged(ChangeType type);
	}

	private HashSet<IRoomSettingChangedCallback> m_RoomSettingChangedCallbacks = new HashSet<IRoomSettingChangedCallback>();

	private bool m_ReselectCharacterEveryGame = false;

	private bool m_TeamSizeBalancing = false;

	private bool m_IsImmuneToDizzy = false;

	private bool m_DisableWeapon = false;

	private float m_GameTimeRatio = 1f;

	private float m_MaxHealthRatio = 1f;

	private float m_MaxPowerRatio = 1f;

	private float m_PowerRegenRatio = 1f;

	public string mapIndexListStr { get; private set; }

	public int[] mapIndexList { get; private set; }

	public bool reselectCharacterEveryGame
	{
		get
		{
			return m_ReselectCharacterEveryGame;
		}
		set
		{
			if (m_ReselectCharacterEveryGame == value)
			{
				return;
			}
			m_ReselectCharacterEveryGame = value;
			Debug.LogFormat("[RoomInfo] reselectCharacterEveryGame:{0}", m_ReselectCharacterEveryGame);
			foreach (IRoomSettingChangedCallback roomSettingChangedCallback in m_RoomSettingChangedCallbacks)
			{
				roomSettingChangedCallback.OnRoomSettingChanged(ChangeType.ReselectCharacter);
			}
		}
	}

	public bool teamSizeBalancing
	{
		get
		{
			return m_TeamSizeBalancing;
		}
		set
		{
			if (m_TeamSizeBalancing == value)
			{
				return;
			}
			m_TeamSizeBalancing = value;
			Debug.LogFormat("[RoomInfo] teamSizeBalancing:{0}", m_TeamSizeBalancing);
			foreach (IRoomSettingChangedCallback roomSettingChangedCallback in m_RoomSettingChangedCallbacks)
			{
				roomSettingChangedCallback.OnRoomSettingChanged(ChangeType.TeamBalancing);
			}
		}
	}

	public bool isImmuneToDizzy
	{
		get
		{
			return m_IsImmuneToDizzy;
		}
		set
		{
			if (m_IsImmuneToDizzy == value)
			{
				return;
			}
			m_IsImmuneToDizzy = value;
			Debug.LogFormat("[RoomInfo] isImmuneToDizzy:{0}", m_IsImmuneToDizzy);
			foreach (IRoomSettingChangedCallback roomSettingChangedCallback in m_RoomSettingChangedCallbacks)
			{
				roomSettingChangedCallback.OnRoomSettingChanged(ChangeType.DisableKnockOut);
			}
		}
	}

	public bool disableWeapon
	{
		get
		{
			return m_DisableWeapon;
		}
		set
		{
			if (m_DisableWeapon == value)
			{
				return;
			}
			m_DisableWeapon = value;
			Debug.LogFormat("[RoomInfo] disableWeapon:{0}", m_DisableWeapon);
			foreach (IRoomSettingChangedCallback roomSettingChangedCallback in m_RoomSettingChangedCallbacks)
			{
				roomSettingChangedCallback.OnRoomSettingChanged(ChangeType.DisableWeapon);
			}
		}
	}

	public float gameTimeRatio
	{
		get
		{
			return m_GameTimeRatio;
		}
		set
		{
			if (m_GameTimeRatio == value)
			{
				return;
			}
			m_GameTimeRatio = value;
			Debug.LogFormat("[RoomInfo] gameTimeRatio:{0}", m_GameTimeRatio);
			foreach (IRoomSettingChangedCallback roomSettingChangedCallback in m_RoomSettingChangedCallbacks)
			{
				roomSettingChangedCallback.OnRoomSettingChanged(ChangeType.GameLength);
			}
		}
	}

	public float maxHealthRatio
	{
		get
		{
			return m_MaxHealthRatio;
		}
		set
		{
			if (m_MaxHealthRatio == value)
			{
				return;
			}
			m_MaxHealthRatio = value;
			Debug.LogFormat("[RoomInfo] maxHealthRatio:{0}", m_MaxHealthRatio);
			foreach (IRoomSettingChangedCallback roomSettingChangedCallback in m_RoomSettingChangedCallbacks)
			{
				roomSettingChangedCallback.OnRoomSettingChanged(ChangeType.MaximumHp);
			}
		}
	}

	public float maxPowerRatio
	{
		get
		{
			return m_MaxPowerRatio;
		}
		set
		{
			if (m_MaxPowerRatio == value)
			{
				return;
			}
			m_MaxPowerRatio = value;
			Debug.LogFormat("[RoomInfo] maxPowerRatio:{0}", m_MaxPowerRatio);
			foreach (IRoomSettingChangedCallback roomSettingChangedCallback in m_RoomSettingChangedCallbacks)
			{
				roomSettingChangedCallback.OnRoomSettingChanged(ChangeType.MaximumStamina);
			}
		}
	}

	public float powerRegenRatio
	{
		get
		{
			return m_PowerRegenRatio;
		}
		set
		{
			if (m_PowerRegenRatio == value)
			{
				return;
			}
			m_PowerRegenRatio = value;
			Debug.LogFormat("[RoomInfo] powerRegenRatio:{0}", m_PowerRegenRatio);
			foreach (IRoomSettingChangedCallback roomSettingChangedCallback in m_RoomSettingChangedCallbacks)
			{
				roomSettingChangedCallback.OnRoomSettingChanged(ChangeType.StaminaRegenSpeed);
			}
		}
	}

	public void AddRoomSettingChangedCallback(IRoomSettingChangedCallback callback)
	{
		m_RoomSettingChangedCallbacks.Add(callback);
	}

	public void RemoveRoomSettingChangedCallback(IRoomSettingChangedCallback callback)
	{
		m_RoomSettingChangedCallbacks.Remove(callback);
	}

	public void CloneValue(RoomInfo roomInfo)
	{
		if (roomInfo != this)
		{
			reselectCharacterEveryGame = roomInfo.reselectCharacterEveryGame;
			teamSizeBalancing = roomInfo.teamSizeBalancing;
			isImmuneToDizzy = roomInfo.isImmuneToDizzy;
			disableWeapon = roomInfo.disableWeapon;
			gameTimeRatio = roomInfo.gameTimeRatio;
			maxHealthRatio = roomInfo.maxHealthRatio;
			maxPowerRatio = roomInfo.maxPowerRatio;
			powerRegenRatio = roomInfo.powerRegenRatio;
			SetMapIndexListStr(roomInfo.mapIndexListStr);
		}
	}

	public void SetMapIndexListStr(string _mapIndexListStr)
	{
		Debug.LogFormat("[RoomInfo] SetAllMapIndex:{0}", _mapIndexListStr);
		mapIndexListStr = _mapIndexListStr;
		mapIndexList = HelperUtil.StrToMapIndexList(_mapIndexListStr);
	}

	public void ResetToDefault()
	{
		SetMapIndexListStr(string.Empty);
		reselectCharacterEveryGame = false;
		teamSizeBalancing = false;
		isImmuneToDizzy = false;
		disableWeapon = false;
		gameTimeRatio = 1f;
		maxHealthRatio = 1f;
		maxPowerRatio = 1f;
		powerRegenRatio = 1f;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[mapIndexListStr:{0}", mapIndexListStr);
		stringBuilder.AppendFormat(", reselectCharacterEveryGame:{0}", reselectCharacterEveryGame);
		stringBuilder.AppendFormat(", teamSizeBalancing:{0}", teamSizeBalancing);
		stringBuilder.AppendFormat(", isImmuneToDizzy:{0}", isImmuneToDizzy);
		stringBuilder.AppendFormat(", disableWeapon:{0}", disableWeapon);
		stringBuilder.AppendFormat(", gameTimeRatio:{0}", gameTimeRatio);
		stringBuilder.AppendFormat(", maxHealthRatio:{0}", maxHealthRatio);
		stringBuilder.AppendFormat(", maxPowerRatio:{0}", maxPowerRatio);
		stringBuilder.AppendFormat(", powerRegenRatio:{0}.]", powerRegenRatio);
		return stringBuilder.ToString();
	}
}
