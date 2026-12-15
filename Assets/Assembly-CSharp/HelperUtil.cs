using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Bolt;
using Character;
using ConfigData;
using Crosstales.BWF;
using Crosstales.BWF.Model;
using DG.Tweening;
using I2.Loc;
using Network;
using Rewired;
using UnityEngine;

public class HelperUtil : MonoBehaviour
{
	public static int maxValidPosition = 8;

	private static float s_Interval = 1.6f;

	private static bool s_IsRedPillRead = false;

	private static bool s_IsRedPillExist = false;

	private static string s_RedPillKey = string.Empty;

	private static float[] s_PosX = new float[10] { 0f, 1f, -1f, 2f, -2f, 3f, -3f, 4f, -4f, 5f };

	private static Dictionary<float, int> m_PercentToInt = new Dictionary<float, int>
	{
		{ 0.08f, 1 },
		{ 0.5f, 2 },
		{ 1f, 3 },
		{ 1.5f, 4 },
		{ 2f, 5 }
	};

	private static Dictionary<int, float> m_IntToPercent = new Dictionary<int, float>
	{
		{ 1, 0.08f },
		{ 2, 0.5f },
		{ 3, 1f },
		{ 4, 1.5f },
		{ 5, 2f }
	};

	public static string kOnePercent = "1%";

	public static string kFiftyPercent = "50%";

	public static string kOneHundredPercent = "100%";

	public static string kOneHundredAndFiftyPercent = "150%";

	public static string kTwoHundredPercent = "200%";

	private static bool m_IsGetUtcNowThrowException = false;

	private static DateTime m_DateTimeUtcNow = DateTime.MinValue;

	private static bool m_IsGetNowThrowException = false;

	private static DateTime m_DateTimeNow = DateTime.MinValue;

	public static DateTime dateTimeUtcNow
	{
		get
		{
			if (!m_IsGetUtcNowThrowException)
			{
				try
				{
					m_DateTimeUtcNow = DateTime.UtcNow;
				}
				catch (Exception arg)
				{
					m_IsGetUtcNowThrowException = true;
					Debug.LogError($"[StaticGameInfo] get utc time exception:{arg}");
				}
			}
			return m_DateTimeUtcNow;
		}
	}

	public static DateTime dateTimeNow
	{
		get
		{
			if (!m_IsGetNowThrowException)
			{
				try
				{
					m_DateTimeNow = DateTime.Now;
				}
				catch (Exception arg)
				{
					m_IsGetNowThrowException = true;
					Debug.LogError($"[StaticGameInfo] get time exception:{arg}");
				}
			}
			return m_DateTimeNow;
		}
	}

	public static int ColorToInt(Color color)
	{
		int num = 0;
		int num2 = (int)(color.r * 255f);
		int num3 = (int)(color.g * 255f);
		int num4 = (int)(color.b * 255f);
		int num5 = (int)(color.a * 255f);
		num |= num2;
		num |= num3 << 8;
		num |= num4 << 16;
		return num | (num5 << 24);
	}

	public static Color IntToColor(int c)
	{
		return new Color((float)(c & 0xFF) / 255f, (float)((c >> 8) & 0xFF) / 255f, (float)((c >> 16) & 0xFF) / 255f, (float)((c >> 24) & 0xFF) / 255f);
	}

	public static Vector3 StringToVector3(string pVector3)
	{
		if (string.IsNullOrEmpty(pVector3))
		{
			return Vector3.zero;
		}
		if (pVector3.StartsWith("(") && pVector3.EndsWith(")"))
		{
			pVector3 = pVector3.Substring(1, pVector3.Length - 2);
			string[] array = pVector3.Split(',');
			if (array.Length != 3)
			{
				return Vector3.zero;
			}
			if (!float.TryParse(array[0], out var result))
			{
				result = 0f;
			}
			if (!float.TryParse(array[1], out var result2))
			{
				result2 = 0f;
			}
			if (!float.TryParse(array[2], out var result3))
			{
				result3 = 0f;
			}
			return new Vector3(result, result2, result3);
		}
		return Vector3.zero;
	}

	public static GameObject InstantiateResourcesPrefab(string resourcesPath, string gameObjectName, Transform parentTransform)
	{
		GameObject original = Resources.Load(resourcesPath) as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate(original);
		gameObject.gameObject.name = gameObjectName;
		gameObject.transform.SetParent(parentTransform, worldPositionStays: false);
		return gameObject;
	}

	public static int GetScoreByKillNumberAndWinNumber(int killNumber, int winNumber)
	{
		return winNumber * 10 + killNumber * 5;
	}

	public static int GetKillNumber(int score, int winNumber)
	{
		return (score - winNumber * 10) / 5;
	}

	public static Quaternion GetCharacterRotation()
	{
		return Quaternion.Euler(0f, 25f, 0f);
	}

	private static float GetCharacterPosY(int index)
	{
		return 120f;
	}

	private static float GetCharacterPosZ(int index, int firstRowNum)
	{
		index = Math.Min(9, index);
		if (index < firstRowNum)
		{
			return 0f;
		}
		return -1f * s_Interval;
	}

	private static float GetCharacterPosX(int index, int firstRowNum)
	{
		index = Math.Min(9, index);
		float num = s_PosX[index];
		if (firstRowNum % 2 == 0)
		{
			num -= 0.5f;
		}
		return num * s_Interval;
	}

	public static Vector3 GetCharacterPos(int index, int firstRowNum)
	{
		return new Vector3(GetCharacterPosX(index, firstRowNum), GetCharacterPosY(index), GetCharacterPosZ(index, firstRowNum));
	}

	public static void ChangeLayerRecursively(GameObject go, int layer)
	{
		if (!(go == null))
		{
			ChangeLayerRecursively(go.transform, layer);
		}
	}

	public static void ChangeLayerRecursively(Transform root, int layer)
	{
		if (root == null)
		{
			return;
		}
		root.gameObject.layer = layer;
		foreach (Transform item in root)
		{
			ChangeLayerRecursively(item, layer);
		}
	}

	public static string CombinePaths(params string[] paths)
	{
		if (paths == null)
		{
			return null;
		}
		string text = paths[0];
		for (int i = 1; i < paths.Length; i++)
		{
			text = Path.Combine(text, paths[i]);
		}
		return text;
	}

	public static string GetLocalIPAddress()
	{
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			NetworkInterfaceType networkInterfaceType = NetworkInterfaceType.Wireless80211;
			NetworkInterfaceType networkInterfaceType2 = NetworkInterfaceType.Ethernet;
			if ((networkInterface.NetworkInterfaceType != networkInterfaceType && networkInterface.NetworkInterfaceType != networkInterfaceType2) || networkInterface.OperationalStatus != OperationalStatus.Up)
			{
				continue;
			}
			foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
			{
				if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork && !object.Equals(unicastAddress.Address, IPAddress.Loopback))
				{
					return unicastAddress.Address.ToString();
				}
			}
		}
		throw new Exception("No network adapters with an IPv4 address in the system!");
	}

	public static void BoltLoadScene(string sceneName)
	{
		Debug.LogFormat("BoltLoadScene sceneName:{0}", sceneName);
		BoltNetwork.LoadScene(sceneName);
	}

	public static bool IsGameScene(string sceneName)
	{
		return !string.IsNullOrEmpty(sceneName) && sceneName != "Menu" && sceneName != "HallScene" && sceneName != "NetworkDefaultScene" && sceneName != "000_Tutorial" && sceneName != "RoomScene";
	}

	public static Rect RectTransform(Rect rect, RectTransform from, RectTransform to)
	{
		Matrix4x4 matrix4x = to.worldToLocalMatrix * from.localToWorldMatrix;
		Vector3 vector = matrix4x.MultiplyPoint(rect.min);
		Vector3 vector2 = matrix4x.MultiplyPoint(rect.max);
		rect.min = vector;
		rect.max = vector2;
		return rect;
	}

	public static Vector3 RectTransformPoint(Vector3 pos, RectTransform from, RectTransform to)
	{
		return (to.worldToLocalMatrix * from.localToWorldMatrix).MultiplyPoint(pos);
	}

	public static bool RectContains(Rect container, Rect child)
	{
		return child.xMin >= container.xMin && child.xMax <= container.xMax && child.yMin >= container.yMin && child.yMax <= container.yMax;
	}

	public static Bounds GetBoundsOfColliders(Collider[] colliders)
	{
		Bounds result = default(Bounds);
		if (colliders != null)
		{
			if (colliders.Length != 0)
			{
				result = colliders[0].bounds;
			}
			foreach (Collider collider in colliders)
			{
				if (collider != null && collider.enabled)
				{
					result.Encapsulate(collider.bounds);
				}
			}
		}
		return result;
	}

	public static string GeneratePlayerSessionForLan(string accountId)
	{
		return $"{accountId}-{UnityEngine.Random.Range(0, 1000000).ToString()}";
	}

	public static bool IsRandomOrTeamMode(GlobalVariables.GameModeType gameModeType)
	{
		if (gameModeType == GlobalVariables.GameModeType.RandomTeam)
		{
			return true;
		}
		return IsTeamMode(gameModeType);
	}

	public static bool IsTeamMode(GlobalVariables.GameModeType gameModeType)
	{
		return gameModeType == GlobalVariables.GameModeType.CaptureTheFlagTeamMode || gameModeType == GlobalVariables.GameModeType.DeathMatchTeamMode;
	}

	public static WaitingCharacterType GetCharacterTypeByRoomIndex(int roomIndex)
	{
		if (roomIndex > 0 && roomIndex <= 8)
		{
			return WaitingCharacterType.Player;
		}
		if (roomIndex > 8 && roomIndex <= 12)
		{
			return WaitingCharacterType.Spectator;
		}
		return WaitingCharacterType.Unknown;
	}

	public static BoltEntity BoltInstantiateScopeAll(PrefabId prefabId)
	{
		BoltEntity boltEntity = BoltNetwork.Instantiate(prefabId);
		boltEntity.SetScopeAll(inScope: true);
		return boltEntity;
	}

	public static int[] StrToMapIndexList(string mapIndexListStr)
	{
		Debug.LogFormat("[HelperUtil] StrToMapIndexList:{0}", mapIndexListStr);
		if (!string.IsNullOrEmpty(mapIndexListStr))
		{
			string[] array = mapIndexListStr.Split(';');
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = int.Parse(array[i]);
			}
			return array2;
		}
		return null;
	}

	public static string MapIndexListToStr(int[] mapIndexList)
	{
		string empty = string.Empty;
		if (mapIndexList == null || mapIndexList.Length == 0)
		{
			return empty;
		}
		empty = mapIndexList[0].ToString();
		for (int i = 1; i < mapIndexList.Length; i++)
		{
			empty += $";{mapIndexList[i]}";
		}
		return empty;
	}

	public static int[] ShuffleIndexes(int[] indexes)
	{
		if (indexes == null || indexes.Length <= 1)
		{
			return indexes;
		}
		for (int i = 0; i < indexes.Length - 1; i++)
		{
			int max = indexes.Length;
			int num = UnityEngine.Random.Range(i, max);
			int num2 = indexes[i];
			indexes[i] = indexes[num];
			indexes[num] = num2;
		}
		return indexes;
	}

	public static string ShuffleMapIndexListStr(string mapIndexListStr)
	{
		int[] indexes = StrToMapIndexList(mapIndexListStr);
		indexes = ShuffleIndexes(indexes);
		return MapIndexListToStr(indexes);
	}

	public static GlobalVariables.GameModeTeamType GetGameModeTeamType(GlobalVariables.GameModeType gameModeType)
	{
		if (gameModeType == GlobalVariables.GameModeType.RandomSolo || gameModeType == GlobalVariables.GameModeType.RandomTeam)
		{
			return GlobalVariables.GameModeTeamType.Random;
		}
		if (gameModeType == GlobalVariables.GameModeType.DeathMatchSolo || gameModeType == GlobalVariables.GameModeType.RoundBaseSolo)
		{
			return GlobalVariables.GameModeTeamType.Solo;
		}
		if (gameModeType == GlobalVariables.GameModeType.DeathMatchTeamMode || gameModeType == GlobalVariables.GameModeType.CaptureTheFlagTeamMode)
		{
			return GlobalVariables.GameModeTeamType.Team;
		}
		return GlobalVariables.GameModeTeamType.Unknown;
	}

	public static GlobalVariables.GameMode GetGameMode(GlobalVariables.GameModeType gameModeType)
	{
		if (gameModeType == GlobalVariables.GameModeType.RandomSolo || gameModeType == GlobalVariables.GameModeType.RandomTeam)
		{
			return GlobalVariables.GameMode.Random;
		}
		if (gameModeType == GlobalVariables.GameModeType.DeathMatchSolo || gameModeType == GlobalVariables.GameModeType.DeathMatchTeamMode)
		{
			return GlobalVariables.GameMode.DeathMatch;
		}
		return gameModeType switch
		{
			GlobalVariables.GameModeType.RoundBaseSolo => GlobalVariables.GameMode.RoundBase, 
			GlobalVariables.GameModeType.CaptureTheFlagTeamMode => GlobalVariables.GameMode.CaptureTheFlag, 
			_ => GlobalVariables.GameMode.Unknown, 
		};
	}

	public static int[] GenerateRandomMapList(GlobalVariables.GameModeType gameModeType, int lastMapIndex = 0)
	{
		if (gameModeType == GlobalVariables.GameModeType.Unknown)
		{
			return null;
		}
		int[] array = null;
		Dictionary<int, SelectableScene> allSelectableScene = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllSelectableScene();
		Dictionary<int, SelectableScene> source = allSelectableScene.Where((KeyValuePair<int, SelectableScene> keyValuePair) => keyValuePair.Value.isFormalMap).ToDictionary((KeyValuePair<int, SelectableScene> keyValuePair) => keyValuePair.Key, (KeyValuePair<int, SelectableScene> keyValuePair) => keyValuePair.Value);
		List<int> list = new List<int>();
		if (gameModeType == GlobalVariables.GameModeType.RandomSolo)
		{
			list.AddRange(source.Where(delegate(KeyValuePair<int, SelectableScene> selectableScene)
			{
				KeyValuePair<int, SelectableScene> keyValuePair7 = selectableScene;
				return !keyValuePair7.Value.isTeamMode;
			}).Select(delegate(KeyValuePair<int, SelectableScene> selectableScene)
			{
				KeyValuePair<int, SelectableScene> keyValuePair6 = selectableScene;
				return keyValuePair6.Key;
			}));
		}
		else if (gameModeType == GlobalVariables.GameModeType.RandomTeam)
		{
			list.AddRange(source.Where(delegate(KeyValuePair<int, SelectableScene> selectableScene)
			{
				KeyValuePair<int, SelectableScene> keyValuePair5 = selectableScene;
				return keyValuePair5.Value.isTeamMode;
			}).Select(delegate(KeyValuePair<int, SelectableScene> selectableScene)
			{
				KeyValuePair<int, SelectableScene> keyValuePair4 = selectableScene;
				return keyValuePair4.Key;
			}));
		}
		else
		{
			list.AddRange(source.Where(delegate(KeyValuePair<int, SelectableScene> selectableScene)
			{
				KeyValuePair<int, SelectableScene> keyValuePair3 = selectableScene;
				return keyValuePair3.Value.gameModeType == gameModeType.ToString();
			}).Select(delegate(KeyValuePair<int, SelectableScene> selectableScene)
			{
				KeyValuePair<int, SelectableScene> keyValuePair2 = selectableScene;
				return keyValuePair2.Key;
			}));
		}
		array = list.ToArray();
		array = ShuffleIndexes(array);
		if (lastMapIndex >= 1 && array[0] == lastMapIndex)
		{
			int num = array[array.Length - 1];
			array[array.Length - 1] = lastMapIndex;
			array[0] = num;
		}
		return array;
	}

	private static string GetAiName(string aiOriName)
	{
		return string.IsNullOrEmpty(aiOriName) ? string.Empty : string.Format(ScriptLocalization.Lobby.AI_Player, aiOriName);
	}

	public static string GetDisplayName(MainController mainController)
	{
		if (mainController == null)
		{
			return string.Empty;
		}
		return (mainController.clientId == "AiClientId") ? GetAiName(mainController.playerName) : mainController.playerName;
	}

	public static string GetDisplayName(WaitingCharacter waitingCharacter)
	{
		if (waitingCharacter == null)
		{
			return string.Empty;
		}
		return (waitingCharacter.accountId == "AiClientId") ? GetAiName(waitingCharacter.characterName) : waitingCharacter.characterName;
	}

	private static void ReadRedPill()
	{
		if (!s_IsRedPillRead)
		{
			string path = "C:/Red.pill";
			s_IsRedPillExist = File.Exists(path);
			if (!s_IsRedPillExist)
			{
				string currentDirectory = Directory.GetCurrentDirectory();
				string pathRoot = Path.GetPathRoot(currentDirectory);
				path = pathRoot + "Red.pill";
				s_IsRedPillExist = File.Exists(path);
			}
			if (!s_IsRedPillExist)
			{
				path = Application.persistentDataPath + "/Red.pill";
				s_IsRedPillExist = File.Exists(path);
			}
			if (s_IsRedPillExist)
			{
				s_RedPillKey = File.ReadAllText(path);
			}
			s_IsRedPillRead = true;
		}
	}

	public static bool IsRedPillExist()
	{
		if (!s_IsRedPillRead)
		{
			ReadRedPill();
		}
		return s_IsRedPillExist;
	}

	public static string GetRedPillKey()
	{
		if (!s_IsRedPillRead)
		{
			ReadRedPill();
		}
		return s_RedPillKey;
	}

	public static int PercentToInt(float percent)
	{
		if (!m_PercentToInt.ContainsKey(percent))
		{
			percent = 1f;
		}
		return m_PercentToInt[percent];
	}

	public static float IntToPercent(int value)
	{
		if (!m_IntToPercent.ContainsKey(value))
		{
			value = 3;
		}
		return m_IntToPercent[value];
	}

	public static float StringToFloat(string str)
	{
		if (str == kOnePercent)
		{
			return 0.08f;
		}
		if (str == kFiftyPercent)
		{
			return 0.5f;
		}
		if (str == kOneHundredPercent)
		{
			return 1f;
		}
		if (str == kOneHundredAndFiftyPercent)
		{
			return 1.5f;
		}
		if (str == kTwoHundredPercent)
		{
			return 2f;
		}
		return 1f;
	}

	public static string FloatToString(float ratio)
	{
		if (Mathf.Approximately(ratio, 0.08f))
		{
			return kOnePercent;
		}
		if (Mathf.Approximately(ratio, 0.5f))
		{
			return kFiftyPercent;
		}
		if (Mathf.Approximately(ratio, 1f))
		{
			return kOneHundredPercent;
		}
		if (Mathf.Approximately(ratio, 1.5f))
		{
			return kOneHundredAndFiftyPercent;
		}
		if (Mathf.Approximately(ratio, 2f))
		{
			return kTwoHundredPercent;
		}
		return string.Empty;
	}

	public static void KillTween(Tween tween)
	{
		if (tween != null && tween.active)
		{
			tween.Kill();
			tween = null;
		}
	}

	public static Color Lerp(Color oriColor, Color desColor, float ratio)
	{
		return oriColor + (desColor - oriColor) * Mathf.Clamp01(ratio);
	}

	public static string ValidateAccountName(string oriName)
	{
		if (string.IsNullOrEmpty(oriName))
		{
			return "***";
		}
		string text = oriName.Replace(" ", string.Empty);
		text = BWFManager.ReplaceAll(text, ManagerMask.BadWord);
		if (text.Length < 2)
		{
			text += "*";
			while (text.Length < 2)
			{
				text += "*";
			}
		}
		else if (text.Length > 12)
		{
			text = text.Substring(0, 12);
		}
		return text;
	}

	public static int GetMouseButtonCount()
	{
		if (!ReInput.isReady)
		{
			return 2;
		}
		return ReInput.controllers.Mouse.buttonCount;
	}

	public static Transform GetChild(Transform currentTransform, string gameObjectName)
	{
		if (currentTransform == null)
		{
			return null;
		}
		for (int i = 0; i < currentTransform.childCount; i++)
		{
			Transform child = currentTransform.GetChild(i);
			if (child.gameObject.name == gameObjectName)
			{
				return child;
			}
			Transform child2 = GetChild(child, gameObjectName);
			if (child2 != null)
			{
				return child2;
			}
		}
		return null;
	}
}
