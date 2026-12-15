using System;
using System.Collections.Generic;
using System.Text;
using Amazon.GameLift.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.OrchestratorAgent;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;
using UnityEngine.Networking;

namespace Network.OrchestratorAgent;

public class HeoGameProperty
{
	public interface IIsPrivateCallback
	{
		void OnIsPrivateChanged(bool isPrivate);
	}

	public class SortRoomPropertyByPing : IComparer<HeoGameProperty>
	{
		int IComparer<HeoGameProperty>.Compare(HeoGameProperty x, HeoGameProperty y)
		{
			int num = x.ping.CompareTo(y.ping);
			if (num != 0)
			{
				return num;
			}
			return y.createTime.CompareTo(x.createTime);
		}
	}

	public class SortRoomPropertyByOccupancyRate : IComparer<HeoGameProperty>
	{
		int IComparer<HeoGameProperty>.Compare(HeoGameProperty x, HeoGameProperty y)
		{
			int num = x.ping.CompareTo(y.ping);
			if (num != 0)
			{
				return num;
			}
			return (x.maxGamerNum - x.curGamerNum).CompareTo(y.maxGamerNum - y.curGamerNum);
		}
	}

	private HashSet<IIsPrivateCallback> m_IsPrivateCallbackses = new HashSet<IIsPrivateCallback>();

	public bool isLanMode;

	public bool isRoomMode;

	public int curGamerNum;

	private string m_Id = string.Empty;

	private string m_Ip = string.Empty;

	private int m_Port;

	private string m_OwnerId = string.Empty;

	public string roomName = string.Empty;

	public string queueName = string.Empty;

	public string placementId = string.Empty;

	public string guid = string.Empty;

	public string migratedRoomId = string.Empty;

	private string m_MapIndexListStr = string.Empty;

	public GlobalVariables.GameModeType gameModeType = GlobalVariables.GameModeType.Unknown;

	private int m_CurMapId;

	private string m_PwdHash;

	private readonly Dictionary<string, HeoGamer> m_ConnectedCarbonBasedHeoGamers = new Dictionary<string, HeoGamer>();

	private readonly Dictionary<string, HeoGamer> m_ConnectedSiliconBasedHeoGamers = new Dictionary<string, HeoGamer>();

	private readonly Dictionary<string, HeoGamer> m_SessionIdToGamer = new Dictionary<string, HeoGamer>();

	public Dictionary<string, HeoGamer> migratedGamer = new Dictionary<string, HeoGamer>();

	public bool reselectCharacterEveryGame;

	public bool teamSizeBalancing;

	public bool isImmuneToDizzy;

	public bool disableWeapon;

	public int gameTimeRatio;

	public int maxHealthRatio;

	public int maxPowerRatio;

	public int powerRegenRatio;

	public int maxGamerNum
	{
		get
		{
			if (isRoomMode)
			{
				return new RoomSeatsState(closedSeatsMask).GetMaxGamerNum();
			}
			return new RoomSeatsState(closedSeatsMask).GetMaxCharacterNum();
		}
	}

	public int maxCharacterNum => RoomSeatsState.GetMaxCharacterNum(closedSeatsMask);

	public int maxCharacterNumInTeam1 => RoomSeatsState.GetMaxCharacterNumInTeam1(closedSeatsMask);

	public int maxCharacterNumInTeam2 => RoomSeatsState.GetMaxCharacterNumInTeam2(closedSeatsMask);

	public int maxObserverNum => RoomSeatsState.GetMaxObserverNum(closedSeatsMask);

	public int curCharacterNum => Mathf.Max(0, Mathf.Min(curGamerNum - observerNum, maxCharacterNum));

	public int[] shuffledIndexes { get; private set; }

	public string mapIndexListStr
	{
		get
		{
			return m_MapIndexListStr;
		}
		set
		{
			if (m_MapIndexListStr != value)
			{
				m_MapIndexListStr = value;
				shuffledIndexes = HelperUtil.StrToMapIndexList(m_MapIndexListStr);
			}
		}
	}

	public int currentIndex { get; set; }

	public int curMapId
	{
		get
		{
			return m_CurMapId;
		}
		private set
		{
			if (m_CurMapId != value)
			{
				m_CurMapId = value;
				Debug.LogFormat("[HeoGameProperty] new curMapId:{0}", m_CurMapId);
			}
		}
	}

	public string pwdHash
	{
		get
		{
			return m_PwdHash;
		}
		set
		{
			if (!(m_PwdHash != value))
			{
				return;
			}
			m_PwdHash = value;
			foreach (IIsPrivateCallback isPrivateCallbackse in m_IsPrivateCallbackses)
			{
				isPrivateCallbackse.OnIsPrivateChanged(!string.IsNullOrEmpty(m_PwdHash));
			}
		}
	}

	public bool isGaming { get; set; }

	public int ping { get; set; }

	public long createTime { get; set; }

	public bool isMigratedRoom { get; set; }

	public bool hadMigrated { get; set; }

	public short closedSeatsMask { get; set; }

	public int observerNum { get; set; }

	public string id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	public string ip
	{
		get
		{
			return m_Ip;
		}
		set
		{
			m_Ip = value;
		}
	}

	public int port
	{
		get
		{
			return m_Port;
		}
		set
		{
			if (m_Port != value)
			{
				m_Port = value;
			}
		}
	}

	public string ownerId
	{
		get
		{
			return m_OwnerId;
		}
		set
		{
			if (m_OwnerId != value)
			{
				m_OwnerId = value;
			}
		}
	}

	public void AddIsPrivateChangeCallback(IIsPrivateCallback callbacks)
	{
		m_IsPrivateCallbackses.Add(callbacks);
	}

	public void RemoveIsPrivateChangeCallback(IIsPrivateCallback callbacks)
	{
		m_IsPrivateCallbackses.Remove(callbacks);
	}

	public HeoGameProperty()
	{
	}

	public HeoGameProperty(bool isLanMode, bool isRoomMode, int maxPlayerNum)
	{
		this.isLanMode = isLanMode;
		this.isRoomMode = isRoomMode;
	}

	public HeoGameProperty(JObject data, string dataLevel)
	{
		id = (string)data["id"];
		guid = (string)data["guid"];
		roomName = (string)data["roomName"];
		if (Enum.TryParse<GlobalVariables.GameModeType>((string)data["gameModeType"], out var result))
		{
			gameModeType = result;
		}
		else
		{
			Debug.LogErrorFormat("HeoGameProperty: bad game mode type string = {0}", (string)data["gameModeType"]);
			gameModeType = GlobalVariables.GameModeType.Unknown;
		}
		curMapId = (int)data["curMapId"];
		pwdHash = (string)data["pwdHash"];
		isGaming = ConvertStringToBool((string)data["isGaming"]);
		curGamerNum = (int)data["curGamerNum"];
		observerNum = (int)data["observerNum"];
		closedSeatsMask = (short)data["closedSeatsMask"];
		createTime = (long)data["createTime"];
		hadMigrated = ConvertStringToBool((string)data["hadMigrated"]);
		ip = (string)data["ip"];
		port = (int)data["port"];
		isRoomMode = ConvertStringToBool((string)data["isRoomMode"]);
		if (dataLevel == "detail")
		{
			isLanMode = ConvertStringToBool((string)data["isLanMode"]);
			ownerId = (string)data["ownerId"];
			queueName = (string)data["queueName"];
			shuffledIndexes = ConvertStringToIntArray((string)data["shuffledIndexes"]);
			mapIndexListStr = (string)data["mapIndexListStr"];
			currentIndex = (int)data["currentIndex"];
			curMapId = (int)data["curMapId"];
			reselectCharacterEveryGame = ConvertStringToBool((string)data["reselectCharacterEveryGame"]);
			teamSizeBalancing = ConvertStringToBool((string)data["teamSizeBalancing"]);
			isImmuneToDizzy = ConvertStringToBool((string)data["isImmuneToDizzy"]);
			disableWeapon = ConvertStringToBool((string)data["disableWeapon"]);
			gameTimeRatio = (int)data["gameTimeRatio"];
			maxHealthRatio = (int)data["maxHealthRatio"];
			maxPowerRatio = (int)data["maxPowerRatio"];
			powerRegenRatio = (int)data["powerRegenRatio"];
			isMigratedRoom = ConvertStringToBool((string)data["isMigratedRoom"]);
			migratedRoomId = (string)data["migratedRoomId"];
		}
	}

	public HeoGameProperty(JObject session, bool isGameSessionPlacement)
	{
		UpdateProperty(session, isGameSessionPlacement);
	}

	public HeoGameProperty(GameSession session)
	{
		UpdateProperty(session);
	}

	public HeoGameProperty(GameSessionPlacement sessionPlacement)
	{
		UpdateProperty(sessionPlacement);
	}

	public HeoGameProperty(HeoGameProperty heoGameProperty)
	{
		CloneValue(heoGameProperty);
	}

	public void CloneValue(HeoGameProperty heoGameProperty)
	{
		if (this == heoGameProperty)
		{
			return;
		}
		CloneValueExceptConnectedGamer(heoGameProperty);
		ClearAllGamer();
		foreach (KeyValuePair<string, HeoGamer> item in heoGameProperty.m_SessionIdToGamer)
		{
			AddNewConnectedGamer(item.Key, item.Value);
		}
	}

	public void CloneValueExceptConnectedGamer(HeoGameProperty heoGameProperty)
	{
		if (this != heoGameProperty)
		{
			isLanMode = heoGameProperty.isLanMode;
			isRoomMode = heoGameProperty.isRoomMode;
			curGamerNum = heoGameProperty.curGamerNum;
			observerNum = heoGameProperty.observerNum;
			id = heoGameProperty.id;
			ip = heoGameProperty.ip;
			port = heoGameProperty.port;
			ownerId = heoGameProperty.ownerId;
			guid = heoGameProperty.guid;
			roomName = heoGameProperty.roomName;
			queueName = heoGameProperty.queueName;
			shuffledIndexes = heoGameProperty.shuffledIndexes;
			mapIndexListStr = heoGameProperty.mapIndexListStr;
			gameModeType = heoGameProperty.gameModeType;
			currentIndex = heoGameProperty.currentIndex;
			curMapId = heoGameProperty.curMapId;
			pwdHash = heoGameProperty.pwdHash;
			isGaming = heoGameProperty.isGaming;
			ping = heoGameProperty.ping;
			isMigratedRoom = heoGameProperty.isMigratedRoom;
			hadMigrated = heoGameProperty.hadMigrated;
			curMapId = heoGameProperty.curMapId;
			reselectCharacterEveryGame = heoGameProperty.reselectCharacterEveryGame;
			teamSizeBalancing = heoGameProperty.teamSizeBalancing;
			isImmuneToDizzy = heoGameProperty.isImmuneToDizzy;
			disableWeapon = heoGameProperty.disableWeapon;
			gameTimeRatio = heoGameProperty.gameTimeRatio;
			maxHealthRatio = heoGameProperty.maxHealthRatio;
			maxPowerRatio = heoGameProperty.maxPowerRatio;
			powerRegenRatio = heoGameProperty.powerRegenRatio;
			createTime = heoGameProperty.createTime;
			closedSeatsMask = heoGameProperty.closedSeatsMask;
		}
	}

	public void UpdateProperty(GameSession session)
	{
		id = session.GameSessionId;
		ownerId = session.CreatorId;
		ip = session.IpAddress;
		port = session.Port;
		curGamerNum = session.CurrentPlayerSessionCount;
		if (session.GameProperties == null)
		{
			return;
		}
		List<GameProperty> gameProperties = session.GameProperties;
		gameProperties.ForEach(delegate(GameProperty p)
		{
			Debug.LogFormat("OnGameSessionChanged: key = {0} value = {1}", p.Key, p.Value);
			switch (p.Key)
			{
			case "guid":
				guid = p.Value;
				break;
			case "ownerId":
				ownerId = p.Value;
				break;
			case "isRoomMode":
				isRoomMode = bool.Parse(p.Value);
				break;
			case "isLanMode":
				isLanMode = bool.Parse(p.Value);
				break;
			case "isMigratedRoom":
				isMigratedRoom = bool.Parse(p.Value);
				break;
			case "hadMigrated":
				hadMigrated = bool.Parse(p.Value);
				break;
			case "mapIndexListStr":
				mapIndexListStr = p.Value;
				break;
			case "createTime":
				createTime = long.Parse(p.Value);
				break;
			case "currentIndex":
				currentIndex = int.Parse(p.Value);
				break;
			case "queueName":
				queueName = p.Value;
				break;
			default:
				Debug.LogErrorFormat("Unknown game property: ({0}:{1})", p.Key, p.Value);
				break;
			}
		});
		Deserialize(session.Name);
	}

	public void UpdateProperty(GameSessionPlacement session)
	{
		id = session.GameSessionId;
		ip = session.IpAddress;
		port = session.Port;
		curGamerNum = session.PlacedPlayerSessions.Count;
		placementId = session.PlacementId;
		if (session.GameProperties == null)
		{
			return;
		}
		List<GameProperty> gameProperties = session.GameProperties;
		gameProperties.ForEach(delegate(GameProperty p)
		{
			switch (p.Key)
			{
			case "guid":
				guid = p.Value;
				break;
			case "ownerId":
				ownerId = p.Value;
				break;
			case "isRoomMode":
				isRoomMode = bool.Parse(p.Value);
				break;
			case "isLanMode":
				isLanMode = bool.Parse(p.Value);
				break;
			case "isMigratedRoom":
				isMigratedRoom = bool.Parse(p.Value);
				break;
			case "hadMigrated":
				hadMigrated = bool.Parse(p.Value);
				break;
			case "mapIndexListStr":
				mapIndexListStr = p.Value;
				break;
			case "createTime":
				createTime = long.Parse(p.Value);
				break;
			case "currentIndex":
				currentIndex = int.Parse(p.Value);
				break;
			case "queueName":
				queueName = p.Value;
				break;
			default:
				Debug.LogErrorFormat("Unknown game property: ({0}:{1})", p.Key, p.Value);
				break;
			}
		});
		Deserialize(session.GameSessionName);
	}

	public void UpdateProperty(JObject session, bool isGameSessionPlacement)
	{
		id = (string)session["GameSessionId"];
		ip = (string)session["IpAddress"];
		port = (int)session["Port"];
		if (isGameSessionPlacement)
		{
			placementId = (string)session["PlacementId"];
		}
		if (!isGameSessionPlacement)
		{
			ownerId = (string)session["CreatorId"];
		}
		if (isGameSessionPlacement)
		{
			if (session["PlacedPlayerSessions"] != null)
			{
				curGamerNum = ((JArray)session["PlacedPlayerSessions"]).Count;
			}
			else
			{
				curGamerNum = 0;
			}
		}
		else
		{
			curGamerNum = (int)session["CurrentPlayerSessionCount"];
		}
		if (session["GameProperties"] == null)
		{
			return;
		}
		JArray jArray = (JArray)session["GameProperties"];
		foreach (JObject item in jArray.Children())
		{
			Debug.LogFormat("OnGameSessionChanged: key = {0} value = {1}", item["Key"], item["Value"]);
			switch ((string)item["Key"])
			{
			case "guid":
				guid = (string)item["Value"];
				continue;
			case "ownerId":
				ownerId = (string)item["Value"];
				continue;
			case "isRoomMode":
				isRoomMode = bool.Parse((string)item["Value"]);
				continue;
			case "isLanMode":
				isLanMode = bool.Parse((string)item["Value"]);
				continue;
			case "isMigratedRoom":
				isMigratedRoom = bool.Parse((string)item["Value"]);
				continue;
			case "hadMigrated":
				hadMigrated = bool.Parse((string)item["Value"]);
				continue;
			case "mapIndexListStr":
				mapIndexListStr = (string)item["Value"];
				continue;
			case "createTime":
				createTime = long.Parse((string)item["Value"]);
				continue;
			case "currentIndex":
				currentIndex = int.Parse((string)item["Value"]);
				continue;
			case "queueName":
				queueName = (string)item["Value"];
				continue;
			case "placementId":
				placementId = (string)item["placementId"];
				continue;
			}
			Debug.LogErrorFormat("Unknown game property: ({0}:{1})", item["Key"], item["Value"]);
		}
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}

	public void AddGamer(HeoGamer gamer)
	{
		if (migratedGamer != null && migratedGamer.ContainsKey(gamer.GetKey()))
		{
			HeoGamer heoGamer = migratedGamer[gamer.GetKey()];
			migratedGamer.Remove(gamer.GetKey());
			gamer.roomIndex = heoGamer.roomIndex;
			gamer.teamIndex = heoGamer.teamIndex;
			gamer.isReserved = true;
			Debug.LogFormat("Migrated gamer {0} connected.", gamer);
		}
		if (m_SessionIdToGamer.ContainsKey(gamer.sessionId))
		{
			RemoveConnectedGamer(gamer.sessionId);
			Debug.LogErrorFormat("Duplicated session id = {0}, gamer = {1}", gamer.sessionId, gamer);
		}
		AddNewConnectedGamer(gamer.sessionId, gamer);
		curGamerNum = m_SessionIdToGamer.Count;
		Debug.LogFormat("[HeoGameProperty] Add gamer:{0}, current connected gamer = {1}", gamer, curGamerNum);
	}

	public void RemoveGamer(string accountId, string sessionId)
	{
		if (string.IsNullOrEmpty(sessionId))
		{
			Debug.LogErrorFormat("Try to remove non-exist gamer, accountId = {0}, sessionId = {1}", accountId, sessionId ?? "null");
		}
		else if (m_SessionIdToGamer.ContainsKey(sessionId))
		{
			HeoGamer heoGamer = m_SessionIdToGamer[sessionId];
			RemoveConnectedGamer(sessionId);
			curGamerNum = m_SessionIdToGamer.Count;
			Debug.LogFormat("[HeoGameProperty] RemoveGamer gamer: {0}, current connected gamer = {1}", heoGamer, curGamerNum);
		}
		else
		{
			Debug.LogErrorFormat("Try to remove non-exist gamer, accountId: {0}, sessionId: {1}", accountId, sessionId);
		}
	}

	public List<HeoGamer> GetAllGamers()
	{
		List<HeoGamer> allConnectedGamers = GetAllConnectedGamers();
		if (migratedGamer != null)
		{
			allConnectedGamers.AddRange(migratedGamer.Values);
		}
		return allConnectedGamers;
	}

	public int GetAllConnectedCarbonBasedHeoGamersCount()
	{
		return m_ConnectedCarbonBasedHeoGamers.Count;
	}

	public List<HeoGamer> GetAllConnectedGamers()
	{
		return new List<HeoGamer>(m_SessionIdToGamer.Values);
	}

	public HashSet<string> GetAllAccountIds()
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (HeoGamer value in m_SessionIdToGamer.Values)
		{
			hashSet.Add(value.accountId);
		}
		return hashSet;
	}

	public HeoGamer GetGamer(string accountId, int localId)
	{
		foreach (HeoGamer value in m_SessionIdToGamer.Values)
		{
			if (value.accountId == accountId && value.localId == localId)
			{
				return value;
			}
		}
		return null;
	}

	public HeoGamer GetGamer(string accountId, string sessionId)
	{
		if (!string.IsNullOrEmpty(sessionId) && m_SessionIdToGamer.ContainsKey(sessionId))
		{
			return m_SessionIdToGamer[sessionId];
		}
		return null;
	}

	public static void CalcPwdHash(string pwd, Action<string> callback)
	{
		new CalcPwdHashTask(callback).Execute(pwd);
	}

	public static void VerifyPwdHash(string pwd, string pwdHash, Action<bool> callback)
	{
		new VerifyPwdHashTask(callback).Execute(pwd, pwdHash);
	}

	public static void VerifyInvitationToken(string inviteeToken, string inviterToken, Action<bool> callback)
	{
		new VerifyInvitationTokenTask(callback).Execute(inviteeToken, inviterToken);
	}

	public void ClearAllGamer()
	{
		Debug.LogFormat("[HeoGameProperty] ClearAllGamer");
		m_SessionIdToGamer.Clear();
		m_ConnectedCarbonBasedHeoGamers.Clear();
		m_ConnectedSiliconBasedHeoGamers.Clear();
	}

	public void AddNewConnectedGamer(string gamerSessionId, HeoGamer heoGamer)
	{
		Debug.LogFormat("[HeoGameProperty] AddNewConnectedGamer gamerSessionId:{0}, heoGamer:{1}", gamerSessionId, heoGamer);
		m_SessionIdToGamer.Add(gamerSessionId, heoGamer);
		if (heoGamer.accountId == "AiClientId")
		{
			m_ConnectedSiliconBasedHeoGamers.Add(gamerSessionId, heoGamer);
		}
		else
		{
			m_ConnectedCarbonBasedHeoGamers.Add(gamerSessionId, heoGamer);
		}
	}

	public void RemoveConnectedGamer(string gamerSessionId)
	{
		Debug.LogFormat("[HeoGameProperty] RemoveConnectedGamer gamerSessionId:{0}", gamerSessionId);
		m_SessionIdToGamer.Remove(gamerSessionId);
		if (m_ConnectedCarbonBasedHeoGamers.ContainsKey(gamerSessionId))
		{
			m_ConnectedCarbonBasedHeoGamers.Remove(gamerSessionId);
		}
		if (m_ConnectedSiliconBasedHeoGamers.ContainsKey(gamerSessionId))
		{
			m_ConnectedSiliconBasedHeoGamers.Remove(gamerSessionId);
		}
	}

	public void UpdateCurMapId(int mapIndex)
	{
		Debug.LogFormat("[HeoGameProperty] UpdateCurMapId");
		if (shuffledIndexes != null && shuffledIndexes.Length != 0)
		{
			if (shuffledIndexes.Length >= mapIndex)
			{
				int num = Mathf.Max(0, mapIndex - 1);
				curMapId = shuffledIndexes[num];
			}
			else
			{
				curMapId = shuffledIndexes[0];
			}
		}
		else
		{
			curMapId = 1;
		}
	}

	public string Serialize()
	{
		byte[] array = new byte[1024];
		int index = 0;
		index = EncodeString(array, pwdHash, index);
		array[index++] = (byte)gameModeType;
		array[index++] = (byte)observerNum;
		array[index++] = (byte)(isGaming ? 1u : 0u);
		array[index++] = (byte)(hadMigrated ? 1u : 0u);
		index = EncodeShort(array, closedSeatsMask, index);
		array[index++] = (byte)curMapId;
		array[index++] = (byte)(reselectCharacterEveryGame ? 1u : 0u);
		array[index++] = (byte)(teamSizeBalancing ? 1u : 0u);
		array[index++] = (byte)(isImmuneToDizzy ? 1u : 0u);
		array[index++] = (byte)(disableWeapon ? 1u : 0u);
		array[index++] = Convert.ToByte(gameTimeRatio);
		array[index++] = Convert.ToByte(maxHealthRatio);
		array[index++] = Convert.ToByte(maxPowerRatio);
		array[index++] = Convert.ToByte(powerRegenRatio);
		return UnityWebRequest.EscapeURL(roomName + "|" + Convert.ToBase64String(array, 0, index), Encoding.UTF8);
	}

	private int EncodeString(byte[] buf, string s, int index)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(s ?? string.Empty);
		buf[index++] = (byte)bytes.Length;
		bytes.CopyTo(buf, index);
		index += bytes.Length;
		return index;
	}

	private int EncodeShort(byte[] buf, short value, int i)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		buf[i++] = (byte)bytes.Length;
		bytes.CopyTo(buf, i);
		return i + bytes.Length;
	}

	public bool Deserialize(string base64)
	{
		if (string.IsNullOrEmpty(base64))
		{
			return false;
		}
		try
		{
			return DeserializeInternal(base64);
		}
		catch (IndexOutOfRangeException ex)
		{
			Debug.LogErrorFormat("[HeoGameProperty](Deserialize) failed, ex = ", ex);
			return false;
		}
	}

	private bool DeserializeInternal(string base64)
	{
		base64 = UnityWebRequest.UnEscapeURL(base64, Encoding.UTF8);
		string[] array = base64.Split('|');
		if (array.Length < 2)
		{
			Debug.LogFormat("UpdateGameProperty: No serialized property in base64, base64 is {0}, splits.length is {1}", base64, array.Length);
			roomName = base64;
			return false;
		}
		roomName = string.Join(null, array, 0, array.Length - 1);
		byte[] array2 = Convert.FromBase64String(array[array.Length - 1]);
		int i = 0;
		pwdHash = DecodeString(array2, ref i);
		gameModeType = (GlobalVariables.GameModeType)array2[i++];
		observerNum = array2[i++];
		isGaming = array2[i++] == 1;
		hadMigrated = array2[i++] == 1;
		closedSeatsMask = DecodeShort(array2, ref i);
		if (i < array2.Length)
		{
			curMapId = array2[i++];
		}
		else
		{
			Debug.LogWarningFormat("[HeoGameProperty] No curMapId is found, may be server is running old version?");
		}
		reselectCharacterEveryGame = array2[i++] == 1;
		teamSizeBalancing = array2[i++] == 1;
		isImmuneToDizzy = array2[i++] == 1;
		disableWeapon = array2[i++] == 1;
		gameTimeRatio = Convert.ToInt32(array2[i++]);
		maxHealthRatio = Convert.ToInt32(array2[i++]);
		maxPowerRatio = Convert.ToInt32(array2[i++]);
		powerRegenRatio = Convert.ToInt32(array2[i++]);
		return true;
	}

	private string DecodeString(byte[] buf, ref int i)
	{
		int num = buf[i++];
		string @string = Encoding.ASCII.GetString(buf, i, num);
		i += num;
		return @string;
	}

	private short DecodeShort(byte[] buf, ref int i)
	{
		int num = buf[i++];
		byte[] array = new byte[num];
		for (int j = 0; j < num; j++)
		{
			array[j] = buf[i + j];
		}
		i += num;
		return BitConverter.ToInt16(array, 0);
	}

	public List<GameProperty> ToGamePropertyList()
	{
		List<GameProperty> list = new List<GameProperty>();
		list.Add(new GameProperty
		{
			Key = "isLanMode",
			Value = isLanMode.ToString()
		});
		list.Add(new GameProperty
		{
			Key = "isRoomMode",
			Value = isRoomMode.ToString()
		});
		list.Add(new GameProperty
		{
			Key = "createTime",
			Value = createTime.ToString()
		});
		list.Add(new GameProperty
		{
			Key = "isMigratedRoom",
			Value = isMigratedRoom.ToString()
		});
		list.Add(new GameProperty
		{
			Key = "hadMigrated",
			Value = hadMigrated.ToString()
		});
		list.Add(new GameProperty
		{
			Key = "currentIndex",
			Value = currentIndex.ToString()
		});
		if (!string.IsNullOrEmpty(guid))
		{
			list.Add(new GameProperty
			{
				Key = "guid",
				Value = guid
			});
		}
		if (ownerId != null)
		{
			list.Add(new GameProperty
			{
				Key = "ownerId",
				Value = ownerId
			});
		}
		if (mapIndexListStr != null)
		{
			list.Add(new GameProperty
			{
				Key = "mapIndexListStr",
				Value = mapIndexListStr
			});
		}
		if (!string.IsNullOrEmpty(queueName))
		{
			list.Add(new GameProperty
			{
				Key = "queueName",
				Value = queueName
			});
		}
		return list;
	}

	public JArray GetJArrayForGameProperties()
	{
		JArray jArray = new JArray();
		JObject item = new JObject
		{
			["Key"] = "isLanMode",
			["Value"] = isLanMode.ToString()
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "isRoomMode",
			["Value"] = isRoomMode.ToString()
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "createTime",
			["Value"] = createTime.ToString()
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "isMigratedRoom",
			["Value"] = isMigratedRoom.ToString()
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "hadMigrated",
			["Value"] = hadMigrated.ToString()
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "currentIndex",
			["Value"] = currentIndex.ToString()
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "guid",
			["Value"] = guid
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "queueName",
			["Value"] = queueName
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "placementId",
			["Value"] = placementId
		};
		jArray.Add(item);
		if (ownerId != null)
		{
			item = new JObject
			{
				["Key"] = "ownerId",
				["Value"] = ownerId
			};
			jArray.Add(item);
		}
		if (mapIndexListStr != null)
		{
			item = new JObject
			{
				["Key"] = "mapIndexListStr",
				["Value"] = mapIndexListStr
			};
			jArray.Add(item);
		}
		return jArray;
	}

	public JObject ToJObject()
	{
		JObject jObject = new JObject();
		jObject["isLanMode"] = isLanMode;
		jObject["isRoomMode"] = isRoomMode;
		jObject["curGamerNum"] = curGamerNum;
		jObject["observerNum"] = observerNum;
		jObject["id"] = id;
		jObject["ip"] = ip;
		jObject["port"] = port;
		jObject["ownerId"] = ownerId;
		jObject["guid"] = guid;
		jObject["roomName"] = roomName;
		jObject["queueName"] = queueName;
		jObject["shuffledIndexes"] = ConvertIntArrayToString(shuffledIndexes);
		jObject["mapIndexListStr"] = mapIndexListStr;
		jObject["gameModeType"] = gameModeType.ToString();
		jObject["currentIndex"] = currentIndex;
		jObject["curMapId"] = curMapId;
		jObject["pwdHash"] = pwdHash;
		jObject["isGaming"] = isGaming;
		jObject["ping"] = ping;
		jObject["isMigratedRoom"] = isMigratedRoom;
		jObject["hadMigrated"] = hadMigrated;
		jObject["curMapId"] = curMapId;
		jObject["reselectCharacterEveryGame"] = reselectCharacterEveryGame;
		jObject["teamSizeBalancing"] = teamSizeBalancing;
		jObject["isImmuneToDizzy"] = isImmuneToDizzy;
		jObject["disableWeapon"] = disableWeapon;
		jObject["gameTimeRatio"] = gameTimeRatio;
		jObject["maxHealthRatio"] = maxHealthRatio;
		jObject["maxPowerRatio"] = maxPowerRatio;
		jObject["powerRegenRatio"] = powerRegenRatio;
		jObject["createTime"] = createTime;
		jObject["closedSeatsMask"] = closedSeatsMask;
		jObject["migratedRoomId"] = migratedRoomId;
		jObject["maxGamerNum"] = maxGamerNum;
		return jObject;
	}

	private string ConvertIntArrayToString(int[] a)
	{
		if (a == null)
		{
			return "";
		}
		return string.Join("-", a);
	}

	private int[] ConvertStringToIntArray(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return null;
		}
		List<int> list = new List<int>();
		string[] array = s.Split('-');
		string[] array2 = array;
		foreach (string s2 in array2)
		{
			list.Add(int.Parse(s2));
		}
		return list.ToArray();
	}

	private bool ConvertStringToBool(string s)
	{
		if (s == "0")
		{
			return false;
		}
		if (s == "1")
		{
			return true;
		}
		if (bool.TryParse(s, out var result))
		{
			return result;
		}
		Debug.LogErrorFormat("ConvertStringToBool: error, {0}", s);
		return false;
	}
}
